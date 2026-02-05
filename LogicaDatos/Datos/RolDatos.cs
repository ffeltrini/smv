using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace LogicaDatos.Datos
{
    public class RolDatos : IRolDatos
    {
        private readonly string _cadenaSql;

        public RolDatos(Conexion conexion)
        {
            _cadenaSql = conexion.CadenaSQL;
        }

        public List<Rol> ListarRoles()
        {
            var lista = new List<Rol>();

            using (var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();

                SqlCommand cmd = new SqlCommand("sp_ListarRoles", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Rol
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString(),
                            Descripcion = dr["Descripcion"] == DBNull.Value? null: dr["Descripcion"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public void CrearRol(Rol rol)
        {
            using(var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand("sp_RegistrarRol", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

        }

        public Rol ObtenerPorNombre(string nombre)
        {
            Rol rol = null;

            using (var cn = new SqlConnection(_cadenaSql))
            {
                cn.Open();

                var cmd = new SqlCommand("sp_ObtenerRolPorNombre", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nombre);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        rol = new Rol
                        {
                            Id = (int)dr["Id"],
                            Nombre = dr["Nombre"].ToString(),
                            Descripcion = dr["Descripcion"]?.ToString()
                        };
                    }
                }
            }

            return rol;
        }
    }

}
