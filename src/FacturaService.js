import axios from 'axios';


const API_URL = 'https://localhost:7136/api/Factura'; 

export const getFacturas = async () => {
    const response = await axios.get(API_URL);
    return response.data;
};

export const procesarRecordatorios = async () => {
    await axios.post(`${API_URL}/procesar-recordatorios`);

};
