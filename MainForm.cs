using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

// Supuestos: Se asume que las clases Contacto, Cita, Tarea, ContactRepository, CitaRepository, 
// TareaRepository, ContactoService, FileHelper, ContactEditForm, CitaEditForm y TareaEditForm existen
// y están definidas en el proyecto.

namespace AgendaWinForms
{
    public class MainForm : Form
    {
        // Controles de la UI
        private TabControl tabControl;
        private TabPage tabContactos, tabCitas, tabTareas, tabReportes;
        private DataGridView dgvContactos, dgvCitas, dgvTareas;
        private Button btnAddContacto, btnEditContacto, btnDelContacto, btnExportContacts;
        private TextBox txtBuscarContacto;

        // Repositorios y Servicios (Se asume que estas clases están implementadas)
        private ContactRepository contactRepo = new ContactRepository();
        private CitaRepository citaRepo = new CitaRepository();
        private TareaRepository tareaRepo = new TareaRepository();
        private ContactoService contactoService = new ContactoService(); // Asume patrón Service con eventos

        public MainForm()
        {
            Text = "Agenda - WinForms (Completo)";
            Width = 1000;
            Height = 700;
            InitializeComponent();

            // Suscribir evento de servicio: Garantiza que la lista se recargue cuando se agrega/edita
            // un contacto desde un formulario secundario.
            contactoService.OnContactoAgregado += (c) =>
            {
                // Usamos BeginInvoke/Invoke para asegurar que la actualización de UI se haga en el hilo principal
                BeginInvoke(new Action(async () => await LoadContactosAsync()));
            };

            // Carga inicial de datos de forma asíncrona
            _ = LoadContactosAsync();
            _ = LoadCitasAsync();
            _ = LoadTareasAsync();
        }

        private void InitializeComponent()
        {
            // --- Configuración de Controles Principales ---
            tabControl = new TabControl { Dock = DockStyle.Fill };
            tabContactos = new TabPage("Contactos");
            tabCitas = new TabPage("Citas");
            tabTareas = new TabPage("Tareas");
            tabReportes = new TabPage("Reportes");

            // --- Pestaña Contactos ---
            dgvContactos = new DataGridView { Dock = DockStyle.Top, Height = 420, ReadOnly = true, AutoGenerateColumns = false };
            dgvContactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Apellido", DataPropertyName = "Apellido", Width = 150 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teléfono", DataPropertyName = "Telefono", Width = 120 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 200 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Categoría", DataPropertyName = "Categoria", Width = 100 });
            dgvContactos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "FechaRegistro", DataPropertyName = "FechaRegistro", Width = 160 });

            txtBuscarContacto = new TextBox { Left = 10, Top = 430, Width = 300 };
            var lblBuscar = new Label { Left = 10, Top = 410, Text = "Buscar:" };
            btnAddContacto = new Button { Left = 330, Top = 430, Text = "Agregar" };
            btnEditContacto = new Button { Left = 420, Top = 430, Text = "Editar" };
            btnDelContacto = new Button { Left = 510, Top = 430, Text = "Eliminar" };
            btnExportContacts = new Button { Left = 600, Top = 430, Text = "Exportar CSV" };

            // Suscripción de eventos de Contactos
            btnAddContacto.Click += BtnAddContacto_Click;
            btnEditContacto.Click += BtnEditContacto_Click;
            btnDelContacto.Click += BtnDelContacto_Click;
            btnExportContacts.Click += BtnExportContacts_Click;
            txtBuscarContacto.KeyUp += (s, e) => _ = LoadContactosAsync(txtBuscarContacto.Text);

            tabContactos.Controls.Add(dgvContactos);
            tabContactos.Controls.Add(lblBuscar);
            tabContactos.Controls.Add(txtBuscarContacto);
            tabContactos.Controls.Add(btnAddContacto);
            tabContactos.Controls.Add(btnEditContacto);
            tabContactos.Controls.Add(btnDelContacto);
            tabContactos.Controls.Add(btnExportContacts);

