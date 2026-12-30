const test=require('node:test'),assert=require('node:assert/strict'),s=require('../src/seasons.js');
test('temporadas anuales y elección manual',()=>{
 for(const [m,d,w] of [[10,31,'halloween'],[12,24,'christmas'],[12,30,'yearend'],[1,15,'winter'],[7,10,'normal']])assert.equal(s.current('auto',new Date(2026,m-1,d)),w);
 assert.equal(s.current('halloween',new Date(2026,5,1)),'halloween');
});
test('Pascua cambia cada año',()=>{
 const d=s.easter(2027);assert.equal(d.getMonth(),2);assert.equal(d.getDate(),28);assert.equal(s.current('auto',d),'easter');
});
