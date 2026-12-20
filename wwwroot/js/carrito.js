(() => {
    const carrito = new Map();
    const contenedor = document.getElementById('cart-items');
    const moneda = valor => `S/ ${valor.toFixed(2)}`;

    document.addEventListener('click',event=>{
            const boton=event.target.closest('.add-to-cart');
            if(!boton) return;
            const id = Number(boton.dataset.id);
            const actual = carrito.get(id);
            const stock = Number(boton.dataset.stock);
            if(stock<=0 || (actual && actual.cantidad>=stock)){el('aviso').textContent='Ya agregaste todas las unidades disponibles.';return;}
            carrito.set(id, {
                id,
                nombre: boton.dataset.name, codigo:boton.dataset.codigo,
                precio: Number(boton.dataset.price),
                stock,
                cantidad: actual ? actual.cantidad + 1 : 1
            });
            dibujarCarrito();
    });

    document.getElementById('clear-cart')?.addEventListener('click', () => {
        carrito.clear();
        dibujarCarrito();
    });

    function cambiarCantidad(id, cambio) {
        const producto = carrito.get(id);
        if (!producto) return;
        producto.cantidad += cambio;
        if (producto.cantidad <= 0) carrito.delete(id);
        else if(producto.cantidad>producto.stock){producto.cantidad=producto.stock;el('aviso').textContent='No hay más unidades disponibles.';return;}
        dibujarCarrito();
    }

    function dibujarCarrito() {
        document.getElementById('aviso').textContent='';
        const productos = [...carrito.values()];
        document.getElementById('cart-count').textContent = productos.reduce((suma, item) => suma + item.cantidad, 0);
        if (productos.length === 0) {
            contenedor.innerHTML = '<div class="cart-empty"><span>▣</span><strong>Tu carrito está vacío</strong><small>Agrega productos del catálogo.</small></div>';
        } else {
            contenedor.replaceChildren();
            productos.forEach(item => {
                const fila = document.createElement('div');
                fila.className = 'cart-row';
                const texto = document.createElement('div');
                const nombre = document.createElement('strong');
                nombre.textContent = item.nombre;
                const detalle = document.createElement('small');
                detalle.textContent = `${moneda(item.precio)} · ${item.cantidad} unid.`;
                const imagen=document.createElement('span');
                imagen.className='foto mini';
                Object.assign(imagen.dataset,{foto:item.id,codigo:item.codigo,nombre:item.nombre});
                texto.append(imagen,nombre, detalle);
                const importe = document.createElement('div');
                importe.className = 'cart-row-price';
                importe.textContent = moneda(item.precio * item.cantidad);
                const controles = document.createElement('div');
                controles.className = 'cart-row-controls';
                const menos = document.createElement('button');
                menos.type = 'button'; menos.textContent = '−'; menos.setAttribute('aria-label', 'Quitar una unidad');
                menos.addEventListener('click', () => cambiarCantidad(item.id, -1));
                const cantidad = document.createElement('span'); cantidad.textContent = item.cantidad;
                const mas = document.createElement('button');
                mas.type = 'button'; mas.textContent = '+'; mas.setAttribute('aria-label', 'Agregar una unidad');
                mas.addEventListener('click', () => cambiarCantidad(item.id, 1));
                const quitar = document.createElement('button');
                quitar.type = 'button'; quitar.className = 'remove-item'; quitar.textContent = 'Quitar';
                quitar.addEventListener('click', () => { carrito.delete(item.id); dibujarCarrito(); });
                controles.append(menos, cantidad, mas, quitar);
                fila.append(texto, importe, controles);
                contenedor.append(fila);
            });
        }
        mostrarFichas();
        const subtotal = productos.reduce((suma, item) => suma + item.precio * item.cantidad, 0);
        const igv = Math.round(Math.round(subtotal*100)*18/100)/100;
        document.getElementById('cart-subtotal').textContent = moneda(subtotal);
        document.getElementById('cart-tax').textContent = moneda(igv);
        document.getElementById('cart-total').textContent = moneda(subtotal + igv);
        window.actualizarCobro?.(subtotal+igv);
    }
    const el=id=>document.getElementById(id);
    const portal=!!el('buscar');
    el('filtro')?.addEventListener('input',e=>{
        for(const card of document.querySelectorAll('.catalog-item'))
            card.hidden=!card.textContent.toLowerCase().includes(e.target.value.toLowerCase());
    });
    let pagina=1, secuencia=0;
    async function listar(n){
        const seq=++secuencia;
        const params=new URLSearchParams({texto:el('buscar').value,categoria:el('categoria').value,pagina:n});
        try{
            const r=await fetch('/api/productos?'+params);
            const data=await r.json();
            if(seq!==secuencia)return;
            pagina=data.pagina;
            el('productos').replaceChildren();
            for(const p of data.datos){
                const card=document.createElement('article');
                card.className='catalog-item';
                card.innerHTML='<div class="foto"></div><small></small><h3></h3><p></p><p class="descripcion"></p><div class="catalog-bottom"><strong></strong><button type="button" class="btn portal-secondary add-to-cart">Agregar</button></div>';
                Object.assign(card.querySelector('.foto').dataset,{foto:p.id,codigo:p.codigo,nombre:p.nombre});
                card.querySelector('small').textContent=p.categoria+' · '+p.codigo;
                card.querySelector('h3').textContent=p.nombre;
                card.querySelector('p').textContent=p.stock+' disponibles';
                card.querySelector('strong').textContent=moneda(p.precio);
                Object.assign(card.querySelector('button').dataset,{id:p.id,codigo:p.codigo,name:p.nombre,price:p.precio,stock:p.stock});
                el('productos').append(card);
            }
            mostrarFichas();
            el('pagina').textContent=data.datos.length?'Página '+pagina+' de '+data.paginas:'Sin resultados';
            el('anterior').disabled=pagina<=1;
            el('siguiente').disabled=pagina>=data.paginas;
        }catch{
            if(seq===secuencia)el('pagina').textContent='No se pudo cargar el catálogo';
        }
    }
    if(portal){
        listar(1);
        el('buscar').oninput=el('categoria').onchange=()=>listar(1);
        el('anterior').onclick=()=>listar(pagina-1);
        el('siguiente').onclick=()=>listar(pagina+1);
    }
    const clave=crypto.randomUUID();
    el('confirmar').onclick=async()=>{
        if(!portal&&el("dniCaja").value&&!el("sale-customer").value)return el("aviso").textContent="Selecciona o registra al cliente, o borra el DNI para usar consumidor final.";
        if(!carrito.size)return el('aviso').textContent='Agrega un producto.';
        if(portal&&!/^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?:[ ’'-][A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$/.test(el("nombre").value.trim()))return el('aviso').textContent='Usa letras y espacios en el nombre para el recojo.';
        if(!portal&&!actualizarCobro())return el('aviso').textContent='Verifica el efectivo recibido.';
        const confirmacion = await mostrarAviso({
            title: portal ? '¿Enviar pedido?' : '¿Registrar venta?',
            text: 'Total con IGV ' + el('cart-total').textContent,
            icon: 'question',
            showCancelButton: true,
            confirmButtonText: portal ? 'Enviar pedido' : 'Registrar venta'
        });
        if (!confirmacion.isConfirmed) return;
        el('confirmar').disabled=true;
        try{
            const r=await fetch(portal?'/api/pedidos':'/api/ventas',{method:'POST',
                headers:{'Content-Type':'application/json',RequestVerificationToken:document.querySelector('[name=__RequestVerificationToken]').value},
                body:JSON.stringify({clave,nombre:el('nombre')?.value,clienteId:Number(el('sale-customer')?.value)||null,
                  pago:el('pago')?.value,recibido:el('pago')?.value==='Efectivo'?Number(el('recibido').value):null,items:[...carrito.values()].map(({id,precio,cantidad})=>({id,precio,cantidad}))})});
            if(!r.ok||r.redirected)throw Error(r.headers.get('content-type')?.startsWith('text/plain')?(await r.text()).slice(0,160):'Revisa los datos y tu sesión.');
            const v=await r.json();
            location.replace(portal?'/Portal/PedidoDetalle/'+v.referencia:'/Movimientos/Detalle/'+v.id);
        }catch(e){el('aviso').textContent=e instanceof TypeError?'No se pudo conectar. Revisa el historial antes de volver a intentar.':e.message;el('confirmar').disabled=false;}
    };
})();
