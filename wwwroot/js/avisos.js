window.mostrarAviso = ({ peligro = false, ...opciones }) => Swal.fire({
    confirmButtonText: 'Aceptar',
    cancelButtonText: 'Cancelar',
    closeButtonAriaLabel: 'Cerrar aviso',
    buttonsStyling: false,
    focusCancel: peligro,
    customClass: {
        popup: 'botica-dialog',
        confirmButton: 'botica-dialog-boton ' + (peligro ? 'botica-dialog-peligro' : 'botica-dialog-aceptar'),
        cancelButton: 'botica-dialog-boton botica-dialog-cancelar'
    },
    ...opciones
});
