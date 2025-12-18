using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;

using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BL
{
    public class Direccion
    {
        public static async Task<ML.Result> GetByCP(int cp)
        {
            ML.Result result = new ML.Result();
             
            string _urlBase = "https://thona-api-desarrollo.azurewebsites.net/";   

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(_urlBase);

                    var response = await client.GetAsync($"api/CatalogoCP?CP={cp}");

                    if (response.IsSuccessStatusCode)
                    {
                        var xml = await response.Content.ReadAsStringAsync();

                        var root = new XmlRootAttribute("DATA")
                        {
                            Namespace = ""
                        };

                        var serializer = new XmlSerializer(typeof(ML.Direccion), root);


                        using (StringReader reader = new StringReader(xml))
                        {
                            result.Object = (ML.Direccion)serializer.Deserialize(reader);
                            result.Correct = true;
                        }

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = response.RequestMessage.ToString();
                    }

                }

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }



    }
}
