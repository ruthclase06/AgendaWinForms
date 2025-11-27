using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    // Repositorio concreto para Contacto (usa SQLite)
    public class ContactRepository : IRepository<Contacto>
    {
        public async Task<int> AddAsync(Contacto c)
        {
            try
            {
                using var conn = Database.GetConnection();
                await conn.OpenAsync();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Contacto (Nombre, Apellido, Telefono, Email, Categoria, FechaRegistro) VALUES ($n,$a,$t,$e,$c,$f); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$n", c.Nombre ?? "");
                cmd.Parameters.AddWithValue("$a", c.Apellido ?? "");
                cmd.Parameters.AddWithValue("$t", c.Telefono ?? "");
                cmd.Parameters.AddWithValue("$e", c.Email ?? "");
                cmd.Parameters.AddWithValue("$c", c.Categoria ?? "");
                cmd.Parameters.AddWithValue("$f", c.FechaRegistro.ToString("o"));
                var id = (long)await cmd.ExecuteScalarAsync();
                return (int)id;
            }
            catch (Exception) { throw; }
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Contacto WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<Contacto>> GetAllAsync()
        {
            var list = new List<Contacto>();
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, Apellido, Telefono, Email, Categoria, FechaRegistro FROM Contacto";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Contacto
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Apellido = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Telefono = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Categoria = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    FechaRegistro = reader.IsDBNull(6) ? DateTime.MinValue : DateTime.Parse(reader.GetString(6))
                });
            }
            return list;
        }

        public async Task<Contacto> GetByIdAsync(int id)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, Apellido, Telefono, Email, Categoria, FechaRegistro FROM Contacto WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Contacto
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Apellido = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Telefono = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Categoria = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    FechaRegistro = reader.IsDBNull(6) ? DateTime.MinValue : DateTime.Parse(reader.GetString(6))
                };
            }
            return null;
        }

        public async Task<List<Contacto>> QueryAsync(Func<Contacto, bool> predicate)
        {
            var all = await GetAllAsync();
            return all.FindAll(new Predicate<Contacto>(predicate));
        }

        public async Task UpdateAsync(Contacto c)
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Contacto SET Nombre=$n, Apellido=$a, Telefono=$t, Email=$e, Categoria=$c WHERE Id=$id";
            cmd.Parameters.AddWithValue("$n", c.Nombre ?? "");
            cmd.Parameters.AddWithValue("$a", c.Apellido ?? "");
            cmd.Parameters.AddWithValue("$t", c.Telefono ?? "");
            cmd.Parameters.AddWithValue("$e", c.Email ?? "");
            cmd.Parameters.AddWithValue("$c", c.Categoria ?? "");
            cmd.Parameters.AddWithValue("$id", c.Id);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
