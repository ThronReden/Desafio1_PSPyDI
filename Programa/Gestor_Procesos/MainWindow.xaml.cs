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
        public Servidor servidor;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Iniciar_Servidor(object sender, RoutedEventArgs e)
        {
            if (servidor != null)
            {
                MessageBox.Show("El servidor ya está en ejecución.");
                return;
            }
            servidor = new Servidor();
            servidor.Mensaje += texto => Dispatcher.Invoke(() => barraEstado.Text = texto);
            Task.Run(() => servidor.Iniciar());
        }

        private void Detener_Servidor(object sender, RoutedEventArgs e)
        {
            if (servidor != null)
            {
                servidor.Detener();
                servidor = null;
            }
        }

        private void Ver_Peticiones(object sender, RoutedEventArgs e)
        {
            if (servidor != null)
            {
                RegistroPeticionesRespuestas ventanaEstado = new RegistroPeticionesRespuestas(servidor._registroPeticiones, servidor._registroRespuestas);
                ventanaEstado.ShowDialog();
            }
        }
    }
}