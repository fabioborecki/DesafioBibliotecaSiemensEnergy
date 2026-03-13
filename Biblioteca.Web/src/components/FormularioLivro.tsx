import React, { useState } from 'react';
import { useBiblioteca } from '../contexts/BibliotecaContext';

export const FormularioLivro = () => {
  const { autores, generos, adicionarLivro } = useBiblioteca();
  const [titulo, setTitulo] = useState('');
  const [autorId, setAutorId] = useState('');
  const [generoId, setGeneroId] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    // debug para conferir o que foi capturado
    console.log("DEBUG - Dados no State antes de enviar:", { 
      titulo, 
      autorId, 
      generoId,
      tipoAutor: typeof autorId 
    });

    if (!titulo.trim() || !autorId || !generoId) {
      alert('Por favor, preencha o título e selecione as opções!');
      return;
    }

    try {
      await adicionarLivro({ 
        titulo: titulo.trim(), 
        autorId: Number(autorId), 
        generoId: Number(generoId) 
      });
      
      setTitulo('');
      setAutorId('');
      setGeneroId('');
      alert('Livro cadastrado com sucesso!');
    } catch (err) {
      console.error("Erro no cadastro:", err);
      alert('Erro técnico ao salvar. Olhe o console.');
    }
  };

  return (
    <form onSubmit={handleSubmit} style={{ display: 'flex', gap: '10px', flexWrap: 'wrap', alignItems: 'center' }}>
      <input 
        placeholder="Título do Livro" 
        value={titulo} 
        onChange={(e) => setTitulo(e.target.value)} 
        style={{ padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }} 
      />

      <select 
        value={autorId} 
        onChange={(e) => {
            console.log("Evento onChange disparado - Autor:", e.target.value);
            setAutorId(e.target.value);
        }} 
        style={{ padding: '8px', borderRadius: '4px' }}
      >
        <option value="">Selecione o Autor</option>
        {autores && autores.map((a: any) => {
          const id = a.id ?? a.Id ?? a.ID;
          const nome = a.nome ?? a.Nome;
          return <option key={id} value={id}>{nome}</option>;
        })}
      </select>

      <select 
        value={generoId} 
        onChange={(e) => {
            console.log("Evento onChange disparado - Gênero:", e.target.value);
            setGeneroId(e.target.value);
        }}
        style={{ padding: '8px', borderRadius: '4px' }}
      >
        <option value="">Selecione o Gênero</option>
        {generos && generos.map((g: any) => {
          const id = g.id ?? g.Id ?? g.ID;
          const nome = g.nome ?? g.Nome;
          return <option key={id} value={id}>{nome}</option>;
        })}
      </select>

      <button type="submit" style={{ 
        cursor: 'pointer', 
        padding: '8px 20px', 
        backgroundColor: '#007bff', 
        color: 'white', 
        border: 'none', 
        borderRadius: '4px' 
      }}>
        Cadastrar Livro
      </button>
    </form>
  );
};