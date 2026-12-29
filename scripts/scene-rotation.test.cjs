const {test}=require('node:test'),assert=require('node:assert/strict');
const {quote,nextCover,seconds,quotes}=require('../src/scene-rotation.js');
const catalog=[{id:'a',experience:'siege'},{id:'b',experience:'siege'},{id:'c',experience:'siege'},{id:'x',experience:'jobs'}];
test('cada experiencia tiene varias frases y el índice vuelve al inicio',()=>{
 for(const [id,list] of Object.entries(quotes)){assert.ok(list.length>=3);assert.equal(quote(id,list.length),list[0])}
});
test('la rotación recorre solo la experiencia activa',()=>{
 assert.equal(nextCover(catalog,'siege','a'),'b');assert.equal(nextCover(catalog,'siege','c'),'a');
 assert.equal(nextCover(catalog,'jobs','x'),'x');
});
test('favoritos, pausa e intervalos',()=>{
 assert.equal(nextCover(catalog,'siege','a',['a','c'],'favorites'),'c');
 assert.equal(nextCover(catalog,'siege','a',['a'],'favorites'),'a');
 assert.equal(nextCover(catalog,'siege','a',[],'off'),'a');
 assert.equal(seconds(30),30);assert.equal(seconds(-1),15);
});
