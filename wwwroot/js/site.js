// Mensajes de los formularios, incluso cuando el navegador está en otro idioma.
document.addEventListener('invalid',e=>{
 const campo=e.target,v=campo.validity;
 if(!v)return;
 const detalle=campo.name==="cantidad"?"Ingresa entre 1 y 250 unidades enteras.":campo.name==="telefono"?"Escribe 9 dígitos.":campo.name==="dato"?"El RUC debe tener 11 dígitos.":"";
 if(detalle){campo.setCustomValidity(detalle);return;}
 if(campo.name==="hasta"&&v.customError)return;
 const texto=v.valueMissing?'Completa este campo.':
  v.typeMismatch&&campo.type==='email'?'Escribe un correo electrónico válido.':
  v.tooShort?'Usa al menos '+campo.minLength+' caracteres.':
  v.rangeUnderflow?'El mínimo permitido es '+campo.min+'.':
  v.rangeOverflow?'El máximo permitido es '+campo.max+'.':
  v.badInput||v.stepMismatch?'Escribe un número válido.':'Revisa el valor ingresado.';
 campo.setCustomValidity(texto);
},true);
for(const tipo of ['input','change'])document.addEventListener(tipo,e=>e.target.setCustomValidity?.(''));
if(window.jQuery?.validator){
 const v=jQuery.validator;
 Object.assign(v.messages,{
 required:'Completa este campo.',email:'Escribe un correo electrónico válido.',
 number:'Escribe un número válido.',digits:'Usa solo dígitos.',date:'Escribe una fecha válida.',
 dateISO:'Usa una fecha válida.',remote:'Revisa este dato.',url:'Escribe una dirección web válida.',
 equalTo:'Los valores deben coincidir.',maxlength:v.format('Escribe como máximo {0} caracteres.'),
 minlength:v.format('Escribe al menos {0} caracteres.'),range:v.format('Elige un valor entre {0} y {1}.'),
 min:v.format('El valor mínimo es {0}.'),max:v.format('El valor máximo es {0}.'),
 step:v.format('Usa un múltiplo de {0}.'),rangelength:v.format('Escribe entre {0} y {1} caracteres.')
 });
}
// El servidor vuelve a comprobar cada operación.
document.querySelectorAll('form').forEach(form=>{
 const desde=form.elements.namedItem('desde'),hasta=form.elements.namedItem('hasta');
 if(desde&&hasta){
   const revisar=()=>hasta.setCustomValidity(desde.value&&hasta.value&&desde.value>hasta.value?'La fecha final debe ser igual o posterior a la inicial.':'');
   form.addEventListener('input',revisar);
   form.addEventListener('change',revisar);
   revisar();
 }
});
if(window.jQuery?.validator){
 const v=jQuery.validator;
 v.addMethod('vigente',(valor,campo)=>valor>=campo.min,'Elige una fecha a partir de hoy.');
 v.addMethod('entero',valor=>/^[0-9]+$/.test(valor),'Ingresa unidades enteras.');
 v.addMethod('importe',valor=>/^[0-9]+([.][0-9]{1,2})?$/.test(valor),'Usa como máximo dos decimales.');
 jQuery(function(){
   const reglas={FechaVencimiento:'vigente',Stock:'entero',Precio:'importe'};
   for(const [id,regla] of Object.entries(reglas)){
     const campo=jQuery('#'+id);
     if(campo.length&&campo.closest('form').data('validator'))campo.rules('add',{[regla]:true});
   }
 });
}
