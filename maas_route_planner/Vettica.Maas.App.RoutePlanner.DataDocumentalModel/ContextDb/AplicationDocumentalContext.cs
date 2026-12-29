using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;

namespace Vettica.Maas.App.RoutePlanner.DataDocumentalModel.ContextDb
{
    public class AplicationDocumentalContext
    {
        private readonly IMongoDatabase _database;
        private readonly ConnectionStrings _connectionStringSettings;

        public AplicationDocumentalContext(ConnectionStrings connectionStringSettings)
        {
            this._connectionStringSettings = connectionStringSettings;
           
            string certificatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", _connectionStringSettings.TlsCertificatePath);            

            if (!File.Exists(certificatePath))
            {
                throw new FileNotFoundException($"El certificado TLS no se encontró en la ruta: {certificatePath}");
            }
            var certificate = new X509Certificate2(certificatePath);
            var settings = MongoClientSettings.FromConnectionString(connectionStringSettings.DefaultConnectionDocumental);

            settings.SslSettings = new SslSettings
            {
                ServerCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            try
            {
                var client = new MongoClient(settings);
                _database = client.GetDatabase(connectionStringSettings.DocumentalDataBaseName);
            }
            catch (MongoConnectionException ex)
            {
                Console.WriteLine($"Error de conexión a MongoDB: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }

        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
    }
}
