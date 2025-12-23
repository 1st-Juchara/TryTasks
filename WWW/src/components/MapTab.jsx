// src/components/MapTab.jsx
import React, { useState, useEffect, useRef, useCallback } from 'react';
import * as signalR from '@microsoft/signalr';

const MapTab = ({ jwtToken, userRole, addLog }) => {
    const [tasks, setTasks] = useState([]);
    const [isConnected, setIsConnected] = useState(false);
    const [connection, setConnection] = useState(null);
    const [mapPoints, setMapPoints] = useState([]);
    const [roads, setRoads] = useState([]);
    const [driverRoute, setDriverRoute] = useState([]);
    const [driverCoords, setDriverCoords] = useState({ x: 0, y: 0 });
    const [driverPosition, setDriverPosition] = useState(null);
    const [targetDriverId, setTargetDriverId] = useState('');
    const [loading, setLoading] = useState(false);
    const [coordsInput, setCoordsInput] = useState('');

    const canvasRef = useRef(null);
    const containerRef = useRef(null);
    const [canvasSize, setCanvasSize] = useState({ width: 800, height: 600 });
    const [needsRedraw, setNeedsRedraw] = useState(false);

    // Обновление размера canvas
    useEffect(() => {
        const updateCanvasSize = () => {
            if (containerRef.current) {
                const width = containerRef.current.clientWidth - 40;
                const height = 500;
                setCanvasSize({ width, height });
                setNeedsRedraw(true);
            }
        };

        updateCanvasSize();
        window.addEventListener('resize', updateCanvasSize);

        return () => {
            window.removeEventListener('resize', updateCanvasSize);
        };
    }, []);

    // Автоматическое подключение к WebSocket
    useEffect(() => {
        if (!jwtToken) return;

        const connectToHub = async () => {
            try {
                const newConnection = new signalR.HubConnectionBuilder()
                    .withUrl('http://localhost:5000/driver-hub')
                    .withAutomaticReconnect()
                    .build();

                newConnection.on('DirectionsUpdate', () => {
                    addLog('Получено обновление направления движения');
                    if (userRole === 'Driver') {
                        fetchDriverRoute();
                    }
                });

                newConnection.on('EndWorkShift', () => {
                    addLog('Смена завершена');
                });

                newConnection.on('ReceiveNewTask', (newTask) => {
                    addLog(`Получена новая задача: ID ${newTask.id}`);
                    setTasks(prev => [...prev, newTask]);
                });

                newConnection.on('Error', (error) => {
                    addLog(`Ошибка от сервера: ${error}`);
                });

                newConnection.on('Subscribed', (message) => {
                    addLog(`Подписка: ${message}`);
                });

                await newConnection.start();
                setConnection(newConnection);
                setIsConnected(true);
                addLog('Подключено к WebSocket');

                if (userRole === 'Driver') {
                    await newConnection.invoke('SubscribeToTasks', jwtToken);
                } else {
                    await newConnection.invoke('SubscribeToOperatorUpdates', jwtToken);
                }

            } catch (error) {
                addLog(`Ошибка подключения к WebSocket: ${error}`);
            }
        };

        connectToHub();

        return () => {
            if (connection) {
                connection.stop();
            }
        };
    }, [jwtToken, userRole]);

    // Загрузка карты
    useEffect(() => {
        if (jwtToken) {
            fetchMapPoints();
            fetchRoads();
        }
    }, [jwtToken]);

    // Автоматическая загрузка данных для водителя
    useEffect(() => {
        if (jwtToken && userRole === 'Driver') {
            // Ждем загрузки карты перед получением позиции
            if (mapPoints.length > 0) {
                setTimeout(() => {
                    fetchDriverTasks();
                    fetchDriverRoute();
                    fetchDriverPosition();
                }, 500);
            }
        }
    }, [jwtToken, userRole, mapPoints]);

    // Вспомогательные функции для карты
    const parseCoords = useCallback((coordsString) => {
        if (!coordsString) return { x: 0, y: 0 };
        const [x, y] = coordsString.split(',').map(coord => parseFloat(coord.trim()));
        return { x: x || 0, y: y || 0 };
    }, []);

    const calculateBounds = useCallback(() => {
        if (mapPoints.length === 0) {
            return { minX: 0, maxX: 100, minY: 0, maxY: 100 };
        }

        let minX = Infinity, maxX = -Infinity, minY = Infinity, maxY = -Infinity;

        mapPoints.forEach(point => {
            const coords = parseCoords(point.coords);
            minX = Math.min(minX, coords.x);
            maxX = Math.max(maxX, coords.x);
            minY = Math.min(minY, coords.y);
            maxY = Math.max(maxY, coords.y);
        });

        if (driverCoords.x !== 0 || driverCoords.y !== 0) {
            minX = Math.min(minX, driverCoords.x);
            maxX = Math.max(maxX, driverCoords.x);
            minY = Math.min(minY, driverCoords.y);
            maxY = Math.max(maxY, driverCoords.y);
        }

        const paddingX = (maxX - minX) * 0.1;
        const paddingY = (maxY - minY) * 0.1;

        return {
            minX: minX - paddingX,
            maxX: maxX + paddingX,
            minY: minY - paddingY,
            maxY: maxY + paddingY
        };
    }, [mapPoints, driverCoords, parseCoords]);

    const transformToCanvas = useCallback((realCoords, bounds, padding = 40) => {
        const { x, y } = realCoords;
        const { minX, maxX, minY, maxY } = bounds;
        const { width, height } = canvasSize;

        const scaleX = (width - padding * 2) / (maxX - minX);
        const scaleY = (height - padding * 2) / (maxY - minY);
        const scale = Math.min(scaleX, scaleY);

        const canvasX = (x - minX) * scale + padding;
        const canvasY = height - ((y - minY) * scale + padding);

        return { x: canvasX, y: canvasY };
    }, [canvasSize]);

    const findPointById = useCallback((pointId) => {
        return mapPoints.find(point => point.crossroadId === pointId);
    }, [mapPoints]);

    // Отрисовка карты
    const drawMap = useCallback(() => {
        const canvas = canvasRef.current;
        if (!canvas || mapPoints.length === 0) {
            console.log('Карта не готова для отрисовки');
            return;
        }

        console.log('Отрисовка карты...');
        const ctx = canvas.getContext('2d');
        const bounds = calculateBounds();

        // Очищаем canvas
        ctx.clearRect(0, 0, canvas.width, canvas.height);

        // Фон
        ctx.fillStyle = '#f8f9fa';
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        // 1. Рисуем все дороги
        ctx.strokeStyle = '#6c757d';
        ctx.lineWidth = 2;
        ctx.lineCap = 'round';

        roads.forEach(road => {
            const pointA = findPointById(road.crossroadAId);
            const pointB = findPointById(road.crossroadBId);

            if (pointA && pointB) {
                const coordsA = parseCoords(pointA.coords);
                const coordsB = parseCoords(pointB.coords);

                const canvasA = transformToCanvas(coordsA, bounds);
                const canvasB = transformToCanvas(coordsB, bounds);

                ctx.beginPath();
                ctx.moveTo(canvasA.x, canvasA.y);
                ctx.lineTo(canvasB.x, canvasB.y);
                ctx.stroke();
            }
        });

        // 2. Рисуем точки
        mapPoints.forEach(point => {
            const realCoords = parseCoords(point.coords);
            const canvasCoords = transformToCanvas(realCoords, bounds);

            const isFacility = point.facilityId && point.name;
            const color = isFacility ? '#28a745' : '#007bff';
            const radius = isFacility ? 6 : 5;

            // Точка
            ctx.beginPath();
            ctx.arc(canvasCoords.x, canvasCoords.y, radius, 0, Math.PI * 2);
            ctx.fillStyle = color;
            ctx.fill();

            // Обводка
            ctx.strokeStyle = '#ffffff';
            ctx.lineWidth = 1;
            ctx.stroke();

            // Подпись
            ctx.fillStyle = '#212529';
            ctx.font = isFacility ? '12px Arial' : '11px Arial';
            ctx.textAlign = 'center';
            ctx.textBaseline = 'bottom';

            const label = isFacility ? point.name : `#${point.crossroadId}`;
            ctx.fillText(label, canvasCoords.x, canvasCoords.y - radius - 5);
        });

        // 3. Рисуем маршрут (если есть)
        if (driverRoute.length > 1) {
            ctx.strokeStyle = '#dc3545';
            ctx.lineWidth = 4;
            ctx.lineCap = 'round';

            for (let i = 0; i < driverRoute.length - 1; i++) {
                const currentPointId = driverRoute[i];
                const nextPointId = driverRoute[i + 1];

                const pointA = findPointById(currentPointId);
                const pointB = findPointById(nextPointId);

                if (pointA && pointB) {
                    const coordsA = parseCoords(pointA.coords);
                    const coordsB = parseCoords(pointB.coords);

                    const canvasA = transformToCanvas(coordsA, bounds);
                    const canvasB = transformToCanvas(coordsB, bounds);

                    ctx.beginPath();
                    ctx.moveTo(canvasA.x, canvasA.y);
                    ctx.lineTo(canvasB.x, canvasB.y);
                    ctx.stroke();
                }
            }
        }

        // 4. Рисуем позицию водителя (если есть не нулевые координаты)
        if (driverCoords.x !== 0 || driverCoords.y !== 0) {
            const canvasCoords = transformToCanvas(driverCoords, bounds);

            // Красный кружок водителя
            ctx.beginPath();
            ctx.arc(canvasCoords.x, canvasCoords.y, 12, 0, Math.PI * 2);
            ctx.fillStyle = '#ff0000';
            ctx.fill();

            // Белая обводка
            ctx.strokeStyle = '#ffffff';
            ctx.lineWidth = 3;
            ctx.stroke();

            // Подпись "Водитель"
            ctx.fillStyle = '#212529';
            ctx.font = 'bold 14px Arial';
            ctx.textAlign = 'center';
            ctx.textBaseline = 'top';
            ctx.fillText('Водитель', canvasCoords.x, canvasCoords.y + 18);
        }

        console.log('Карта отрисована');
        setNeedsRedraw(false);
    }, [mapPoints, roads, driverRoute, driverCoords, calculateBounds, parseCoords, transformToCanvas, findPointById]);

    // Автоматическая перерисовка при изменении данных
    useEffect(() => {
        if (mapPoints.length > 0 && needsRedraw) {
            console.log('Данные изменились, перерисовываю...');
            requestAnimationFrame(() => drawMap());
        }
    }, [mapPoints, roads, driverRoute, driverCoords, needsRedraw, drawMap]);

    // API методы
    const fetchMapPoints = async () => {
        try {
            const response = await fetch('http://localhost:5000/RoadMap/get_map_points', {
                headers: { 'Authorization': `Bearer ${jwtToken}` }
            });
            if (response.ok) {
                const points = await response.json();
                setMapPoints(points);
                addLog(`Загружено ${points.length} точек карты`);
                setNeedsRedraw(true);
            }
        } catch (error) {
            addLog(`Ошибка загрузки карты: ${error}`);
        }
    };

    const fetchRoads = async () => {
        try {
            const response = await fetch('http://localhost:5000/RoadMap/get_roadmap', {
                headers: { 'Authorization': `Bearer ${jwtToken}` }
            });
            if (response.ok) {
                const roadsData = await response.json();
                setRoads(roadsData);
                addLog(`Загружено ${roadsData.length} дорог`);
                setNeedsRedraw(true);
            }
        } catch (error) {
            addLog(`Ошибка загрузки дорог: ${error}`);
        }
    };

    const fetchDriverTasks = async (driverId = null) => {
        try {
            const url = driverId
                ? `http://localhost:5000/Operator/get_driver_worktasks?driverId=${driverId}`
                : 'http://localhost:5000/Operator/get_driver_worktasks';

            const response = await fetch(url, {
                headers: { 'Authorization': `Bearer ${jwtToken}` }
            });

            if (response.ok) {
                const tasksData = await response.json();
                setTasks(tasksData);
                addLog(`Загружено ${tasksData.length} задач`);
            }
        } catch (error) {
            addLog(`Ошибка загрузки задач: ${error}`);
        }
    };

    const fetchDriverRoute = async (driverId = null) => {
        try {
            setLoading(true);
            const url = driverId
                ? `http://localhost:5000/RoadMap/get_driver_directions?driverId=${driverId}`
                : 'http://localhost:5000/RoadMap/get_driver_directions';

            const response = await fetch(url, {
                headers: { 'Authorization': `Bearer ${jwtToken}` }
            });

            if (response.ok) {
                const route = await response.json();
                setDriverRoute(route);
                addLog(`Получен маршрут: ${route.length} точек`);
                setNeedsRedraw(true);
            }
        } catch (error) {
            addLog(`Ошибка получения маршрута: ${error}`);
        } finally {
            setLoading(false);
        }
    };

    const fetchDriverPosition = async () => {
        try {
            const response = await fetch('http://localhost:5000/RoadMap/get_driver_location', {
                headers: { 'Authorization': `Bearer ${jwtToken}` }
            });

            if (response.ok) {
                const positionId = await response.json();

                const point = mapPoints.find(p => p.crossroadId === positionId);
                if (point) {
                    const coords = parseCoords(point.coords);
                    setDriverPosition({
                        id: positionId,
                        point,
                        coords
                    });
                    setDriverCoords(coords);
                    addLog(`Текущая позиция: пункт ${positionId}`);
                    setNeedsRedraw(true);
                } else {
                    addLog(`Точка с ID ${positionId} не найдена на карте`);
                }
            }
        } catch (error) {
            addLog(`Ошибка получения позиции: ${error}`);
        }
    };

    // Функции для перемещения водителя
    const findConnectedPoints = (pointId) => {
        const connected = [];
        roads.forEach(road => {
            if (road.crossroadAId === pointId) {
                connected.push(road.crossroadBId);
            } else if (road.crossroadBId === pointId) {
                connected.push(road.crossroadAId);
            }
        });
        return connected;
    };

    const isCloseToPoint = (coords, point) => {
        const pointCoords = parseCoords(point.coords);
        const diffX = Math.abs(coords.x - pointCoords.x);
        const diffY = Math.abs(coords.y - pointCoords.y);
        return diffX <= 2 && diffY <= 2;
    };

    const handleMoveDriver = async () => {
        if (userRole !== 'Driver' || !driverPosition) {
            addLog('Перемещение доступно только для водителей');
            return;
        }

        const parts = coordsInput.trim().split(/\s+/);
        if (parts.length !== 2) {
            addLog('Введите координаты в формате: "120 240"');
            return;
        }

        const x = parseFloat(parts[0]);
        const y = parseFloat(parts[1]);

        if (isNaN(x) || isNaN(y)) {
            addLog('Координаты должны быть числами');
            return;
        }

        const newCoords = { x, y };
        setDriverCoords(newCoords);
        addLog(`Водитель перемещен в координаты: ${x} ${y}`);
        setNeedsRedraw(true);

        // Проверяем близость к соседним пунктам
        const connectedPointIds = findConnectedPoints(driverPosition.id);

        for (const pointId of connectedPointIds) {
            const point = findPointById(pointId);
            if (point && isCloseToPoint(newCoords, point)) {
                // Обновляем позицию на сервере
                try {
                    const response = await fetch(`http://localhost:5000/RoadMap/post_driver_location?crossroadId=${pointId}`, {
                        method: 'POST',
                        headers: { 'Authorization': `Bearer ${jwtToken}` }
                    });

                    if (response.ok) {
                        const newPositionId = await response.json();
                        addLog(`Позиция обновлена: пункт ${newPositionId}`);

                        // Обновляем локальные данные
                        const updatedPoint = mapPoints.find(p => p.crossroadId === pointId);
                        if (updatedPoint) {
                            setDriverPosition({
                                id: pointId,
                                point: updatedPoint,
                                coords: parseCoords(updatedPoint.coords)
                            });
                            setDriverCoords(parseCoords(updatedPoint.coords));
                            fetchDriverRoute(); // Обновляем маршрут
                        }
                    }
                } catch (error) {
                    addLog(`Ошибка обновления позиции: ${error}`);
                }
                return;
            }
        }

        addLog('Водитель не приблизился к соседнему пункту');
    };

    // Управление задачами
    const completeTask = async (taskId) => {
        if (!connection) {
            addLog('Нет подключения к WebSocket');
            return;
        }
        try {
            await connection.invoke('CompleteWorkTask', taskId);
            addLog(`Задача ${taskId} отправлена на завершение`);
        } catch (error) {
            addLog(`Ошибка отправки завершения: ${error}`);
        }
    };

    const ruinTask = async (taskId) => {
        if (!connection) {
            addLog('Нет подключения к WebSocket');
            return;
        }
        try {
            await connection.invoke('RuinWorkTask', taskId);
            addLog(`Задача ${taskId} отправлена на отмену`);
        } catch (error) {
            addLog(`Ошибка отправки отмены: ${error}`);
        }
    };

    // Исправляем AuthTab.jsx для обработки ошибки 400
    // Вместо проверки роли оператором, просто определим что если пользователь не водитель, то оператор
    const handleManualRedraw = () => {
        setNeedsRedraw(true);
    };

    return (
        <div className="map-tab">
            <div className="map-controls-panel panel">
                <h2>{userRole === 'Driver' ? '👨‍✈️ Мои задачи' : '🗺️ Мониторинг водителей'}</h2>

                <div className="connection-status">
                    WebSocket: <span className={isConnected ? 'connected' : 'disconnected'}>
            {isConnected ? 'Подключено' : 'Отключено'}
          </span>
                </div>

                {userRole === 'Driver' ? (
                    <div className="driver-move-controls">
                        <h3>Перемещение</h3>
                        {driverPosition ? (
                            <>
                                <div className="move-form">
                                    <input
                                        type="text"
                                        placeholder="Координаты (120 240)"
                                        value={coordsInput}
                                        onChange={(e) => setCoordsInput(e.target.value)}
                                        className="coords-input"
                                    />
                                    <button
                                        onClick={handleMoveDriver}
                                        disabled={!coordsInput || loading}
                                        className="move-btn"
                                    >
                                        {loading ? '...' : 'Переместить'}
                                    </button>
                                </div>
                                <div className="current-position">
                                    <div>Текущий пункт: <strong>#{driverPosition.id}</strong></div>
                                    <div>Координаты: {driverPosition.coords.x}, {driverPosition.coords.y}</div>
                                </div>
                            </>
                        ) : (
                            <div className="loading-position">
                                <p>Загрузка текущей позиции...</p>
                                <button
                                    onClick={fetchDriverPosition}
                                    disabled={loading}
                                    className="refresh-position-btn"
                                >
                                    Обновить позицию
                                </button>
                            </div>
                        )}
                    </div>
                ) : (
                    <div className="operator-controls">
                        <h3>Выбор водителя</h3>
                        <div className="driver-select">
                            <input
                                type="number"
                                placeholder="ID водителя"
                                value={targetDriverId}
                                onChange={(e) => setTargetDriverId(e.target.value)}
                                className="driver-id-input"
                                min="1"
                            />
                            <button
                                onClick={() => {
                                    fetchDriverTasks(targetDriverId);
                                    fetchDriverRoute(targetDriverId);
                                }}
                                disabled={!targetDriverId || loading}
                                className="control-btn"
                            >
                                {loading ? '...' : 'Загрузить'}
                            </button>
                        </div>
                    </div>
                )}

                <div className="tasks-section">
                    <h3>Задачи ({tasks.length})</h3>
                    <div className="tasks-list">
                        {tasks.length === 0 ? (
                            <p className="no-tasks">Нет активных задач</p>
                        ) : (
                            tasks.map(task => (
                                <div key={task.id} className="task-item">
                                    <div className="task-info">
                                        <span className="task-id">#{task.id}</span>
                                        <span>От пункта {task.facilityFromId} → К пункту {task.facilityToId}</span>
                                        
                                        {userRole !== 'Driver' && (
                                            <span className="task-driver">
                        Водитель: {task.driverId || 'не назначен'}
                      </span>
                                        )}
                                    </div>
                                </div>
                            ))
                        )}
                    </div>
                </div>
            </div>

            <div className="map-main-panel panel">
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
                    <h2 style={{ margin: 0 }}>Карта объекта</h2>
                </div>

                <div className="map-container" ref={containerRef}>
                    {mapPoints.length === 0 ? (
                        <div className="map-placeholder">
                            <p>Загрузка карты...</p>
                            <button
                                onClick={() => {
                                    fetchMapPoints();
                                    fetchRoads();
                                }}
                                className="load-map-btn"
                            >
                                Загрузить карту
                            </button>
                        </div>
                    ) : (
                        <canvas
                            ref={canvasRef}
                            width={canvasSize.width}
                            height={canvasSize.height}
                            className="map-canvas"
                        />
                    )}
                </div>

                <div className="map-stats">
                    <span>Точек: {mapPoints.length}</span>
                    <span>Дорог: {roads.length}</span>
                    {driverRoute.length > 0 && <span>Маршрут: {driverRoute.length} точек</span>}
                    {userRole === 'Driver' && driverPosition && (
                        <span>Текущий пункт: {driverPosition.id}</span>
                    )}
                </div>

                <div className="debug-info">
                    <div>Карта: {mapPoints.length > 0 ? '✓ Загружена' : '✗ Загрузка...'}</div>
                    <div>Дороги: {roads.length > 0 ? '✓ Загружены' : '✗ Загрузка...'}</div>
                    <div>Маршрут: {driverRoute.length > 0 ? '✓ Загружен' : '✗ Нет'}</div>
                    <div>Водитель: {driverPosition ? `✓ ID ${driverPosition.id}` : '✗ Не загружен'}</div>
                </div>

                <div className="map-legend">
                    <div className="legend-item">
                        <div className="legend-color" style={{ backgroundColor: '#007bff' }}></div>
                        <span>Перекрестки</span>
                    </div>
                    <div className="legend-item">
                        <div className="legend-color" style={{ backgroundColor: '#28a745' }}></div>
                        <span>Установки</span>
                    </div>
                    <div className="legend-item">
                        <div className="legend-line" style={{ borderTop: '2px solid #6c757d' }}></div>
                        <span>Дороги</span>
                    </div>
                    {driverRoute.length > 0 && (
                        <div className="legend-item">
                            <div className="legend-line" style={{ borderTop: '4px solid #dc3545' }}></div>
                            <span>Маршрут</span>
                        </div>
                    )}
                    <div className="legend-item">
                        <div className="legend-color" style={{ backgroundColor: '#ff0000' }}></div>
                        <span>Водитель</span>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default MapTab;