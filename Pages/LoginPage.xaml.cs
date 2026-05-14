namespace jnoboaExamen.Pages;

public partial class LoginPage : ContentPage
{
    // Matriz 3x2 de credenciales
    private readonly string[,] _credenciales = new string[3, 2]
    {
        { "estudiante2025", "moviles" },
        { "uisrael",        "2025"    },
        { "sistemas",       "2025_1"  }
    };

    public LoginPage()
    {
        InitializeComponent();
    }

    private bool ValidarCredenciales(string usuario, string contrasena)
    {
        for (int i = 0; i < _credenciales.GetLength(0); i++)
        {
            if (_credenciales[i, 0] == usuario && _credenciales[i, 1] == contrasena)
                return true;
        }
        return false;
    }

    private async void BtnIniciarSesion_Clicked(object sender, EventArgs e)
    {
        string usuario = "";
        string contrasena = "";

        if (entryUsuario.Text != null)
            usuario = entryUsuario.Text.Trim();

        if (entryContrasena.Text != null)
            contrasena = entryContrasena.Text.Trim();

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
        {
            await DisplayAlert("Campos Vacios",
                "Por favor complete los campos:\n\nUsuario: Requerido\nContrasena: Requerida",
                "Entendido");
            return;
        }

        if (ValidarCredenciales(usuario, contrasena))
        {
            await Navigation.PushAsync(new RegistroPage(usuario));
        }
        else
        {
            await DisplayAlert("Acceso Denegado",
                "Datos incorrectos.\n\nUsuario o contrasena invalidos.\nVerifique sus credenciales e intente de nuevo.",
                "Aceptar");

            entryContrasena.Text = "";
            entryUsuario.Focus();
        }
    }

    private async void BtnAcercaDe_Clicked(object sender, EventArgs e)
    {
        string usuario = "No conectado";
        if (entryUsuario.Text != null)
            usuario = entryUsuario.Text.Trim();

        await Navigation.PushAsync(new AcercaDePage(usuario));
    }
}
