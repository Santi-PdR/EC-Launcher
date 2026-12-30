const test=require('node:test');
const assert=require('node:assert/strict');
const seasons=require('../src/seasons.js');
const library=require('../src/library.cjs');
test('temporadas automáticas y selección manual',()=>{
  assert.equal(seasons.current('auto',new Date(2026,11,24)),'christmas');
  assert.equal(seasons.current('auto',new Date(2026,11,29)),'yearend');
  assert.equal(seasons.current('auto',new Date(2027,0,8)),'winter');
  assert.equal(seasons.current('auto',new Date(2027,5,1)),'normal');
  assert.equal(seasons.current('normal',new Date(2026,11,29)),'normal');
});
test('perfiles de rendimiento por instancia y límites',()=>{
  const settings={memory:4096,performance:{siege:{memory:8192,width:1920,height:1080},jobs:{memory:-1,width:0,height:0}}};
  assert.deepEqual(library.performance(settings,'siege'),{memory:8192,width:1920,height:1080});
  assert.deepEqual(library.performance(settings,'jobs'),{memory:4096,width:1280,height:720});
});
test('rechaza skins con formato o dimensiones incorrectas',()=>{
  assert.throws(()=>library.validateSkin(Buffer.from('not a skin')));
  const png=Buffer.alloc(33);Buffer.from([137,80,78,71,13,10,26,10]).copy(png);
  png.write('IHDR',12);png.writeUInt32BE(64,16);png.writeUInt32BE(64,20);
  assert.equal(library.validateSkin(png),png);png.writeUInt32BE(128,16);assert.throws(()=>library.validateSkin(png));
});

test('las estadísticas se separan por perfil offline',async()=>{
  const fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
  const {EventEmitter}=require('node:events');
  const dir=await fs.mkdtemp(path.join(os.tmpdir(),'ec-stats-'));
  try{
    const stats=library.createStats(path.join(dir,'stats.json')),proc=new EventEmitter();
    stats.track('siege',proc,'PlayerOne');proc.emit('close');
    assert.equal((await stats.read('playerone')).siege.sessions,1);
    assert.deepEqual(await stats.read('PlayerTwo'),{});
  }finally{await fs.rm(dir,{recursive:true,force:true})}
});
