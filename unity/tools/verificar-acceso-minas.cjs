const fs=require('node:fs'),assert=require('node:assert/strict');
const d=JSON.parse(fs.readFileSync('unity/SalinasRecorrido/Assets/Resources/cartografia-salinas.json','utf8'));
// Se leen las posiciones que usa el modelo, sin duplicar el catálogo de pozas.
// El control usa elipses conservadoras, independientes de su borde irregular.
const fuente=fs.readFileSync('unity/SalinasRecorrido/Assets/Scripts/VistaRecorridoSalinas.Minas.cs','utf8');
const pozas=[...fuente.matchAll(/new PozaMinas\(([-\d.]+)f,([-.\d]+)f,([-.\d]+)f,([-.\d]+)f,/g)]
 .map(m=>m.slice(1,5).map(Number));
assert.equal(pozas.length,6,'Revisar el control de pozas si cambia su definición');
const minas=d.lugares.find(l=>l.id===6).punto;
function revisar(puntos){
 for(let i=1;i<puntos.length;i++){
  const a=puntos[i-1],b=puntos[i],n=Math.ceil(Math.hypot(b.x-a.x,b.z-a.z)/.004);
  for(let j=0;j<=n;j++){
   const t=j/(n||1),x=a.x+(b.x-a.x)*t-minas.x,z=a.z+(b.z-a.z)*t-minas.z;
   for(const [cx,cz,rx,rz]of pozas){
    // La superficie de agua ocupa como máximo 1,052 veces los radios.
    // Se añade margen para el ancho del visitante y la línea.
    const u=(x-cx)/(rx*1.052+.025),v=(z-cz)/(rz*1.052+.025);
    assert.ok(u*u+v*v>1,'El acceso atraviesa el agua o su margen de paso');
   }
  }
 }
}
const acceso=d.accesos.find(a=>a.id===6);
assert.ok(acceso.aproximado,'El acceso aún requiere confirmación local');
revisar(acceso.puntos);
for(const r of d.rutas.filter(r=>r.origen===6||r.destino===6))revisar(r.puntos);
console.log('Acceso a minas verificado: las tres rutas evitan las seis pozas con margen para el visitante.');
