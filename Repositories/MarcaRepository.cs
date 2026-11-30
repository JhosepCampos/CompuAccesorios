using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly ConexionBD _conexion;

        public MarcaRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<MarcaEntity>> FindByActivoTrueAsync()
        {
            var marcas = new List<MarcaEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_MARCAS_ACTIVAS", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            marcas.Add(new MarcaEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty,
                                Activo = Convert.ToBoolean(reader["Activo"])
                            });
                        }
                    }
                }
            }

            return marcas;
        }

        public async Task<bool> ExistsByNombreAsync(string nombre)
        {
            bool existe = false;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("EXISTE_MARCA_NOMBRE", ctx))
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

        public async Task<MarcaEntity> SaveAsync(MarcaEntity marca)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_MARCA", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", marca.Nombre);
                    cmd.Parameters.AddWithValue("@Activo", marca.Activo);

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
                        marca.Id = Convert.ToInt64(idParam.Value);
                    }
                }
            }

            return marca;
        }

        public async Task<MarcaEntity?> FindByIdAsync(long id)
        {
            MarcaEntity? result = null;
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_MARCA_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = new MarcaEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty,
                                Activo = Convert.ToBoolean(reader["Activo"])
                            };
                        }
                    }
                }
            }
            return result;
        }
    }
}
