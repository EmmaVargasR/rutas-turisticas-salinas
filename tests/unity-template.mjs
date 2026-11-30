import test from 'node:test';
import assert from 'node:assert/strict';
import vm from 'node:vm';
import { readFile } from 'node:fs/promises';
const html=await readFile(new URL('../unity/SalinasRecorrido/Assets/WebGLTemplates/Salinas/index.html',import.meta.url),'utf8');
const codigo=html.match(/<script>([\s\S]*?)<\/script>/)[1];
const origen='http://127.0.0.1:8080';
async function contexto(escenaPrimero=true){
  const avisos=[],llamadas=[],eventos={};let cargador;
  const padre={postMessage:(dato,destino)=>avisos.push({dato,destino})};
  const elementos=new Map();
  const sandbox={URLSearchParams,console,location:{origin:origen,search:'?integrado=1'},
    document:{getElementById:id=>{
      if(!elementos.has(id))elementos.set(id,{focos:0,addEventListener(){},focus(){this.focos++;}});
      return elementos.get(id);
    },createElement:()=>({}),body:{appendChild:valor=>{cargador=valor;}}},
    createUnityInstance:async()=>{
      if(escenaPrimero)sandbox.salinasNotificar({tipo:'listo'});
      return {SendMessage:(...args)=>llamadas.push(args)};
    },addEventListener:(tipo,accion)=>{eventos[tipo]=accion;},parent:padre,devicePixelRatio:1};
  sandbox.window=sandbox;vm.runInNewContext(codigo,sandbox);
  cargador.onload();await new Promise(resolve=>setImmediate(resolve));
  if(!escenaPrimero)sandbox.salinasNotificar({tipo:'listo'});
  const enviar=(dato,source=padre,origin=origen)=>eventos.message({source,origin,data:{canal:'salinas-unity-v1',...dato}});
  return {sandbox,padre,avisos,llamadas,enviar,elementos};
}
test('avisa listo solo con instancia y escena preparadas, en ambos órdenes de arranque',async()=>{
  for(const orden of [true,false]){
    const c=await contexto(orden);assert.equal(c.avisos.length,1);
    assert.equal(c.avisos[0].dato.tipo,'listo');assert.equal(c.avisos[0].destino,origen);
    assert.equal(c.llamadas[0][1],'LimpiarDesdeWeb');
  }
});
test('envía la ruta al receptor Unity y devuelve la confirmación con su revisión',async()=>{
  const c=await contexto();const json=JSON.stringify({encontrada:true,lugares:[{id:6}],tramos:[],distanciaTotal:0,tiempoTotal:0});
  const focos=c.elementos.get('salinas').focos;
  c.enviar({tipo:'ruta',json,revision:7});
  assert.equal(c.elementos.get('salinas').focos,focos+1,'La nueva ruta debe recuperar el foco sin un clic adicional');
  assert.deepEqual(c.llamadas.at(-1),['RecorridoSalinas','CargarYReproducir',json]);
  c.sandbox.salinasNotificar({tipo:'aceptada',mensaje:'Mismo lugar'});
  assert.equal(c.avisos.at(-1).dato.revision,7);
  c.enviar({tipo:'limpiar',revision:8});assert.equal(c.llamadas.at(-1)[1],'LimpiarDesdeWeb');
  const total=c.llamadas.length;c.enviar({tipo:'ruta',json,revision:7});assert.equal(c.llamadas.length,total);
});
test('rechaza mensajes de otra ventana, origen, canal y revisión inválida',async()=>{
  const c=await contexto();const total=c.llamadas.length;
  c.enviar({tipo:'limpiar',revision:3},{});
  c.enviar({tipo:'limpiar',revision:3},c.padre,'https://otro.example');
  c.enviar({tipo:'limpiar',revision:3,canal:'otro'});
  c.enviar({tipo:'limpiar',revision:'3'});
  assert.equal(c.llamadas.length,total);
});
