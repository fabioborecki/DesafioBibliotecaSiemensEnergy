import React, { useState } from 'react';
import { api } from '../services/api';
import { useBiblioteca } from '../contexts/BibliotecaContext';

export const FormularioGenero = () => {
  const [nome, setNome] = useState('');
  const { carregarDados } = useBiblioteca();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!nome) return;
    await api.post('/v1/Generos', { nome });
    setNome('');
    await carregarDados(); 
    alert('Gênero cadastrado!');
  };

  return (
    <form onSubmit={handleSubmit} style={{ marginBottom: '10px' }}>
      <input value={nome} onChange={e => setNome(e.target.value)} placeholder="Novo Gênero" />
      <button type="submit">Add Gênero</button>
    </form>
  );
};
