using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows.Forms;

namespace GestionOdontoMesLGForm
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break; // cerró login → salir de la app

                    var usuario = login.UsuarioAutenticado;

                    // Ejecutar el formulario principal para ese usuario
                    using (var main = new PacientesForm(usuario))
                    {
                        Application.Run(main);
                    }

                    // Cuando main se cierra por btnAtras, el while vuelve a mostrar Login
                }
            }
        }

    }
}
