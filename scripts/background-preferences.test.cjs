const test=require('node:test');
const assert=require('node:assert/strict');
const {rotate}=require('../src/background-preferences.js');
const catalog=[{id:'s1',experience:'siege'},{id:'s2',experience:'siege'},{id:'j1',experience:'jobs'},{id:'j2',experience:'jobs'}];
test('la rotación desactivada conserva las elecciones',()=>assert.deepEqual(rotate(catalog,{siege:'s1'},[],'off'),{siege:'s1'}));
test('la rotación cambia cada fondo disponible sin repetir',()=>assert.deepEqual(rotate(catalog,{siege:'s1',jobs:'j2'},[],'all',()=>0),{siege:'s2',jobs:'j1'}));
test('los favoritos insuficientes conservan la selección',()=>assert.deepEqual(rotate(catalog,{siege:'s1'},['s1','j1'],'favorites',()=>0),{siege:'s1'}));
test('la rotación de favoritos excluye otros fondos',()=>assert.deepEqual(rotate(catalog,{siege:'s1'},['s1','s2'],'favorites',()=>0),{siege:'s2'}));
