export const paginas={
  conoce:{ruta:'/',titulo:'Conoce Salinas'},
  explorar:{ruta:'/explorar-salinas',titulo:'Explorar Salinas'},
  lugares:{ruta:'/lugares',titulo:'Lugares'},
  esquema:{ruta:'/esquema',titulo:'Esquema de conexiones'},
  recorridos:{ruta:'/recorridos',titulo:'Planifica tu recorrido'}
};
const anclas={'#conoce-salinas':'conoce','#explorar-salinas':'explorar','#lugares':'lugares',
  '#caminos':'recorridos','#mapa-visual':'esquema','#planificador':'recorridos'};
export function paginaDeURL(url){
  if(anclas[url.hash])return anclas[url.hash];
  const ruta=url.pathname.replace(/\/$/,'')||'/';
  if(ruta==='/caminos')return 'recorridos';
  if(ruta==='/conoce-salinas'||ruta==='/index.html')return 'conoce';
  return Object.keys(paginas).find(nombre=>paginas[nombre].ruta===ruta)||null;
}
