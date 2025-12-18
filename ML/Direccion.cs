using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ML
{
    [XmlRoot("DATA")]
    public class Direccion
    {
        [XmlElement("DESCESTADO")]
        public string DescEstado { get; set; }

        [XmlElement("CODESTADO")]
        public string CodEstado { get; set; }

        [XmlElement("CODMUNICIPIO")]
        public string CodMunicipio { get; set; }

        [XmlElement("DESCMUNICIPIO")]
        public string DescMunicipio { get; set; }

        [XmlArray("COLONIAS")]
        [XmlArrayItem("COLONIA")]
        public List<Colonia> Colonias { get; set; }
    }
}