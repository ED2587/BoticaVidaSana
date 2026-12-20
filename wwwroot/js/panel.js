(()=>{
const el=id=>document.getElementById(id),graficas={},colores=['#147651','#e7aa47','#427da2','#a2648b','#8ead4a'];
function dibujar(id,datos,tipo){
 const lienzo=el(id);
 const tieneVentas=datos.some(dato=>dato.total>0);
 if(graficas[id])graficas[id].destroy();
 lienzo.hidden=!tieneVentas;
 lienzo.nextElementSibling.hidden=tieneVentas;
 if(!tieneVentas){delete graficas[id];return;}
 const pastel=tipo==='doughnut';
 graficas[id]=new Chart(lienzo,{type:tipo,data:{labels:datos.map(x=>x.dia||x.nombre),datasets:[{label:id==='top'?'Unidades':'S/',data:datos.map(x=>x.total),borderRadius:5,backgroundColor:pastel?colores:'#16845d'}]},options:{
 maintainAspectRatio:false,indexAxis:id==='top'?'y':'x',plugins:{legend:{display:pastel,position:'bottom'}},
 scales:pastel?{}:id==='top'?{x:{beginAtZero:true,ticks:{precision:0}},y:{ticks:{callback:function(i){return this.getLabelForValue(i).slice(0,15);}}}}:{y:{beginAtZero:true}}}});
}
let sec=0;
async function refrescar(completo=true){
 const n=++sec;
 try{
 const datos=await (await fetch('/Home/Indicadores')).json();
 if(n!==sec)return;
 dibujar('dias',datos.dias,'bar');dibujar('top',datos.top,'bar');dibujar('pagos',datos.pagos,'doughnut');
 el('mes').textContent='Ventas del mes S/ '+datos.mensual.toFixed(2);
 if(completo){
 const html=await (await fetch('/Home')).text();
 if(n!==sec)return;
 const doc=new DOMParser().parseFromString(html,'text/html');
 for(const selector of ['#resumenDia','.row.g-3.mb-4','.table-responsive']){
 const original=document.querySelector(selector),nuevo=doc.querySelector(selector);
 if(original&&nuevo)original.replaceWith(nuevo);
 }
 mostrarFichas();
 }
 el('actualizado').textContent='Actualizado '+new Date().toLocaleTimeString('es-PE');
 }catch{el('actualizado').textContent='No se pudo actualizar. Revisa tu sesión.';}
}
const canal=new signalR.HubConnectionBuilder().withUrl('/panelhub').withAutomaticReconnect().build();
canal.on('Actualizar',()=>refrescar());
canal.onreconnected(()=>refrescar());
canal.start().catch(()=>el('actualizado').textContent='Sin conexión en vivo');
refrescar(false);
setInterval(()=>{if(!document.hidden)refrescar();},60000);
})();
