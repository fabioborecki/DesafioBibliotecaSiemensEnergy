import React, { createContext, useContext, useState, ReactNode } from 'react';
import { api } from '../services/api';

interface BibliotecaContextData {
  livros: any[];
  autores: any[];
  generos: any[];
  carregarDados: () => Promise<void>;
  adicionarLivro: (livro: any) => Promise<void>;
}

const BibliotecaContext = createContext<BibliotecaContextData>({} as BibliotecaContextData);

export const BibliotecaProvider = ({ children }: { children: ReactNode }) => {
  const [livros, setLivros] = useState([]);
  const [autores, setAutores] = useState([]);
  const [generos, setGeneros] = useState([]);

  const carregarDados = async () => {
    try {
        const [resLivros, resAutores, resGeneros] = await Promise.all([
          api.get('/v1/Livros'),
          api.get('/v1/Autores'),
          api.get('/v1/Generos')
        ]);
        setLivros(resLivros.data);
        setAutores(resAutores.data);
        setGeneros(resGeneros.data);
    } catch (err) { console.error("Erro ao carregar dados", err); }
  };

  const adicionarLivro = async (livro: any) => {
    await api.post('/v1/Livros', livro);
    await carregarDados();
  };

  return (
    <BibliotecaContext.Provider value={{ livros, autores, generos, carregarDados, adicionarLivro }}>
      {children}
    </BibliotecaContext.Provider>
  );
};

export const useBiblioteca = () => useContext(BibliotecaContext);
