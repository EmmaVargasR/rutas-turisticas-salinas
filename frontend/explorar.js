import { RutaUnity } from './ruta-unity.js';
import { irAPagina,paginaActual } from './navegacion.js';
const abrir=document.querySelector('#abrir-exploracion');
const portada=document.querySelector('#explorar-portada');
const visita=document.querySelector('#explorar-visita');
const marco=document.querySelector('#explorar-marco');
const estado=document.querySelector('#explorar-estado');
const estadoRuta=document.querySelector('#ruta-unity-estado');
const cerrar=document.querySelector('#cerrar-exploracion');
const seccion=document.querySelector('#explorar-salinas');
const cabecera=document.querySelector('.header');
const ajustarAltura=()=>document.documentElement.style.setProperty('--alto-cabecera',Math.ceil(cabecera.getBoundingClientRect().height)+'px');
new ResizeObserver(ajustarAltura).observe(cabecera);
ajustarAltura();
let carga=null,visor=null,rutaActual=null;
function informar(texto){estado.textContent=texto;estado.hidden=!texto;estadoRuta.textContent=texto;}
const puente=new RutaUnity(location.origin,(tipo,mensaje,fuente)=>{
  informar(mensaje);
  // La navegación abre esta página antes de cargar Unity; una confirmación
  // tardía no debe cambiar la página que el visitante eligió después.
});
window.addEventListener('message',evento=>puente.recibir(evento));
async function cargarMapa(){
  if(visor)return;
  if(carga)return carga;
  carga=(async()=>{
    abrir.disabled=true;informar('Preparando el mapa de Salinas…');
    try{
      if(location.protocol==='file:')throw new Error('Abre la página desde el servidor local para cargar el mapa.');
      const respuesta=await fetch('/visor-salinas/index.html',{method:'HEAD',signal:AbortSignal.timeout(8000)});
      if(!respuesta.ok)throw new Error('El mapa interactivo no está disponible. Puedes consultar el resultado en Recorridos.');
      if(paginaActual()!=='explorar')return;
      visor=document.createElement('iframe');
      visor.title='Mapa de Salinas y recorrido calculado en C++';
      visor.src='/visor-salinas/?integrado=1';
      marco.replaceChildren(visor);puente.registrar(visor.contentWindow);
      portada.hidden=true;visita.hidden=false;
      seccion.classList.add('explorar-abierto');
      informar(rutaActual?'Cargando el mapa para animar tu recorrido…':'Explora el mapa o busca un recorrido para verlo en movimiento.');
    }catch(error){informar(error.message);}
    finally{abrir.disabled=false;}
  })();
  try{await carga;}finally{carga=null;}
}
export function limpiarUnity(){
  rutaActual=null;puente.actualizar(null);
  informar('Busca un recorrido actualizado para mostrarlo en el mapa.');
}
export function mostrarEnUnity(ruta){
  rutaActual=ruta?.encontrada?ruta:null;puente.actualizar(rutaActual);
  if(!rutaActual){informar('No hay una ruta disponible para animar.');return;}
  irAPagina('explorar');
  informar('Enviando al mapa el recorrido calculado en C++…');void cargarMapa();
}
abrir.addEventListener('click',()=>{void cargarMapa();});
function retirarVisor(){
  puente.retirar(visor?.contentWindow);visor=null;
  marco.replaceChildren();visita.hidden=true;portada.hidden=false;
  seccion.classList.remove('explorar-abierto');
}
document.addEventListener('salinas:pagina',evento=>{
  if(evento.detail.pagina!=='explorar')retirarVisor();
  else if(rutaActual)void cargarMapa();
});
cerrar.addEventListener('click',()=>{
  retirarVisor();
  informar('');abrir.focus();
});
