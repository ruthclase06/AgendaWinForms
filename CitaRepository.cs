using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    public class CitaRepository : IRepository<Cita>
    {
        public async Task<int> AddAsync(Cita c)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Cita (ContactoId, Titulo, Descripcion, FechaHora, Ubicacion, TipoEvento) VALUES ($cid,$t,$d,$f,$u,$tp); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$cid", c.ContactoId);
            cmd.Parameters.AddWithValue("$t", c.Titulo ?? "");
            cmd.Parameters.AddWithValue("$d", c.Descripcion ?? "");
            cmd.Parameters.AddWithValue("$f", c.FechaHora.ToString("o"));
            cmd.Parameters.AddWithValue("$u", c.Ubicacion ?? "");
            cmd.Parameters.AddWithValue("$tp", c.TipoEvento ?? "");
            var id = (long)await cmd.ExecuteScalarAsync();
            return (int)id;
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Cita WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<Cita>> GetAllAsync()
        {
            var list = new List<Cita>();
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, ContactoId, Titulo, Descripcion, FechaHora, Ubicacion, TipoEvento FROM Cita";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Cita
                {
                    Id = reader.GetInt32(0),
                    ContactoId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    Titulo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    FechaHora = reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)),
                    Ubicacion = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    TipoEvento = reader.IsDBNull(6) ? "" : reader.GetString(6)
                });
            }
            return list;
        }

        public async Task<Cita> GetByIdAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, ContactoId, Titulo, Descripcion, FechaHora, Ubicacion, TipoEvento FROM Cita WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Cita
                {
                    Id = reader.GetInt32(0),
                    ContactoId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    Titulo = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    FechaHora = reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)),
                    Ubicacion = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    TipoEvento = reader.IsDBNull(6) ? "" : reader.GetString(6)
                };
            }
            return null;
        }

        public async Task<List<Cita>> QueryAsync(Func<Cita, bool> predicate)
        {
            var all = await GetAllAsync();
            return all.FindAll(new Predicate<Cita>(predicate));
        }

        public async Task UpdateAsync(Cita c)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Cita SET ContactoId=$cid, Titulo=$t, Descripcion=$d, FechaHora=$f, Ubicacion=$u, TipoEvento=$tp WHERE Id=$id";
            cmd.Parameters.AddWithValue("$cid", c.ContactoId);
            cmd.Parameters.AddWithValue("$t", c.Titulo ?? "");
            cmd.Parameters.AddWithValue("$d", c.Descripcion ?? "");
            cmd.Parameters.AddWithValue("$f", c.FechaHora.ToString("o"));
            cmd.Parameters.AddWithValue("$u", c.Ubicacion ?? "");
            cmd.Parameters.AddWithValue("$tp", c.TipoEvento ?? "");
            cmd.Parameters.AddWithValue("$id", c.Id);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
