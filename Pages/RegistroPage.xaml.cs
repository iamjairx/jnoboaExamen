using jnoboaExamen.Models;

namespace jnoboaExamen.Pages;

public partial class RegistroPage : ContentPage
{
    private readonly string _usuarioConectado;
    private decimal _cuotaMensual = 0;

    public RegistroPage(string usuarioConectado)
    {
        InitializeComponent();
        _usuarioConectado = usuarioConectado;
        lblUsuarioConectado.Text = "Usuario conectado: " + _usuarioConectado;
        CargarDatosIniciales();
    }

    private void CargarDatosIniciales()
    {
        pickerVA.ItemsSource = new List<string> { "500 VA", "750 VA", "1000 VA" };

        pickerCiudad.ItemsSource = new List<string>
        {
            "Quito", "Guayaquil", "Cuenca", "Ambato", "Manta",
            "Loja", "Ibarra", "Riobamba", "Santo Domingo", "Esmeraldas"
        };

        entryMontoInicial.Text = ClienteModel.CalcularMontoInicial().ToString("F2");
    }

    private async void BtnCalcular_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryNombre.Text))
        {
            await DisplayAlert("Validacion",
                "El campo Nombre es requerido.\nPor favor ingrese el nombre.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryApellido.Text))
        {
            await DisplayAlert("Validacion",
                "El campo Apellido es requerido.\nPor favor ingrese el apellido.", "Aceptar");
            return;
        }

        if (pickerVA.SelectedIndex < 0)
        {
            await DisplayAlert("Validacion",
                "Debe seleccionar el Voltiamperio (VA).\nOpciones:\n500 VA\n750 VA\n1000 VA", "Aceptar");
            return;
        }

        if (pickerCiudad.SelectedIndex < 0)
        {
            await DisplayAlert("Validacion",
                "Debe seleccionar la Ciudad.", "Aceptar");
            return;
        }

        _cuotaMensual = ClienteModel.CalcularCuotaMensual();
        entryCuotaMensual.Text = "$ " + _cuotaMensual.ToString("F2");

        decimal pagoTotal    = ClienteModel.CalcularPagoTotal();
        decimal montoInicial = ClienteModel.CalcularMontoInicial();
        decimal resto        = ClienteModel.CostoUPS - montoInicial;

        await DisplayAlert("Calculo Completado",
            "Costo UPS:           $ " + ClienteModel.CostoUPS.ToString("F2") + "\n" +
            "Monto inicial (15%): $ " + montoInicial.ToString("F2") + "\n" +
            "Resto a financiar:   $ " + resto.ToString("F2") + "\n" +
            "Cuota mensual (x3):  $ " + _cuotaMensual.ToString("F2") + "\n" +
            "Pago Total:          $ " + pagoTotal.ToString("F2"),
            "Continuar");
    }

    private async void BtnVerResumen_Clicked(object sender, EventArgs e)
    {
        if (_cuotaMensual == 0)
        {
            await DisplayAlert("Atencion",
                "Debe calcular el pago mensual primero.\n" +
                "Presione 'Calcular Pago mensual' antes de continuar.", "Entendido");
            return;
        }

        if (string.IsNullOrWhiteSpace(entryNombre.Text)   ||
            string.IsNullOrWhiteSpace(entryApellido.Text) ||
            pickerVA.SelectedIndex < 0                    ||
            pickerCiudad.SelectedIndex < 0)
        {
            await DisplayAlert("Datos Incompletos",
                "Complete todos los campos:\nNombre\nApellido\nVA\nCiudad", "Aceptar");
            return;
        }

        // DateTime: obtener el valor sin problema de nullable
        DateTime fechaFinal = DateTime.Now;
        try { fechaFinal = (DateTime)datePickerFecha.Date; }
        catch { fechaFinal = DateTime.Now; }

        string nombre   = entryNombre.Text != null   ? entryNombre.Text.Trim()   : "";
        string apellido = entryApellido.Text != null ? entryApellido.Text.Trim() : "";
        string va       = pickerVA.SelectedItem != null     ? pickerVA.SelectedItem.ToString()     : "";
        string ciudad   = pickerCiudad.SelectedItem != null ? pickerCiudad.SelectedItem.ToString() : "";

        var cliente = new ClienteModel
        {
            UsuarioConectado = _usuarioConectado,
            Nombre           = nombre,
            Apellido         = apellido,
            Voltiamperio     = va,
            Fecha            = fechaFinal,
            Ciudad           = ciudad,
            MontoInicial     = ClienteModel.CalcularMontoInicial(),
            CuotaMensual     = _cuotaMensual,
            PagoTotal        = ClienteModel.CalcularPagoTotal()
        };

        await Navigation.PushAsync(new ResumenPage(cliente));
    }
}
