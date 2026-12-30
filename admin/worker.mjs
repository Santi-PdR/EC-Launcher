import { S3Client, PutObjectCommand, GetObjectCommand, ListObjectsV2Command, DeleteObjectCommand } from '@aws-sdk/client-s3';

const EXPERIENCE_IDS = ['siege', 'ghouls', 'eternal', 'jobs'];
const BUCKET = 'eternal-craft-packs';
const COOKIE = 'ec_owner_session';
const SESSION_SECONDS = 900;
const MAX_UPLOAD = 95 * 1024 * 1024;
const attempts = new Map();

const json = (data, status = 200, headers = {}) => new Response(JSON.stringify(data), {
  status, headers: { 'content-type': 'application/json; charset=utf-8', 'cache-control': 'no-store', ...headers },
});
const fail = (message, status = 400) => json({ error: message }, status);
const bytes = value => new TextEncoder().encode(value);
const toBase64Url = data => btoa(String.fromCharCode(...new Uint8Array(data))).replaceAll('+', '-').replaceAll('/', '_').replaceAll('=', '');
const fromBase64Url = value => Uint8Array.from(atob(value.replace(/-/g, '+').replace(/_/g, '/') + '='.repeat((4 - value.length % 4) % 4)), c => c.charCodeAt(0));

