using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ConexionBD _conexion;

        public PedidoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<PedidoEntity?> FindByClienteIdAndTokenAsync(long clienteId, string token)
        {
            PedidoEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_PEDIDO_POR_CLIENTE_TOKEN", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                    cmd.Parameters.AddWithValue("@Token", token);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearPedido(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<PedidoEntity?> FindByIdAsync(long id)
        {
            PedidoEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_PEDIDO_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearPedido(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<List<PedidoEntity>> FindByClienteIdOrderByIdDescAsync(long clienteId)
        {
            var pedidos = new List<PedidoEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_PEDIDOS_POR_CLIENTE", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteId", clienteId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(MapearPedido(reader));
                        }
                    }
                }
            }

            return pedidos;
        }

        public async Task<List<PedidoEntity>> FindAllOrderByIdDescAsync()
        {
            var pedidos = new List<PedidoEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_TODOS_PEDIDOS", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(MapearPedido(reader));
                        }
                    }
                }
            }

            return pedidos;
        }

        public async Task<PedidoEntity> SaveAsync(PedidoEntity pedido)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();

                if (pedido.Id == 0)
                {
                    using (SqlCommand cmd = new SqlCommand("INSERTA_PEDIDO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ClienteId", pedido.ClienteId);
                        cmd.Parameters.AddWithValue("@Token", pedido.Token);
                        cmd.Parameters.AddWithValue("@Fecha", pedido.Fecha);
                        cmd.Parameters.AddWithValue("@Vence", pedido.Vence);
                        cmd.Parameters.AddWithValue("@Estado", pedido.Estado);
                        cmd.Parameters.AddWithValue("@Total", pedido.Total);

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
                            pedido.Id = Convert.ToInt64(idParam.Value);
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("ACTUALIZA_PEDIDO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", pedido.Id);
                        cmd.Parameters.AddWithValue("@Estado", pedido.Estado);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }

            return pedido;
        }

        private static PedidoEntity MapearPedido(SqlDataReader reader)
        {
            long clienteId = Convert.ToInt64(reader["ClienteId"]);

            return new PedidoEntity
            {
                Id = Convert.ToInt64(reader["Id"]),
                ClienteId = clienteId,
                Token = Convert.ToString(reader["Token"]) ?? string.Empty,
                Fecha = Convert.ToDateTime(reader["Fecha"]),
                Vence = Convert.ToDateTime(reader["Vence"]),
                Estado = Convert.ToString(reader["Estado"]) ?? string.Empty,
                Total = Convert.ToDecimal(reader["Total"]),
                Cliente = new UsuarioEntity
                {
                    Id = clienteId,
                    Nombre = Convert.ToString(reader["ClienteNombre"]) ?? string.Empty,
                    Correo = Convert.ToString(reader["ClienteCorreo"]) ?? string.Empty,
                    Activo = Convert.ToBoolean(reader["ClienteActivo"])
                }
            };
        }
    }
}
