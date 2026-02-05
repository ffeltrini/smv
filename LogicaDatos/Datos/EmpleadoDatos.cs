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
    public class EmpleadoDatos : IEmpleadoDatos
    {
        private readonly string _cadenaSql;

        public EmpleadoDatos(Conexion conexion)
        {
            _cadenaSql = conexion.CadenaSQL;
        }
        public List<UsuarioEmpleado> ListarEmpleados()
        {
            var lista = new List<UsuarioEmpleado>();

            using(var conexion = new SqlConnection(_cadenaSql))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand("sp_ListarUsuariosEmpleados", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using(var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UsuarioEmpleado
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

                            Cargo = new Cargo
                            {
                                Id = (int)dr["CargoId"],
                                NombreCargo = dr["NombreCargo"].ToString()
                            },
                            Foto = dr["Foto"].ToString(),
                            FechaIngreso = (DateTime)dr["FechaIngreso"],
                            Salario = (decimal)dr["Salario"],
                            BonoPorcentaje = (decimal)dr["BonoPorcentaje"]
                        });
                    }
                }
            }
            return lista;
        }
    }
}
