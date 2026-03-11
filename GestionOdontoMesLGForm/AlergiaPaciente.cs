using GestionOdontoMesLGForm.GestionOdontoMesLGForm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace GestionOdontoMesLGForm
{
    public class AlergiaPaciente
    {
        public int IDPaciente { get; set; }
        public Alergia Alergia { get; set; }
        public object IDAlergia { get; internal set; }
    }

}
