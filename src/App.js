import React, { useEffect, useState } from 'react';
import { getFacturas, procesarRecordatorios } from './FacturaService';

function App() {
  const [facturas, setFacturas] = useState([]);
  const [mensaje, setMensaje] = useState(""); // Nuevo: para mostrar el aviso de envío

  const cargarDatos = async () => {
    const data = await getFacturas();
    setFacturas(data);
  };

  useEffect(() => {
    cargarDatos();
  }, []);

  const ejecutarProceso = async () => {
    setMensaje("⏳ Procesando facturas y enviando correos...");
    try {
      await procesarRecordatorios();
      setMensaje("✅ ¡Correos enviados y base de datos actualizada!");
      await cargarDatos();
      // El mensaje desaparece después de 5 segundos
      setTimeout(() => setMensaje(""), 5000);
    } catch (error) {
      setMensaje("❌ Error al conectar con el servidor.");
    }
  };

  return (
    <div style={{ padding: '40px', fontFamily: 'Arial, sans-serif', maxWidth: '900px', margin: 'auto' }}>
      <header style={{ textAlign: 'center', marginBottom: '30px' }}>
        <h1>Panel de Gestión Monolegal</h1>
        <p>Sistema automático de cobro y recordatorios</p>
      </header>

      {/* Alerta Visual */}
      {mensaje && (
        <div style={{
          padding: '15px',
          backgroundColor: mensaje.includes('✅') ? '#d4edda' : '#fff3cd',
          color: mensaje.includes('✅') ? '#155724' : '#856404',
          borderRadius: '5px',
          marginBottom: '20px',
          textAlign: 'center',
          fontWeight: 'bold',
          border: '1px solid'
        }}>
          {mensaje}
        </div>
      )}

      <button 
        onClick={ejecutarProceso}
        style={{
          backgroundColor: '#007bff',
          color: 'white',
          padding: '12px 24px',
          fontSize: '16px',
          border: 'none',
          borderRadius: '5px',
          cursor: 'pointer',
          width: '100%',
          marginBottom: '30px',
          boxShadow: '0 4px 6px rgba(0,0,0,0.1)'
        }}
      >
        🚀 Ejecutar Ciclo de Facturación (Enviar Emails)
      </button>

      <table style={{ width: '100%', borderCollapse: 'collapse', boxShadow: '0 2px 15px rgba(0,0,0,0.1)' }}>
        <thead>
          <tr style={{ backgroundColor: '#343a40', color: 'white' }}>
            <th style={{ padding: '15px' }}>Cliente</th>
            <th style={{ padding: '15px' }}>Email</th>
            <th style={{ padding: '15px' }}>Monto</th>
            <th style={{ padding: '15px' }}>Estado Actual</th>
          </tr>
        </thead>
        <tbody>
          {facturas.map((f) => (
            <tr key={f.id} style={{ borderBottom: '1px solid #ddd', textAlign: 'center' }}>
              <td style={{ padding: '12px' }}>{f.clienteNombre}</td>
              <td style={{ padding: '12px' }}>{f.email}</td>
              <td style={{ padding: '12px' }}>${f.monto.toLocaleString()}</td>
              <td style={{ padding: '12px' }}>
                <span style={{
                  padding: '6px 12px',
                  borderRadius: '20px',
                  fontSize: '13px',
                  fontWeight: 'bold',
                  backgroundColor: f.estado === 'desactivado' ? '#f8d7da' : '#d1ecf1',
                  color: f.estado === 'desactivado' ? '#721c24' : '#0c5460'
                }}>
                  {f.estado.toUpperCase()}
                </span>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default App;