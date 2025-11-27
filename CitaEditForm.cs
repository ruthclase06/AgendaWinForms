using System;
using System.Windows.Forms;

namespace AgendaWinForms
{
    public class CitaEditForm : Form
    {
        public Cita Cita { get; private set; }
        private TextBox txtTitulo, txtDescripcion, txtUbicacion, txtTipo;
        private DateTimePicker dtpFecha;
        private Button btnOk, btnCancel;

        public CitaEditForm() : this(new Cita { FechaHora = DateTime.Now }) { }
        public CitaEditForm(Cita c)
        {
            Cita = c ?? new Cita { FechaHora = DateTime.Now };
            Text = Cita.Id == 0 ? "Nueva Cita" : "Editar Cita";
            Width = 520; Height = 420;
            InitializeComponent();
            Bind();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label { Left = 10, Top = 20, Text = "Título" };
            txtTitulo = new TextBox { Left = 120, Top = 20, Width = 360 };
            var lblDescripcion = new Label { Left = 10, Top = 60, Text = "Descripción" };
            txtDescripcion = new TextBox { Left = 120, Top = 60, Width = 360, Height = 80, Multiline = true };
            var lblFecha = new Label { Left = 10, Top = 160, Text = "Fecha y Hora" };
            dtpFecha = new DateTimePicker { Left = 120, Top = 160, Width = 360, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            var lblUbicacion = new Label { Left = 10, Top = 200, Text = "Ubicación" };
            txtUbicacion = new TextBox { Left = 120, Top = 200, Width = 360 };
            var lblTipo = new Label { Left = 10, Top = 240, Text = "Tipo" };
            txtTipo = new TextBox { Left = 120, Top = 240, Width = 360 };
            btnOk = new Button { Left = 120, Top = 280, Text = "Aceptar", DialogResult = DialogResult.OK };
            btnCancel = new Button { Left = 220, Top = 280, Text = "Cancelar", DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;
            Controls.AddRange(new Control[] { lblTitulo, txtTitulo, lblDescripcion, txtDescripcion, lblFecha, dtpFecha, lblUbicacion, txtUbicacion, lblTipo, txtTipo, btnOk, btnCancel });
        }

        private void Bind()
        {
            txtTitulo.Text = Cita.Titulo;
            txtDescripcion.Text = Cita.Descripcion;
            dtpFecha.Value = Cita.FechaHora == DateTime.MinValue ? DateTime.Now : Cita.FechaHora;
            txtUbicacion.Text = Cita.Ubicacion;
            txtTipo.Text = Cita.TipoEvento;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None; return;
            }
            Cita.Titulo = txtTitulo.Text.Trim();
            Cita.Descripcion = txtDescripcion.Text.Trim();
            Cita.FechaHora = dtpFecha.Value;
            Cita.Ubicacion = txtUbicacion.Text.Trim();
            Cita.TipoEvento = txtTipo.Text.Trim();
        }
    }
}
