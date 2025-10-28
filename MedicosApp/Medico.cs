using System;
using System.ComponentModel;

namespace MedicosApp
{
    public class Medico
    {
        [DisplayName("DNI")]
        public string Dni { get; set; }

        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [DisplayName("Apellido")]
        public string Apellido { get; set; }
        
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Especialidad")]
        public string Especialidad { get; set; }
        public override string ToString()
        {
            return $"{Dni} - {Apellido}, {Nombre},{Especialidad},{Email}";
        }
    }
}
