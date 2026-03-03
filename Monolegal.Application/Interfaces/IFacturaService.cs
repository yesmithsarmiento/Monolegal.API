using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Monolegal.Domain.Entities;

namespace Monolegal.Application.Interfaces
{
    public interface IFacturaService
    {
        
        Task<Factura> CrearFactura(string clienteNombre, decimal monto, string email);

        
        Task CambiarEstado(string id, string nuevoEstado);

        
        Task<List<Factura>> ObtenerTodas();

        // Nuevo: El proceso automático que pide el reto
        Task ProcesarRecordatoriosAsync();
    }
}