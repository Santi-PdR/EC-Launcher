const fs=require('node:fs/promises');
const os=require('node:os');
const path=require('node:path');
const {execFile}=require('node:child_process');
const {promisify}=require('node:util');
const {installManagedJava}=require('../src/java.cjs');
(async()=>{
  const root=await fs.mkdtemp(path.join(os.tmpdir(),'eternal-java-smoke-'));
  try{
    const java=await installManagedJava(root,'jre-legacy',{progress:console.log});
    const result=await promisify(execFile)(java,['-version'],{timeout:30000});
    console.log(result.stderr||result.stdout);
  }finally{await fs.rm(root,{recursive:true,force:true})}
})().catch(e=>{console.error(e);process.exitCode=1});