            // --- Pestaña Citas ---
            dgvCitas = new DataGridView { Dock = DockStyle.Top, Height = 420, ReadOnly = true, AutoGenerateColumns = false };
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvCitas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Título", DataPropertyName = "Titulo", Width = 250 });
            dgvCitas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "FechaHora", DataPropertyName = "FechaHora", Width = 160 });
            dgvCitas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ubicación", DataPropertyName = "Ubicacion", Width = 200 });
            dgvCitas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tipo", DataPropertyName = "TipoEvento", Width = 120 });

            var btnAddCita = new Button { Left = 10, Top = 430, Text = "Agregar" };
            var btnEditCita = new Button { Left = 100, Top = 430, Text = "Editar" };
            var btnDelCita = new Button { Left = 190, Top = 430, Text = "Eliminar" };

            btnAddCita.Click += BtnAddCita_Click;
            btnEditCita.Click += BtnEditCita_Click;
            btnDelCita.Click += BtnDelCita_Click;

            tabCitas.Controls.Add(dgvCitas);
            tabCitas.Controls.Add(btnAddCita);
            tabCitas.Controls.Add(btnEditCita);
            tabCitas.Controls.Add(btnDelCita);

            // --- Pestaña Tareas ---
            dgvTareas = new DataGridView { Dock = DockStyle.Top, Height = 420, ReadOnly = true, AutoGenerateColumns = false };
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descripción", DataPropertyName = "Descripcion", Width = 350 });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Prioridad", DataPropertyName = "Prioridad", Width = 100 });
            dgvTareas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "FechaLimite", DataPropertyName = "FechaLimite", Width = 160 });
            dgvTareas.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Completada", DataPropertyName = "Completada", Width = 80 });

            var btnAddTarea = new Button { Left = 10, Top = 430, Text = "Agregar" };
            var btnEditTarea = new Button { Left = 100, Top = 430, Text = "Editar" };
            var btnDelTarea = new Button { Left = 190, Top = 430, Text = "Eliminar" };

            btnAddTarea.Click += BtnAddTarea_Click;
            btnEditTarea.Click += BtnEditTarea_Click;
            btnDelTarea.Click += BtnDelTarea_Click;

            tabTareas.Controls.Add(dgvTareas);
            tabTareas.Controls.Add(btnAddTarea);
            tabTareas.Controls.Add(btnEditTarea);
            tabTareas.Controls.Add(btnDelTarea);

            // --- Pestaña Reportes ---
            var btnReporteCitasProximas = new Button { Left = 10, Top = 10, Text = "Citas próximas (7 días)" };
            btnReporteCitasProximas.Click += async (s, e) => await ReportCitasProximasAsync();
            tabReportes.Controls.Add(btnReporteCitasProximas);

            // --- Ensamblaje Final ---
            tabControl.TabPages.Add(tabContactos);
            tabControl.TabPages.Add(tabCitas);
            tabControl.TabPages.Add(tabTareas);
            tabControl.TabPages.Add(tabReportes);

            Controls.Add(tabControl);
        }

        // --- Loaders Asíncronos ---

        /// <summary>Carga y filtra la lista de contactos.</summary>
        private async Task LoadContactosAsync(string filtro = null)
        {
            try
            {
                var list = await contactRepo.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(filtro))
                    list = list.Where(c => (c.Nombre + " " + c.Apellido + " " + c.Telefono).ToLower().Contains(filtro.ToLower())).ToList();

                // Invoke es necesario para actualizar un control de UI (DataGridView) desde un hilo de fondo.
                dgvContactos.Invoke(new Action(() => dgvContactos.DataSource = list));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando contactos: " + ex.Message);
            }
        }

        /// <summary>Carga la lista de citas.</summary>
        private async Task LoadCitasAsync()
        {
            try
            {
                var list = await citaRepo.GetAllAsync();
                dgvCitas.Invoke(new Action(() => dgvCitas.DataSource = list));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando citas: " + ex.Message);
            }
        }

        /// <summary>Carga la lista de tareas.</summary>
        private async Task LoadTareasAsync()
        {
            try
            {
                var list = await tareaRepo.GetAllAsync();
                dgvTareas.Invoke(new Action(() => dgvTareas.DataSource = list));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando tareas: " + ex.Message);
            }
        }

        // --- Eventos de Contactos ---
        private void BtnAddContacto_Click(object sender, EventArgs e)
        {
            // Se asume que ContactEditForm recibe ContactoService para emitir eventos al guardar.
            using var f = new ContactEditForm(contactoService);
            if (f.ShowDialog() == DialogResult.OK)
            {
                // La recarga de la lista se gestiona mediante el evento suscrito en el constructor.
            }
        }

        private async void BtnEditContacto_Click(object sender, EventArgs e)
        {
            if (dgvContactos.CurrentRow == null) return;
            var c = dgvContactos.CurrentRow.DataBoundItem as Contacto;

            // Se asume que ContactEditForm recibe ContactoService.
            using var f = new ContactEditForm(contactoService, c);
            if (f.ShowDialog() == DialogResult.OK)
            {
                await LoadContactosAsync();
            }
        }

        private async void BtnDelContacto_Click(object sender, EventArgs e)
        {
            if (dgvContactos.CurrentRow == null) return;
            var c = dgvContactos.CurrentRow.DataBoundItem as Contacto;
            var res = MessageBox.Show($"Eliminar contacto {c.Nombre} {c.Apellido}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                try
                {
                    await contactRepo.DeleteAsync(c.Id);
                    await LoadContactosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo eliminar: " + ex.Message);
                }
            }
        }

        // CORRECCIÓN: Arreglo de la sintaxis Python ("try: ... except Exception as ex:") a C#
        private async void BtnExportContacts_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.SaveFileDialog sfd;
            try
            {
                sfd = new System.Windows.Forms.SaveFileDialog { Filter = "CSV|*.csv", FileName = "contactos.csv" };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creando diálogo: " + ex.Message);
                return;
            }

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var contactos = await contactRepo.GetAllAsync();
                    // Se asume la existencia de la clase y método FileHelper
                    await FileHelper.ExportContactsToCsvAsync(contactos, sfd.FileName);
                    MessageBox.Show("Exportación completada en: " + sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error durante la exportación: " + ex.Message);
                }
            }
        }

        // --- Eventos de Citas ---
        private async void BtnAddCita_Click(object sender, EventArgs e)
        {
            using var f = new CitaEditForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                // Se ejecuta la adición en el hilo de la UI (sin Task.Run) para que await funcione
                // correctamente y LoadCitasAsync se ejecute después.
                await Task.Run(async () => await citaRepo.AddAsync(f.Cita));
                await LoadCitasAsync();
            }
        }

        private async void BtnEditCita_Click(object sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow == null) return;
            var c = dgvCitas.CurrentRow.DataBoundItem as Cita;
            using var f = new CitaEditForm(c);
            if (f.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(async () => await citaRepo.UpdateAsync(f.Cita));
                await LoadCitasAsync();
            }
        }

        private async void BtnDelCita_Click(object sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow == null) return;
            var c = dgvCitas.CurrentRow.DataBoundItem as Cita;
            var res = MessageBox.Show($"Eliminar cita {c.Titulo}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                await Task.Run(async () => await citaRepo.DeleteAsync(c.Id));
                await LoadCitasAsync();
            }
        }

        // --- Eventos de Tareas ---
        private async void BtnAddTarea_Click(object sender, EventArgs e)
        {
            using var f = new TareaEditForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(async () => await tareaRepo.AddAsync(f.Tarea));
                await LoadTareasAsync();
            }
        }

        private async void BtnEditTarea_Click(object sender, EventArgs e)
        {
            if (dgvTareas.CurrentRow == null) return;
            var t = dgvTareas.CurrentRow.DataBoundItem as Tarea;
            using var f = new TareaEditForm(t);
            if (f.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(async () => await tareaRepo.UpdateAsync(f.Tarea));
                await LoadTareasAsync();
            }
        }

        private async void BtnDelTarea_Click(object sender, EventArgs e)
        {
            if (dgvTareas.CurrentRow == null) return;
            var t = dgvTareas.CurrentRow.DataBoundItem as Tarea;
            var res = MessageBox.Show($"Eliminar tarea {t.Descripcion}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                await Task.Run(async () => await tareaRepo.DeleteAsync(t.Id));
                await LoadTareasAsync();
            }
        }

        // --- Reportes ---
        private async Task ReportCitasProximasAsync()
        {
            try
            {
                var all = await citaRepo.GetAllAsync();

                // Filtra citas que están entre la hora actual y los próximos 7 días
                var proximas = all.Where(c => c.FechaHora >= DateTime.Now && c.FechaHora <= DateTime.Now.AddDays(7))
                                  .OrderBy(c => c.FechaHora)
                                  .ToList();

                var text = string.Join("\n", proximas.Select(p => $"{p.FechaHora:yyyy-MM-dd HH:mm} - {p.Titulo} ({p.Ubicacion})"));

                MessageBox.Show(string.IsNullOrWhiteSpace(text) ? "No hay citas próximas para la próxima semana." : text, "Citas Próximas (7 días) 🗓️");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando reporte: " + ex.Message);
            }
        }
    }
}