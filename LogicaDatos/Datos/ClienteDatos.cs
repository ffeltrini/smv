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
    public class ClienteDatos: IClienteDatos
    {
        private readonly string _cadenaSql;
        public ClienteDatos(Conexion conexion)
        {
            _cadenaSql = conexion.CadenaSQL;
        }

        public List<UsuarioCliente> ListarClientes()
        {
            var lista = new List<UsuarioCliente>();
            using (var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand("sp_ListarUsuariosClientes", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UsuarioCliente
                        {
                            Id = (int)dr["Id"],
                            Cedula = dr["Cedula"].ToString(),
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            FechaNacimiento = (DateTime)dr["FechaNacimiento"],
                            Correo = dr["Correo"].ToString(),
                            PasswordHash = dr["PasswordHash"].ToString(),
                            Rol = new Rol
                            {
                                Id = (int)dr["RolId"],
                                Nombre = dr["RolNombre"].ToString()
                            },
                            Activo = (bool)dr["Activo"],

                            LicenciaId = dr["LicenciaId"].ToString(),
                            FechaInicio = (DateTime)dr["FechaInicio"],
                            Frecuente = (bool)dr["Frecuente"],
                            Actividad = dr["Actividad"].ToString(),
                            Puntos = (int)dr["Puntos"]
                        });
                    }
                }

            }
            return lista;
        }

        public void CrearCliente(Cliente cliente)
        {
            using (var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();

                var cmd = new SqlCommand("sp_RegistrarCliente", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                cmd.Parameters.AddWithValue("@LicenciaId", cliente.LicenciaId);
                cmd.Parameters.AddWithValue("@FechaInicio", cliente.FechaInicio);
                cmd.Parameters.AddWithValue("@Frecuente", cliente.Frecuente);
                cmd.Parameters.AddWithValue("@Actividad", cliente.Actividad);

                cmd.ExecuteNonQuery();
            }
        }



    }
}
