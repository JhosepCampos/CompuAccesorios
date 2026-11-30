using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ConexionBD _conexion;

        public UsuarioRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<UsuarioEntity?> FindByIdAsync(long id)
        {
            UsuarioEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_USUARIO_POR_ID", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearUsuario(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<UsuarioEntity?> FindByCorreoAsync(string correo)
        {
            UsuarioEntity? result = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("OBTENER_USUARIO_POR_CORREO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Correo", correo.Trim());

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            result = MapearUsuario(reader);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<bool> ExistsByCorreoAsync(string correo)
        {
            bool existe = false;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("EXISTE_USUARIO_CORREO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Correo", correo.Trim());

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

        public async Task<List<UsuarioEntity>> FindAllAsync()
        {
            var usuarios = new List<UsuarioEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("LISTAR_USUARIOS", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            usuarios.Add(MapearUsuario(reader));
                        }
                    }
                }
            }

            return usuarios;
        }

        public async Task<UsuarioEntity> SaveAsync(UsuarioEntity usuario)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();

                if (usuario.Id == 0)
                {
                    using (SqlCommand cmd = new SqlCommand("INSERTA_USUARIO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                        cmd.Parameters.AddWithValue("@Password", usuario.Password);
                        cmd.Parameters.AddWithValue("@RolId", usuario.RolId);
                        cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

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
                            usuario.Id = Convert.ToInt64(idParam.Value);
                        }
                    }
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("ACTUALIZA_USUARIO", ctx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", usuario.Id);
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                        cmd.Parameters.AddWithValue("@Password", usuario.Password ?? string.Empty);
                        cmd.Parameters.AddWithValue("@RolId", usuario.RolId);
                        cmd.Parameters.AddWithValue("@Activo", usuario.Activo);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }

            return usuario;
        }

        private static UsuarioEntity MapearUsuario(SqlDataReader reader)
        {
            long rolId = Convert.ToInt64(reader["RolId"]);

            return new UsuarioEntity
            {
                Id = Convert.ToInt64(reader["Id"]),
                Nombre = Convert.ToString(reader["Nombre"]) ?? string.Empty,
                Correo = Convert.ToString(reader["Correo"]) ?? string.Empty,
                Password = Convert.ToString(reader["Password"]) ?? string.Empty,
                RolId = rolId,
                Activo = Convert.ToBoolean(reader["Activo"]),
                Rol = new RolEntity
                {
                    Id = rolId,
                    Nombre = Convert.ToString(reader["RolNombre"]) ?? string.Empty
                }
            };
        }
    }
}
