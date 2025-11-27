using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    public class TareaRepository : IRepository<Tarea>
    {
        public async Task<int> AddAsync(Tarea t)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Tarea (Descripcion, Prioridad, FechaLimite, Completada) VALUES ($d,$p,$f,$c); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$d", t.Descripcion ?? "");
            cmd.Parameters.AddWithValue("$p", t.Prioridad ?? "");
            cmd.Parameters.AddWithValue("$f", t.FechaLimite.ToString("o"));
            cmd.Parameters.AddWithValue("$c", t.Completada ? 1 : 0);
            var id = (long)await cmd.ExecuteScalarAsync();
            return (int)id;
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Tarea WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<Tarea>> GetAllAsync()
        {
            var list = new List<Tarea>();
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Descripcion, Prioridad, FechaLimite, Completada FROM Tarea";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Tarea
                {
                    Id = reader.GetInt32(0),
                    Descripcion = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Prioridad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    FechaLimite = reader.IsDBNull(3) ? DateTime.MinValue : DateTime.Parse(reader.GetString(3)),
                    Completada = reader.IsDBNull(4) ? false : reader.GetInt32(4) == 1
                });
            }
            return list;
        }

        public async Task<Tarea> GetByIdAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Descripcion, Prioridad, FechaLimite, Completada FROM Tarea WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Tarea
                {
                    Id = reader.GetInt32(0),
                    Descripcion = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Prioridad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    FechaLimite = reader.IsDBNull(3) ? DateTime.MinValue : DateTime.Parse(reader.GetString(3)),
                    Completada = reader.IsDBNull(4) ? false : reader.GetInt32(4) == 1
                };
            }
            return null;
        }

        public async Task<List<Tarea>> QueryAsync(Func<Tarea, bool> predicate)
        {
            var all = await GetAllAsync();
            return all.FindAll(new Predicate<Tarea>(predicate));
        }

        public async Task UpdateAsync(Tarea t)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Tarea SET Descripcion=$d, Prioridad=$p, FechaLimite=$f, Completada=$c WHERE Id=$id";
            cmd.Parameters.AddWithValue("$d", t.Descripcion ?? "");
            cmd.Parameters.AddWithValue("$p", t.Prioridad ?? "");
            cmd.Parameters.AddWithValue("$f", t.FechaLimite.ToString("o"));
            cmd.Parameters.AddWithValue("$c", t.Completada ? 1 : 0);
            cmd.Parameters.AddWithValue("$id", t.Id);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
