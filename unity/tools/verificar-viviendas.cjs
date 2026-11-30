const fs=require('node:fs'),assert=require('node:assert/strict');
const leer=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
const datos=leer('unity/SalinasRecorrido/Assets/Resources/cartografia-salinas.json');
const fuentes=leer('docs/referencia-cartografica/salinas-osm.geojson').features;
assert.equal(datos.viviendas.length,161,'Faltan edificaciones cartográficas');
assert.equal(new Set(datos.viviendas.map(v=>v.id)).size,161);
for(const casa of datos.viviendas){
 const fuente=fuentes.find(f=>String(f.properties.osm_id)===casa.id);
 const proyectar=p=>[+((p[0]-datos.origenLon)*111320*Math.cos(datos.origenLat*Math.PI/180)*datos.unidadesPorMetro).toFixed(5),+((p[1]-datos.origenLat)*111320*datos.unidadesPorMetro).toFixed(5)].join(',');
 assert.deepEqual(casa.huella.map(p=>[p.x,p.z].join(',')).sort(),fuente.geometry.coordinates[0].slice(0,-1).map(proyectar).sort(),'Huella desplazada: '+casa.id);
 assert.ok(casa.plantas>=1&&casa.plantas<=3);
}
// Regresión del defecto visual: una vivienda cuadrada debe tener paredes
// orientadas al exterior, y un tejado inclinado con caras visibles desde arriba.
const caras=[];
const arte=require('./viviendas-salinas.cjs')({triangulo:(tipo,a,b,c)=>caras.push({tipo,a,b,c}),tramosCalles:[[{x:-2,z:-1},{x:2,z:-1}]]});
let casa;
for(let i=1;i<20;i++){
 caras.length=0;
 casa=arte.preparar([{x:0,y:0,z:0},{x:0,y:0,z:1},{x:1,y:0,z:1},{x:1,y:0,z:0}],{osm_id:String(i)});
 if(casa.tipo!=='terraza')break;
}
arte.cubrir(casa,[{x:0,z:0},{x:0,z:1},{x:1,z:1}]);
arte.cubrir(casa,[{x:0,z:0},{x:1,z:1},{x:1,z:0}]);
for(const {tipo,a,b,c} of caras){
 const n={x:(b.y-a.y)*(c.z-a.z)-(b.z-a.z)*(c.y-a.y),y:(b.z-a.z)*(c.x-a.x)-(b.x-a.x)*(c.z-a.z),z:(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x)};
 if(tipo.startsWith('paredes')&&Math.hypot(n.x,n.z)>1e-9)assert.ok(n.x*((a.x+b.x+c.x)/3-.5)+n.z*((a.z+b.z+c.z)/3-.5)>0,'Fachada invertida');
 if(tipo.startsWith('cubiertas'))assert.ok(n.y>0,'Tejado invertido');
}
assert.ok(caras.some(t=>t.tipo.startsWith('cubiertas')&&Math.max(t.a.y,t.b.y,t.c.y)>casa.altura+.01));
assert.ok(new Set(datos.viviendas.map(v=>v.cubierta)).size>=3);
console.log('Viviendas verificadas: 161 huellas conservadas, fachadas exteriores y cubiertas orientadas correctamente.');
