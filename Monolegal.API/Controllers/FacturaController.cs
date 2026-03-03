using Microsoft.AspNetCore.Mvc;
using Monolegal.Application.Interfaces;
using Monolegal.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Monolegal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _facturaService;

        public FacturaController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(string clienteNombre, decimal monto, string email)
        {
            // 
            var factura = await _facturaService.CrearFactura(clienteNombre, monto, email);
            return Ok(factura);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> CambiarEstado(string id, string nuevoEstado)
        {
            await _facturaService.CambiarEstado(id, nuevoEstado);
            return Ok("Estado actualizado exitosamente");
        }

        // NUEVO: Este endpoint permite ver todas las facturas  interfaz de Angular
        [HttpGet]
        public async Task<ActionResult<List<Factura>>> ObtenerTodas()
        {
            var facturas = await _facturaService.ObtenerTodas();
            return Ok(facturas);
        }

        //  que procesa los correos y estados
        [HttpPost("procesar-recordatorios")]
        public async Task<IActionResult> ProcesarRecordatorios()
        {
            await _facturaService.ProcesarRecordatoriosAsync();
            return Ok("Proceso de recordatorios y envío de correos finalizado.");
        }
    }
}