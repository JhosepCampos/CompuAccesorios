using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class MensajeChatRepository : IMensajeChatRepository
    {
        private readonly ConexionBD _conexion;

        public MensajeChatRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<MensajeChatEntity>> FindUltimosAsync()
        {
            var mensajes = new List<MensajeChatEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_MENSAJES_CHAT", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            mensajes.Add(new MensajeChatEntity
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                UsuarioId = Convert.ToInt64(reader["UsuarioId"]),
                                UsuarioNombre = Convert.ToString(reader["UsuarioNombre"]) ?? string.Empty,
                                Mensaje = Convert.ToString(reader["Mensaje"]) ?? string.Empty,
                                FechaEnvio = Convert.ToDateTime(reader["FechaEnvio"])
                            });
                        }
                    }
                }
            }

            return mensajes;
        }

        public async Task<MensajeChatEntity> SaveAsync(MensajeChatEntity mensaje)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_MENSAJE_CHAT", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioId", mensaje.UsuarioId);
                    cmd.Parameters.AddWithValue("@UsuarioNombre", mensaje.UsuarioNombre.Trim());
                    cmd.Parameters.AddWithValue("@Mensaje", mensaje.Mensaje.Trim());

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
                        mensaje.Id = Convert.ToInt64(idParam.Value);
                    }
                }
            }

            return mensaje;
        }
    }
}
