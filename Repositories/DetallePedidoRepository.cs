using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class DetallePedidoRepository : IDetallePedidoRepository
    {
        private readonly ConexionBD _conexion;

        public DetallePedidoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<DetallePedidoEntity>> FindByPedidoIdAsync(long pedidoId)
        {
            var detalles = new List<DetallePedidoEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_DETALLE_PEDIDO_POR_PEDIDO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PedidoId", pedidoId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            detalles.Add(new DetallePedidoEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                PedidoId = Convert.ToInt64(reader["PedidoId"]),
                                ProductoId = Convert.ToInt64(reader["ProductoId"]),
                                Cantidad = Convert.ToInt64(reader["Cantidad"]),
                                Precio = Convert.ToDecimal(reader["Precio"]),
                                Producto = new ProductoEntity
                                {
                                    Id = Convert.ToInt64(reader["ProductoId"]),
                                    Sku = Convert.ToString(reader["ProductoSku"]) ?? string.Empty,
                                    Nombre = Convert.ToString(reader["ProductoNombre"]) ?? string.Empty,
                                    Precio = Convert.ToDecimal(reader["ProductoPrecio"]),
                                    Imagen = Convert.ToString(reader["ProductoImagen"]) ?? "general"
                                }
                            });
                        }
                    }
                }
            }

            return detalles;
        }

        public async Task<DetallePedidoEntity> SaveAsync(DetallePedidoEntity detalle)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_DETALLE_PEDIDO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PedidoId", detalle.PedidoId);
                    cmd.Parameters.AddWithValue("@ProductoId", detalle.ProductoId);
                    cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                    cmd.Parameters.AddWithValue("@Precio", detalle.Precio);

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
                        detalle.Id = Convert.ToInt64(idParam.Value);
                    }
                }
            }

            return detalle;
        }
    }
}
