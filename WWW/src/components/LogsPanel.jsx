// src/components/LogsPanel.jsx
import React from 'react';

const LogsPanel = ({ logs, setLogs }) => {
    const clearLogs = () => {
        setLogs([]);
    };

    return (
        <div className="panel logs-panel">
            <h2>Логи системы ({logs.length})</h2>
            <div className="logs-header">
                <button onClick={clearLogs} className="clear-logs-btn">
                    Очистить логи
                </button>
            </div>
            <div className="logs-container">
                {logs.length === 0 ? (
                    <p>Логи отсутствуют</p>
                ) : (
                    logs.map((log, index) => (
                        <div key={index} className="log-entry">
                            {log}
                        </div>
                    ))
                )}
            </div>
        </div>
    );
};

export default LogsPanel;