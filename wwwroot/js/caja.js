(()=>{
const el=id=>document.getElementById(id);
const aviso=(title,icon='success')=>mostrarAviso({title,icon});
const cobro=document.querySelector('.cobro');
if(cobro){
 const pago=el('pago'),rec=el('recibido'),info=el('vuelto');
 let total=Number(cobro.dataset.total)||0;
 window.actualizarCobro=monto=>{
    if(typeof monto==='number')total=monto;
    const efectivo=pago.value==='Efectivo',digital=['Yape','Plin'].includes(pago.value);
    el('grupoEfectivo').hidden=rec.disabled=!efectivo;
    const diferencia=Math.round(Number(rec.value)*100)-Math.round(total*100);
    const correcto=total>0&&(!efectivo||(rec.checkValidity()&&diferencia>=0));
    info.textContent=efectivo?(diferencia<0?'Faltan S/ ':'Vuelto S/ ')+(Math.abs(diferencia)/100).toFixed(2):digital?'Comprueba el pago antes de registrar.':'';
    info.className=efectivo&&diferencia<0?'text-danger':'text-success';
    return correcto;
 };
 for(const input of [rec,pago])input.addEventListener('input',()=>actualizarCobro());
 actualizarCobro();
 cobro.closest('form')?.addEventListener('submit',e=>{
    if(!actualizarCobro()){e.preventDefault();aviso('Revisa el importe recibido.','warning');}
 });
}
const anular=document.querySelector('[data-anular]');
anular?.addEventListener('submit',async e=>{
 if(anular.elements.motivo.value)return;
 e.preventDefault();
 const btn=e.submitter;
 const r=await mostrarAviso({
  title:'¿Anular esta operación?',text:'Si se cobró la venta, se devolverán las existencias.',
  icon:'warning',peligro:true,input:'textarea',inputLabel:'Motivo de anulación',
  inputAttributes:{maxlength:250},inputValidator:t=>t.trim().length<3?'Escribe el motivo con al menos tres caracteres.':undefined,
  showCancelButton:true,confirmButtonText:'Anular'
 });
 if(r.isConfirmed){anular.elements.motivo.value=r.value.trim();anular.requestSubmit(btn);}
});
const dialog=el('altaCliente');
for(const btn of document.querySelectorAll('[data-eliminar]'))btn.onclick=async e=>{
 e.preventDefault();
 const r=await mostrarAviso({title:'¿Eliminar el registro?',icon:'warning',peligro:true,showCancelButton:true,confirmButtonText:'Eliminar'});
 if(r.isConfirmed)btn.form.requestSubmit(btn);
};
if(!dialog)return;
const form=dialog.querySelector('form'),dni=el('dniCaja'),lista=el('sale-customer');
dni.oninput=()=>{
 const o=[...lista.options].find(o=>o.dataset.dni===dni.value);
 lista.value=o?.value||'';
 el('resultadoDni').textContent=o?'Cliente encontrado':dni.value.length===8?'Sin coincidencias entre clientes activos.':dni.value?'El DNI requiere ocho dígitos.':'';
};
lista.onchange=()=>{dni.value=lista.selectedOptions[0].dataset.dni||'';el('resultadoDni').textContent='';};
el('nuevoCliente').onclick=()=>{form.elements.Dni.value=dni.value;dialog.showModal();};
form.querySelector('a').onclick=e=>{e.preventDefault();dialog.close();};
form.querySelector('.form-check').hidden=true;
form.onsubmit=async e=>{
 e.preventDefault();
 if(!jQuery(form).valid())return;
 const boton=form.querySelector('[type=submit]');
 boton.disabled=true;
 try{
 const res=await fetch('/Ventas/Rapido',{method:'POST',body:new FormData(form)});
 if(!res.ok||res.redirected){el('errorAlta').textContent=res.status===409?await res.text():'Revisa los datos y la sesión.';return;}
 const c=await res.json(),o=new Option(c.nombre,c.id,true,true);
 o.dataset.dni=c.dni;lista.add(o);lista.value=c.id;lista.onchange();
 form.reset();dialog.close();el('errorAlta').textContent='';aviso('Cliente registrado y seleccionado');
 }catch{el('errorAlta').textContent='No se pudo guardar al cliente.';}finally{boton.disabled=false;}
};
})();
