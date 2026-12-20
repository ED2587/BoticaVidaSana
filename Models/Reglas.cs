using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models;

public static class Reglas
{
    public const string Dni = "^[0-9]{8}$";
    public const string Celular = "^9[0-9]{8}$";
    public const string Nombre = @"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?:[ '’\-][A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$";
    public const string Correo = @"^[a-zA-Z0-9_%+\-]+(?:\.[a-zA-Z0-9_%+\-]+)*@[a-zA-Z0-9](?:[a-zA-Z0-9\-]*[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9\-]*[a-zA-Z0-9])?)*\.[a-zA-Z]{2,63}$";
    public const string ErrorNombre = "Escribe solo letras. Puedes usar tildes, espacios, guiones y apóstrofes.";
    public const string ErrorCorreo = "Escribe un correo válido, por ejemplo, nombre@dominio.com.";
    public const string ErrorCelular = "El celular debe tener 9 dígitos y empezar con 9.";
    public const int MaxIngreso = 250;
    public const string ErrorIngreso = "Ingresa entre 1 y 250 unidades enteras por reposición.";
    public static bool IngresoValido(int cantidad) => cantidad is >=1 and <=MaxIngreso;

    public static IEnumerable<ValidationResult> ValidarProducto(Producto p, bool alta)
    {
        if (alta && (p.Stock < 0 || p.Stock > MaxIngreso))
            yield return new ValidationResult("Las existencias iniciales deben estar entre 0 y 250.", new[]{nameof(p.Stock)});
        if (p.FechaVencimiento.Date < Reloj.Ahora.Date || p.FechaVencimiento.TimeOfDay != TimeSpan.Zero)
            yield return new ValidationResult("Elige una fecha válida a partir de hoy.", new[]{nameof(p.FechaVencimiento)});
        if (decimal.Round(p.Precio,2) != p.Precio)
            yield return new ValidationResult("Usa como máximo dos decimales en el precio.", new[]{nameof(p.Precio)});
    }
}
