namespace Application.UseCase.FormaDePagoOperation
{
    /// <summary>
    /// Regla de nombres de las formas de pago: no puede haber dos ACTIVAS con el mismo nombre
    /// (no tiene sentido tener dos "Transferencia" para elegir al cobrar). Se compara sin importar
    /// mayúsculas ni espacios de más ("transferencia " = "Transferencia").
    /// </summary>
    public static class NombreFormaDePago
    {
        public static string Normalizar(string? nombre) => (nombre ?? string.Empty).Trim();

        public static bool Iguales(string? a, string? b) =>
            string.Equals(Normalizar(a), Normalizar(b), StringComparison.OrdinalIgnoreCase);
    }
}
