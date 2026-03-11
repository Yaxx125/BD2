using GestionOdontoMesLGForm.GestionOdontoMesLGForm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GestionOdontoMesLGForm
{
    public static class DatosGlobales
    {
        public static List<Paciente> ListaPacientes = new List<Paciente>();
        public static List<Odontologo> ListaOdontologos = new List<Odontologo>();
        public static List<Cita> ListaCitas = new List<Cita>();

        public static List<Alergia> CatalogoAlergias = new List<Alergia>
        {
            new Alergia { IDAlergia = 1, Nombre = "Ninguna" },
            new Alergia { IDAlergia = 2, Nombre = "Penicilina" },
            new Alergia { IDAlergia = 3, Nombre = "Aspirina" },
            new Alergia { IDAlergia = 4, Nombre = "Látex" },
            new Alergia { IDAlergia = 5, Nombre = "Sulfa" }
        };

        public static List<Especialidad> CatalogoEspecialidades = new List<Especialidad>
        {
            new Especialidad { IDEspecialidad = 1, Nombre = "Ortodoncia" },
            new Especialidad { IDEspecialidad = 2, Nombre = "Periodoncia" },
            new Especialidad { IDEspecialidad = 3, Nombre = "Endodoncia" }
        };

        public static List<Servicio> CatalogoServicios = new List<Servicio>
        {
            new Servicio { IDServicio = 1, Nombre = "Limpieza dental" },
            new Servicio { IDServicio = 2, Nombre = "Resina" },
            new Servicio { IDServicio = 3, Nombre = "Extracción de muela" }
        };

        public static Dictionary<int, string> EstadosCita = new Dictionary<int, string>
        {
            { 1, "Pendiente" },
            { 2, "En proceso" },
            { 3, "Realizado" },
            { 4, "Cancelada" }
        };

        public static List<Usuario> ListaUsuarios = new List<Usuario>
        {
            new Usuario { IDUsuario = 1, Nombre = "Admin", Password = "123", Rol = "Admin" },
            new Usuario { IDUsuario = 2, Nombre = "Recepcionista", Password = "123", Rol = "Recepcionista" },
            new Usuario { IDUsuario = 3, Nombre = "Odontólogo", Password = "123", Rol = "Odontologo" }
        };
    }

}
