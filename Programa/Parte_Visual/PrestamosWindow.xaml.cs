using System.Windows;
using System.Windows.Controls;
using Modelos;

namespace Parte_Visual
{
    public partial class PrestamosWindow : Window
    {
        public PrestamosWindow()
        {
            InitializeComponent();
            dgDatos.ItemsSource = Cliente.Instance().ListarPrestamos();
            cmbEjemplar.ItemsSource = Cliente.Instance().ListarEjemplares();
            cmbSocio.ItemsSource = Cliente.Instance().ListarSocios();
        }

        private void dgDatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDatos.SelectedItem is Prestamo p)
            {
                cmbEjemplar.SelectedValue = p.EjemplarId;
                cmbSocio.SelectedValue = p.SocioId;
                dpFechaPrestamo.SelectedDate = p.FechaPrestamo;
                dpFechaEsperada.SelectedDate = p.FechaEsperada;
                dpFechaEntrega.SelectedDate = p.FechaEntrega;
                cmbEjemplar.IsEnabled = cmbSocio.IsEnabled = dpFechaPrestamo.IsEnabled = dpFechaEsperada.IsEnabled = false;
            }
        }

        private void Nuevo_Click(object sender, RoutedEventArgs e)
        {
            dgDatos.SelectedItem = null;
            LimpiarFormulario();
            dpFechaPrestamo.SelectedDate = DateTime.Today;
            dpFechaEsperada.SelectedDate = DateTime.Today.AddDays(15);
            cmbEjemplar.Focus();
            cmbEjemplar.IsEnabled = cmbSocio.IsEnabled = dpFechaPrestamo.IsEnabled = dpFechaEsperada.IsEnabled = true;
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (!(cmbEjemplar.SelectedItem is Ejemplar ejemplar) ||
                !(cmbSocio.SelectedItem is Socio socio) ||
                !dpFechaPrestamo.SelectedDate.HasValue ||
                !dpFechaEsperada.SelectedDate.HasValue)
            {
                MessageBox.Show("Ejemplar, socio, fecha de préstamo y fecha esperada de entrega son obligatorios.",
                                "Datos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fPrestamo = dpFechaPrestamo.SelectedDate.Value;
            DateTime fEsperada = dpFechaEsperada.SelectedDate.Value;
            DateTime? fEntrega = dpFechaEntrega.SelectedDate;

            if (fEsperada < fPrestamo || (fEntrega.HasValue && fEntrega.Value < fPrestamo))
            {
                MessageBox.Show("Las fechas de entrega no pueden ser anteriores a la fecha del préstamo.",
                                "Fechas incorrectas", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var actual = dgDatos.SelectedItem as Prestamo;

            // Un ejemplar no puede estar prestado dos veces a la vez
            if (!fEntrega.HasValue &&
                Cliente.Instance().ListarPrestamos().Any(p => p.Id != actual?.Id && p.EjemplarId == ejemplar.Id && !p.FechaEntrega.HasValue))
            {
                MessageBox.Show("Ese ejemplar ya está prestado y todavía no se ha devuelto.",
                                "Ejemplar no disponible", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (actual != null)
            {
                if (!fEntrega.HasValue)
                {
                    MessageBox.Show("No se puede devolver un prestamo si la fecha de entrega no está definida.",
                        "Datos no validos", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                actual.FechaEntrega = fEntrega;
                var respuesta = Cliente.Instance().Devolver(actual);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarPrestamos();
                dgDatos.ItemsSource = lista;
                dgDatos.SelectedItem = lista.FirstOrDefault(x => x.Id == actual.Id);
            }
            else
            {
                if (fEntrega.HasValue)
                {
                    MessageBox.Show("No se puede crear un prestamo si la fecha de entrega está definida.",
                        "Datos no validos", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int nuevoId = Cliente.Instance().ListarPrestamos().Count == 0 ? 1 : Cliente.Instance().ListarPrestamos().Max(x => x.Id) + 1;
                var nuevo = new Prestamo
                {
                    Id = nuevoId,
                    EjemplarId = ejemplar.Id,
                    SocioId = socio.Id,
                    FechaPrestamo = fPrestamo,
                    FechaEsperada = fEsperada
                };
                var respuesta = Cliente.Instance().Prestar(nuevo);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarPrestamos();
                dgDatos.ItemsSource = lista;
                var creado = lista.FirstOrDefault(x => x.Id == nuevoId);
                dgDatos.SelectedItem = creado;
                if (creado != null) dgDatos.ScrollIntoView(creado);
            }
        }

        private void LimpiarFormulario()
        {
            cmbEjemplar.SelectedItem = null;
            cmbSocio.SelectedItem = null;
            dpFechaPrestamo.SelectedDate = null;
            dpFechaEsperada.SelectedDate = null;
            dpFechaEntrega.SelectedDate = null;
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
