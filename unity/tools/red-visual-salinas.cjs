// Ajuste local de presentación. No edita OpenStreetMap ni el GeoJSON guardado.
// Dos vías de la fuente se desvían hasta la plaza y regresan al sur atravesando
// viviendas. Se conserva el resto de sus vértices y se enlazan sus extremos
// próximos. Este empalme es ilustrativo y necesita comprobación local.
module.exports=function redVisual(geo){
 const copia=structuredClone(geo);
 const via=id=>copia.features.find(f=>String(f.properties.osm_id)===id&&f.properties.kind==='street');
 const panzaleos=via('98683053'),mina=via('120603250');
 if(!panzaleos||!mina)throw Error('Faltan las vías del empalme visual');
 const c=panzaleos.geometry.coordinates,desvio=[-79.018881,-1.4045911];
 const indice=c.findIndex(p=>p.every((n,i)=>Math.abs(n-desvio[i])<1e-8));
 if(indice<=0||indice>=c.length-1||!mina.geometry.coordinates[0].every((n,i)=>Math.abs(n-desvio[i])<1e-8))
  throw Error('La fuente cambió: revisar el empalme antes de regenerar');
 const a=c[indice-1],b=c[indice+1],p=mina.geometry.coordinates[1];
 const cos=Math.cos(a[1]*Math.PI/180),dx=(b[0]-a[0])*cos,dz=b[1]-a[1];
 const t=Math.max(0,Math.min(1,((p[0]-a[0])*cos*dx+(p[1]-a[1])*dz)/(dx*dx+dz*dz)));
 const q=[a[0]+t*(b[0]-a[0]),a[1]+t*(b[1]-a[1])];
 c.splice(indice,1,q);
 mina.geometry.coordinates[0]=q.slice();
 return {geo:copia,ajustes:[{
  vias:['98683053','120603250'],tipo:'Empalme visual aproximado',
  motivo:'Se omite el desvío hacia la plaza que atraviesa las huellas de viviendas.',
  puntoOmitido:desvio,puntoEmpalme:q,
  pendiente:'Confirmar localmente la unión de Los Panzaleos con el acceso a las minas.'
 }]};
};
