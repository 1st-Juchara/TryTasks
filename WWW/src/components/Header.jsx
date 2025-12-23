// src/components/Header.jsx
import React from 'react';

const Header = () => {
    return (
        <header className="app-header">
            <div className="logo-container">
                <svg className="logo" viewBox="0 0 100 100" width="40" height="40">
                    {/* Простой векторный логотип - стилизованная машина/дорога */}
                    <defs>
                        <linearGradient id="gradient" x1="0%" y1="0%" x2="100%" y2="100%">
                            <stop offset="0%" stopColor="#007bff" />
                            <stop offset="100%" stopColor="#0056b3" />
                        </linearGradient>
                    </defs>

                    {/* Фон */}
                    <circle cx="50" cy="50" r="45" fill="url(#gradient)" />

                    {/* Дорога */}
                    <path d="M20,60 L80,60" stroke="#AAAAAA" strokeWidth="18" strokeLinecap="round" />
                    <path d="M20,60 L80,60" stroke="#dee2e6" strokeWidth="4" strokeLinecap="round" strokeDasharray="5,5" />

                    {/* Машина */}
                    <rect x="40" y="45" width="20" height="10" rx="2" fill="#ddddff" />
                    <circle cx="40" cy="60" r="5" fill="#343a40" />
                    <circle cx="60" cy="60" r="5" fill="#343a40" />
                    <rect x="30" y="50" width="40" height="6" rx="1" fill="#88ff88"/>
                </svg>

                <div className="logo-text">
                    <h1>DriveControl</h1>
                    <p className="tagline">Управление транспортными средствами</p>
                </div>
            </div>
        </header>
    );
};

export default Header;