import { BrowserRouter as Router, Routes, Route, Link } from 'react-router-dom'
import Users from './pages/Users'
import Places from './pages/Places'
import Applications from './pages/Applications'
import Subscriptions from './pages/Subscriptions'
import Invoices from './pages/Invoices'
import './App.css'

function App() {
  return (
    <Router
      future={{
        v7_startTransition: true,
        v7_relativeSplatPath: true,
      }}
    >
      <div className="app">
        <nav className="navbar">
          <div className="nav-container">
            <Link to="/" className="nav-logo">
              <h1>Subma</h1>
            </Link>
            <div className="nav-links">
              <Link to="/users" className="nav-link">Пользователи</Link>
              <Link to="/places" className="nav-link">Пиццерии</Link>
              <Link to="/applications" className="nav-link">Приложения</Link>
              <Link to="/subscriptions" className="nav-link">Подписки</Link>
              <Link to="/invoices" className="nav-link">Счета</Link>
            </div>
          </div>
        </nav>

        <main className="main-content">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/users" element={<Users />} />
            <Route path="/places" element={<Places />} />
            <Route path="/applications" element={<Applications />} />
            <Route path="/subscriptions" element={<Subscriptions />} />
            <Route path="/invoices" element={<Invoices />} />
          </Routes>
        </main>
      </div>
    </Router>
  )
}

function Dashboard() {
  return (
    <div className="dashboard">
      <h2>Добро пожаловать в Subma</h2>
      <p>Система управления подписками, пиццериями и счетами</p>
      <div className="dashboard-cards">
        <Link to="/users" className="dashboard-card">
          <h3>Пользователи</h3>
          <p>Управление пользователями системы</p>
        </Link>
        <Link to="/places" className="dashboard-card">
          <h3>Пиццерии</h3>
          <p>Управление пиццериями</p>
        </Link>
        <Link to="/applications" className="dashboard-card">
          <h3>Приложения</h3>
          <p>Управление приложениями</p>
        </Link>
        <Link to="/subscriptions" className="dashboard-card">
          <h3>Подписки</h3>
          <p>Управление подписками</p>
        </Link>
        <Link to="/invoices" className="dashboard-card">
          <h3>Счета</h3>
          <p>Управление счетами</p>
        </Link>
      </div>
    </div>
  )
}

export default App

