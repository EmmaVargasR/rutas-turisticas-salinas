// Fachadas y cubiertas sobre polígonos reales. Sin desplazar sus puntos ni calles.
module.exports=function({triangulo,tramosCalles}){
 const cruz=(a,b,c)=>({x:(b.y-a.y)*(c.z-a.z)-(b.z-a.z)*(c.y-a.y),y:(b.z-a.z)*(c.x-a.x)-(b.x-a.x)*(c.z-a.z),z:(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x)});
 function tri(tipo,a,b,c,normal){const n=cruz(a,b,c);if(n.x*normal.x+n.y*normal.y+n.z*normal.z<0)triangulo(tipo,a,c,b);else triangulo(tipo,a,b,c);}
 const quad=(tipo,a,b,c,d,n)=>{tri(tipo,a,b,c,n);tri(tipo,a,c,d,n);};
 const punto=(e,t,y,fuera=0)=>({x:e.a.x+e.u.x*t+e.n.x*fuera,y,z:e.a.z+e.u.z*t+e.n.z*fuera});
 function panel(tipo,e,t,y,w,h,fuera){quad(tipo,punto(e,t-w/2,y-h/2,fuera),punto(e,t+w/2,y-h/2,fuera),punto(e,t+w/2,y+h/2,fuera),punto(e,t-w/2,y+h/2,fuera),e.n);}
 function caja(tipo,e,t,y,w,h,fondo,fuera){
  const p=(x,z,alto)=>punto(e,t+x,y+alto,fuera+z);
  const a=p(-w/2,-fondo/2,-h/2),b=p(w/2,-fondo/2,-h/2),c=p(w/2,fondo/2,-h/2),d=p(-w/2,fondo/2,-h/2);
  const A=p(-w/2,-fondo/2,h/2),B=p(w/2,-fondo/2,h/2),C=p(w/2,fondo/2,h/2),D=p(-w/2,fondo/2,h/2);
  quad(tipo,A,B,C,D,{x:0,y:1,z:0});quad(tipo,d,c,C,D,e.n);
  quad(tipo,b,a,A,B,{x:-e.n.x,y:0,z:-e.n.z});
  quad(tipo,a,d,D,A,{x:-e.u.x,y:0,z:-e.u.z});quad(tipo,c,b,B,C,e.u);
 }
 function distancia(p,a,b){const dx=b.x-a.x,dz=b.z-a.z;const t=Math.max(0,Math.min(1,((p.x-a.x)*dx+(p.z-a.z)*dz)/(dx*dx+dz*dz||1)));return Math.hypot(p.x-a.x-t*dx,p.z-a.z-t*dz);}
 function hash(id){let h=2166136261;for(const c of String(id))h=Math.imul(h^c.charCodeAt(0),16777619);return h>>>0;}
 function preparar(r,prop){
  const semilla=hash(prop.osm_id),plantas=Math.max(1,Math.min(3,Math.round(Number(prop['building:levels'])||(semilla%9===0?1:semilla%7===0?3:2))));
  const altura=.035+plantas*.15,paleta=semilla%7,tipo=semilla%5===0?'terraza':semilla%5<3?'teja':'zinc';
  const bordes=r.map((a,i)=>{const b=r[(i+1)%r.length],l=Math.hypot(b.x-a.x,b.z-a.z);return{a,b,l,u:{x:(b.x-a.x)/l,y:0,z:(b.z-a.z)/l},n:{x:-(b.z-a.z)/l,y:0,z:(b.x-a.x)/l}};}).filter(e=>e.l>.01);
  const eje=bordes.reduce((a,b)=>a.l>b.l?a:b).u;
  const normal={x:-eje.z,z:eje.x};const v=p=>p.x*normal.x+p.z*normal.z;
  const min=Math.min(...r.map(v)),max=Math.max(...r.map(v)),mitad=(min+max)/2;
  const elevacion=tipo==='terraza'?0:Math.min(.16,Math.max(.05,(max-min)*.21));
  const techo=p=>altura+elevacion*Math.max(0,1-Math.abs((v(p)-mitad)/((max-min)/2||1)));
  const entrada=bordes.filter(e=>e.l>.20).sort((a,b)=>{
   const centro=e=>punto(e,e.l*.5,0);
   return Math.min(...tramosCalles.map(s=>distancia(centro(a),...s)))-Math.min(...tramosCalles.map(s=>distancia(centro(b),...s)));
  })[0]||bordes[0];
  let ventanas=0,balcones=0;
  for(const e of bordes){
   const a0={...e.a,y:.035},b0={...e.b,y:.035},a1={...e.a,y:altura},b1={...e.b,y:altura};
   // Normal hacia fuera: las fachadas anteriores estaban invertidas y desaparecían.
   quad('paredes_'+paleta,a0,b0,b1,a1,e.n);
   panel('zocalos',e,e.l*.5,.058,e.l,.046,.001);
   for(let piso=1;piso<plantas;piso++)panel('cornisas',e,e.l*.5,.035+piso*.15,e.l,.012,.002);
   const ta={...e.a,y:techo(e.a)},tb={...e.b,y:techo(e.b)};
   quad('paredes_'+paleta,a1,b1,tb,ta,e.n);
   if(tipo==='terraza')panel('cornisas',e,e.l*.5,altura+.009,e.l,.018,.002);
   const modulos=e.l>.085?Math.max(1,Math.floor(e.l/.17)):0,w=Math.min(.085,e.l/(Math.max(1,modulos)*1.9));
   for(let piso=0;piso<plantas;piso++)for(let i=0;i<modulos;i++){
    const t=(i+.5)*e.l/modulos;
    if(e===entrada&&piso===0&&Math.abs(t-e.l/2)<.09)continue;
    const y=.035+piso*.15+.092;
    panel('marcos_'+(semilla%2),e,t,y,w+.014,.088,.003);
    panel('vidrios',e,t,y,w,.072,.0045);
    panel('marcos_'+(semilla%2),e,t,y,.005,.073,.0055);
    if(w>.06)panel('marcos_'+(semilla%2),e,t,y,w,.005,.006);
    ventanas++;
   }
   if(e===entrada){
    panel('marcos_'+(semilla%2),e,e.l*.5,.10,.076,.13,.003);
    panel('puertas',e,e.l*.5,.099,.058,.126,.005);
    panel('herrajes',e,e.l*.5+.018,.097,.005,.005,.006);
    if(plantas>1&&e.l>.28&&semilla%3===0){
     const ancho=Math.min(.30,e.l*.65),y=.035+.15;
     caja('balcones_suelo',e,e.l*.5,y,ancho,.014,.075,.038);
     caja('barandas',e,e.l*.5,y+.074,ancho,.009,.009,.077);
     for(let i=0;i<=6;i++)caja('barandas',e,e.l*.5-ancho/2+i*ancho/6,y+.038,.006,.072,.006,.077);
     for(const signo of [-1,1])caja('barandas',e,e.l*.5+signo*ancho/2,y+.074,.008,.009,.075,.04);
     balcones++;
    }
   }
  }
  return{altura,techo,v,mitad,tipo,resumen:{id:String(prop.osm_id),plantas,fuentePlantas:prop['building:levels']?'OSM':'ilustrativas',acabado:paleta,cubierta:tipo,ventanas,balcones,huella:r.map(p=>({...p}))}};
 }
 function cubrir(casa,trianguloBase){
  // Corta cada triángulo por la cumbrera. Funciona también en huellas cóncavas.
  function recortar(poly,signo){const salida=[];for(let i=0;i<poly.length;i++){
   const a=poly[i],b=poly[(i+1)%poly.length],da=(casa.v(a)-casa.mitad)*signo,db=(casa.v(b)-casa.mitad)*signo;
   if(da<=1e-9)salida.push(a);
   if((da<0&&db>0)||(da>0&&db<0)){const t=da/(da-db);salida.push({x:a.x+(b.x-a.x)*t,y:0,z:a.z+(b.z-a.z)*t});}
  }return salida;}
  const partes=casa.tipo==='terraza'?[trianguloBase]:[recortar(trianguloBase,1),recortar(trianguloBase,-1)];
  for(const poly of partes)for(let i=1;i+1<poly.length;i++){
   const [a,b,c]=[poly[0],poly[i],poly[i+1]].map(p=>({...p,y:casa.techo(p)}));
   if(Math.abs(cruz(a,b,c).y)>1e-10)tri('cubiertas_'+casa.tipo,a,b,c,{x:0,y:1,z:0});
  }
 }
 return{preparar,cubrir};
};
