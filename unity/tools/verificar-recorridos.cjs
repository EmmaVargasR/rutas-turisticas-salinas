const fs=require('node:fs'),assert=require('node:assert/strict');
const d=JSON.parse(fs.readFileSync('unity/SalinasRecorrido/Assets/Resources/cartografia-salinas.json','utf8'));
function dentro(p,v){let q=false;for(let i=0,j=v.length-1;i<v.length;j=i++){
 const a=v[i],b=v[j];if((a.z>p.z)!=(b.z>p.z)&&p.x<(b.x-a.x)*(p.z-a.z)/(b.z-a.z)+a.x)q=!q;
}return q;}
function distancia(p,a,b){const dx=b.x-a.x,dz=b.z-a.z,t=Math.max(0,Math.min(1,((p.x-a.x)*dx+(p.z-a.z)*dz)/(dx*dx+dz*dz||1)));
 return Math.hypot(p.x-a.x-t*dx,p.z-a.z-t*dz);}
function cruza(a,b,c,e){
 const lado=(p,q,r)=>(q.x-p.x)*(r.z-p.z)-(q.z-p.z)*(r.x-p.x);
 return lado(a,b,c)*lado(a,b,e)<-1e-14&&lado(c,e,a)*lado(c,e,b)<-1e-14;
}
const calles=d.mallas.filter(m=>/^(calles|senderos)(__\d+)?$/.test(m.nombre)).flatMap(m=>{
 const tramos=[];for(let i=0;i<m.vertices.length;i+=6){const v=m.vertices.slice(i,i+6);
 tramos.push([{x:(v[0].x+v[2].x)/2,z:(v[0].z+v[2].z)/2},{x:(v[1].x+v[5].x)/2,z:(v[1].z+v[5].z)/2}]);}return tramos;
});
let muestras=0;
const rect=(id,p,x0,z0,x1,z1)=>({id,huella:[{x:p.x+x0,z:p.z+z0},{x:p.x+x1,z:p.z+z0},{x:p.x+x1,z:p.z+z1},{x:p.x+x0,z:p.z+z1}]});
const punto=id=>d.lugares.find(l=>l.id===id).punto;
const obstaculos=[...d.viviendas,
 rect('Museo y galerías',punto(4),-.94,-.55,.24,-.10),
 rect('Choza',punto(4),.36,-.39,.69,-.07),
 rect('Iglesia',d.iglesia,-.364,-.06,.364,.51),
 rect('Fachada parroquial',d.iglesia,.464,-.05,1.524,.38),
 rect('Fachada izquierda',d.iglesia,-.976,-.05,-.464,.38),
 rect('Fachada extremo izquierdo',d.iglesia,-1.416,-.05,-1.048,.38)
];
for(const r of d.rutas)for(let i=1;i<r.puntos.length;i++){
 const a=r.puntos[i-1],b=r.puntos[i],n=Math.max(1,Math.ceil(Math.hypot(a.x-b.x,a.z-b.z)/.004));
 for(const casa of obstaculos)for(let k=0;k<casa.huella.length;k++)
  assert.ok(!cruza(a,b,casa.huella[k],casa.huella[(k+1)%casa.huella.length]),`Ruta ${r.origen}–${r.destino}: segmento cruza el muro de ${casa.id}`);
 for(let j=0;j<=n;j++){
  const t=j/n,p={x:a.x+(b.x-a.x)*t,z:a.z+(b.z-a.z)*t};muestras++;
  for(const casa of obstaculos)assert.ok(!dentro(p,casa.huella),`Ruta ${r.origen}–${r.destino}, segmento ${i}: atraviesa edificio ${casa.id}`);
  const enCalle=calles.some(([a,b])=>distancia(p,a,b)<.00004);
  const enAcceso=d.accesos.filter(a=>a.id===r.origen||a.id===r.destino)
   .some(a=>a.puntos.slice(1).some((b,k)=>distancia(p,a.puntos[k],b)<.00004));
  assert.ok(enCalle||enAcceso,`Ruta ${r.origen}–${r.destino}: atajo fuera de calle o acceso declarado`);
 }
}
assert.equal(d.rutas.length,6);
assert.ok(d.ajustesVisuales?.some(a=>a.tipo==='Empalme visual aproximado'));
console.log(`Recorridos verificados: seis rutas sin cruces de muros; ${muestras} muestras fuera de viviendas, museo, choza y fachadas; recorrido sobre calles, senderos o accesos declarados.`);
