using CompuAccesorios.Data;
using CompuAccesorios.Models.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CompuAccesorios.Repositories
{
    public class MovimientoInventarioRepository : IMovimientoInventarioRepository
    {
        private readonly ConexionBD _conexion;

        public MovimientoInventarioRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<MovimientoInventarioEntity> SaveAsync(MovimientoInventarioEntity movimiento)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERTA_MOVIMIENTO_INVENTARIO", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductoId", movimiento.ProductoId);
                    cmd.Parameters.AddWithValue("@UsuarioId", movimiento.UsuarioId.HasValue ? movimiento.UsuarioId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tipo", movimiento.Tipo);
                    cmd.Parameters.AddWithValue("@Cantidad", movimiento.Cantidad);
                    cmd.Parameters.AddWithValue("@Motivo", movimiento.Motivo);
                    cmd.Parameters.AddWithValue("@Fecha", movimiento.Fecha);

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
                        movimiento.Id = Convert.ToInt64(idParam.Value);
                    }
                }
            }

            return movimiento;
        }
    }
}
