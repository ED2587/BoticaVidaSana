(() => {
    const buscar = id => document.getElementById(id);
    const chat = buscar('chat');
    const personal = chat.dataset.personal === 'true';
    const dialogo = buscar('chat-dialogo');
    const conexion = buscar('chat-conexion');
    const bandeja = buscar('chat-salas');
    const mensajes = buscar('chat-mensajes');
    const vacio = buscar('chat-vacio');
    const aviso = buscar('chat-feedback');
    const formulario = buscar('chat-enviar');
    const campo = buscar('chat-texto');
    const enviar = formulario.querySelector('button');
    const finalizar = buscar('chat-finalizar');
    const tituloSala = buscar('chat-sala-titulo');
    const formatoHora = new Intl.DateTimeFormat('es-PE', { hour: '2-digit', minute: '2-digit' });
    const etiquetaRol = new Map([
        ['ADMINISTRADOR', 'Administrador'],
        ['FARMACEUTICO', 'Farmacéutico'],
        ['CAJERO', 'Cajero']
    ]);
    const hub = new signalR.HubConnectionBuilder().withUrl('/chathub').withAutomaticReconnect().build();

    let conectando;
    let sincronizado = false;
    let enviando = false;
    let salas = [];
    let salaActiva = null;
    let revisionBandeja = 0;
    let historialPendiente;
    let ids = new Set();
    let relojEscritura;
    let ultimoAvisoEscritura = 0;

    const etiqueta = sala => 'Consulta ' + sala.slice(0, 6).toUpperCase();
    const salaAbierta = () => salas.some(sala => sala.sala === salaActiva && sala.estado !== 'Finalizada');

    function actualizarControles() {
        const disponible = sincronizado && (!personal || salaAbierta()) && !historialPendiente;
        campo.disabled = !disponible;
        enviar.disabled = !disponible || enviando;
        if (finalizar) finalizar.disabled = !disponible || enviando;
    }

    function mostrar(mensaje) {
        if (ids.has(mensaje.id)) return;
        ids.add(mensaje.id);
        vacio.hidden = true;

        const fila = document.createElement('li');
        fila.className = 'chat-message';
        const cuerpo = document.createElement('p');
        cuerpo.textContent = mensaje.texto;

        if (mensaje.tipo === 'Cierre') {
            fila.classList.add('is-system');
        } else {
            const esVisitante = mensaje.tipo === 'Consulta' || mensaje.autor === 'Visitante';
            const propio = personal ? !esVisitante && mensaje.autor === chat.dataset.usuario : esVisitante;
            fila.classList.toggle('is-own', propio);

            const meta = document.createElement('div');
            meta.className = 'chat-message-meta';
            const nombre = document.createElement('strong');
            const rol = etiquetaRol.get(mensaje.rolAutor) ?? 'Personal de la botica';
            nombre.textContent = esVisitante ? (propio ? 'Tú' : 'Visitante') : (propio ? 'Tú · ' + rol : rol);
            meta.append(nombre);

            const fecha = new Date(mensaje.fecha);
            if (!Number.isNaN(fecha.getTime())) {
                const hora = document.createElement('time');
                hora.dateTime = mensaje.fecha;
                hora.textContent = formatoHora.format(fecha);
                meta.append(hora);
            }
            fila.append(meta);
        }

        fila.append(cuerpo);
        mensajes.append(fila);
    }

    function desplazar() {
        mensajes.scrollTop = mensajes.scrollHeight;
    }

    async function abrirSala() {
        mensajes.replaceChildren();
        ids = new Set();
        vacio.hidden = false;
        aviso.textContent = '';
        if (personal && !salaActiva) {
            historialPendiente = null;
            vacio.textContent = 'Las consultas de los clientes aparecerán aquí.';
            actualizarControles();
            return;
        }

        const pendiente = { sala: salaActiva, nuevos: [] };
        historialPendiente = pendiente;
        vacio.textContent = 'Cargando mensajes…';
        actualizarControles();
        try {
            const anteriores = await hub.invoke('Abrir', pendiente.sala);
            if (historialPendiente !== pendiente) return;
            vacio.textContent = personal
                ? 'Aún no hay mensajes en esta conversación.'
                : 'Escribe tu consulta. El personal te responderá por aquí.';
            for (const mensaje of [...anteriores, ...pendiente.nuevos].sort((a, b) => a.id - b.id)) {
                mostrar(mensaje);
            }
            desplazar();
        } catch {
            if (historialPendiente === pendiente) vacio.textContent = 'No se pudo abrir la conversación.';
            throw new Error('No se pudo cargar el chat.');
        } finally {
            if (historialPendiente === pendiente) historialPendiente = null;
            actualizarControles();
        }
    }

    function actualizarSalaActiva() {
        for (const boton of bandeja.children) {
            boton.setAttribute('aria-pressed', boton.dataset.sala === salaActiva ? 'true' : 'false');
        }
        buscar('chat-sala-activa').hidden = !salaActiva;
        tituloSala.textContent = salaActiva ? etiqueta(salaActiva) : '';
        actualizarControles();
    }

    function errorDeConexion() {
        conexion.textContent = personal
            ? 'No se pudo cargar el chat. Recarga la página.'
            : 'No se pudo cargar el chat. Ábrelo de nuevo.';
    }

    async function cargarBandeja(recargarSala = false) {
        const revision = ++revisionBandeja;
        const nuevasSalas = await hub.invoke('Salas');
        if (revision !== revisionBandeja) return;
        salas = nuevasSalas;
        const anterior = salaActiva;
        const pendientes = salas.filter(sala => sala.estado === 'Pendiente').length;
        buscar('chat-pendientes').textContent = pendientes === 1 ? '1 consulta pendiente' : pendientes + ' consultas pendientes';
        if (!salas.some(sala => sala.sala === salaActiva)) salaActiva = salas[0]?.sala ?? null;

        bandeja.replaceChildren(...salas.map(sala => {
            const boton = document.createElement('button');
            boton.type = 'button';
            boton.className = 'chat-room';
            boton.dataset.sala = sala.sala;
            const nombre = document.createElement('strong');
            nombre.textContent = etiqueta(sala.sala);
            const estado = document.createElement('span');
            estado.textContent = sala.estado;
            boton.append(nombre, estado);
            return boton;
        }));
        actualizarSalaActiva();
        if (recargarSala || anterior !== salaActiva) await abrirSala();
    }

    async function sincronizar() {
        if (personal) await cargarBandeja(true);
        else await abrirSala();
        sincronizado = true;
        conexion.textContent = personal ? 'Bandeja de atención' : 'Atención directa con el personal';
        actualizarControles();
    }

    function conectar() {
        if (conectando || sincronizado) return;
        if (![signalR.HubConnectionState.Disconnected, signalR.HubConnectionState.Connected].includes(hub.state)) return;
        conexion.textContent = 'Conectando…';
        conectando = (async () => {
            if (hub.state === signalR.HubConnectionState.Disconnected) await hub.start();
            await sincronizar();
        })().catch(errorDeConexion).finally(() => { conectando = null; });
    }

    hub.on('Mensaje', mensaje => {
        if (personal && mensaje.sala !== salaActiva) return;
        if (historialPendiente) {
            historialPendiente.nuevos.push(mensaje);
            return;
        }
        aviso.textContent = '';
        mostrar(mensaje);
        desplazar();
    });

    hub.on('Aviso', () => {
        if (personal) cargarBandeja().catch(errorDeConexion);
    });

    hub.on('Escribe', sala => {
        if (personal && sala !== salaActiva) return;
        clearTimeout(relojEscritura);
        aviso.textContent = 'Escribiendo…';
        relojEscritura = setTimeout(() => { aviso.textContent = ''; }, 1500);
    });

    function desconectar(texto) {
        sincronizado = false;
        conexion.textContent = texto;
        actualizarControles();
    }
    hub.onreconnecting(() => desconectar('Reconectando…'));
    hub.onreconnected(() => sincronizar().catch(errorDeConexion));
    hub.onclose(() => desconectar(personal ? 'Chat desconectado. Recarga la página.' : 'Chat desconectado. Ábrelo de nuevo.'));

    campo.addEventListener('input', () => {
        if (sincronizado && Date.now() - ultimoAvisoEscritura > 850) {
            ultimoAvisoEscritura = Date.now();
            hub.send('Escribiendo', salaActiva).catch(() => {});
        }
    });

    formulario.addEventListener('submit', async evento => {
        evento.preventDefault();
        const texto = campo.value.trim();
        if (!texto || enviar.disabled) return;
        const destino = salaActiva;
        enviando = true;
        actualizarControles();
        try {
            await hub.invoke('Enviar', destino, texto);
            if (destino === salaActiva && campo.value.trim() === texto) campo.value = '';
        } catch {
            aviso.textContent = 'No se pudo enviar el mensaje. Inténtalo de nuevo.';
        } finally {
            enviando = false;
            actualizarControles();
        }
    });

    if (personal) {
        bandeja.addEventListener('click', evento => {
            const boton = evento.target.closest('[data-sala]');
            if (!boton || !sincronizado || boton.dataset.sala === salaActiva) return;
            salaActiva = boton.dataset.sala;
            campo.value = '';
            actualizarSalaActiva();
            abrirSala().catch(errorDeConexion);
        });
        finalizar.addEventListener('click', async () => {
            if (finalizar.disabled) return;
            enviando = true;
            actualizarControles();
            try {
                await hub.invoke('Finalizar', salaActiva);
                await cargarBandeja();
            } catch {
                aviso.textContent = 'No se pudo finalizar la atención.';
            } finally {
                enviando = false;
                actualizarControles();
            }
        });
        conectar();
    } else {
        document.querySelectorAll('[data-abrir-chat]').forEach(boton => {
            boton.addEventListener('click', () => {
                dialogo.showModal();
                desplazar();
                conectar();
            });
        });
        buscar('chat-cerrar').addEventListener('click', () => dialogo.close());
        dialogo.addEventListener('click', evento => {
            if (evento.target === dialogo) dialogo.close();
        });
    }
})();
