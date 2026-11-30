using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly ConexionBD _conexion;

        public InventarioRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<InventarioEntity>> FindAllAsync()
        {
            var lista = new List<InventarioEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_INVENTARIO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(MapearInventario(reader));
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<InventarioEntity?> FindByIdAsync(long productoId)
        {
            InventarioEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_INVENTARIO_POR_PRODUCTO_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductoId", productoId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearInventario(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<InventarioEntity?> FindByIdConBloqueoAsync(long productoId)
        {
            InventarioEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_INVENTARIO_CON_BLOQUEO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductoId", productoId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearInventario(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<InventarioEntity> SaveAsync(InventarioEntity inventario)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("GUARDAR_INVENTARIO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductoId", inventario.ProductoId);
                    cmd.Parameters.AddWithValue("@StockFisico", inventario.StockFisico);
                    cmd.Parameters.AddWithValue("@Reservado", inventario.Reservado);

                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return inventario;
        }

        private static InventarioEntity MapearInventario(SqlDataReader reader)
        {
            long productoId = Convert.ToInt64(reader["ProductoId"]);

            return new InventarioEntity
            {
                ProductoId = productoId,
                StockFisico = Convert.ToInt64(reader["StockFisico"]),
                Reservado = Convert.ToInt64(reader["Reservado"]),
                Producto = new ProductoEntity
                {
                    Id = productoId,
                    Sku = Convert.ToString(reader["ProductoSku"]) ?? string.Empty,
                    Nombre = Convert.ToString(reader["ProductoNombre"]) ?? string.Empty,
                    Precio = Convert.ToDecimal(reader["ProductoPrecio"]),
                    StockMinimo = Convert.ToInt64(reader["ProductoStockMinimo"]),
                    Activo = Convert.ToBoolean(reader["ProductoActivo"]),
                    Imagen = Convert.ToString(reader["ProductoImagen"]) ?? "general"
                }
            };
        }
    }
}
