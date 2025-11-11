using SEGUNDOPARCIAL.Models;

namespace SEGUNDOPARCIAL.Views;

public partial class MainPage : ContentPage
{
    private List<OrigenDePaquete> _Origenes;

    public MainPage()
	{
		InitializeComponent();
        _Origenes = new List<OrigenDePaquete>();
        CargarDatos();
        OrigenesListView.ItemsSource = _Origenes;
    }

    private void OnAgregarButton_Cliked(object sender, EventArgs e)
    {

        _Origenes.Add(new OrigenDePaquete
        {
            Nombre = "nuget.org",
            Origen = "httsp://api.nuget.org/v3/index.json",
            EstaHabilitado = true,
        });

        _Origenes.Add(new OrigenDePaquete
        {
            Nombre = "microsof cisual estudio offline package",
            Origen = "c:\\Programfilesx86\\microsoft SDKs\\NugetPackage",
            EstaHabilitado = false,
        });

    }
    private void CargarDatos()

    {
        _Origenes.Add(new OrigenDePaquete
        {
            Nombre = "nuget.org",
            Origen = "httsp://api.nuget.org/v3/index.json",
            EstaHabilitado = true,
        });

        _Origenes.Add(new OrigenDePaquete
        {
            Nombre = "microsof cisual estudio offline package",
            Origen = "c:\\Programfilesx86\\microsoft SDKs\\NugetPackage",
            EstaHabilitado = false,
        });


    }


    private void OnDeleteButton_Clicked(object sender, EventArgs e)
    {

        OrigenDePaquete seleccionado = (OrigenDePaquete)OrigenesListView.SelectedItem;


        if (seleccionado != null)
        {
            _Origenes.Remove(seleccionado);
            OrigenesListView.ItemsSource = null;
            OrigenesListView.ItemsSource = _Origenes;

        }

    }
}