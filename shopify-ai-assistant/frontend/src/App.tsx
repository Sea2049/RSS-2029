import { BrowserRouter as Router, Routes, Route, Link } from 'react-router-dom';
import Dashboard from './pages/Dashboard';
import Recommendations from './pages/Recommendations';
import History from './pages/History';
import ListingWorkflow from './pages/ListingWorkflow';
import './App.css';

// Layout component with navigation
const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  return (
    <div className="app">
      <nav className="navbar">
        <div className="navbar-brand">
          <Link to="/">Shopify AI 助手</Link>
        </div>
        <ul className="navbar-nav">
          <li>
            <Link to="/">Dashboard</Link>
          </li>
          <li>
            <Link to="/recommendations">选品推荐</Link>
          </li>
          <li>
            <Link to="/history">发布历史</Link>
          </li>
        </ul>
      </nav>
      <main className="main-content">
        {children}
      </main>
    </div>
  );
};

function App() {
  return (
    <Router>
      <Layout>
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/recommendations" element={<Recommendations />} />
          <Route path="/history" element={<History />} />
          <Route path="/listing" element={<ListingWorkflow />} />
        </Routes>
      </Layout>
    </Router>
  );
}

export default App;
