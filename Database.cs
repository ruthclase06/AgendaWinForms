using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace AgendaWinForms
{
    public static class Database
    {
        private static string DbFile => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "agenda.db");
        private static string ConnString => $"Data Source={DbFile}";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnString);
        }

        public static void InitDatabase()
        {
            var exists = File.Exists(DbFile);
            if (!exists)
            {
                using var conn = GetConnection();
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
CREATE TABLE Contacto(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT,
    Apellido TEXT,
    Telefono TEXT,
    Email TEXT,
    Categoria TEXT,
    FechaRegistro TEXT
);

CREATE TABLE Cita(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ContactoId INTEGER,
    Titulo TEXT,
    Descripcion TEXT,
    FechaHora TEXT,
    Ubicacion TEXT,
    TipoEvento TEXT
);

CREATE TABLE Tarea(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Descripcion TEXT,
    Prioridad TEXT,
    FechaLimite TEXT,
    Completada INTEGER
);
";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
