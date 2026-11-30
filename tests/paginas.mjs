import test from 'node:test';
import assert from 'node:assert/strict';
import { paginas,paginaDeURL } from '../frontend/paginas.js';
const url=ruta=>new URL(ruta,'http://127.0.0.1:8080');
test('cada página tiene dirección propia, también con barra final',()=>{
  assert.equal(new Set(Object.values(paginas).map(p=>p.ruta)).size,5);
  for(const [nombre,pagina] of Object.entries(paginas)){
    assert.equal(paginaDeURL(url(pagina.ruta)),nombre);
    assert.equal(paginaDeURL(url(pagina.ruta==='/'?'/':pagina.ruta+'/')),nombre);
  }
});
test('los enlaces guardados con anclas conservan su destino',()=>{
  for(const [ancla,nombre] of [['planificador','recorridos'],['mapa-visual','esquema'],['explorar-salinas','explorar'],['conoce-salinas','conoce'],['lugares','lugares'],['caminos','recorridos']])
    assert.equal(paginaDeURL(url('/#'+ancla)),nombre);
  assert.equal(paginaDeURL(url('/index.html')),'conoce');
  assert.equal(paginaDeURL(url('/conoce-salinas')),'conoce');
});

test('los antiguos enlaces a Caminos abren Recorridos',()=>{
  assert.equal(paginaDeURL(url('/caminos')),'recorridos');
  assert.equal(paginaDeURL(url('/caminos/')),'recorridos');
});
test('los archivos estáticos, API y visor Unity no se confunden con páginas',()=>{
  for(const ruta of ['/api/mapa','/visor-salinas/','/app.js','/no-existe'])assert.equal(paginaDeURL(url(ruta)),null);
});
