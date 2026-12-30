const test=require('node:test');
const assert=require('node:assert/strict');
const ownerWorker=import('../admin/worker.mjs').then(module=>module.default);
const origin='https://eternal-craft-owner.example.workers.dev';
const env={OWNER_PASSWORD:'this-is-a-long-test-owner-passphrase-123'};
test('owner web login sets a short-lived secure session and logout removes it',async()=>{
 const worker=await ownerWorker;
 const login=await worker.fetch(new Request(origin+'/api/login',{method:'POST',headers:{origin,'content-type':'application/json'},body:JSON.stringify({password:env.OWNER_PASSWORD})}),env);
 assert.equal(login.status,200);
 const cookie=login.headers.get('set-cookie');
 assert.match(cookie,/HttpOnly/);assert.match(cookie,/Secure/);assert.match(cookie,/SameSite=Strict/);
 const session=await worker.fetch(new Request(origin+'/api/session',{headers:{cookie}}),env);
 assert.deepEqual(await session.json(),{authenticated:true});
 const logout=await worker.fetch(new Request(origin+'/api/logout',{method:'POST',headers:{origin,cookie}}),env);
 assert.equal(logout.status,200);
 const closed=await worker.fetch(new Request(origin+'/api/session',{headers:{cookie:logout.headers.get('set-cookie')}}),env);
 assert.deepEqual(await closed.json(),{authenticated:false});
});
test('owner web rejects wrong passwords and cross-origin login requests',async()=>{
 const worker=await ownerWorker;
 const wrong=await worker.fetch(new Request(origin+'/api/login',{method:'POST',headers:{origin,'content-type':'application/json'},body:JSON.stringify({password:'wrong'})}),env);
 assert.equal(wrong.status,401);
 const cross=await worker.fetch(new Request(origin+'/api/login',{method:'POST',headers:{origin:'https://not-owner.example','content-type':'application/json'},body:JSON.stringify({password:env.OWNER_PASSWORD})}),env);
 assert.equal(cross.status,403);
});
