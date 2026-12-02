namespace Domain.Common
{
    /// <summary>
    /// Catálogo de permisos individuales que el Administrador puede otorgar a cada usuario
    /// (no hay roles fijos: cada usuario tiene exactamente los permisos que se le tildaron).
    /// Un usuario con EsAdministrador=true los tiene todos automáticamente, sin necesidad de
    /// tildar nada — ver AuthService.GenerateToken.
    /// </summary>
    public static class Permisos
    {
        public const string Ventas = "ventas";
        public const string Compras = "compras";
        public const string Cobros = "cobros";
        public const string Pagos = "pagos";
        public const string CuentasPorCobrar = "cuentas_cobrar";
        public const string CuentasPorPagar = "cuentas_pagar";
        public const string Inventario = "inventario";
        public const string VentasDelDia = "ventas_dia";
        public const string Usuarios = "usuarios";
        public const string Configuracion = "configuracion";

        /// <summary>Registrar boletas de entrega de bienes (pago en especie) — operativo, sin
        /// impacto en la deuda todavía (eso pasa recién al liquidar).</summary>
        public const string Entregas = "entregas";

        /// <summary>Liquidar entregas (fijar precio y aplicarlas contra la deuda del cliente) —
        /// más sensible que registrar la boleta, por eso es un permiso aparte.</summary>
        public const string Liquidaciones = "liquidaciones";

        /// <summary>Ver las ventas de TODOS los vendedores (ranking de desempeño, historial por
        /// vendedor, trazabilidad por artículo) — información sensible sobre el personal, por
        /// eso es un permiso aparte del de Ventas (uno puede vender sin poder ver esto).</summary>
        public const string VentasPorVendedor = "ventas_vendedor";

        /// <summary>Anular ventas y compras ya registradas (error de caja, compra cargada dos veces).
        /// Aparte de Ventas/Compras a propósito: anular una venta cobrada en efectivo es la forma
        /// típica de sacar plata de la caja, así que solo lo hace quien el dueño elija.</summary>
        public const string Anular = "anular";

        /// <summary>Ver la ganancia bruta en "Ventas del día" (y lo vendido sin costo cargado). Aparte
        /// de VentasDelDia a propósito: el cajero necesita ese reporte para cerrar la caja, pero no
        /// tiene por qué ver cuánto gana el negocio.</summary>
        public const string VerGanancias = "ver_ganancias";

        public static readonly string[] Todos =
        {
            Ventas, Compras, Cobros, Pagos, CuentasPorCobrar, CuentasPorPagar,
            Inventario, VentasDelDia, Usuarios, Configuracion, Entregas, Liquidaciones,
            VentasPorVendedor, Anular, VerGanancias,
        };
    }
}
