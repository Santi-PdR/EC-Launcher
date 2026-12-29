const assert=require('node:assert/strict');
const core=require('@xmcl/core');
const installer=require('@xmcl/installer');
console.log('Installer exports:',Object.keys(installer).sort().join(', '));
for(const key of ['launch','Version'])assert.ok(core[key], 'Missing core export '+key);
for(const key of ['getVersionList','installMinecraft','installFabric','installForge','completeInstallation'])
  assert.equal(typeof installer[key],'function','Missing installer export '+key);
console.log('Minecraft engine exports available');
