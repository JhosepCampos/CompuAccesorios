using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly ConexionBD _conexion;

        public DetalleVentaRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<DetalleVentaEntity>> FindByVentaIdAsync(long ventaId)
        {
            var detalles = new List<DetalleVentaEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_DETALLE_VENTA_POR_VENTA", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VentaId", ventaId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            detalles.Add(new DetalleVentaEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                VentaId = Convert.ToInt64(reader["VentaId"]),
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

        public async Task<DetalleVentaEntity> SaveAsync(DetalleVentaEntity detalle)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_DETALLE_VENTA", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VentaId", detalle.VentaId);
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
