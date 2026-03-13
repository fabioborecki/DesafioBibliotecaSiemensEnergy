import React, { useState } from 'react';
import { api } from '../services/api';
import { useBiblioteca } from '../contexts/BibliotecaContext';

export const FormularioAutor = () => {
  const [nome, setNome] = useState('');
  const { carregarDados } = useBiblioteca();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!nome) return;
    await api.post('/v1/Autores', { nome });
    setNome('');
    await carregarDados();
    alert('Autor cadastrado!');
  };

  return (
    <form onSubmit={handleSubmit} style={{ marginBottom: '10px' }}>
      <input value={nome} onChange={e => setNome(e.target.value)} placeholder="Novo Autor" />
      <button type="submit">Add Autor</button>
    </form>
  );
};
