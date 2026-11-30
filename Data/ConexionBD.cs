using Microsoft.Data.SqlClient;

namespace CompuAccesorios.Data
{
    public class ConexionBD
    {
        private readonly string _cnn;
        
        public ConexionBD(IConfiguration configuration)
        {
            _cnn = configuration.GetConnectionString("CompuAccesoriosBD") ?? throw new InvalidOperationException("No se encontró la cadena 'CompuAccesoriosBD'.");
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cnn);
        }
    }
}
