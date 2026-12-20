(()=>{
 const ejemplos={
 "MED001": [
  "Paracetamol 500 mg",
  "paracetamol",
  "Presentación de 500 mg. Consulta la cantidad por envase."
 ],
 "MED002": [
  "Ibuprofeno 400 mg",
  "ibuprofeno",
  "Presentación de 400 mg en blíster."
 ],
 "MED003": [
  "Naproxeno 550 mg",
  "naproxeno",
  "Tabletas de 550 mg en envase comercial."
 ],
 "MED004": [
  "Diclofenaco gel 1%",
  "diclofenaco-gel",
  "Gel de uso externo en tubo al 1 %."
 ],
 "ATB001": [
  "Amoxicilina 500 mg",
  "amoxicilina",
  "Antibiótico de 500 mg. Requiere receta médica."
 ],
 "ATB002": [
  "Azitromicina 500 mg",
  "azitromicina",
  "Antibiótico de 500 mg. Requiere receta médica."
 ],
 "ATB003": [
  "Cefalexina 500 mg",
  "cefalexina",
  "Antibiótico de 500 mg. Requiere receta médica."
 ],
 "VIT001": [
  "Vitamina C 1000 mg",
  "vitamina",
  "Suplemento de vitamina C de 1000 mg."
 ],
 "VIT002": [
  "Complejo B x 30 tabletas",
  "complejo-b",
  "Complejo de vitaminas del grupo B. Envase de 30 tabletas."
 ],
 "VIT003": [
  "Multivitamínico adulto",
  "multivitaminico-adulto",
  "Suplemento de vitaminas para adultos."
 ],
 "VIT004": [
  "Vitamina D3 2000 UI",
  "vitamina-d3",
  "Suplemento de vitamina D3 de 2000 UI."
 ],
 "RES001": [
  "Loratadina 10 mg",
  "loratodina",
  "Presentación de 10 mg en blíster."
 ],
 "RES002": [
  "Jarabe para la tos adulto",
  "jarabe-tos-adulto",
  "Jarabe para adultos en frasco."
 ],
 "RES003": [
  "Descongestionante nasal en aerosol",
  "descongestionante-nasal",
  "Envase con aplicador nasal."
 ],
 "RES004": [
  "Pastillas para garganta miel limón",
  "pastillas-garganta",
  "Pastillas con sabor a miel y limón."
 ],
 "DIG001": [
  "Omeprazol 20 mg",
  "omeprazol",
  "Presentación de 20 mg en cápsulas."
 ],
 "DIG002": [
  "Sales de rehidratación oral",
  "sales-rehidratacion",
  "Sales de rehidratación oral en sobre."
 ],
 "DIG003": [
  "Simeticona gotas",
  "simeticona",
  "Presentación líquida en frasco con dosificador."
 ],
 "DIG004": [
  "Antiácido masticable",
  "antiacido",
  "Tabletas masticables para adultos."
 ],
 "DER001": [
  "Clotrimazol crema 1%",
  "clotrimazol",
  "Crema al 1 % en tubo para uso externo."
 ],
 "DER002": [
  "Bloqueador solar FPS 50",
  "bloqueador-solar",
  "Protector solar con factor de protección 50."
 ],
 "DER003": [
  "Alcohol medicinal 70%",
  "alcohol-medicinal",
  "Alcohol al 70 % de uso externo."
 ],
 "DER004": [
  "Agua oxigenada 120 ml",
  "agua-oxigenada",
  "Frasco de 120 ml para el botiquín."
 ],
 "HIG001": [
  "Gel antibacterial 250 ml",
  "gel-antibacterial",
  "Gel para la higiene de manos. Frasco de 250 ml."
 ],
 "HIG002": [
  "Jabón antiséptico",
  "jabon-antiseptico",
  "Jabón para el aseo personal."
 ],
 "HIG003": [
  "Mascarillas quirúrgicas x 50",
  "mascarillas",
  "Caja de 50 mascarillas quirúrgicas."
 ],
 "HIG004": [
  "Papel higiénico húmedo",
  "papel-higienico-humedo",
  "Papel húmedo para la higiene personal."
 ],
 "BOT001": [
  "Gasas estériles x 10",
  "gasas-esteriles",
  "Paquete de 10 gasas estériles."
 ],
 "BOT002": [
  "Vendas elásticas 4 pulgadas",
  "vendas-elasticas",
  "Vendas elásticas de 4 pulgadas de ancho."
 ],
 "BOT003": [
  "Curitas surtidas x 100",
  "curitas",
  "Caja con 100 apósitos adhesivos surtidos."
 ],
 "BOT004": [
  "Termómetro digital",
  "termometro-digital",
  "Termómetro con pantalla digital."
 ],
 "INF001": [
  "Pañal infantil talla M",
  "panal-infantil",
  "Pañal para bebé de talla mediana."
 ],
 "INF002": [
  "Jarabe pediátrico multivitamínico",
  "jarabe-multivitaminico",
  "Suplemento infantil en presentación líquida."
 ],
 "INF003": [
  "Crema para escaldaduras",
  "crema-escaldaduras",
  "Crema para el cuidado de la piel del bebé."
 ],
 "INF004": [
  "Toallitas húmedas para bebé",
  "toallitas-bebe",
  "Toallitas húmedas para la higiene del bebé."
 ]
};
 const normalizar=s=>s.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/\s+/g,' ').trim();
 const conocidas=new Map();
 function pintar(n,f){
    const {foto:id,codigo,nombre}=n.dataset;
    const ejemplo=ejemplos[codigo]||Object.values(ejemplos).find(e=>normalizar(e[0])===normalizar(nombre));
    const usar=ejemplo&&normalizar(nombre).split(' ')[0]===normalizar(ejemplo[0]).split(' ')[0];
    const descripcion=f?.descripcion||(usar?ejemplo[2]:'Consulta la presentación en la botica.');
    const caja=n.closest('.catalog-item,.detail-card');
    if(caja)caja.querySelector('.descripcion').textContent=descripcion;
    const campo=document.querySelector('#descripcionFicha');
    if(campo&&!campo.dataset.iniciado){
        campo.placeholder=descripcion;
        if(f){campo.value=f.descripcion||'';campo.dataset.iniciado='1';}
    }
    n.setAttribute('role','img');
    n.setAttribute('aria-label',(f?.foto?'Foto de ':'Imagen referencial de ')+nombre);
    n.replaceChildren();
    const img=new Image();
    img.alt=nombre;
    img.src=f?.foto?'/foto/'+id+'?v='+f.revision:usar?'/img/productos/'+ejemplo[1]+'.jpg':'/img/botica-logo.png';
    img.onerror=()=>{img.onerror=null;img.src='/img/botica-logo.png';};
    n.append(img);
 }
 window.mostrarFichas=async()=>{
    const nodos=[...document.querySelectorAll('[data-foto]:not([data-listo])')];
    const ids=new Set();
    nodos.forEach(n=>{
        n.dataset.listo='1';
        pintar(n,conocidas.get(n.dataset.foto));
        if(!conocidas.has(n.dataset.foto))ids.add(n.dataset.foto);
    });
    if(!ids.size)return;
    try{
      const todos=[...ids];
      while(todos.length){
        const lote=todos.splice(0,90);
        const r=await fetch('/fichas?'+new URLSearchParams(lote.map(id=>['id',id])));
        if(!r.ok)throw Error();
        const datos=await r.json();
        lote.forEach(id=>conocidas.set(id,datos.find(x=>String(x.id)===id)||{}));
      }
      nodos.forEach(n=>pintar(n,conocidas.get(n.dataset.foto)));
    }catch{if(document.querySelector('#descripcionFicha'))document.querySelector('#descripcionFicha').form.querySelector('button').disabled=true;}
 };
 mostrarFichas();
})();
