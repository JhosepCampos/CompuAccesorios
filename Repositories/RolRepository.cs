using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly ConexionBD _conexion;

        public RolRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<bool> ExistsByNombreAsync(string nombre)
        {
            bool existe = false;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("EXISTE_ROL_NOMBRE", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());

                    SqlParameter existeParam = new SqlParameter
                    {
                        Direction = ParameterDirection.Output,
                        ParameterName = "@Existe",
                        SqlDbType = SqlDbType.Bit
                    };
                    cmd.Parameters.Add(existeParam);

                    await cmd.ExecuteNonQueryAsync();

                    if (existeParam.Value != null && existeParam.Value != DBNull.Value)
                    {
                        existe = Convert.ToBoolean(existeParam.Value);
                    }
                }
            }

            return existe;
        }

        public async Task<RolEntity?> FindByIdAsync(long id)
        {
            RolEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_ROL_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = new RolEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty
                            };
                        }
                    }
                }
            }

            return result;
        }

        public async Task<List<RolEntity>> FindAllAsync()
        {
            var roles = new List<RolEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_ROLES", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            roles.Add(new RolEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty
                            });
                        }
                    }
                }
            }

            return roles;
        }

        public async Task<RolEntity> SaveAsync(RolEntity rol)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();

                if (rol.Id == 0)
                {
                    using (SqlCommand cmd = new SqlCommand("INSERTA_ROL", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);

                        SqlParameter idParam = new SqlParameter
                        {
                            Direction = ParameterDirection.Output,
                            ParameterName = "@Id",
                            SqlDbType = SqlDbType.BigInt
                        };
                        cmd.Parameters.Add(idParam);

                        await cmd.ExecuteNonQueryAsync();

                        if (idParam.Value != null && idParam.Value != DBNull.Value)
                        {
                            rol.Id = Convert.ToInt64(idParam.Value);
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("ACTUALIZA_ROL", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", rol.Id);
                        cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }

            return rol;
        }
    }
}
