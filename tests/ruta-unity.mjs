import test from 'node:test';
import assert from 'node:assert/strict';
import { RutaUnity } from '../frontend/ruta-unity.js';
const origen='http://127.0.0.1:8080';
const ruta=id=>({encontrada:true,lugares:[{id,nombre:'Nombre <literal>'}],tramos:[],distanciaTotal:0,tiempoTotal:0});
function contexto(){
  const mensajes=[],avisos=[];
  const ventana={closed:false,postMessage:(dato,destino)=>mensajes.push({dato,destino})};
  const puente=new RutaUnity(origen,(...args)=>avisos.push(args));puente.registrar(ventana);
  const recibir=(dato,source=ventana,origin=origen)=>puente.recibir({origin,source,data:{canal:'salinas-unity-v1',...dato}});
  return {puente,ventana,mensajes,avisos,recibir};
}
test('espera a Unity y envía únicamente la última ruta calculada, con JSON y destino exactos',()=>{
  const c=contexto();c.puente.actualizar(ruta(2));c.puente.actualizar(ruta(4));
  assert.equal(c.mensajes.length,0);c.recibir({tipo:'listo'});
  assert.equal(c.mensajes.length,1);assert.equal(c.mensajes[0].destino,origen);
  assert.deepEqual(JSON.parse(c.mensajes[0].dato.json),ruta(4));
});
test('un cambio o una ruta no encontrada limpia también la ruta pendiente de carga',()=>{
  const c=contexto();c.puente.actualizar(ruta(2));c.puente.actualizar({encontrada:false});
  c.recibir({tipo:'listo'});assert.equal(c.mensajes.at(-1).dato.tipo,'limpiar');
  c.puente.actualizar(ruta(6));assert.equal(c.mensajes.at(-1).dato.tipo,'ruta');
  c.puente.actualizar(null);assert.equal(c.mensajes.at(-1).dato.tipo,'limpiar');
});
test('ignora otras ventanas, otros orígenes, otros canales y respuestas de rutas antiguas',()=>{
  const c=contexto();c.puente.actualizar(ruta(2));
  c.recibir({tipo:'listo'},{});c.recibir({tipo:'listo'},c.ventana,'https://otro.example');
  c.recibir({tipo:'listo',canal:'otro'});assert.equal(c.mensajes.length,0);
  c.recibir({tipo:'listo'});const anterior=c.puente.revision;c.puente.actualizar(ruta(4));
  c.recibir({tipo:'aceptada',mensaje:'Antigua',revision:anterior});assert.equal(c.avisos.length,0);
  c.recibir({tipo:'rechazada',mensaje:'Sin representación',revision:c.puente.revision});
  assert.equal(c.avisos[0][1],'Sin representación');
});
test('al reabrir recibe la ruta actual y las ventanas retiradas no pueden confirmar nada',()=>{
  const c=contexto();c.recibir({tipo:'listo'});c.puente.actualizar(ruta(6));
  c.puente.retirar(c.ventana);const total=c.mensajes.length;c.recibir({tipo:'listo'});
  assert.equal(c.mensajes.length,total);
  c.puente.registrar(c.ventana);c.recibir({tipo:'listo'});
  assert.deepEqual(JSON.parse(c.mensajes.at(-1).dato.json),ruta(6));
});
test('comunica errores de carga aunque Unity todavía no haya recibido una revisión',()=>{
  const c=contexto();c.puente.actualizar(ruta(2));
  c.recibir({tipo:'error',mensaje:'No se pudo cargar el mapa.',revision:-1});
  assert.equal(c.avisos[0][0],'error');
});
