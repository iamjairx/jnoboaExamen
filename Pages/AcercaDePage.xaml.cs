namespace jnoboaExamen.Pages;

public partial class AcercaDePage : ContentPage
{
    private readonly string _usuarioConectado;

    public AcercaDePage(string usuarioConectado)
    {
        InitializeComponent();
        _usuarioConectado = usuarioConectado;
        lblUsuarioConectado.Text = "Usuario conectado: " + _usuarioConectado;
    }

    private async void BtnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
