(()=>{
const barra=document.getElementById('exportar'),tipo=barra.dataset.tipo;
const cargar=src=>new Promise((ok,error)=>{
 const s=document.createElement('script');s.src='/lib/local/'+src+'.js';s.onload=ok;s.onerror=error;document.head.append(s);
});
barra.onclick=async e=>{
 const formato=e.target.dataset.formato;if(!formato)return;
 e.target.disabled=true;
 try{
 const params=new URLSearchParams(location.search);params.set('tipo',tipo);params.delete('pagina');
 const r=await fetch('/Informes/Datos?'+params);
 if(!r.ok||r.redirected)throw Error();
 const {columnas,filas,total}=await r.json();
 if(!filas.length)return mostrarAviso({title:'Sin resultados',text:'Cambia los filtros antes de exportar.',icon:'info'});
 const titulo='Botica Vida Sana · '+tipo;
 const filtros=[...params].filter(([k,v])=>k!=='tipo'&&v).map(([k,v])=>k+' = '+v).join(' · ')||'Todos los registros';
 const resumen=filas.length+' registros'+(total==null?'':' · Cobrado sin anulaciones S/ '+total.toFixed(2));
 const nombre='Botica-'+tipo+'.'+formato;
 if(formato==='xlsx'){
 if(!window.ExcelJS)await cargar('exceljs.min');
 const libro=new ExcelJS.Workbook(),hoja=libro.addWorksheet(tipo,{views:[{state:'frozen',ySplit:4}]});
 for(const texto of [titulo,filtros,resumen]){
 const n=hoja.addRow([texto]);hoja.mergeCells(n.number,1,n.number,columnas.length);n.height=22;}
 hoja.getRow(1).font={bold:true,size:15,color:{argb:'FF136545'}};
 const fila=hoja.addRow(columnas);
 fila.eachCell(c=>{c.fill={type:'pattern',pattern:'solid',fgColor:{argb:'FF14674C'}};c.font={bold:true,color:{argb:'FFFFFFFF'}};});
 hoja.addRows(filas);hoja.autoFilter={from:{row:4,column:1},to:{row:4,column:columnas.length}};
 hoja.columns.forEach((c,i)=>{c.width=filas.reduce((a,f)=>Math.min(45,Math.max(a,String(f[i]).length+3)),Math.max(13,columnas[i].length+3));c.alignment={wrapText:true,vertical:'middle'};});
 if(tipo==='Ventas')hoja.getColumn(7).numFmt='0.00';
 const a=document.createElement('a');a.download=nombre;
 a.href=URL.createObjectURL(new Blob([await libro.xlsx.writeBuffer()],{type:'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'}));a.click();setTimeout(()=>URL.revokeObjectURL(a.href),15000);
 }else{
 if(!window.pdfMake){await cargar('pdfmake.min');await cargar('vfs_fonts');}
 const body=[columnas.map(text=>({text,bold:true,color:'white',fillColor:'#126447'})),...filas.map(f=>f.map((x,i)=>({text:tipo==='Ventas'&&i===6?x.toFixed(2):String(x)})))];
 pdfMake.createPdf({pageOrientation:'landscape',defaultStyle:{fontSize:9},footer:(p,n)=>({text:p+' / '+n,alignment:'center'}),content:[
 {text:titulo,bold:true,fontSize:18,color:'#126447'}, {text:filtros,margin:[0,8]}, {text:resumen,bold:true,margin:[0,0,0,12]},
 {table:{headerRows:1,widths:Array(columnas.length).fill('*'),body},layout:'lightHorizontalLines'}]}).download(nombre);
 }
 }catch{mostrarAviso({title:'No se pudo exportar',text:'Verifica la sesión y los filtros.',icon:'error'});}
 finally{e.target.disabled=false;}
};
})();
