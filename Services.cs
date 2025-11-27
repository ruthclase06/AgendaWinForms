using System;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    // Delegado para evento de contacto agregado
    public delegate void ContactoAgregadoHandler(Contacto c);

    public class ContactoService
    {
        private readonly ContactRepository _repo = new ContactRepository();

        public event ContactoAgregadoHandler OnContactoAgregado;

        public async Task<int> AgregarAsync(Contacto c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            int id = await _repo.AddAsync(c);
            c.Id = id;
            // Disparar evento (puede suscribirse UI u otros servicios)
            OnContactoAgregado?.Invoke(c);
            return id;
        }

        // Método con manejo de excepciones y reintentos simple (ejemplo)
        public async Task<int> AgregarConManejoAsync(Contacto c)
        {
            try
            {
                return await AgregarAsync(c);
            }
            catch (Exception ex)
            {
                // Loguear o manejar
                throw new InvalidOperationException("No se pudo agregar el contacto.", ex);
            }
        }
    }
}
