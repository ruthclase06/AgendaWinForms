using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    public static class FileHelper
    {
        // Exportar contactos a CSV (async)
        public static async Task ExportContactsToCsvAsync(IEnumerable<Contacto> contactos, string path)
        {
            using var sw = new StreamWriter(path, false, Encoding.UTF8);
            await sw.WriteLineAsync("Id,Nombre,Apellido,Telefono,Email,Categoria,FechaRegistro");
            foreach (var c in contactos)
            {
                var line = $"{c.Id},\"{Escape(c.Nombre)}\",\"{Escape(c.Apellido)}\",\"{Escape(c.Telefono)}\",\"{Escape(c.Email)}\",\"{Escape(c.Categoria)}\",{c.FechaRegistro:o}";
                await sw.WriteLineAsync(line);
            }
        }

        // Leer CSV simple
        public static async Task<List<string[]>> ReadCsvAsync(string path)
        {
            var lines = new List<string[]>();
            using var sr = new StreamReader(path);
            string header = await sr.ReadLineAsync();
            while (!sr.EndOfStream)
            {
                var l = await sr.ReadLineAsync();
                // split simple por comas (no maneja comillas complejas)
                lines.Add(l.Split(','));
            }
            return lines;
        }

        private static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\"", "\"\""); 
        }
    }
}
