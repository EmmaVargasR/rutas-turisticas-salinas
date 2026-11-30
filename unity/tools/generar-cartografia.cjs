// Ejecutar desde la raíz del repositorio. Usa exclusivamente las referencias guardadas.
const fs=require('node:fs');
const leer=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
const origen=[-79.0188418,-1.404804],factor=.04;
const limites=[-79.0225,-1.4091,-79.0162,-1.4032];
const xy=p=>({x:+((p[0]-origen[0])*111320*Math.cos(origen[1]*Math.PI/180)*factor).toFixed(5),y:0,z:+((p[1]-origen[1])*111320*factor).toFixed(5)});
const redVisual=require('./red-visual-salinas.cjs')(leer('docs/referencia-cartografica/salinas-osm.geojson'));
const geo=redVisual.geo;
// Reserva visual de las fachadas modeladas con las fotografías. Se compara la
// huella completa: el centro de la iglesia OSM quedaba fuera del radio antiguo.
const iglesia=xy([-79.0188449,-1.4045081]);
const museo=xy([-79.0192235,-1.4065336]);
const zonaFachadas={minX:iglesia.x-1.50,maxX:iglesia.x+1.65,minZ:iglesia.z-.32,maxZ:iglesia.z+.60};
const zonaMuseo={minX:museo.x-2.05,maxX:museo.x+1.10,minZ:museo.z-.47,maxZ:museo.z+1.0};
const invadeDetalle=r=>[zonaFachadas,zonaMuseo].some(zona=>Math.min(...r.map(v=>v.x))<=zona.maxX &&
 Math.max(...r.map(v=>v.x))>=zona.minX &&
 Math.min(...r.map(v=>v.z))<=zona.maxZ &&
 Math.max(...r.map(v=>v.z))>=zona.minZ);
const min=xy([limites[0],limites[1]]),max=xy([limites[2],limites[3]]);
function recortar(a,b){let lo=0,hi=1;const dx=b.x-a.x,dz=b.z-a.z;for(const [p,q]of [[-dx,a.x-min.x],[dx,max.x-a.x],[-dz,a.z-min.z],[dz,max.z-a.z]]){if(Math.abs(p)<1e-10){if(q<0)return null;continue;}const t=q/p;if(p<0)lo=Math.max(lo,t);else hi=Math.min(hi,t);if(lo>hi)return null;}return [{x:a.x+dx*lo,y:0,z:a.z+dz*lo},{x:a.x+dx*hi,y:0,z:a.z+dz*hi}];}
const mallas={};
const partes={};
function malla(tipo){let n=partes[tipo]||0;let clave=n?tipo+'__'+n:tipo;if(mallas[clave]?.vertices.length>=60000){partes[tipo]=++n;clave=tipo+'__'+n;}return mallas[clave]??=({nombre:clave,vertices:[],triangulos:[]});}
function triangulo(tipo,a,b,c){const m=malla(tipo),n=m.vertices.length;m.vertices.push(a,b,c);m.triangulos.push(n,n+1,n+2);}
function cinta(tipo,a,b,ancho,y){const dx=b.x-a.x,dz=b.z-a.z,l=Math.hypot(dx,dz);if(l<1e-6)return;const nx=-dz/l*ancho/2,nz=dx/l*ancho/2;const p=(v,s)=>({x:v.x+nx*s,y,z:v.z+nz*s});triangulo(tipo,p(a,1),p(b,1),p(a,-1));triangulo(tipo,p(a,-1),p(b,1),p(b,-1));}
const nodos=new Map(),grafo=new Map();
const segmentosRed=[];
const clave=p=>`${p.x.toFixed(5)},${p.z.toFixed(5)}`;
function enlace(a,b){const ka=clave(a),kb=clave(b);nodos.set(ka,a);nodos.set(kb,b);if(!grafo.has(ka))grafo.set(ka,[]);if(!grafo.has(kb))grafo.set(kb,[]);const d=Math.hypot(a.x-b.x,a.z-b.z);grafo.get(ka).push([kb,d]);grafo.get(kb).push([ka,d]);}
let calles=0,cauces=0,edificios=0;
const viviendas=[];
// Arte procedural determinista: conserva cada huella OSM y viste sus fachadas.
// Las plantas sin etiqueta OSM y los acabados son interpretaciones de las fotos.
const estilosCasas=require('./viviendas-salinas.cjs');
const tramosCalles=geo.features.filter(f=>f.properties.kind==='street').flatMap(f=>{
 const v=f.geometry.coordinates.map(xy);return v.slice(1).map((p,i)=>[v[i],p]);
});
const casas=estilosCasas({triangulo,tramosCalles});
for(const f of geo.features){const p=f.properties;
 if(p.kind==='street'||p.kind==='water'){
  const c=f.geometry.coordinates.map(xy);let visible=false;
  for(let i=1;i<c.length;i++){const s=recortar(c[i-1],c[i]);if(!s)continue;visible=true;
   if(p.kind==='water'){cinta('ribera',...s,.21,.013);cinta('agua',...s,.13,.020);}
   else{const pie=['steps','path','footway','track'].includes(p.highway);const ancho=pie?.085:['secondary','tertiary'].includes(p.highway)?.34:.24;cinta(pie?'senderos':'calles',...s,ancho,.028);segmentosRed.push(s);}
  }
  if(visible){if(p.kind==='water')cauces++;else calles++;}
 }else if(p.kind==='building'&&f.geometry.type==='Polygon'){
  let r=f.geometry.coordinates[0].slice(0,-1).map(xy);
  if(r.length<3||r.some(v=>v.x<min.x||v.x>max.x||v.z<min.z||v.z>max.z))continue;
  const c={x:r.reduce((s,v)=>s+v.x,0)/r.length,z:r.reduce((s,v)=>s+v.z,0)/r.length};
  // La plaza y sus fachadas conservan los modelos ya revisados con fotografías.
  if(Math.hypot(c.x,c.z)<1.65 || invadeDetalle(r))continue;
  let area=0;for(let i=0;i<r.length;i++){const b=r[(i+1)%r.length];area+=r[i].x*b.z-b.x*r[i].z;}if(area>0)r.reverse();
  const casa=casas.preparar(r,p);
  // Recorte de orejas para cubiertas cóncavas; orientación superior +Y.
  const cruz=(a,b,c)=>(b.x-a.x)*(c.z-a.z)-(b.z-a.z)*(c.x-a.x);
  const ids=r.map((_,i)=>i);let guardia=0;
  while(ids.length>2&&guardia++<r.length*r.length){let encontrado=false;for(let j=0;j<ids.length;j++){
   const ia=ids[(j+ids.length-1)%ids.length],ib=ids[j],ic=ids[(j+1)%ids.length],a=r[ia],b=r[ib],c=r[ic];if(cruz(a,b,c)>=-1e-9)continue;
   if(ids.some(k=>k!==ia&&k!==ib&&k!==ic&&cruz(a,b,r[k])<=1e-9&&cruz(b,c,r[k])<=1e-9&&cruz(c,a,r[k])<=1e-9))continue;
   casas.cubrir(casa,[a,b,c]);ids.splice(j,1);encontrado=true;break;
  }if(!encontrado)break;}
  if(ids.length>2)throw Error('No se pudo triangular el edificio OSM '+p.osm_id);
  viviendas.push(casa.resumen);
  edificios++;
 }
}
const lugares=[{id:2,nombre:'Plaza central',punto:xy(origen),fuente:'Marcador del usuario en Google Maps'},
 {id:4,nombre:'Salinas Yuyay',punto:museo,fuente:'Resultado Salinas Yuyay en Google Maps; consulta 2026-11-27'},
 {id:5,nombre:'Confites',punto:xy([-79.0195311,-1.4060846]),fuente:'OpenStreetMap nodo 1884462426'},
 {id:6,nombre:'Minas de sal',punto:xy([-79.0201337,-1.407602]),fuente:'Marcador Minas de Sal de Salinas en Google Maps'}];
