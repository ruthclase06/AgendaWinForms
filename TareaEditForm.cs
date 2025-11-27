using System;
using System.Windows.Forms;

namespace AgendaWinForms
{
    public class TareaEditForm : Form
    {
        public Tarea Tarea { get; private set; }
        private TextBox txtDescripcion;
        private ComboBox cbPrioridad;
        private DateTimePicker dtpFechaLimite;
        private CheckBox chkCompletada;
        private Button btnOk, btnCancel;

        public TareaEditForm() : this(new Tarea { FechaLimite = DateTime.Now.AddDays(1) }) { }
        public TareaEditForm(Tarea t)
        {
            Tarea = t ?? new Tarea { FechaLimite = DateTime.Now.AddDays(1) };
            Text = Tarea.Id == 0 ? "Nueva Tarea" : "Editar Tarea";
            Width = 420; Height = 320;
            InitializeComponent();
            Bind();
        }

        private void InitializeComponent()
        {
            var lblDesc = new Label { Left = 10, Top = 20, Text = "Descripción" };
            txtDescripcion = new TextBox { Left = 120, Top = 20, Width = 260 };
            var lblPrio = new Label { Left = 10, Top = 60, Text = "Prioridad" };
            cbPrioridad = new ComboBox { Left = 120, Top = 60, Width = 160 }; cbPrioridad.Items.AddRange(new[] { "Alta", "Media", "Baja" });
            var lblFecha = new Label { Left = 10, Top = 100, Text = "Fecha límite" };
            dtpFechaLimite = new DateTimePicker { Left = 120, Top = 100, Width = 260, Format = DateTimePickerFormat.Short };
            chkCompletada = new CheckBox { Left = 120, Top = 140, Text = "Completada" };
            btnOk = new Button { Left = 120, Top = 180, Text = "Aceptar", DialogResult = DialogResult.OK };
            btnCancel = new Button { Left = 220, Top = 180, Text = "Cancelar", DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;
            Controls.AddRange(new Control[] { lblDesc, txtDescripcion, lblPrio, cbPrioridad, lblFecha, dtpFechaLimite, chkCompletada, btnOk, btnCancel });
        }

        private void Bind()
        {
            txtDescripcion.Text = Tarea.Descripcion;
            cbPrioridad.SelectedItem = string.IsNullOrEmpty(Tarea.Prioridad) ? "Media" : Tarea.Prioridad;
            dtpFechaLimite.Value = Tarea.FechaLimite == DateTime.MinValue ? DateTime.Now.AddDays(1) : Tarea.FechaLimite;
            chkCompletada.Checked = Tarea.Completada;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None; return;
            }
            Tarea.Descripcion = txtDescripcion.Text.Trim();
            Tarea.Prioridad = cbPrioridad.SelectedItem?.ToString() ?? "Media";
            Tarea.FechaLimite = dtpFechaLimite.Value;
            Tarea.Completada = chkCompletada.Checked;
        }
    }
}
