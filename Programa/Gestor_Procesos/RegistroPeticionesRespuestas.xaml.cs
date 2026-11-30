using Modelos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Gestor_Procesos
{
    /// <summary>
    /// Lógica de interacción para RegistroPeticionesRespuestas.xaml
    /// </summary>
    public partial class RegistroPeticionesRespuestas : Window
    {
        private ObservableCollection<Peticion> RegistroPeticiones { get; }
        private ObservableCollection<Respuesta> RegistroRespuestas { get; }

        public RegistroPeticionesRespuestas(ObservableCollection<Peticion> registroPeticiones, ObservableCollection<Respuesta> registroRespuestas)
        {
            InitializeComponent();
            RegistroPeticiones = registroPeticiones;
            RegistroRespuestas = registroRespuestas;
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}