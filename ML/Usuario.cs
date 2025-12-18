using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Usuario
    {
        public string IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public  string Hobby { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string email { get; set; }
        public List<object> usuarios { get; set; } 
    }
}
