import { BrowserRouter as Router, Routes, Route, Link, useLocation } from 'react-router-dom';
import Dashboard from './pages/Dashboard';
import Recommendations from './pages/Recommendations';
import History from './pages/History';
import ListingWorkflow from './pages/ListingWorkflow';
import './App.css';

// Navigation link component with aria-current support
const NavLink: React.FC<{ to: string; children: React.ReactNode }> = ({ to, children }) => {
  const location = useLocation();
  const isActive = location.pathname === to;
  
  return (
    <Link 
      to={to} 
      aria-current={isActive ? 'page' : undefined}
      className={isActive ? 'active' : ''}
    >
      {children}
    </Link>
  );
};

// Layout component with navigation
const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  return (
    <div className="app">
      <nav className="navbar" role="navigation" aria-label="主导航">
        <div className="navbar-brand">
          <Link to="/">Shopify AI 助手</Link>
        </div>
        <ul className="navbar-nav" role="menubar">
          <li role="none">
            <NavLink to="/">Dashboard</NavLink>
          </li>
          <li role="none">
            <NavLink to="/recommendations">选品推荐</NavLink>
          </li>
          <li role="none">
            <NavLink to="/history">发布历史</NavLink>
          </li>
        </ul>
      </nav>
      <main className="main-content" role="main">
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
