import { useEffect } from 'react';
import { Routes, Route, Link } from 'react-router-dom';
import { useBiblioteca } from './contexts/BibliotecaContext';
import { TabelaLivros } from './components/TabelaLivros';
import { FormularioLivro } from './components/FormularioLivro';
import { FormularioAutor } from './components/FormularioAutor';
import { FormularioGenero } from './components/FormularioGenero';

function Home() {
  return (
    <div style={{ textAlign: 'center', marginTop: '50px' }}>
      <h2>Sistema de Gestão de Biblioteca</h2>
      <p>Selecione "Gerenciar Livros" no menu acima para começar.</p>
    </div>
  );
}

function LivrosPage() {
  const { carregarDados } = useBiblioteca();
  
  useEffect(() => { 
    carregarDados(); 
  }, []);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '30px' }}>
      <section style={{ padding: '20px', border: '1px solid #eee', borderRadius: '12px', backgroundColor: '#fdfdfd' }}>
        <h4 style={{ marginTop: 0 }}>1. Cadastrar Auxiliares</h4>
        <div style={{ display: 'flex', gap: '20px', flexWrap: 'wrap' }}>
          <FormularioAutor />
          <FormularioGenero />
        </div>
        <p style={{ fontSize: '0.85rem', color: '#666' }}>* Cadastre primeiro o autor e o gênero para que apareçam no livro.</p>
      </section>

      <section style={{ padding: '20px', border: '2px solid #007bff', borderRadius: '12px' }}>
        <h4 style={{ marginTop: 0 }}>2. Cadastrar Novo Livro</h4>
        <FormularioLivro />
      </section>

      <section>
        <TabelaLivros />
      </section>
    </div>
  );
}

export default function App() {
  return (
    <div style={{ padding: '20px', maxWidth: '900px', margin: '0 auto', fontFamily: 'sans-serif' }}>
      <nav style={{ 
        marginBottom: '30px', 
        padding: '15px', 
        borderBottom: '1px solid #eee',
        display: 'flex',
        gap: '20px'
      }}>
        <Link to="/" style={{ fontWeight: 'bold', textDecoration: 'none', color: '#333' }}>Início</Link>
        <Link to="/livros" style={{ fontWeight: 'bold', textDecoration: 'none', color: '#007bff' }}>Gerenciar Livros</Link>
      </nav>

      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/livros" element={<LivrosPage />} />
      </Routes>
    </div>
  );
}