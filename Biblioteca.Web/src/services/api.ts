import axios from 'axios';

export const api = axios.create({
  baseURL: 'http://localhost:5213' 
});

api.interceptors.response.use(
  response => response,
  error => {
    if (error.response) {
    
      console.error(`Erro ${error.response.status}: `, error.response.data);
      
      if (error.response.status === 400) {
        alert('Dados inválidos. Verifique os campos.');
      }
    }
    return Promise.reject(error);
  }
);
