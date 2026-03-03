using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Monolegal.Domain.Entities
{
    public class Factura
    {
        [BsonId] //  llave primaria
        public string Id { get; private set; }

        public string ClienteNombre { get; private set; }

        public string Estado { get; private set; }

        public decimal Monto { get; private set; }

        // NUEVO
        public string Email { get; private set; }

        // constructor para recibir el email
        public Factura(string clienteNombre, decimal monto, string email)
        {
            Id = Guid.NewGuid().ToString();
            ClienteNombre = clienteNombre;
            Monto = monto;
            Email = email;
            
            Estado = "primerrecordatorio";
        }

        public void CambiarEstado(string nuevoEstado)
        {
            Estado = nuevoEstado;
        }
    }
}