using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ML
{
    public class Colonia
    {
        [XmlAttribute("ID")]
        public string Id { get; set; }

        [XmlElement("DESCRIPCION_COLONIA")]
        public string Descripcion { get; set; }

        [XmlElement("CODIGO_COLONIA")]
        public string Codigo { get; set; }
    }
}

