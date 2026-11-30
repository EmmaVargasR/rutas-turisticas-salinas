const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict'),zlib=require('node:zlib'),vm=require('node:vm');
const raiz=path.resolve(__dirname,'../../build/unity-web');
const informe=JSON.parse(fs.readFileSync(path.join(raiz,'../unity-web-informe.json'),'utf8'));
assert.equal(informe.resultado,'Succeeded','La compilación debe finalizar correctamente');
const html=fs.readFileSync(path.join(raiz,'index.html'),'utf8');
assert.ok(!html.includes('{{{'),'Quedaron variables de plantilla sin sustituir');
const archivos=[...new Set([...html.matchAll(/['"]Build\/([^'"]+)['"]/g)].map(m=>m[1]))];
assert.equal(archivos.length,4,'Se esperan cargador, framework, datos y WebAssembly');
let total=0;
for(const nombre of archivos){
 const archivo=path.join(raiz,'Build',nombre),bytes=fs.readFileSync(archivo);total+=bytes.length;
 assert.ok(bytes.length>0,'Archivo vacío: '+nombre);
 const contenido=nombre.endsWith('.unityweb')?zlib.gunzipSync(bytes):bytes;
 if(nombre.includes('.wasm'))assert.deepEqual([...contenido.subarray(0,4)],[0,97,115,109],'WebAssembly inválido');
 if(nombre.includes('.js'))new vm.Script(contenido.toString('utf8'),{filename:nombre});
 if(nombre.includes('.data'))assert.ok(contenido.subarray(0,20).toString('ascii').startsWith('UnityWebData'),'Datos Unity inválidos');
}
console.log(JSON.stringify({resultado:'Archivos Web verificados',archivos:archivos.length,bytesDescarga:total,megabytesDescarga:+(total/1048576).toFixed(2)}));
