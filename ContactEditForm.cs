using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaWinForms
{
    public class ContactEditForm : Form
    {
        public Contacto Contacto { get; private set; }
        private TextBox txtNombre, txtApellido, txtTelefono, txtEmail, txtCategoria;
        private Button btnOk, btnCancel;
        private readonly ContactoService _service;
        private readonly bool _isEdit;

        public ContactEditForm(ContactoService service) : this(service, new Contacto()) { }
        public ContactEditForm(ContactoService service, Contacto c)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            Contacto = c ?? new Contacto();
            _isEdit = Contacto.Id != 0;
            Text = _isEdit ? "Editar Contacto" : "Nuevo Contacto";
            Width = 420; Height = 320;
            InitializeComponent();
            Bind();
        }

        private void InitializeComponent()
        {
            var lblNombre = new Label { Left = 10, Top = 20, Text = "Nombre" };
            txtNombre = new TextBox { Left = 120, Top = 20, Width = 260 };
            var lblApellido = new Label { Left = 10, Top = 60, Text = "Apellido" };
            txtApellido = new TextBox { Left = 120, Top = 60, Width = 260 };
            var lblTelefono = new Label { Left = 10, Top = 100, Text = "Teléfono" };
            txtTelefono = new TextBox { Left = 120, Top = 100, Width = 260 };
            var lblEmail = new Label { Left = 10, Top = 140, Text = "Email" };
            txtEmail = new TextBox { Left = 120, Top = 140, Width = 260 };
            var lblCategoria = new Label { Left = 10, Top = 180, Text = "Categoría" };
            txtCategoria = new TextBox { Left = 120, Top = 180, Width = 260 };
            btnOk = new Button { Left = 120, Top = 220, Text = "Aceptar", DialogResult = DialogResult.OK };
            btnCancel = new Button { Left = 220, Top = 220, Text = "Cancelar", DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;
            Controls.AddRange(new Control[] { lblNombre, txtNombre, lblApellido, txtApellido, lblTelefono, txtTelefono, lblEmail, txtEmail, lblCategoria, txtCategoria, btnOk, btnCancel });
        }

        private void Bind()
        {
            txtNombre.Text = Contacto.Nombre;
            txtApellido.Text = Contacto.Apellido;
            txtTelefono.Text = Contacto.Telefono;
            txtEmail.Text = Contacto.Email;
            txtCategoria.Text = Contacto.Categoria;
        }

        private async void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None; return;
            }

            Contacto.Nombre = txtNombre.Text.Trim();
            Contacto.Apellido = txtApellido.Text.Trim();
            Contacto.Telefono = txtTelefono.Text.Trim();
            Contacto.Email = txtEmail.Text.Trim();
            Contacto.Categoria = txtCategoria.Text.Trim();

            try
            {
                if (_isEdit)
                {
                    await new ContactRepository().UpdateAsync(Contacto);
                }
                else
                {
                    await _service.AgregarAsync(Contacto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error guardando el contacto: " + ex.Message);
                DialogResult = DialogResult.None; return;
            }
        }
    }
}
