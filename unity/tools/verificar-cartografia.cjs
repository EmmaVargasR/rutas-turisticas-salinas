const fs=require('node:fs'),assert=require('node:assert/strict');
const leer=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
const d=leer('unity/SalinasRecorrido/Assets/Resources/cartografia-salinas.json');
const referencias=leer('docs/referencia-cartografica/puntos-confirmados.geojson').features;
for(const [id,referencia]of [[2,referencias[0]],[6,referencias[1]]]){
 const [lon,lat]=referencia.geometry.coordinates,p=d.lugares.find(l=>l.id===id).punto;
 const x=(lon-d.origenLon)*111320*Math.cos(d.origenLat*Math.PI/180)*d.unidadesPorMetro;
 const z=(lat-d.origenLat)*111320*d.unidadesPorMetro;
 assert.ok(Math.hypot(x-p.x,z-p.z)<.0001,'Marcador fuera de su coordenada confirmada');
}
assert.equal(d.rutas.length,6);
for(const r of d.rutas){
 assert.deepEqual(r.puntos[0],d.lugares.find(l=>l.id===r.origen).punto);
 assert.deepEqual(r.puntos.at(-1),d.lugares.find(l=>l.id===r.destino).punto);
 assert.ok(r.puntos.length>=2);
}
for(const m of d.mallas){
 assert.equal(m.triangulos.length%3,0);
 assert.ok(m.vertices.length<65536);
 assert.ok(m.triangulos.every(i=>Number.isInteger(i)&&i>=0&&i<m.vertices.length));
 assert.ok(m.vertices.every(p=>[p.x,p.y,p.z].every(Number.isFinite)));
}
const minas=d.lugares.find(l=>l.id===6).punto;
const separacion=Math.hypot(minas.x,minas.z)/d.unidadesPorMetro;
assert.ok(separacion>342&&separacion<344,'Escala plaza–minas alterada');
assert.ok(d.mallas.some(m=>m.nombre==='agua')&&d.mallas.some(m=>m.nombre==='calles'));
// Regresión: ninguna cubierta genérica debe atravesar la nave de la iglesia
// detallada (1,82 × 1,28 unidades locales, a escala horizontal 0,4).
const iglesia=d.iglesia;
for(const m of d.mallas.filter(m=>m.nombre.startsWith('cubiertas')))for(let i=0;i<m.triangulos.length;i+=3){
 const t=m.triangulos.slice(i,i+3).map(j=>m.vertices[j]);
 const cruza=Math.min(...t.map(p=>p.x))<iglesia.x+.37 && Math.max(...t.map(p=>p.x))>iglesia.x-.37 &&
  Math.min(...t.map(p=>p.z))<iglesia.z+.53 && Math.max(...t.map(p=>p.z))>iglesia.z-.08;
 assert.ok(!cruza,'Una cubierta OSM invade la iglesia detallada');
}
console.log('Cartografía verificada: marcadores, escala, seis trazados y mallas válidos.');
const museo=d.lugares.find(l=>l.id===4).punto;
for(const m of d.mallas.filter(m=>m.nombre.startsWith('cubiertas')))for(let i=0;i<m.triangulos.length;i+=3){
 const t=m.triangulos.slice(i,i+3).map(j=>m.vertices[j]);
 const cruza=Math.min(...t.map(p=>p.x))<museo.x+.57 && Math.max(...t.map(p=>p.x))>museo.x-.57 &&
  Math.min(...t.map(p=>p.z))<museo.z+.90 && Math.max(...t.map(p=>p.z))>museo.z+.16;
 assert.ok(!cruza,'Una cubierta OSM invade el museo detallado');
}
console.log('Museo detallado libre de cubiertas OSM superpuestas.');
