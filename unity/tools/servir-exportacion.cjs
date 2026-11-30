// Vista previa local de la exportación. No publica ni modifica la web C++.
const http=require('node:http'),fs=require('node:fs/promises'),path=require('node:path');
const raiz=path.resolve(__dirname,'../../build/unity-web');
const puerto=Number(process.argv[2]||8081);
if(!Number.isInteger(puerto)||puerto<1||puerto>65535)throw Error('Puerto inválido.');
const tipos={'.html':'text/html; charset=utf-8','.js':'application/javascript; charset=utf-8','.wasm':'application/wasm','.json':'application/json','.css':'text/css; charset=utf-8','.png':'image/png','.jpg':'image/jpeg','.svg':'image/svg+xml','.unityweb':'application/octet-stream','.data':'application/octet-stream'};
const servidor=http.createServer(async(req,res)=>{
 if(!['GET','HEAD'].includes(req.method)){res.writeHead(405,{Allow:'GET, HEAD'});res.end();return;}
 try{
  const ruta=decodeURIComponent(new URL(req.url,'http://localhost').pathname);
  let archivo=path.resolve(raiz,'.'+ruta);
  if(archivo!==raiz&&!archivo.startsWith(raiz+path.sep)){res.writeHead(403);res.end();return;}
  let info=await fs.stat(archivo);
  if(info.isDirectory()){archivo=path.join(archivo,'index.html');info=await fs.stat(archivo);}
  if(!info.isFile()){res.writeHead(404);res.end();return;}
  res.writeHead(200,{'Content-Type':tipos[path.extname(archivo)]||'application/octet-stream','Content-Length':info.size,'Cache-Control':'no-cache','X-Content-Type-Options':'nosniff'});
  if(req.method==='HEAD'){res.end();return;}
  const {createReadStream}=require('node:fs');
  createReadStream(archivo).on('error',()=>res.destroy()).pipe(res);
 }catch(error){res.writeHead(error.code==='ENOENT'?404:400);res.end('No se encontró el archivo de la exportación.');}
});
servidor.on('error',e=>{console.error('No se pudo iniciar la vista previa:',e.message);process.exitCode=1;});
servidor.listen(puerto,'127.0.0.1',()=>console.log(`Salinas Web: http://127.0.0.1:${puerto}/`));
