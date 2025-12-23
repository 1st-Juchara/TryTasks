// src/components/DriversTab.jsx
import React, { useState, useEffect } from 'react';
import DriversPanel from './DriversPanel';
import LogsPanel from './LogsPanel';

const DriversTab = ({ jwtToken, addLog, logs, setLogs }) => {
    const [isOperator, setIsOperator] = useState(false);

    useEffect(() => {
        const checkOperatorRole = async () => {
            if (!jwtToken) return;

            try {
                const response = await fetch('http://localhost:5000/Auth/get_account_role?required_role=Operator', {
                    method: 'POST',
                    headers: { 'Authorization': `Bearer ${jwtToken}` },
                });

                if (response.ok) {
                    setIsOperator(true);
                    addLog('Доступ к панели оператора подтвержден');
                } else {
                    setIsOperator(false);
                    addLog('Доступ запрещен: требуется роль оператора');
                }
            } catch (error) {
                setIsOperator(false);
                addLog(`Ошибка проверки роли: ${error}`);
            }
        };

        checkOperatorRole();
    }, [jwtToken]);

    if (!isOperator) {
        return (
            <div className="panel access-denied-panel">
                <h2>🚫 Доступ запрещен</h2>
                <p>Для доступа к этой панели требуется роль оператора.</p>
                <p>Текущий пользователь не имеет необходимых прав.</p>
            </div>
        );
    }

    return (
        <div className="drivers-tab">
            <div className="drivers-main">
                <DriversPanel
                    jwtToken={jwtToken}
                    addLog={addLog}
                    isLoggedIn={true}
                />
            </div>

            <div className="logs-sidebar">
                <LogsPanel
                    logs={logs}
                    setLogs={setLogs}
                />
            </div>
        </div>
    );
};

export default DriversTab;