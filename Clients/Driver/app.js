class DriverApp {
    constructor() {
        this.signalRService = signalRService;
        this.mapService = mapService;
        this.driverId = 1; // id тестового водителя
        this.moveDelta = 5; // Каждые 5 у.е. расстояния пересчёт маршрутаа
        this.driverMoveProgress = 0; // Отсчёт до пересчёта расстояния
        this.currentLocation = null; // Х lat, lng Ъ

        this.initializeApp();
    }

    initializeApp() {
        // Инициализируем обработчики событий SignalR
        this.setupSignalRHandlers();
        
        // Настраиваем обработчики кнопок
        this.setupEventListeners();
        
        // Автоподключение при загрузке (опционально)
        // this.autoConnect();
    }

    setupSignalRHandlers() {
        // Переопределяем обработчики SignalR сервиса
        this.signalRService.onConnected = () => {
            this.updateConnectionStatus('Подключено', 'connected');
            this.addMessage('Успешное подключение к SignalR Hub!');
        };

        this.signalRService.onDisconnected = () => {
            this.updateConnectionStatus('Отключено', 'disconnected');
            this.addMessage('Отключено от сервера');
        };

        this.signalRService.onReconnecting = () => {
            this.updateConnectionStatus('Переподключение...', 'reconnecting');
            this.addMessage('Переподключение...');
        };

        this.signalRService.onReconnected = () => {
            this.updateConnectionStatus('Подключено', 'connected');
            this.addMessage('Переподключено успешно');
        };

        this.signalRService.onConnectionError = (error) => {
            this.updateConnectionStatus('Ошибка подключения', 'disconnected');
            this.addMessage(`Ошибка подключения: ${error.message}`);
        };

        this.signalRService.onReceiveNewTask = (task) => {
            this.addMessage(`НОВАЯ ЗАДАЧА: ${JSON.stringify(task)}`);
            this.handleNewTask(task);
        };

        this.signalRService.onReceiveDriverLocation = () => {
            //this.addMessage(`Водитель ${driverId}: ${lat.toFixed(4)}, ${lng.toFixed(4)}`);
            this.getAndDrawDriverRoute(this.driverId)
        };
    }

    setupEventListeners() {
        document.getElementById('connectBtn').addEventListener('click', () => {
            this.connectToServer();
        });

        document.getElementById('getTasksBtn').addEventListener('click', () => {
            this.getDriverTasks();
        });

        document.getElementById('getMapBtn').addEventListener('click', () => {
            this.getObjectMap();
        });
        
        document.getElementById('getRouteBtn').addEventListener('click', () => {
            if (!isNaN(this.driverId)) {
                this.getAndDrawDriverRoute(this.driverId);
            }
        });

        document.getElementById("setLocationBtn").addEventListener('click', () => {

            const input = prompt("Введите координаты через пробел:");

            if (input) {
                const coords = this.parseCoordinates(input)
                if (!isNaN(coords[0])) {
                    console.log("Широта:", coords[0]);
                    console.log("Долгота:", coords[1]);
                    this.mapService.driverX = coords[0];
                    this.mapService.driverY = coords[1];
                    this.mapService.redrawMap();
                    this.signalRService.sendLocation(this.driverId, Number(coords[0]), Number(coords[1]));
                }
            }
            

            //const lat = parseFloat(prompt('Введите широту'));
            //const log = parseFloat(prompt('Введите долготу'));
            
        });

        document.getElementById('clearRouteBtn').addEventListener('click', () => {
            const driverId = parseInt(prompt('Введите ID водителя:'));
            if (!isNaN(driverId)) {
                this.clearDriverRoute(driverId);
            }
        });
    }

    parseCoordinates(input) {
        const coords = input.trim().split(/\s+/); // Разделяем по пробелам
    
        if (coords.length === 2) {
            const lat = parseFloat(coords[0]);
            const lng = parseFloat(coords[1])
            if (!isNaN(lat) && !isNaN(lng)) {
                //console.log("Широта:", lat);
                //console.log("Долгота:", lng);
                // Используем координаты
                return coords;
            } else {
                alert("Ошибка: введите числа в правильном формате");
            }
        } else {
            alert("Ошибка: введите ровно два числа через пробел");
        }
    }

    async connectToServer() {
        try {
            this.addMessage('Пытаемся подключиться к серверу...');
            
            // Инициализируем подключение
            this.signalRService.initializeConnection();
            
            // Подключаемся
            const success = await this.signalRService.connect();
            
            if (success) {
                // Подписываемся на задачи после подключения
                await this.signalRService.subscribeToTasks(this.driverId);
                this.addMessage('Подписались на обновления задач');
            }
        } catch (error) {
            this.addMessage(`Ошибка: ${error.message}`);
        }
    }

    async getDriverTasks() {
        try {
            this.addMessage('Запрашиваем задачи...');
            const tasks = await this.signalRService.getDriverTasks(this.driverId);
            this.addMessage(`Задачи получены: ${JSON.stringify(tasks)}`);
            this.displayTasks(tasks);
        } catch (error) {
            this.addMessage(`Ошибка получения задач: ${error.message}`);
        }
    }

    async getObjectMap() {
        try {
            
            // Показываем контейнер с картой
            //this.showMapContainer();
            
            // Загружаем точки карты
            this.addMessage('🗺️ Загружаем карту...');
            const points = await this.mapService.loadMapPoints();
            
            this.isMapLoaded = true;
            //this.enableMapControls();
            
            this.addMessage(`✅ Карта загружена: ${points.length} точек`);
            
        } catch (error) {
            this.addMessage(`❌ Ошибка: ${error.message}`);
        }
    }

    async getAndDrawDriverRoute(driverId) {
        try {
            this.addMessage(`🛣️ Запрашиваем маршрут водителя ${driverId}...`);
            
            // Получаем маршрут через SignalR
            const routeCoordinates = await this.signalRService.getDriverDirection(driverId);
            
            if (routeCoordinates && routeCoordinates.length > 0) {
                // Передаем координаты в MapService для отрисовки
                this.mapService.addDriverRoute(driverId, routeCoordinates);
                this.addMessage(`✅ Маршрут водителя ${driverId} получен: ${routeCoordinates.length} точек`);
            } else {
                this.addMessage(`ℹ️ У водителя ${driverId} нет активного маршрута`);
            }
            
        } catch (error) {
            this.addMessage(`❌ Ошибка получения маршрута: ${error.message}`);
        }
    }

    clearDriverRoute(driverId) {
        this.mapService.removeDriverRoute(driverId);
        this.addMessage(`🗑️ Маршрут водителя ${driverId} удален`);
    }

    // Вспомогательные методы
    addMessage(message) {
        const messagesDiv = document.getElementById('messages');
        const messageElement = document.createElement('div');
        messageElement.textContent = `${new Date().toLocaleTimeString()}: ${message}`;
        messagesDiv.appendChild(messageElement);
        messagesDiv.scrollTop = messagesDiv.scrollHeight;
    }

    updateConnectionStatus(status, statusClass) {
        const statusElement = document.getElementById('connectionStatus');
        statusElement.textContent = status;
        statusElement.className = `status ${statusClass}`;
    }

    // Заглушки для будущей реализации
    handleNewTask(task) {
        // Здесь будет логика обработки новой задачи
        console.log('New task received:', task);
    }

    updateDriverOnMap(driverId, lat, lng) {
        // Здесь будет обновление карты 
        console.log(`Driver ${driverId} at:`, lat, lng);
    }

    displayTasks(tasks) {
        // Здесь будет отображение задач в UI
        console.log('Tasks to display:', tasks);
    }

    autoConnect() {
        // Автоподключение при загрузке страницы
        setTimeout(() => {
            this.connectToServer();
        }, 1000);
    }
}

// Инициализируем приложение когда DOM загружен
document.addEventListener('DOMContentLoaded', () => {
    window.driverApp = new DriverApp();
});