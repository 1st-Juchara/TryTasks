class DriverApp {
    constructor() {
        this.signalRService = signalRService;
        this.mapService = mapService;
        this.driverId = 1; // ID тестового водителя
        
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

        this.signalRService.onReceiveLocation = (driverId, lat, lng) => {
            this.addMessage(`Водитель ${driverId}: ${lat.toFixed(4)}, ${lng.toFixed(4)}`);
            this.updateDriverOnMap(driverId, lat, lng);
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