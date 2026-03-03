using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using Monolegal.Application.Interfaces;
using Monolegal.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace Monolegal.Infrastructure.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly IMongoCollection<Factura> _facturas;

        public FacturaService(IMongoClient mongoClient, IConfiguration configuration)
        {
            // se lee el nombre de la base de datos desde el appsettings.json
            var databaseName = configuration.GetValue<string>("DatabaseName");
            var database = mongoClient.GetDatabase(databaseName);
            _facturas = database.GetCollection<Factura>("Facturas");
        }

        public async Task<Factura> CrearFactura(string clienteNombre, decimal monto, string email)
        {
            var factura = new Factura(clienteNombre, monto, email);
            await _facturas.InsertOneAsync(factura);
            return factura;
        }

        public async Task<List<Factura>> ObtenerTodas()
        {
            return await _facturas.Find(_ => true).ToListAsync();
        }

        public async Task CambiarEstado(string id, string nuevoEstado)
        {
            var filter = Builders<Factura>.Filter.Eq(f => f.Id, id);
            var update = Builders<Factura>.Update.Set(f => f.Estado, nuevoEstado);
            await _facturas.UpdateOneAsync(filter, update);
        }

        // --- LÓGICA PRINCIPAL DE LA PRUEBA TÉCNICA ---
        public async Task ProcesarRecordatoriosAsync()
        {
            // 1. Extraer facturas en los estados requeridos
            var pendientes = await _facturas.Find(f =>
                f.Estado == "primerrecordatorio" || f.Estado == "segundorecordatorio").ToListAsync();

            foreach (var factura in pendientes)
            {
                string estadoAnterior = factura.Estado;
                string proximoEstado = (estadoAnterior == "primerrecordatorio")
                    ? "segundorecordatorio"
                    : "desactivado";

                // Enviar email según el estado
                EnviarEmailSimulado(factura.Email, estadoAnterior, proximoEstado);

                //  Actualizar en Base de Datos
                await CambiarEstado(factura.Id, proximoEstado);
            }
        }

      
        private void EnviarEmailSimulado(string email, string estadoOrigen, string estadoDestino)
        {
            string asunto = "Notificación de Estado de Factura - Monolegal";
            string cuerpo = "";

            if (estadoOrigen == "primerrecordatorio")
            {
                cuerpo = $"Su factura ha pasado a: {estadoDestino}. (Segundo aviso)";
            }
            else if (estadoOrigen == "segundorecordatorio")
            {
                cuerpo = $"Su factura va a ser: {estadoDestino}. Por favor regularice su situación.";
            }

            
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"ENVIANDO EMAIL A: {email}");
            Console.WriteLine($"ASUNTO: {asunto}");
            Console.WriteLine($"MENSAJE: {cuerpo}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}