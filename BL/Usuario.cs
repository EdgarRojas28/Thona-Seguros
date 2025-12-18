using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Usuario
    {
        public static ML.Result GetAll() { 
        ML.Result result = new ML.Result();
            try {
                using (DL.ThonaPruebaEntities1 con = new DL.ThonaPruebaEntities1()) {
                    var GetAllSp = con.MostrarUsuario();
                    result.Objects = new List<object>();
                    foreach (var db in GetAllSp)
                    {
                        ML.Usuario usuario = new ML.Usuario();
                        usuario.IdUsuario =   db.IdUsuario;
                        usuario.NombreCompleto = db.NombreCompleto;
                        usuario.Hobby = db.Hobby;
                        usuario.FechaNacimiento = (DateTime)db.FechaNacimiento;
                        usuario.email = db.Email;
                       result.Objects.Add(usuario);
                    }
                    result.Correct = true;
                }
            }

            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            
            return result;
        }

        public static ML.Result Add(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();
            try {
                using (DL.ThonaPruebaEntities1 con = new DL.ThonaPruebaEntities1()) {
                    var Sp = con.AgregarUsuario(usuario.IdUsuario, usuario.NombreCompleto, usuario.Hobby, usuario.FechaNacimiento, usuario.email);
                    if (Sp > 0)
                    {
                        result.Correct = true;

                    }
                    else {
                        result.Correct = false;
                    }


                }
            }
            catch (Exception ex)
            {
                result.Correct= false;
                result.ErrorMessage = ex.Message;
            }
            
            return result;

        }
    }
}
