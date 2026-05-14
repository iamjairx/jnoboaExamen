using jnoboaExamen.Models;

namespace jnoboaExamen.Pages;

public partial class ResumenPage : ContentPage
{
    private readonly ClienteModel _cliente;

    public ResumenPage(ClienteModel cliente)
    {
        InitializeComponent();
        _cliente = cliente;
        CargarDatos();
    }

    private void CargarDatos()
    {
        lblUsuarioConectado.Text = "Usuario conectado: " + _cliente.UsuarioConectado;
        lblNombre.Text           = _cliente.Nombre;
        lblApellido.Text         = _cliente.Apellido;
        lblVA.Text               = _cliente.Voltiamperio;
        lblFecha.Text            = _cliente.Fecha.ToString("dd/MM/yyyy");
        lblCiudad.Text           = _cliente.Ciudad;
        lblMontoInicial.Text     = "$ " + _cliente.MontoInicial.ToString("F2");
        lblCuotaMensual.Text     = "$ " + _cliente.CuotaMensual.ToString("F2") + " x " + ClienteModel.NumeroCuotas + " cuotas";
        lblPagoTotal.Text        = "$ " + _cliente.PagoTotal.ToString("F2");

        lblDetalleFinanciero.Text =
            "Costo UPS: $ " + ClienteModel.CostoUPS.ToString("F2") + "\n" +
            "Pago inicial (15%): $ " + _cliente.MontoInicial.ToString("F2") + "\n" +
            "3 cuotas de $ " + _cliente.CuotaMensual.ToString("F2") + " c/u (incluye 5% recargo)\n" +
            "Total a pagar: $ " + _cliente.PagoTotal.ToString("F2");
    }

    private async void BtnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Cerrar Sesion",
            "Desea cerrar la sesion?\n\nUsuario: " + _cliente.UsuarioConectado,
            "Si, cerrar", "Cancelar");

        if (confirmar)
        {
            await Navigation.PopToRootAsync();
        }
    }
}
