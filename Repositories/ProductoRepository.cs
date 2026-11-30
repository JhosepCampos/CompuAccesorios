using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ConexionBD _conexion;

        public ProductoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<ProductoEntity?> FindByIdAsync(long id)
        {
            ProductoEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_PRODUCTO_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearProducto(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<ProductoEntity?> FindBySkuAsync(string sku)
        {
            ProductoEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_PRODUCTO_POR_SKU", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Sku", sku.Trim());

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearProducto(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<bool> ExistsBySkuAsync(string sku)
        {
            bool existe = false;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("EXISTE_PRODUCTO_SKU", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Sku", sku.Trim());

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

        public async Task<List<ProductoEntity>> FindByActivoTrueAsync()
        {
            var productos = new List<ProductoEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_PRODUCTOS_ACTIVOS", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            productos.Add(MapearProducto(reader));
                        }
                    }
                }
            }

            return productos;
        }

        public async Task<List<ProductoEntity>> FindAllAsync()
        {
            var productos = new List<ProductoEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_PRODUCTOS", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            productos.Add(MapearProducto(reader));
                        }
                    }
                }
            }

            return productos;
        }

        public async Task<ProductoEntity> SaveAsync(ProductoEntity producto)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();

                if (producto.Id == 0)
                {
                    using (SqlCommand cmd = new SqlCommand("INSERTA_PRODUCTO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Sku", producto.Sku);
                        cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                        cmd.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                        cmd.Parameters.AddWithValue("@MarcaId", producto.MarcaId);
                        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@StockMinimo", producto.StockMinimo);
                        cmd.Parameters.AddWithValue("@Activo", producto.Activo);
                        cmd.Parameters.AddWithValue("@Imagen", producto.Imagen);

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
                            producto.Id = Convert.ToInt64(idParam.Value);
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("ACTUALIZA_PRODUCTO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", producto.Id);
                        cmd.Parameters.AddWithValue("@Sku", producto.Sku);
                        cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                        cmd.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                        cmd.Parameters.AddWithValue("@MarcaId", producto.MarcaId);
                        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@StockMinimo", producto.StockMinimo);
                        cmd.Parameters.AddWithValue("@Activo", producto.Activo);
                        cmd.Parameters.AddWithValue("@Imagen", producto.Imagen);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }

            return producto;
        }

        private static ProductoEntity MapearProducto(SqlDataReader reader)
        {
            long catId = Convert.ToInt64(reader["CategoriaId"]);
            long marcaId = Convert.ToInt64(reader["MarcaId"]);

            return new ProductoEntity
            {
                Id = Convert.ToInt64(reader["Id"]),
                Sku = Convert.ToString(reader["Sku"]) ?? string.Empty,
                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty,
                Descripcion = Convert.ToString(reader["Descripcion"]) ?? string.Empty,
                CategoriaId = catId,
                MarcaId = marcaId,
                Precio = Convert.ToDecimal(reader["Precio"]),
                StockMinimo = Convert.ToInt64(reader["StockMinimo"]),
                Activo = Convert.ToBoolean(reader["Activo"]),
                Imagen = Convert.ToString(reader["Imagen"]) ?? "general",
                Categoria = new CategoriaEntity
                {
                    Id = catId,
                    Nombre = Convert.ToString(reader["CategoriaNombre"]) ?? string.Empty,
                    Activo = Convert.ToBoolean(reader["CategoriaActivo"])
                },
                Marca = new MarcaEntity
                {
                    Id = marcaId,
                    Nombre = Convert.ToString(reader["MarcaNombre"]) ?? string.Empty,
                    Activo = Convert.ToBoolean(reader["MarcaActivo"])
                }
            };
        }
    }
}
