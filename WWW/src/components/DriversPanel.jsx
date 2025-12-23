// Обновленный DriversPanel.jsx - исправляем имена классов
import React, { useState, useEffect } from 'react';

const DriversPanel = ({ jwtToken, addLog, isLoggedIn }) => {
    const [drivers, setDrivers] = useState([]);
    const [loading, setLoading] = useState(false);
    const [isOperator, setIsOperator] = useState(false);
    const [sortField, setSortField] = useState('id');
    const [sortDirection, setSortDirection] = useState('asc');
    const [filterState, setFilterState] = useState('');
    const [searchId, setSearchId] = useState('');
    const [viewMode, setViewMode] = useState('table');

    // Проверка роли оператора
    const checkOperatorRole = async () => {
        if (!jwtToken) {
            setIsOperator(false);
            return;
        }

        try {
            const response = await fetch('http://localhost:5000/Auth/get_account_role?required_role=Operator', {
                method: 'POST',
                headers: {
                    'Authorization': `Bearer ${jwtToken}`,
                },
            });

            if (response.ok) {
                setIsOperator(true);
                addLog('Роль оператора подтверждена');
            } else {
                setIsOperator(false);
                const error = await response.text();
                addLog(`Доступ запрещен: ${error}`);
            }
        } catch (error) {
            setIsOperator(false);
            addLog(`Ошибка проверки роли: ${error}`);
        }
    };

    // Получение списка водителей
    const fetchDrivers = async () => {
        if (!jwtToken || !isOperator) {
            addLog('Требуется авторизация и роль оператора');
            return;
        }

        try {
            setLoading(true);
            const response = await fetch('http://localhost:5000/Operator/get_drivers', {
                headers: {
                    'Authorization': `Bearer ${jwtToken}`
                }
            });

            if (response.ok) {
                const driversData = await response.json();
                setDrivers(driversData);
                addLog(`Загружено ${driversData.length} водителей`);
            } else {
                const error = await response.text();
                addLog(`Ошибка получения водителей: ${error}`);
                setDrivers([]);
            }
        } catch (error) {
            addLog(`Ошибка при загрузке водителей: ${error}`);
            setDrivers([]);
        } finally {
            setLoading(false);
        }
    };

    // Преобразование ID состояния в название
    const getStateName = (stateId) => {
        const states = {
            1: 'Отсутствует',
            2: 'Ожидает',
            3: 'В пути',
            4: 'В работе'
        };
        return states[stateId] || `Неизвестно (${stateId})`;
    };

    // Цвет состояния для карточек
    const getStateColor = (stateId) => {
        const colors = {
            1: '#6c757d',
            2: '#17a2b8',
            3: '#ffc107',
            4: '#28a745'
        };
        return colors[stateId] || '#6c757d';
    };

    // Сортировка данных
    const getSortedData = () => {
        if (!drivers.length || viewMode === 'cards') return drivers;

        return [...drivers].sort((a, b) => {
            let aValue = a[sortField];
            let bValue = b[sortField];

            if (typeof aValue === 'string') {
                aValue = aValue.toLowerCase();
                bValue = bValue.toLowerCase();
            }

            if (aValue < bValue) return sortDirection === 'asc' ? -1 : 1;
            if (aValue > bValue) return sortDirection === 'asc' ? 1 : -1;
            return 0;
        });
    };

    // Фильтрация данных
    const getFilteredData = () => {
        let filtered = getSortedData();

        if (filterState) {
            filtered = filtered.filter(driver =>
                driver.stateId.toString() === filterState
            );
        }

        if (searchId) {
            filtered = filtered.filter(driver =>
                driver.id.toString().includes(searchId)
            );
        }

        return filtered;
    };

    // Обработчик сортировки
    const handleSort = (field) => {
        if (sortField === field) {
            setSortDirection(sortDirection === 'asc' ? 'desc' : 'asc');
        } else {
            setSortField(field);
            setSortDirection('asc');
        }
    };

    // Иконка сортировки
    const getSortIcon = (field) => {
        if (sortField !== field) return '↕️';
        return sortDirection === 'asc' ? '↑' : '↓';
    };

    // Рассчет статистики
    const calculateStats = () => {
        if (!drivers.length) return null;

        const totalDrivers = drivers.length;
        const activeDrivers = drivers.filter(d => d.stateId !== 1).length;
        const totalCompleted = drivers.reduce((sum, d) => sum + d.totalWorkTasksCompleted, 0);
        const totalRuined = drivers.reduce((sum, d) => sum + d.totalWorkTasksRuined, 0);
        const successRate = totalCompleted + totalRuined > 0
            ? ((totalCompleted / (totalCompleted + totalRuined)) * 100).toFixed(1)
            : 0;

        return {
            totalDrivers,
            activeDrivers,
            totalCompleted,
            totalRuined,
            successRate
        };
    };

    // Расчет успешности для водителя
    const calculateDriverSuccess = (driver) => {
        const totalTasks = driver.totalWorkTasksCompleted + driver.totalWorkTasksRuined;
        return totalTasks > 0
            ? ((driver.totalWorkTasksCompleted / totalTasks) * 100).toFixed(1)
            : 0;
    };

    // Загрузка данных при наличии прав
    useEffect(() => {
        if (isLoggedIn && jwtToken) {
            checkOperatorRole();
        }
    }, [isLoggedIn, jwtToken]);

    // Загрузка водителей при подтверждении роли
    useEffect(() => {
        if (isOperator) {
            fetchDrivers();
        }
    }, [isOperator]);

    const filteredDrivers = getFilteredData();
    const stats = calculateStats();

    // Рендер карточек водителей
    const renderDriverCards = () => {
        if (filteredDrivers.length === 0) {
            return (
                <div className="no-data">
                    <p>Нет данных для отображения</p>
                </div>
            );
        }

        return (
            <div className="driver-cards-grid">
                {filteredDrivers.map(driver => {
                    const successRate = calculateDriverSuccess(driver);
                    const stateColor = getStateColor(driver.stateId);
                    const stateName = getStateName(driver.stateId);

                    return (
                        <div key={driver.id} className="driver-card" style={{ borderLeft: `4px solid ${stateColor}` }}>
                            <div className="card-header">
                                <div className="driver-id">Водитель #{driver.id}</div>
                                <div className="driver-status" style={{ backgroundColor: stateColor }}>
                                    {stateName}
                                </div>
                            </div>

                            <div className="card-body">
                                <div className="card-info">
                                    <div className="info-item">
                                        <span className="info-label">Текущий пункт:</span>
                                        <span className="info-value">#{driver.crossroadId}</span>
                                    </div>
                                    <div className="info-item">
                                        <span className="info-label">Выполнено задач:</span>
                                        <span className="info-value completed">{driver.totalWorkTasksCompleted}</span>
                                    </div>
                                    <div className="info-item">
                                        <span className="info-label">Отменено задач:</span>
                                        <span className="info-value ruined">{driver.totalWorkTasksRuined}</span>
                                    </div>
                                    <div className="info-item">
                                        <span className="info-label">Отработано смен:</span>
                                        <span className="info-value">{driver.totalShifts}</span>
                                    </div>
                                </div>

                                <div className="success-container">
                                    <div className="success-label">Успешность:</div>
                                    <div className="success-bar">
                                        <div
                                            className="success-fill"
                                            style={{ width: `${successRate}%`, backgroundColor: successRate > 70 ? '#28a745' : successRate > 30 ? '#ffc107' : '#dc3545' }}
                                        ></div>
                                    </div>
                                    <div className="success-rate">{successRate}%</div>
                                </div>
                            </div>

                            <div className="card-footer">
                                <div className="footer-stats">
                                    <div className="stat-mini">
                                        <div className="mini-label">Всего задач</div>
                                        <div className="mini-value">{driver.totalWorkTasksCompleted + driver.totalWorkTasksRuined}</div>
                                    </div>
                                    <div className="stat-mini">
                                        <div className="mini-label">Ср. успешность</div>
                                        <div className="mini-value">{successRate}%</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    );
                })}
            </div>
        );
    };

    // Рендер таблицы водителей
    const renderDriverTable = () => {
        if (filteredDrivers.length === 0) {
            return (
                <div className="no-data">
                    <p>Нет данных для отображения</p>
                </div>
            );
        }

        return (
            <div className="table-container">
                <table className="drivers-table">
                    <thead>
                    <tr>
                        <th onClick={() => handleSort('id')} className="sortable">
                            ID {getSortIcon('id')}
                        </th>
                        <th onClick={() => handleSort('stateId')} className="sortable">
                            Состояние {getSortIcon('stateId')}
                        </th>
                        <th onClick={() => handleSort('crossroadId')} className="sortable">
                            Пункт {getSortIcon('crossroadId')}
                        </th>
                        <th onClick={() => handleSort('totalWorkTasksCompleted')} className="sortable">
                            Выполнено {getSortIcon('totalWorkTasksCompleted')}
                        </th>
                        <th onClick={() => handleSort('totalWorkTasksRuined')} className="sortable">
                            Отменено {getSortIcon('totalWorkTasksRuined')}
                        </th>
                        <th onClick={() => handleSort('totalShifts')} className="sortable">
                            Смен {getSortIcon('totalShifts')}
                        </th>
                        <th>Успешность</th>
                    </tr>
                    </thead>
                    <tbody>
                    {filteredDrivers.map(driver => {
                        const successRate = calculateDriverSuccess(driver);

                        return (
                            <tr key={driver.id} className={`driver-row state-${driver.stateId}`}>
                                <td className="driver-id">#{driver.id}</td>
                                <td>
                    <span className={`status-badge state-${driver.stateId}`}>
                      {getStateName(driver.stateId)}
                    </span>
                                </td>
                                <td>Пункт {driver.crossroadId}</td>
                                <td className="completed-tasks">{driver.totalWorkTasksCompleted}</td>
                                <td className="ruined-tasks">{driver.totalWorkTasksRuined}</td>
                                <td>{driver.totalShifts}</td>
                                <td>
                                    <div className="success-rate">
                                        <div className="rate-bar">
                                            <div
                                                className="rate-fill"
                                                style={{ width: `${successRate}%` }}
                                            ></div>
                                        </div>
                                        <span className="rate-text">{successRate}%</span>
                                    </div>
                                </td>
                            </tr>
                        );
                    })}
                    </tbody>
                </table>
            </div>
        );
    };

    return (
        <div className="panel drivers-panel">
            <h2>Управление водителями</h2>

            {!isOperator ? (
                <div className="access-denied">
                    <p>Требуется роль оператора для доступа к этой панели</p>
                    <button onClick={checkOperatorRole} className="check-role-btn">
                        Проверить роль
                    </button>
                </div>
            ) : (
                <>
                    <div className="drivers-controls">
                        <div className="controls-left">
                            <button
                                onClick={fetchDrivers}
                                disabled={loading}
                                className="refresh-btn"
                            >
                                {loading ? 'Загрузка...' : 'Обновить'}
                            </button>

                            <div className="view-toggle">
                                <button
                                    onClick={() => setViewMode('table')}
                                    className={`view-btn ${viewMode === 'table' ? 'active' : ''}`}
                                >
                                    Таблица
                                </button>
                                <button
                                    onClick={() => setViewMode('cards')}
                                    className={`view-btn ${viewMode === 'cards' ? 'active' : ''}`}
                                >
                                    Карточки
                                </button>
                            </div>

                            <div className="filters">
                                <select
                                    value={filterState}
                                    onChange={(e) => setFilterState(e.target.value)}
                                    className="filter-select"
                                >
                                    <option value="">Все состояния</option>
                                    <option value="1">Отсутствует</option>
                                    <option value="2">Ожидает</option>
                                    <option value="3">В пути</option>
                                    <option value="4">В работе</option>
                                </select>

                                <input
                                    type="text"
                                    placeholder="Поиск по ID"
                                    value={searchId}
                                    onChange={(e) => setSearchId(e.target.value)}
                                    className="search-input"
                                />
                            </div>
                        </div>

                        {stats && (
                            <div className="stats-info">
                                <span>Всего: {stats.totalDrivers}</span>
                                <span>Активных: {stats.activeDrivers}</span>
                                <span>Показано: {filteredDrivers.length}</span>
                            </div>
                        )}
                    </div>

                    {stats && stats.totalDrivers > 0 && (
                        <div className="drivers-stats">
                            <div className="stat-card">
                                <div className="stat-value">{stats.totalCompleted}</div>
                                <div className="stat-label">Выполнено задач</div>
                            </div>
                            <div className="stat-card">
                                <div className="stat-value">{stats.totalRuined}</div>
                                <div className="stat-label">Отменено задач</div>
                            </div>
                            <div className="stat-card">
                                <div className="stat-value">{stats.activeDrivers}</div>
                                <div className="stat-label">Активных водителей</div>
                            </div>
                            <div className="stat-card">
                                <div className="stat-value">{stats.successRate}%</div>
                                <div className="stat-label">Общая успешность</div>
                            </div>
                        </div>
                    )}

                    <div className="drivers-content">
                        {viewMode === 'table' ? renderDriverTable() : renderDriverCards()}
                    </div>

                    <div className="table-footer">
                        <div className="footer-info">
                            Показано: {filteredDrivers.length} из {drivers.length} водителей
                            {viewMode === 'table' ? ' (таблица)' : ' (карточки)'}
                        </div>
                        <div className="legend">
                            <div className="legend-item">
                                <div className="legend-color state-1"></div>
                                <span>Отсутствует</span>
                            </div>
                            <div className="legend-item">
                                <div className="legend-color state-2"></div>
                                <span>Ожидает</span>
                            </div>
                            <div className="legend-item">
                                <div className="legend-color state-3"></div>
                                <span>В пути</span>
                            </div>
                            <div className="legend-item">
                                <div className="legend-color state-4"></div>
                                <span>В работе</span>
                            </div>
                        </div>
                    </div>
                </>
            )}
        </div>
    );
};

export default DriversPanel;