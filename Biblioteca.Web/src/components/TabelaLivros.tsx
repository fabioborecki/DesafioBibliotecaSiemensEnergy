import React, { useEffect } from 'react';
import { useBiblioteca } from '../contexts/BibliotecaContext';

export const TabelaLivros = () => {
  const { livros, carregarDados } = useBiblioteca();

  useEffect(() => {
    carregarDados();
  }, []);

  return (
    <div>
      <h3>Lista de Livros</h3>
      <table border={1} style={{ width: '100%', textAlign: 'left', marginTop: '10px' }}>
        <thead>
          <tr>
            <th>Título</th>
            <th>Autor</th>
            <th>Gênero</th>
          </tr>
        </thead>
        <tbody>
          {livros.length > 0 ? (
            livros.map((livro) => (
              <tr key={livro.id}>
                <td>{livro.titulo}</td>
                <td>{livro.autorNome}</td>
                <td>{livro.generoNome}</td>
              </tr>
            ))
          ) : (
            <tr>
              <td colSpan={3} style={{ textAlign: 'center' }}>Nenhum livro encontrado.</td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
};
