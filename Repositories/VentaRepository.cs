using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly ConexionBD _conexion;

        public VentaRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<VentaEntity?> FindByIdAsync(long id)
        {
            VentaEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_VENTA_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearVenta(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<List<VentaEntity>> FindByFechaBetweenOrderByIdDescAsync(DateTime desde, DateTime hasta)
        {
            var ventas = new List<VentaEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_VENTAS_POR_FECHA", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Desde", desde);
                    cmd.Parameters.AddWithValue("@Hasta", hasta);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            ventas.Add(MapearVenta(reader));
                        }
                    }
                }
            }

            return ventas;
        }

        public async Task<VentaEntity> SaveAsync(VentaEntity venta)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_VENTA", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PedidoId", venta.PedidoId.HasValue ? venta.PedidoId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@ClienteId", venta.ClienteId.HasValue ? venta.ClienteId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@VendedorId", venta.VendedorId);
                    cmd.Parameters.AddWithValue("@Tipo", venta.Tipo);
                    cmd.Parameters.AddWithValue("@Fecha", venta.Fecha);
                    cmd.Parameters.AddWithValue("@Total", venta.Total);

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
                        venta.Id = Convert.ToInt64(idParam.Value);
                    }
                }
            }

            return venta;
        }

        private static VentaEntity MapearVenta(SqlDataReader reader)
        {
            long vendedorId = Convert.ToInt64(reader["VendedorId"]);
            long? pedidoId = reader["PedidoId"] != DBNull.Value ? Convert.ToInt64(reader["PedidoId"]) : null;
            long? clienteId = reader["ClienteId"] != DBNull.Value ? Convert.ToInt64(reader["ClienteId"]) : null;

            return new VentaEntity
            {
                Id = Convert.ToInt64(reader["Id"]),
                PedidoId = pedidoId,
                ClienteId = clienteId,
                VendedorId = vendedorId,
                Tipo = Convert.ToString(reader["Tipo"]) ?? string.Empty,
                Fecha = Convert.ToDateTime(reader["Fecha"]),
                Total = Convert.ToDecimal(reader["Total"]),
                Pedido = pedidoId.HasValue ? new PedidoEntity { Id = pedidoId.Value } : null,
                Cliente = clienteId.HasValue
                    ? new UsuarioEntity
                    {
                        Id = clienteId.Value,
                        Nombre = Convert.ToString(reader["ClienteNombre"]) ?? string.Empty,
                        Correo = Convert.ToString(reader["ClienteCorreo"]) ?? string.Empty
                    }
                    : null,
                Vendedor = new UsuarioEntity
                {
                    Id = vendedorId,
                    Nombre = Convert.ToString(reader["VendedorNombre"]) ?? string.Empty,
                    Correo = Convert.ToString(reader["VendedorCorreo"]) ?? string.Empty
                }
            };
        }
    }
}