// Las intersecciones geométricas deben ser nodos; una vía puede cruzar otra
// entre sus vértices. La línea animada sigue los mismos segmentos dibujados.
const cortes=segmentosRed.map(()=>[0,1]);
const cruz2=(a,b)=>a.x*b.z-a.z*b.x;
for(let i=0;i<segmentosRed.length;i++)for(let j=i+1;j<segmentosRed.length;j++){
 const [a,b]=segmentosRed[i],[c,d]=segmentosRed[j];
 const r={x:b.x-a.x,z:b.z-a.z},s={x:d.x-c.x,z:d.z-c.z},q={x:c.x-a.x,z:c.z-a.z},den=cruz2(r,s);
 if(Math.abs(den)<1e-10)continue;
 const t=cruz2(q,s)/den,u=cruz2(q,r)/den;
 if(t>=0&&t<=1&&u>=0&&u<=1){cortes[i].push(t);cortes[j].push(u);}
}
segmentosRed.forEach(([a,b],i)=>{
 const ts=[...new Set(cortes[i])].sort((a,b)=>a-b);
 const p=t=>({x:+(a.x+(b.x-a.x)*t).toFixed(5),y:0,z:+(a.z+(b.z-a.z)*t).toFixed(5)});
 for(let j=1;j<ts.length;j++)if(ts[j]-ts[j-1]>1e-7)enlace(p(ts[j-1]),p(ts[j]));
});
// Un marcador no debe engancharse a una pequeña vía aislada de la red principal.
const componentes=[],pendientes=new Set(nodos.keys());
while(pendientes.size){const cola=[pendientes.values().next().value],grupo=new Set(cola);pendientes.delete(cola[0]);
 for(let i=0;i<cola.length;i++)for(const [k]of grafo.get(cola[i]))if(!grupo.has(k)){grupo.add(k);pendientes.delete(k);cola.push(k);}
 componentes.push(grupo);
}
const principal=componentes.sort((a,b)=>b.size-a.size)[0];
const anclas=new Map();
function cercano(p){
 const id=clave(p);if(anclas.has(id))return anclas.get(id);
 let mejor=null,distancia=Infinity;
 for(const [ka,vecinos]of grafo)for(const [kb]of vecinos){
  if(ka>=kb||!principal.has(ka)||!principal.has(kb))continue;const a=nodos.get(ka),b=nodos.get(kb),dx=b.x-a.x,dz=b.z-a.z,l2=dx*dx+dz*dz;if(l2<1e-12)continue;
  const t=Math.max(0,Math.min(1,((p.x-a.x)*dx+(p.z-a.z)*dz)/l2));
  const q={x:+(a.x+t*dx).toFixed(5),y:0,z:+(a.z+t*dz).toFixed(5)};
  const d=Math.hypot(p.x-q.x,p.z-q.z);if(d<distancia){distancia=d;mejor={ka,kb,q};}
 }
 if(!mejor)throw Error('No hay calles para conectar el lugar');
 const {ka,kb,q}=mejor,kq=clave(q);
 if(kq!==ka&&kq!==kb){grafo.set(ka,grafo.get(ka).filter(([k])=>k!==kb));grafo.set(kb,grafo.get(kb).filter(([k])=>k!==ka));enlace(nodos.get(ka),q);enlace(q,nodos.get(kb));}
 principal.add(kq);anclas.set(id,kq);return kq;
}
function camino(a,b){const inicio=cercano(a),fin=cercano(b),dist=new Map([[inicio,0]]),prev=new Map(),vistos=new Set();while(true){let u=null,d=Infinity;for(const [k,v]of dist)if(!vistos.has(k)&&v<d){d=v;u=k;}if(u===null)throw Error('Red OSM desconectada');if(u===fin)break;vistos.add(u);for(const [v,peso]of grafo.get(u)){if(d+peso<(dist.get(v)??Infinity)){dist.set(v,d+peso);prev.set(v,u);}}}const ks=[fin];while(ks[0]!==inicio)ks.unshift(prev.get(ks[0]));return [a,...ks.map(k=>nodos.get(k)),b].filter((p,i,arr)=>i===0||Math.hypot(p.x-arr[i-1].x,p.z-arr[i-1].z)>.0001);}
const rutas=[];for(let i=0;i<lugares.length;i++)for(let j=i+1;j<lugares.length;j++)rutas.push({origen:lugares[i].id,destino:lugares[j].id,puntos:camino(lugares[i].punto,lugares[j].punto)});
// Accesos cortos a los marcadores, diferenciados de las calles cartográficas.
const accesos=new Map();
for(const r of rutas){
 for(const [id,a,b]of [[r.origen,r.puntos[0],r.puntos[1]],[r.destino,r.puntos.at(-1),r.puntos.at(-2)]]){
  if(accesos.has(id))continue;
  accesos.set(id,{id,puntos:[a,b],aproximado:true});
 }
}
// El acceso final bordea las pozas de la maqueta por su lado oriental.
// No representa un sendero medido ni altera el marcador geográfico.
const accesoMinas=accesos.get(6),centroMinas=lugares.find(l=>l.id===6).punto;
const local=(x,z)=>({x:+(centroMinas.x+x).toFixed(5),y:0,z:+(centroMinas.z+z).toFixed(5)});
accesoMinas.puntos=[centroMinas,local(.22,-.10),local(.95,-.10),local(1.25,-.10),accesoMinas.puntos[1]];
accesoMinas.nota='Paso visual por roca seca; entrada real y trazado pendientes de confirmación local.';
for(const r of rutas){
 if(r.origen===6)r.puntos=[...accesoMinas.puntos,...r.puntos.slice(2)];
 if(r.destino===6)r.puntos=[...r.puntos.slice(0,-2),...accesoMinas.puntos.slice().reverse()];
}
for(const a of accesos.values())for(let i=1;i<a.puntos.length;i++)
 cinta('accesos_aproximados',a.puntos[i-1],a.puntos[i],.065,.031);
const datos={origenLat:origen[1],origenLon:origen[0],unidadesPorMetro:factor,minimo:min,maximo:max,iglesia,zonaFachadas,lugares,rutas,viviendas,accesos:[...accesos.values()],ajustesVisuales:redVisual.ajustes,mallas:Object.values(mallas),atribucion:'© OpenStreetMap y colaboradores · Puntos: Google Maps · Empalme visual aproximado · 28 nov 2026'};
for(const m of datos.mallas){if(m.vertices.length>65000)throw Error('Malla demasiado grande');if(m.vertices.some(p=>!Number.isFinite(p.x+p.y+p.z)))throw Error('Coordenada inválida');}
const d=Math.hypot(lugares[3].punto.x,lugares[3].punto.z)/factor;if(Math.abs(d-343)>2)throw Error('Escala incorrecta');
fs.writeFileSync('unity/SalinasRecorrido/Assets/Resources/cartografia-salinas.json',JSON.stringify(datos));
console.log(JSON.stringify({calles,cauces,edificios,rutas:rutas.length,distanciaRectaMetros:d,vertices:datos.mallas.reduce((s,m)=>s+m.vertices.length,0)}));
