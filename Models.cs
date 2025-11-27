using System;

namespace AgendaWinForms
{
    // Interfaz base (herencia simple)
    public interface IEntity
    {
        int Id { get; set; }
    }

    // Contacto: entidad principal
    public class Contacto : IEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    // Cita: entidad principal
    public class Cita : IEntity
    {
        public int Id { get; set; }
        public int ContactoId { get; set; } // FK opcional
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaHora { get; set; }
        public string Ubicacion { get; set; }
        public string TipoEvento { get; set; }
    }

    // Tarea: tercer módulo (CRUD opcional completo incluido)
    public class Tarea : IEntity
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Prioridad { get; set; } // Alta/Media/Baja
        public DateTime FechaLimite { get; set; }
        public bool Completada { get; set; }
    }
}
