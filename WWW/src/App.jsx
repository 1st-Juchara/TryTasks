// src/App.jsx
import React, { useState, useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate, useNavigate, useLocation } from 'react-router-dom';
import './App.css';
import Header from './components/Header';
import AuthTab from './components/AuthTab';
import MapTab from './components/MapTab';
import DriversTab from './components/DriversTab';

// Главный компонент с роутингом
function AppContent() {
    const [jwtToken, setJwtToken] = useState('');
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const [userRole, setUserRole] = useState('');
    const [loginData, setLoginData] = useState({ username: '', password: '' });
    const [logs, setLogs] = useState([]);

    const navigate = useNavigate();
    const location = useLocation();

    const addLog = (message) => {
        const timestamp = new Date().toLocaleTimeString();
        setLogs(prev => [...prev, `[${timestamp}] ${message}`]);
    };

    const handleLogin = (token, role) => {
        setJwtToken(token);
        setIsLoggedIn(true);
        setUserRole(role);

        // Перенаправляем в зависимости от роли
        if (role === 'Driver') {
            navigate('/map');
        } else {
            navigate('/drivers');
        }

        addLog(`Пользователь ${loginData.username} вошел как ${role}`);
    };

    const handleLogout = () => {
        setJwtToken('');
        setIsLoggedIn(false);
        setUserRole('');
        setLoginData({ username: '', password: '' });
        navigate('/auth');
        addLog('Выполнен выход из системы');
    };

    // Защищенные роуты - редирект на авторизацию если не залогинен
    if (!isLoggedIn && location.pathname !== '/auth') {
        return <Navigate to="/auth" replace />;
    }

    return (
        <div className="app">
            <Header />

            {isLoggedIn && (
                <div className="tab-navigation">
                    {userRole === 'Driver' ? (
                        <>
                            <button
                                onClick={() => navigate('/map')}
                                className={`tab-btn ${location.pathname === '/map' ? 'active' : ''}`}
                            >
                                🗺️ Моя карта и задачи
                            </button>
                        </>
                    ) : (
                        <>
                            <button
                                onClick={() => navigate('/drivers')}
                                className={`tab-btn ${location.pathname === '/drivers' ? 'active' : ''}`}
                            >
                                👥 Управление водителями
                            </button>
                            <button
                                onClick={() => navigate('/map')}
                                className={`tab-btn ${location.pathname === '/map' ? 'active' : ''}`}
                            >
                                🗺️ Карта и мониторинг
                            </button>
                        </>
                    )}
                    <div className="user-info">
                        <span>{loginData.username} ({userRole})</span>
                        <button onClick={handleLogout} className="logout-btn">
                            Выйти
                        </button>
                    </div>
                </div>
            )}

            <div className="tab-content">
                <Routes>
                    <Route path="/auth" element={
                        <AuthTab
                            loginData={loginData}
                            setLoginData={setLoginData}
                            onLogin={handleLogin}
                            addLog={addLog}
                        />
                    } />

                    <Route path="/map" element={
                        <MapTab
                            jwtToken={jwtToken}
                            userRole={userRole}
                            addLog={addLog}
                            logs={logs}
                            setLogs={setLogs}
                        />
                    } />

                    <Route path="/drivers" element={
                        <DriversTab
                            jwtToken={jwtToken}
                            addLog={addLog}
                            logs={logs}
                            setLogs={setLogs}
                        />
                    } />

                    {/* Редирект с корня */}
                    <Route path="/" element={
                        <Navigate to={isLoggedIn ? (userRole === 'Driver' ? '/map' : '/drivers') : '/auth'} replace />
                    } />
                </Routes>
            </div>
        </div>
    );
}

// Главный App с Router
function App() {
    return (
        <Router>
            <AppContent />
        </Router>
    );
}

export default App;