async function mac(secret, value) {
  const key = await crypto.subtle.importKey('raw', bytes(secret), { name: 'HMAC', hash: 'SHA-256' }, false, ['sign']);
  return toBase64Url(await crypto.subtle.sign('HMAC', key, bytes(value)));
}
async function samePassword(actual, expected) {
  const [a, b] = await Promise.all([
    crypto.subtle.digest('SHA-256', bytes(String(actual))),
    crypto.subtle.digest('SHA-256', bytes(String(expected))),
  ]);
  const aa = new Uint8Array(a), bb = new Uint8Array(b);
  let mismatch = 0;
  for (let i = 0; i < aa.length; i++) mismatch |= aa[i] ^ bb[i];
  return mismatch === 0;
}
async function sessionToken(secret) {
  const payload = toBase64Url(bytes(JSON.stringify({ exp: Date.now() + SESSION_SECONDS * 1000, nonce: crypto.randomUUID() })));
  return payload + '.' + await mac(secret, payload);
}
async function validSession(request, secret) {
  const cookie = request.headers.get('cookie') || '';
  const item = (request.headers.get('cookie') || '').split(';').map(part => part.trim()).find(part => part.startsWith(COOKIE + '='));
  const value = item ? item.slice(COOKIE.length + 1) : '';
  if (!value) return false;
  const [payload, signature, extra] = value.split('.');
  if (!payload || !signature || extra) return false;
  const expected = await mac(secret, payload);
  if (!await samePassword(signature, expected)) return false;
  try { return JSON.parse(new TextDecoder().decode(fromBase64Url(payload))).exp > Date.now(); } catch { return false; }
}
function cookie(value, maxAge = SESSION_SECONDS) {
  return COOKIE + '=' + value + '; Path=/; HttpOnly; Secure; SameSite=Strict; Max-Age=' + maxAge;
}
function sameOrigin(request) { return request.headers.get('origin') === new URL(request.url).origin; }
function clientFor(env) {
  if (!env.DBBYTE_ACCESS_KEY_ID || !env.DBBYTE_API_KEY) throw new Error('Falta configurar el destino de almacenamiento.');
  return new S3Client({
    endpoint: 'https://s3.dbbyte.com', region: 'us-east-1', forcePathStyle: true,
    credentials: { accessKeyId: env.DBBYTE_ACCESS_KEY_ID, secretAccessKey: env.DBBYTE_API_KEY },
    requestChecksumCalculation: 'WHEN_REQUIRED', responseChecksumValidation: 'WHEN_REQUIRED',
  });
}
function validExperience(id) { return EXPERIENCE_IDS.includes(id); }
function objectContentType(path) {
  const name = path.toLowerCase();
  if (name.endsWith('.jar') || name.endsWith('.zip')) return 'application/zip';
  if (name.endsWith('.json')) return 'application/json';
  if (['.cfg', '.properties', '.toml', '.txt'].some(ext => name.endsWith(ext))) return 'text/plain; charset=utf-8';
  if (name.endsWith('.png')) return 'image/png';
  if (name.endsWith('.jpg') || name.endsWith('.jpeg')) return 'image/jpeg';
  return 'application/octet-stream';
}
function safePath(value) {
  const path = String(value || '').replaceAll(String.fromCharCode(92), '/');
  if (!path || path.length > 240 || path.startsWith('/') || path.includes(String.fromCharCode(0)) || path.split('/').some(part => !part || part === '.' || part === '..')) return null;
  if (!path.split('/').every(part => /^[A-Za-z0-9._ -]+$/.test(part))) return null;
  return path;
}
function publicManifestUrl(env, id) {
  if (!env.DBBYTE_PUBLIC_BASE) throw new Error('Falta configurar la URL pública del bucket.');
  return new URL(encodeURIComponent(id) + '/manifest.json', env.DBBYTE_PUBLIC_BASE.endsWith('/') ? env.DBBYTE_PUBLIC_BASE : env.DBBYTE_PUBLIC_BASE + '/').href;
}
async function objectText(client, key) {
  try {
    const result = await client.send(new GetObjectCommand({ Bucket: BUCKET, Key: key }));
    return await result.Body.transformToString();
  } catch (error) {
    if (error?.$metadata?.httpStatusCode === 404 || error?.name === 'NoSuchKey' || error?.name === 'NotFound') return null;
    throw error;
  }
}
async function currentManifest(client, id) {
  const text = await objectText(client, id + '/manifest.json');
  if (!text) return { version: '', notes: '', files: [] };
  const data = JSON.parse(text);
  if (!Array.isArray(data.files)) throw new Error('El manifiesto publicado no tiene formato válido.');
  return data;
}
async function readDraft(client, id) {
  const text = await objectText(client, 'drafts/' + id + '/changes.json');
  if (!text) return { uploads: [], removed: [] };
  const value = JSON.parse(text);
  return { uploads: Array.isArray(value.uploads) ? value.uploads : [], removed: Array.isArray(value.removed) ? value.removed : [] };
}
async function writeDraft(client, id, draft) {
  await client.send(new PutObjectCommand({
    Bucket: BUCKET, Key: 'drafts/' + id + '/changes.json', Body: JSON.stringify(draft),
    ContentType: 'application/json; charset=utf-8', CacheControl: 'no-store',
  }));
}
async function listPrefix(client, prefix) {
  const result = await client.send(new ListObjectsV2Command({ Bucket: BUCKET, Prefix: prefix }));
  return result.Contents || [];
}
async function removeDraftObjects(client, id) {
  const prefix = 'drafts/' + id + '/';
  for (const object of await listPrefix(client, prefix)) if (object.Key) {
    await client.send(new DeleteObjectCommand({ Bucket: BUCKET, Key: object.Key }));
  }
}
function mergedFiles(manifest, draft) {
  const removed = new Set(draft.removed);
  const files = new Map(manifest.files.filter(file => !removed.has(file.path)).map(file => [file.path, file]));
  for (const file of draft.uploads) files.set(file.path, { path: file.path, size: file.size, sha256: file.sha256 });
  return [...files.values()].sort((a, b) => a.path.localeCompare(b.path));
}
async function packState(client, id) {
  const [manifest, draft] = await Promise.all([currentManifest(client, id), readDraft(client, id)]);
  return { id, version: manifest.version || '', notes: manifest.notes || '', published: manifest.files.length, uploads: draft.uploads, removed: draft.removed, files: mergedFiles(manifest, draft) };
}
async function jsonBody(request) {
  try { return await request.json(); } catch { throw new Error('El cuerpo JSON no es válido.'); }
}
function mustText(value, max, field) {
  if (typeof value !== 'string' || !value.trim() || value.length > max) throw new Error(field + ' no es válido.');
  return value.trim();
}
async function authenticatedRoute(request, env) {
  if (!await validSession(request, env.OWNER_PASSWORD)) return fail('Inicia sesión para continuar.', 401);
  if (request.method !== 'GET' && !sameOrigin(request)) return fail('Origen de solicitud no válido.', 403);
  const url = new URL(request.url), parts = url.pathname.split('/').filter(Boolean), client = clientFor(env);
  try {
    if (parts[1] === 'packs' && parts.length === 3 && request.method === 'GET') {
      const id = parts[2]; if (!validExperience(id)) return fail('Experiencia no válida.');
      return json(await packState(client, id));
    }
    if (parts[1] === 'packs' && parts.length === 4 && parts[3] === 'upload' && request.method === 'PUT') {
      const id = parts[2]; if (!validExperience(id)) return fail('Experiencia no válida.');
      const path = safePath(url.searchParams.get('path'));
      const sha256 = url.searchParams.get('sha256') || '';
      const size = Number(request.headers.get('content-length'));
      if (!path || path === 'manifest.json' || path.startsWith('manifest.json/') || path === 'pack-state.json') return fail('Ruta de archivo no válida.');
      if (!/^[a-f0-9]{64}$/.test(sha256) || !Number.isSafeInteger(size) || size < 1 || size > MAX_UPLOAD) return fail('Archivo o hash no válido. El máximo por archivo es 95 MiB.');
      const contentType = objectContentType(path);
      await client.send(new PutObjectCommand({
        Bucket: BUCKET, Key: 'drafts/' + id + '/files/' + path, Body: request.body, ContentLength: size,
        ContentType: contentType, Metadata: { sha256 },
      }));
      const draft = await readDraft(client, id);
      draft.removed = draft.removed.filter(item => item !== path);
      draft.uploads = draft.uploads.filter(item => item.path !== path);
      draft.uploads.push({ path, size, sha256 });
      await writeDraft(client, id, draft);
      return json({ success: true, path, size });
    }
    if (parts[1] === 'packs' && parts.length === 4 && parts[3] === 'remove' && request.method === 'POST') {
      const id = parts[2]; if (!validExperience(id)) return fail('Experiencia no válida.');
      const body = await jsonBody(request), path = safePath(body.path);
      if (!path) return fail('Ruta de archivo no válida.');
      const draft = await readDraft(client, id), manifest = await currentManifest(client, id);
      const existed = manifest.files.some(item => item.path === path);
      const uploaded = draft.uploads.find(item => item.path === path);
      if (!existed && !uploaded) return fail('No se encontró ese archivo en la publicación ni en los cambios.');
      if (uploaded) {
        draft.uploads = draft.uploads.filter(item => item.path !== path);
        await client.send(new DeleteObjectCommand({ Bucket: BUCKET, Key: 'drafts/' + id + '/files/' + path }));
      }
      if (existed && !draft.removed.includes(path)) draft.removed.push(path);
      await writeDraft(client, id, draft);
      return json({ success: true });
    }
    if (parts[1] === 'packs' && parts.length === 4 && parts[3] === 'publish' && request.method === 'POST') {
      const id = parts[2]; if (!validExperience(id)) return fail('Experiencia no válida.');
      const body = await jsonBody(request), version = mustText(body.version, 80, 'La versión');
      const notes = typeof body.notes === 'string' ? body.notes.slice(0, 4000) : '';
      const [manifest, draft] = await Promise.all([currentManifest(client, id), readDraft(client, id)]);
      const files = mergedFiles(manifest, draft);
      if (!files.length) return fail('Añade al menos un archivo antes de publicar.');
      for (const item of draft.uploads) {
        const result = await client.send(new GetObjectCommand({ Bucket: BUCKET, Key: 'drafts/' + id + '/files/' + item.path }));
        await client.send(new PutObjectCommand({
          Bucket: BUCKET, Key: id + '/files/' + item.path, Body: result.Body.transformToWebStream(),
          ContentLength: item.size, ContentType: objectContentType(item.path),
        }));
      }
      const next = { version, notes, files };
      const data = bytes(JSON.stringify(next, null, 2));
      await client.send(new PutObjectCommand({
        Bucket: BUCKET, Key: id + '/manifest.json', Body: data, ContentLength: data.length,
        ContentType: 'application/json; charset=utf-8', CacheControl: 'no-cache',
      }));
      await removeDraftObjects(client, id);
      return json({ success: true, manifestUrl: publicManifestUrl(env, id), count: files.length });
    }
    if (parts[1] === 'news' && parts.length === 2 && request.method === 'GET') {
      const text = await objectText(client, 'community-feed.json');
      return json(text ? JSON.parse(text) : { channels: [{ name: 'Anuncios', description: 'Novedades oficiales de Eternal Craft', url: '', messages: [] }], events: [] });
    }
    if (parts[1] === 'news' && parts.length === 2 && request.method === 'POST') {
      const body = await jsonBody(request);
      const title = mustText(body.title, 120, 'El título'), text = mustText(body.text, 2000, 'El mensaje');
      const feedText = await objectText(client, 'community-feed.json');
      let feed = feedText ? JSON.parse(feedText) : { channels: [{ name: 'Anuncios', description: 'Novedades oficiales de Eternal Craft', url: '', messages: [] }], events: [] };
      if (!Array.isArray(feed.channels) || !feed.channels.length) feed.channels = [{ name: 'Anuncios', description: 'Novedades oficiales de Eternal Craft', url: '', messages: [] }];
      const messages = Array.isArray(feed.channels[0].messages) ? feed.channels[0].messages : [];
      messages.unshift({ title, text, author: 'Eternal Craft', date: new Date().toISOString(), pinned: body.pinned === true });
      feed.channels[0].messages = messages.slice(0, 50);
      const data = bytes(JSON.stringify(feed, null, 2));
      await client.send(new PutObjectCommand({ Bucket: BUCKET, Key: 'community-feed.json', Body: data, ContentLength: data.length, ContentType: 'application/json; charset=utf-8', CacheControl: 'no-cache' }));
      return json({ success: true, count: feed.channels[0].messages.length });
    }
    if (parts[1] === 'news' && parts.length === 3 && request.method === 'DELETE') {
      const index = Number(parts[2]);
      const feedText = await objectText(client, 'community-feed.json');
      const feed = feedText ? JSON.parse(feedText) : { channels: [{ name: 'Anuncios', messages: [] }], events: [] };
      const messages = feed.channels?.[0]?.messages || [];
      if (!Number.isInteger(index) || index < 0 || index >= messages.length) return fail('Anuncio no encontrado.');
      messages.splice(index, 1);
      const data = bytes(JSON.stringify(feed, null, 2));
      await client.send(new PutObjectCommand({ Bucket: BUCKET, Key: 'community-feed.json', Body: data, ContentLength: data.length, ContentType: 'application/json; charset=utf-8', CacheControl: 'no-cache' }));
      return json({ success: true });
    }
    if (parts[1] === 'distribution' && request.method === 'GET') {
      const feeds = {};
      for (const id of EXPERIENCE_IDS) {
        const manifest = await objectText(client, id + '/manifest.json');
        if (manifest) feeds[id] = publicManifestUrl(env, id);
      }
      const communityFeed = await objectText(client, 'community-feed.json') ? new URL('community-feed.json', env.DBBYTE_PUBLIC_BASE.endsWith('/') ? env.DBBYTE_PUBLIC_BASE : env.DBBYTE_PUBLIC_BASE + '/').href : '';
      return json({ feeds, preserve: ['saves', 'screenshots', 'options.txt', 'resourcepacks', 'shaderpacks'], communityFeed, communityUrl: '', statusFeeds: {} });
    }
    return fail('Ruta no encontrada.', 404);
  } catch (error) {
    return fail(error?.message || 'No se pudo completar la operación.', 500);
  } finally { client.destroy(); }
}

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (!url.pathname.startsWith('/api/')) return env.ASSETS.fetch(request);
    if (!env.OWNER_PASSWORD) return fail('Falta configurar la contraseña del propietario.', 503);
    if (env.OWNER_PASSWORD.length < 16) return fail('La contraseña del propietario debe tener al menos 16 caracteres.', 503);
    if (request.method === 'POST' && url.pathname === '/api/login') {
      if (!sameOrigin(request)) return fail('Origen de solicitud no válido.', 403);
      const ip = request.headers.get('cf-connecting-ip') || 'unknown', now = Date.now(), old = attempts.get(ip) || { count: 0, until: now + 60_000 };
      if (now > old.until) { old.count = 0; old.until = now + 60_000; }
      if (old.count >= 5) return fail('Demasiados intentos. Espera un minuto.', 429);
      let body; try { body = await request.json(); } catch { return fail('El cuerpo JSON no es válido.'); }
      if (!await samePassword(body.password, env.OWNER_PASSWORD)) { old.count++; attempts.set(ip, old); return fail('La contraseña no coincide.', 401); }
      attempts.delete(ip);
      return json({ success: true }, 200, { 'set-cookie': cookie(await sessionToken(env.OWNER_PASSWORD)) });
    }
    if (request.method === 'GET' && url.pathname === '/api/session') {
      return json({ authenticated: await validSession(request, env.OWNER_PASSWORD) });
    }
    if (request.method === 'POST' && url.pathname === '/api/logout') {
      if (!sameOrigin(request)) return fail('Origen de solicitud no válido.', 403);
      return json({ success: true }, 200, { 'set-cookie': cookie('', 0) });
    }
    if (!await validSession(request, env.OWNER_PASSWORD)) return fail('Inicia sesión para continuar.', 401);
    return authenticatedRoute(request, env);
  },
};
