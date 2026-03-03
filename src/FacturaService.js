import axios from 'axios';

// IMPORTANTE: Este puerto debe ser el mismo que ves en tu Swagger (ej: 7136 o 5001)
const API_URL = 'https://localhost:7136/api/Factura'; 

export const getFacturas = async () => {
    const response = await axios.get(API_URL);
    return response.data;
};

export const procesarRecordatorios = async () => {
    await axios.post(`${API_URL}/procesar-recordatorios`);
};