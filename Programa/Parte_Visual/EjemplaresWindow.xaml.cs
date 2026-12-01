using System.Windows;
using System.Windows.Controls;
using Modelos;

namespace Parte_Visual
{
    public partial class EjemplaresWindow : Window
    {
        public EjemplaresWindow()
        {
            InitializeComponent();
            dgDatos.ItemsSource = Cliente.Instance().ListarEjemplares();
            cmbLibro.ItemsSource = Cliente.Instance().ListarLibros();
        }

        private void dgDatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDatos.SelectedItem is Ejemplar ej)
            {
                cmbLibro.SelectedValue = ej.LibroId;
                dpFechaIncorporacion.SelectedDate = ej.FechaIncorporacion;
            }
        }

        private void Nuevo_Click(object sender, RoutedEventArgs e)
        {
            dgDatos.SelectedItem = null;
            LimpiarFormulario();
            cmbLibro.Focus();
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (!(cmbLibro.SelectedItem is Libro libro) || !dpFechaIncorporacion.SelectedDate.HasValue)
            {
                MessageBox.Show("Libro y fecha de incorporación son obligatorios.",
                                "Datos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgDatos.SelectedItem is Ejemplar existente)
            {
                existente.LibroId = libro.Id;
                existente.FechaIncorporacion = dpFechaIncorporacion.SelectedDate.Value;
                var respuesta = Cliente.Instance().ActualizarEjemplar(existente);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarEjemplares();
                dgDatos.ItemsSource = lista;
                dgDatos.SelectedItem = lista.FirstOrDefault(x => x.Id == existente.Id);
            }
            else
            {
                int nuevoId = Cliente.Instance().ListarEjemplares().Count == 0 ? 1 : Cliente.Instance().ListarEjemplares().Max(x => x.Id) + 1;
                var nuevo = new Ejemplar
                {
                    Id = nuevoId,
                    LibroId = libro.Id,
                    FechaIncorporacion = dpFechaIncorporacion.SelectedDate.Value
                };
                var respuesta = Cliente.Instance().AgregarEjemplar(nuevo);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarEjemplares();
                dgDatos.ItemsSource = lista;
                var creado = lista.FirstOrDefault(x => x.Id == nuevoId);
                dgDatos.SelectedItem = creado;
                if (creado != null) dgDatos.ScrollIntoView(creado);
            }
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgDatos.SelectedItem is Ejemplar ej))
            {
                MessageBox.Show("Selecciona un ejemplar de la lista.", "Eliminar",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Cliente.Instance().ListarPrestamos().Any(p => p.EjemplarId == ej.Id))
            {
                MessageBox.Show("No se puede eliminar un ejemplar que tiene préstamos registrados.",
                                "Eliminar", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var r = MessageBox.Show($"¿Eliminar el ejemplar {ej.Id}?", "Confirmar",
                                    MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var respuesta = Cliente.Instance().EliminarEjemplar(ej);
            if (respuesta.Resultado == Respuesta.ERROR)
            {
                MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            dgDatos.ItemsSource = Cliente.Instance().ListarEjemplares();
            dgDatos.Items.Refresh();
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cmbLibro.SelectedItem = null;
            dpFechaIncorporacion.SelectedDate = null;
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
