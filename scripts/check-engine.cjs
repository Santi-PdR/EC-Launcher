const assert=require('node:assert/strict');
const core=require('@xmcl/core'),installer=require('@xmcl/installer');
for(const key of ['launch','Version'])assert.ok(core[key], 'Missing core export '+key);
for(const key of ['getVersionList','installVersion','installFabric','installForge','installDependencies','fetchJavaRuntimeManifest'])
  assert.equal(typeof installer[key],'function','Missing installer export '+key);
console.log('Minecraft engine exports available');
