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
            cmbGenero.ItemsSource = Enum.GetValues(typeof(aaaaaaaaaa));
        }

        private void dgDatos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDatos.SelectedItem is Libro l)
            {
                txtTitulo.Text = l.Titulo;
                cmbAutor.SelectedItem = l.Autor;
                txtISBN.Text = l.Isbn;
                cmbGenero.SelectedItem = l.Genero;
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
            if (isbn.Length > 0 && Cliente.Instance().ListarLibros().Any(l => l != actual && l.Isbn == isbn))
            {
                MessageBox.Show("Ya existe un libro con ese ISBN.", "ISBN repetido",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (actual != null)
            {
                actual.Titulo = titulo;
                actual.Autor = autor;
                actual.AutorId = autor.Id;
                actual.Isbn = isbn.Length == 0 ? null : isbn;
                actual.Genero = genero;
                actual.FechaPublicacion = dpFechaPublicacion.SelectedDate.Value;
                actual.Edicion = edicion;
                actual.Editorial = editorial.Length == 0 ? null : editorial;
                Cliente.Instance().ActualizarLibro(actual);
                dgDatos.Items.Refresh();
            }
            else
            {
                int nuevoId = Cliente.Instance().ListarLibros().Count == 0 ? 1 : Cliente.Instance().ListarLibros().Max(x => x.Id) + 1;
                var nuevo = new Libro
                {
                    Id = nuevoId,
                    Titulo = titulo,
                    Autor = autor,
                    AutorId = autor.Id,
                    Isbn = isbn.Length == 0 ? null : isbn,
                    Genero = genero,
                    FechaPublicacion = dpFechaPublicacion.SelectedDate.Value,
                    Edicion = edicion,
                    Editorial = editorial.Length == 0 ? null : editorial
                };
                Cliente.Instance().AgregarLibro(nuevo);
                dgDatos.Items.Refresh();
                dgDatos.SelectedItem = nuevo;
                dgDatos.ScrollIntoView(nuevo);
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

            Cliente.Instance().EliminarLibro(libro);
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
