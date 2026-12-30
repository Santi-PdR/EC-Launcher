const {test}=require('node:test'),assert=require('node:assert/strict');
const {normalizeFeed}=require('../src/community-feed.js');
test('admite el formato anterior',()=>{
 const f=normalizeFeed([{text:'Hola',author:'Eternal Craft',date:'hoy'}]);
 assert.equal(f.channels[0].name,'Noticias');assert.equal(f.channels[0].messages[0].text,'Hola');
});
test('separa canales y conserva sus enlaces',()=>{
 const f=normalizeFeed({channels:[{name:'Eventos',url:'https://discord.gg/example',messages:[{title:'Noche',text:'Comienza hoy'}]},{name:'Anuncios',messages:[]}]});
 assert.equal(f.channels.length,2);assert.equal(f.channels[0].messages[0].title,'Noche');assert.equal(f.channels[1].messages.length,0);
});
test('ignora entradas incompletas y limita el contenido',()=>{
 assert.deepEqual(normalizeFeed(null),{channels:[],events:[]});
 const f=normalizeFeed({channels:[null,{name:'A',messages:[null,{text:2},{text:'x'.repeat(3000)}]}]});
 assert.equal(f.channels[0].messages.length,1);assert.equal(f.channels[0].messages[0].text.length,2000);
});

test('noticias fijadas y eventos válidos',()=>{
 const f=normalizeFeed({channels:[{name:'A',messages:[{text:'Importante',pinned:true}]}],events:[{title:'Evento',startsAt:'2027-04-01T12:00:00Z'},{title:'Inválido',startsAt:'nunca'}]});
 assert.equal(f.channels[0].messages[0].pinned,true);assert.equal(f.events.length,1);
});
