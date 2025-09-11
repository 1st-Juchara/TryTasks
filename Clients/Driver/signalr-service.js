class SignalRService {
    constructor() {
        this.connection = null;
        this.isConnected = false;
    }

    // Инициализация подключения
    initializeConnection() {
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl("https://localhost:7295/driver-hub")
            .configureLogging(signalR.LogLevel.Information)
            .withAutomaticReconnect()
            .build();

        this.setupEventHandlers();
        return this.connection;
    }

    // Настройка обработчиков событий
    setupEventHandlers() {
        // Получение новой задачи
        this.connection.on("ReceiveNewTask", (task) => {
            this.onReceiveNewTask(task);
        });

        //// Получение локации водителя
        //this.connection.on("ReceiveLocation", (driverId, lat, lng) => {
        //    this.onReceiveLocation(driverId, lat, lng);
        //});

        this.connection.on("ReceiveDriverLocation", (coords) => {
            this.onReceiveDriverLocation();
        });

        // События подключения
        this.connection.onreconnecting(() => {
            this.onReconnecting();
        });

        this.connection.onreconnected(() => {
            this.onReconnected();
        });
    }

    // Методы для подключения
    async connect() {
        try {
            await this.connection.start();
            this.isConnected = true;
            this.onConnected();
            return true;
        } catch (error) {
            this.onConnectionError(error);
            return false;
        }
    }

    async disconnect() {
        try {
            await this.connection.stop();
            this.isConnected = false;
            this.onDisconnected();
        } catch (error) {
            console.error('Disconnection error:', error);
        }
    }

    // Публичные методы для вызова hub-методов
    async subscribeToTasks(driverId) {
        if (!this.isConnected) {
            throw new Error('Not connected to server');
        }
        return await this.connection.invoke("SubscribeToTasks", driverId);
    }

    async getDriverTasks(driverId) {
        if (!this.isConnected) {
            throw new Error('Not connected to server');
        }
        return await this.connection.invoke("GetDriverTasks", driverId);
    }

    //TODO
    async sendLocation(driverId, lat, lng) {
        if (!this.isConnected) {
            throw new Error('Not connected to server');
        }
        return await this.connection.invoke("SetDriverLocation", driverId, lat, lng);
    }
    
    async getDriverDirection(driverId) {
        if (!this.isConnected) {
            throw new Error('Not connected to server');
        }
        return await this.connection.invoke("GetDriverDirection", driverId)
    }

    // Методы-заглушки для переопределения в app.js
    onConnected() {}
    onDisconnected() {}
    onReconnecting() {}
    onReconnected() {}
    onConnectionError(error) {}
    onReceiveNewTask(task) {}
    onReceiveDriverLocation() {}
}

// Создаем глобальный экземпляр
const signalRService = new SignalRService();
const serverUrl = "https://localhost:7295"