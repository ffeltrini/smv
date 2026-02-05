using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Datos
{
    public class UsuarioDatos:IUsuarioDatos
    {
        private readonly string _cadenaSql;

        public UsuarioDatos(Conexion conexion)
        {
            _cadenaSql = conexion.CadenaSQL;
        }

        public Usuario CrearUsuario(Usuario usuario)
        {
            using (var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();

                var cmd = new SqlCommand("sp_RegistrarUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Cedula", usuario.Cedula);
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", usuario.Apellido);
                cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@PasswordHash", usuario.PasswordHash);
                cmd.Parameters.AddWithValue("@RolId", usuario.Rol.Id);
                cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

                var idParam = new SqlParameter("@Id", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(idParam);

                cmd.ExecuteNonQuery();

                usuario.Id = (int)idParam.Value;
            }

            return usuario;
        }

        public Usuario ObtenerUsuario(string correo)
        {
            Usuario usuario = null;

            using (var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();

                var cmd = new SqlCommand("sp_ObtenerUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuario = new Usuario
                        {
                            Id = (int)dr["Id"],
                            Correo = dr["Correo"].ToString(),
                            PasswordHash = dr["PasswordHash"].ToString(),
                            Activo = (bool)dr["Activo"],
                            Rol = new Rol
                            {
                                Id = (int)dr["RolId"],
                                Nombre = dr["RolNombre"].ToString()
                            }
                        };
                    }
                }
            }

            return usuario;
        }

        

    }
}
