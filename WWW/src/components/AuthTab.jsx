// src/components/AuthTab.jsx
import React, { useState } from 'react';

const AuthTab = ({ loginData, setLoginData, onLogin, addLog }) => {
    const [loading, setLoading] = useState(false);

    const handleLogin = async () => {
        if (!loginData.username || !loginData.password) {
            addLog('Введите имя пользователя и пароль');
            return;
        }

        try {
            setLoading(true);
            const response = await fetch('http://localhost:5000/Auth/login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    UserName: loginData.username,
                    Password: loginData.password
                })
            });

            if (response.ok) {
                const token = await response.text();

                // Получаем информацию о пользователе для определения роли
                const roleResponse = await fetch('http://localhost:5000/Auth/get_account_role?required_role=Operator', {
                    method: 'POST',
                    headers: {
                        'Authorization': `Bearer ${token}`,
                    },
                });

                const role = roleResponse.ok ? 'Operator' : 'Driver';

                onLogin(token, role);
                addLog(`Успешный вход. Роль: ${role}`);
            } else {
                const error = await response.text();
                addLog(`Ошибка входа: ${error}`);
            }
        } catch (error) {
            addLog(`Ошибка при входе: ${error}`);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="panel auth-panel">
            <h2>🔐 Авторизация</h2>
            <div className="auth-form">
                <div className="form-group">
                    <label>Имя пользователя</label>
                    <input
                        type="text"
                        value={loginData.username}
                        onChange={(e) => setLoginData({...loginData, username: e.target.value})}
                        placeholder="Введите имя пользователя"
                        disabled={loading}
                    />
                </div>
                <div className="form-group">
                    <label>Пароль</label>
                    <input
                        type="password"
                        value={loginData.password}
                        onChange={(e) => setLoginData({...loginData, password: e.target.value})}
                        placeholder="Введите пароль"
                        disabled={loading}
                    />
                </div>
                <button
                    onClick={handleLogin}
                    disabled={loading}
                    className="login-btn"
                >
                    {loading ? 'Вход...' : 'Войти в систему'}
                </button>

                <div className="auth-hint">
                    <p>Тестовые учетные данные:</p>
                    <ul>
                        <li><strong>Водитель:</strong> driver1 / password1</li>
                        <li><strong>Оператор:</strong> operator1 / password1</li>
                    </ul>
                </div>
            </div>
        </div>
    );
};

export default AuthTab;