import { paginas,paginaDeURL } from './paginas.js';
let actual=null;
export function paginaActual(){return actual;}
export function irAPagina(nombre,{historial=true,foco=true}={}){
  if(!paginas[nombre])return;
  const anterior=actual;actual=nombre;
  document.body.dataset.pagina=nombre;
  for(const bloque of document.querySelectorAll('main > [data-paginas]'))
    bloque.hidden=!bloque.dataset.paginas.split(' ').includes(nombre);
  for(const enlace of document.querySelectorAll('.header nav a')){
    if(paginaDeURL(new URL(enlace.href,location.href))===nombre)enlace.setAttribute('aria-current','page');
    else enlace.removeAttribute('aria-current');
  }
  document.title=paginas[nombre].titulo+' · Salinas';
  if(historial&&location.pathname+location.hash!==paginas[nombre].ruta)
    history.pushState({pagina:nombre},'',paginas[nombre].ruta);
  window.scrollTo({top:0,behavior:'auto'});
  if(foco){
    const titulo=document.querySelector('main > [data-paginas]:not([hidden]) h1, main > [data-paginas]:not([hidden]) h2');
    if(titulo){titulo.tabIndex=-1;titulo.focus({preventScroll:true});}
  }
  if(anterior!==nombre)document.dispatchEvent(new CustomEvent('salinas:pagina',{detail:{pagina:nombre,anterior}}));
}
document.addEventListener('click',evento=>{
  const enlace=evento.target.closest('a[href]');
  if(!enlace||evento.defaultPrevented||evento.button!==0||evento.ctrlKey||evento.metaKey||
    evento.shiftKey||evento.altKey||enlace.hasAttribute('download')||enlace.target==='_blank')return;
  const url=new URL(enlace.href,location.href);
  if(url.origin!==location.origin||url.search)return;
  const nombre=paginaDeURL(url);
  if(nombre){evento.preventDefault();irAPagina(nombre);}
});
window.addEventListener('popstate',()=>irAPagina(paginaDeURL(new URL(location.href))||'conoce',{historial:false}));
window.addEventListener('hashchange',()=>{
  const nombre=paginaDeURL(new URL(location.href));
  if(nombre){history.replaceState({pagina:nombre},'',paginas[nombre].ruta);irAPagina(nombre,{historial:false});}
});
const inicial=paginaDeURL(new URL(location.href))||'conoce';
if(location.hash||location.pathname.replace(/\/$/,'')==='/caminos')history.replaceState({pagina:inicial},'',paginas[inicial].ruta);
irAPagina(inicial,{historial:false,foco:false});
