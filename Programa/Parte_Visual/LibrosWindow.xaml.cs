using Modelos;
using System.Windows;
using System.Windows.Controls;
using Modelos;

namespace Parte_Visual
{
    public partial class LibrosWindow : Window
    {
        public LibrosWindow()
        {
            InitializeComponent();
            dgDatos.ItemsSource = Cliente.Instance().ListarLibros();
            cmbAutor.ItemsSource = Cliente.Instance().ListarAutores();
            cmbGenero.ItemsSource = Enum.GetValues(typeof(Genero));
        }

        private void dgDatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDatos.SelectedItem is Libro l)
            {
                txtTitulo.Text = l.Titulo;
                cmbAutor.SelectedValue = l.AutorId;
                txtISBN.Text = l.Isbn;
                if (Enum.TryParse<Genero>(l.Genero, out var g))
                    cmbGenero.SelectedItem = g;
                else
                    cmbGenero.SelectedItem = null;
                dpFechaPublicacion.SelectedDate = l.FechaPublicacion;
                txtEdicion.Text = l.Edicion?.ToString() ?? "";
                txtEditorial.Text = l.Editorial;
            }
        }

        private void Nuevo_Click(object sender, RoutedEventArgs e)
        {
            dgDatos.SelectedItem = null;
            LimpiarFormulario();
            txtTitulo.Focus();
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string isbn = txtISBN.Text.Trim();
            string editorial = txtEditorial.Text.Trim();
            string edicion = txtEdicion.Text.Trim();

            if (titulo.Length == 0 || !(cmbAutor.SelectedItem is Autor autor) ||
                !(cmbGenero.SelectedItem is Genero genero) || !dpFechaPublicacion.SelectedDate.HasValue)
            {
                MessageBox.Show("Título, autor, género y fecha de publicación son obligatorios.",
                                "Datos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var actual = dgDatos.SelectedItem as Libro;

            // El ISBN es único
            if (isbn.Length > 0 && Cliente.Instance().ListarLibros().Any(l => l.Id != actual?.Id && l.Isbn == isbn))
            {
                MessageBox.Show("Ya existe un libro con ese ISBN.", "ISBN repetido",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (actual != null)
            {
                actual.Titulo = titulo;
                actual.AutorId = autor.Id;
                actual.Isbn = isbn.Length == 0 ? null : isbn;
                actual.Genero = genero.ToString();
                actual.FechaPublicacion = dpFechaPublicacion.SelectedDate.Value;
                actual.Edicion = edicion.Length == 0 ? null : edicion;
                actual.Editorial = editorial.Length == 0 ? null : editorial;
                var respuesta = Cliente.Instance().ActualizarLibro(actual);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarLibros();
                dgDatos.ItemsSource = lista;
                dgDatos.SelectedItem = lista.FirstOrDefault(x => x.Id == actual.Id);
            }
            else
            {
                int nuevoId = Cliente.Instance().ListarLibros().Count == 0 ? 1 : Cliente.Instance().ListarLibros().Max(x => x.Id) + 1;
                var nuevo = new Libro
                {
                    Id = nuevoId,
                    Titulo = titulo,
                    AutorId = autor.Id,
                    Isbn = isbn.Length == 0 ? null : isbn,
                    Genero = genero.ToString(),
                    FechaPublicacion = dpFechaPublicacion.SelectedDate.Value,
                    Edicion = edicion.Length == 0 ? null : edicion,
                    Editorial = editorial.Length == 0 ? null : editorial
                };
                var respuesta = Cliente.Instance().AgregarLibro(nuevo);
                if (respuesta.Resultado == Respuesta.ERROR)
                {
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var lista = Cliente.Instance().ListarLibros();
                dgDatos.ItemsSource = lista;
                var creado = lista.FirstOrDefault(x => x.Id == nuevoId);
                dgDatos.SelectedItem = creado;
                if (creado != null) dgDatos.ScrollIntoView(creado);
            }
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgDatos.SelectedItem is Libro libro))
            {
                MessageBox.Show("Selecciona un libro de la lista.", "Eliminar",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Cliente.Instance().ListarEjemplares().Any(x => x.LibroId == libro.Id))
            {
                MessageBox.Show("No se puede eliminar un libro que tiene ejemplares registrados.",
                                "Eliminar", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var r = MessageBox.Show($"¿Eliminar el libro \"{libro.Titulo}\"?", "Confirmar",
                                    MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var respuesta = Cliente.Instance().EliminarLibro(libro);
            if (respuesta.Resultado == Respuesta.ERROR)
            {
                MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            dgDatos.ItemsSource = Cliente.Instance().ListarLibros();
            dgDatos.Items.Refresh();
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtTitulo.Clear();
            cmbAutor.SelectedItem = null;
            txtISBN.Clear();
            cmbGenero.SelectedItem = null;
            dpFechaPublicacion.SelectedDate = null;
            txtEdicion.Clear();
            txtEditorial.Clear();
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
