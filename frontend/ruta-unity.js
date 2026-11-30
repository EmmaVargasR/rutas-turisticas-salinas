// Transporta el resultado de C++; no calcula ni modifica las rutas.
export class RutaUnity {
  constructor(origen,avisar=()=>{}) {
    this.origen=origen;this.avisar=avisar;this.revision=0;this.json=null;
    this.visores=new Map();
  }
  registrar(ventana){this.visores.set(ventana,false);}
  retirar(ventana){this.visores.delete(ventana);}
  actualizar(ruta){
    this.revision++;
    this.json=ruta?.encontrada?JSON.stringify(ruta):null;
    for(const [ventana,listo] of this.visores)if(listo)this.enviar(ventana);
  }
  enviar(ventana){
    if(ventana.closed){this.retirar(ventana);return;}
    ventana.postMessage({canal:'salinas-unity-v1',tipo:this.json?'ruta':'limpiar',
      json:this.json,revision:this.revision},this.origen);
  }
  recibir(evento){
    const dato=evento.data;
    if(evento.origin!==this.origen||!this.visores.has(evento.source)||
       !dato||dato.canal!=='salinas-unity-v1')return;
    if(dato.tipo==='listo'){
      this.visores.set(evento.source,true);this.enviar(evento.source);return;
    }
    if(dato.tipo==='error'&&typeof dato.mensaje==='string'){
      this.avisar(dato.tipo,dato.mensaje,evento.source);return;
    }
    if(dato.revision!==this.revision)return;
    if(['aceptada','rechazada'].includes(dato.tipo)&&typeof dato.mensaje==='string')
      this.avisar(dato.tipo,dato.mensaje,evento.source);
  }
}
