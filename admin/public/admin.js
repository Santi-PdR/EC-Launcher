const $ = selector => document.querySelector(selector);
const $$ = selector => [...document.querySelectorAll(selector)];
const names = { siege: 'SIEGE', ghouls: 'GHOULS', eternal: 'ETERNAL · Season 3', jobs: 'JOBS' };
let experience = 'siege';
let pack = null;
let feed = null;

function esc(value) {
  return String(value ?? '').replace(/[&<>"']/g, char => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]);
}
async function api(path, options = {}) {
  const response = await fetch('/api' + path, { credentials: 'same-origin', ...options });
  let data = {};
  try { data = await response.json(); } catch {}
  if (response.status === 401) { showLogin(); throw new Error('Tu sesión terminó. Vuelve a entrar.'); }
  if (!response.ok) throw new Error(data.error || 'No se pudo completar la operación.');
  return data;
}
function message(id, text, tone = '') {
  const element = $(id); if (!element) return;
  element.textContent = text; element.className = tone ? tone : '';
}
function showLogin() { $('#login-view').hidden = false; $('#app-view').hidden = true; }
function showApp() { $('#login-view').hidden = true; $('#app-view').hidden = false; }
async function checkSession() {
  try { const state = await api('/session'); if (state.authenticated) { showApp(); await loadPack(); } else showLogin(); }
  catch { showLogin(); }
}
$('#login-form').addEventListener('submit', async event => {
  event.preventDefault();
  const password = $('#password').value;
  message('#login-error', '');
  try {
    await api('/login', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ password }) });
    $('#password').value = ''; showApp(); await loadPack();
  } catch (error) { message('#login-error', error.message, 'error'); }
});
$('#logout').addEventListener('click', async () => {
  try { await api('/logout', { method: 'POST' }); } finally { showLogin(); $('#password').value = ''; }
});
$$('.nav-item').forEach(button => button.addEventListener('click', async () => {
  $$('.nav-item').forEach(item => item.classList.toggle('active', item === button));
  const showNews = button.dataset.tab === 'news';
  $('#packs-view').hidden = showNews; $('#news-view').hidden = !showNews;
  $('#page-title').textContent = showNews ? 'Anuncios' : 'Modpacks';
  if (showNews) await loadNews();
}));
$$('.experience').forEach(button => button.addEventListener('click', async () => {
  experience = button.dataset.experience;
  $$('.experience').forEach(item => item.classList.toggle('active', item === button));
  await loadPack();
}));
function fmtSize(size) {
  if (size >= 1024 ** 3) return (size / 1024 ** 3).toFixed(2) + ' GB';
  if (size >= 1024 ** 2) return (size / 1024 ** 2).toFixed(1) + ' MB';
  if (size >= 1024) return (size / 1024).toFixed(0) + ' KB';
  return size + ' B';
}
async function loadPack() {
  $('#experience-title').textContent = names[experience];
  $('#pack-summary').textContent = 'Cargando archivos oficiales…';
  try {
    pack = await api('/packs/' + experience);
    if (!$('#version').value) $('#version').value = pack.version || '';
    if (!$('#notes').value) $('#notes').value = pack.notes || '';
    renderPack();
  } catch (error) { $('#pack-summary').textContent = error.message; }
}
function renderPack() {
  const uploaded = new Set((pack.uploads || []).map(file => file.path));
  const totalBytes = (pack.files || []).reduce((sum, file) => sum + file.size, 0);
  const stagedCount = uploaded.size + (pack.removed || []).length;
  $('#pack-summary').textContent = pack.files.length + ' archivos · ' + fmtSize(totalBytes) + (stagedCount ? ' · ' + stagedCount + ' cambios en borrador' : '');
  $('#file-count').textContent = pack.files.length + (pack.files.length === 1 ? ' archivo' : ' archivos');
  if (!pack.files.length) {
    $('#file-list').innerHTML = '<div class="empty"><strong>Este pack aún no está publicado.</strong><span>Añade los archivos oficiales para crear la primera versión.</span></div>';
    return;
  }
  $('#file-list').innerHTML = pack.files.map(file => {
    const isStaged = uploaded.has(file.path), isMod = file.path.toLowerCase().endsWith('.jar');
    return '<div class="file-row"><span class="file-icon ' + (isMod ? 'jar' : '') + '">' + (isMod ? 'JAR' : 'FILE') + '</span><span class="file-name"><strong>' + esc(file.path.split('/').pop()) + '</strong><small>' + esc(file.path) + '</small></span><span class="file-size">' + fmtSize(file.size) + '</span>' + (isStaged ? '<span class="file-state">Nuevo</span>' : '') + '<button class="remove-file" data-path="' + esc(file.path) + '" aria-label="Quitar ' + esc(file.path) + '">Quitar</button></div>';
  }).join('');
  $$('.remove-file').forEach(button => button.addEventListener('click', async () => {
    if (!confirm('Quitar ' + button.dataset.path + ' de la próxima versión oficial?')) return;
    try { await api('/packs/' + experience + '/remove', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ path: button.dataset.path }) }); await loadPack(); }
    catch (error) { message('#upload-progress', error.message, 'error'); }
  }));
}
async function hashFile(file) {
  const digest = await crypto.subtle.digest('SHA-256', await file.arrayBuffer());
  return [...new Uint8Array(digest)].map(value => value.toString(16).padStart(2, '0')).join('');
}
async function uploadFiles(files) {
  const list = [...files]; if (!list.length) return;
  for (let index = 0; index < list.length; index++) {
    const file = list[index];
    let path = file.webkitRelativePath ? file.webkitRelativePath.split('/').slice(1).join('/') : file.name;
    if (!path) path = file.name;
    message('#upload-progress', 'Preparando ' + (index + 1) + ' de ' + list.length + ': ' + path);
    try {
      const sha256 = await hashFile(file);
      await api('/packs/' + experience + '/upload?path=' + encodeURIComponent(path) + '&sha256=' + sha256, {
        method: 'PUT', headers: { 'content-type': file.type || 'application/octet-stream' }, body: file,
      });
    } catch (error) { message('#upload-progress', path + ': ' + error.message, 'error'); return; }
  }
  message('#upload-progress', list.length + ' archivo' + (list.length === 1 ? '' : 's') + ' añadido' + (list.length === 1 ? '' : 's') + ' al borrador.');
  $('#folder-input').value = ''; $('#file-input').value = ''; await loadPack();
}
$('#folder-input').addEventListener('change', event => uploadFiles(event.target.files));
$('#file-input').addEventListener('change', event => uploadFiles(event.target.files));
$('#publish-pack').addEventListener('click', async () => {
  const version = $('#version').value.trim();
  if (!version) { message('#upload-progress', 'Escribe una versión antes de publicar.', 'error'); $('#version').focus(); return; }
  if (!confirm('Publicar ' + names[experience] + ' ' + version + '? Esta acción hará visibles los archivos a todos los jugadores.')) return;
  const button = $('#publish-pack'); button.disabled = true; button.textContent = 'Publicando…';
  try {
    const result = await api('/packs/' + experience + '/publish', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ version, notes: $('#notes').value }) });
    message('#upload-progress', names[experience] + ' ' + version + ' publicada. ' + result.count + ' archivos oficiales.');
    await loadPack();
  } catch (error) { message('#upload-progress', error.message, 'error'); }
  finally { button.disabled = false; button.textContent = 'Publicar versión'; }
});
$('#show-distribution').addEventListener('click', async () => {
  try { $('#distribution-output').textContent = JSON.stringify(await api('/distribution'), null, 2); }
  catch (error) { $('#distribution-output').textContent = error.message; }
  $('#distribution-output').hidden = false;
});
async function loadNews() {
  try { feed = await api('/news'); renderNews(); }
  catch (error) { $('#news-list').innerHTML = '<div class="empty">' + esc(error.message) + '</div>'; }
}
function renderNews() {
  const messages = feed?.channels?.[0]?.messages || [];
  if (!messages.length) { $('#news-list').innerHTML = '<div class="empty"><strong>Aún no hay anuncios.</strong><span>Las publicaciones aparecerán aquí y en Comunidad.</span></div>'; return; }
  $('#news-list').innerHTML = messages.map((item, index) => '<article class="news-item"><div class="news-item-top"><time>' + esc(item.date ? new Date(item.date).toLocaleString('es') : '') + '</time>' + (item.pinned ? '<span>Fijado</span>' : '') + '</div><h4>' + esc(item.title) + '</h4><p>' + esc(item.text) + '</p><button class="remove-file" data-index="' + index + '">Eliminar anuncio</button></article>').join('');
  $$('#news-list [data-index]').forEach(button => button.addEventListener('click', async () => {
    if (!confirm('Eliminar este anuncio de Comunidad?')) return;
    try { await api('/news/' + button.dataset.index, { method: 'DELETE' }); await loadNews(); }
    catch (error) { alert(error.message); }
  }));
}
$('#news-form').addEventListener('submit', async event => {
  event.preventDefault();
  try {
    await api('/news', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ title: $('#news-title').value, text: $('#news-text').value, pinned: $('#news-pinned').checked }) });
    $('#news-form').reset(); await loadNews();
  } catch (error) { alert(error.message); }
});
checkSession();
