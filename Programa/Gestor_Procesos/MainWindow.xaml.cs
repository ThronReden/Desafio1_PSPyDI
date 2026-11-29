using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gestor_Procesos
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Servidor servidor;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Iniciar_Servidor(object sender, RoutedEventArgs e)
        {
            servidor = new Servidor("Tuberia_Biblioteca_Desafio");
            servidor.Iniciar();
        }

        private void Detener_Servidor(object sender, RoutedEventArgs e)
        {
            if (servidor != null)
            {
                servidor.Detener();
                servidor = null;
            }
        }
    }
}