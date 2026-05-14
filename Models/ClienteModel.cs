namespace jnoboaExamen.Models;

// Modelo de negocio - Distribución UPS
// Alumno: Jairo Miguel Noboa Andino | Paralelo B
//
// Costo UPS         = $300
// Monto inicial     = 15% = $45
// Resto             = $255
// Cuota base        = $255 / 3 = $85
// Recargo por cuota = 5% de $300 = $15
// Cuota final       = $85 + $15 = $100
// Pago total        = $45 + ($100 x 3) = $345

public class ClienteModel
{
    public string UsuarioConectado { get; set; } = "";
    public string Nombre           { get; set; } = "";
    public string Apellido         { get; set; } = "";
    public string Voltiamperio     { get; set; } = "";
    public DateTime Fecha          { get; set; } = DateTime.Now;
    public string Ciudad           { get; set; } = "";
    public decimal MontoInicial    { get; set; }
    public decimal CuotaMensual    { get; set; }
    public decimal PagoTotal       { get; set; }

    public const decimal CostoUPS          = 300m;
    public const decimal PorcentajeInicial = 0.15m;
    public const int     NumeroCuotas      = 3;
    public const decimal PorcentajeCuota   = 0.05m;

    public static decimal CalcularMontoInicial()
        => CostoUPS * PorcentajeInicial;

    public static decimal CalcularCuotaMensual()
    {
        decimal resto     = CostoUPS - CalcularMontoInicial();
        decimal cuotaBase = resto / NumeroCuotas;
        decimal recargo   = CostoUPS * PorcentajeCuota;
        return cuotaBase + recargo;
    }

    public static decimal CalcularPagoTotal()
        => CalcularMontoInicial() + (CalcularCuotaMensual() * NumeroCuotas);
}
