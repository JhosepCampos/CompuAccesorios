using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ConexionBD _conexion;

        public CategoriaRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<CategoriaEntity>> FindAllAsync()
        {
            return await ListarPorProcedimientoAsync("LISTAR_CATEGORIAS");
        }

        public async Task<List<CategoriaEntity>> FindByActivoTrueAsync()
        {
            return await ListarPorProcedimientoAsync("LISTAR_CATEGORIAS_ACTIVAS");
        }

        private async Task<List<CategoriaEntity>> ListarPorProcedimientoAsync(string procedimiento)
        {
            var categorias = new List<CategoriaEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(procedimiento, ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            categorias.Add(MapearCategoria(reader));
                        }
                    }
                }
            }

            return categorias;
        }

        public async Task<bool> ExistsByNombreAsync(string nombre)
        {
            bool existe = false;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("EXISTE_CATEGORIA_NOMBRE", ctx))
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

        public async Task<CategoriaEntity?> FindByNombreAsync(string nombre)
        {
            CategoriaEntity? result = null;
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_CATEGORIA_POR_NOMBRE", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearCategoria(reader);
                        }
                    }
                }
            }
            return result;
        }

        public async Task<CategoriaEntity> SaveAsync(CategoriaEntity categoria)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();

                if (categoria.Id == 0)
                {
                    using (SqlCommand cmd = new SqlCommand("INSERTA_CATEGORIA", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                        cmd.Parameters.AddWithValue("@Activo", categoria.Activo);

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
                            categoria.Id = Convert.ToInt64(idParam.Value);
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("ACTUALIZA_CATEGORIA", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", categoria.Id);
                        cmd.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                        cmd.Parameters.AddWithValue("@Activo", categoria.Activo);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }

            return categoria;
        }

        public async Task<CategoriaEntity?> FindByIdAsync(long id)
        {
            CategoriaEntity? result = null;
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_CATEGORIA_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearCategoria(reader);
                        }
                    }
                }
            }
            return result;
        }

        private static CategoriaEntity MapearCategoria(SqlDataReader reader)
        {
            return new CategoriaEntity
            {
                Id = Convert.ToInt64(reader["Id"]),
                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty,
                Activo = Convert.ToBoolean(reader["Activo"])
            };
        }
    }
}
