class MapService {
    constructor(canvasId) {
        this.signalRService = signalRService;

        this.canvas = document.getElementById(canvasId);
        this.ctx = this.canvas.getContext('2d');
        this.mapPoints = []; // Все точки карты
        this.facilities = new Map(); // Точки с установками
        this.crossroads = []; // Точки без установок (перекрестки)
        this.drivers = new Map(); // Водители
        this.scale = 250;
        this.MaxX = -99999;
        this.MinX = 99999;
        this.MaxY = -99999;
        this.MinY = 99999;

        this.driverX = -999;
        this.driverY = -999;
        
        this.roads = [];
        this.roadColor = '#00681cff'; // Цвет дорог
        this.roadWidth = 3; // Толщина линий дорог

        this.routes = new Map(); // Храним маршруты по driverId
        this.routeColors = ['#e74c3c', '#3498db', '#2ecc71', '#f39c12', '#9b59b6'];
        this.routeWidth = 5;

        this.initializeCanvas();
    }

    initializeCanvas = () => {
        if (!this.canvas || !this.ctx) return;
        
        // Очищаем canvas и рисуем сетку
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.drawGrid();
        this.drawLegend();
        this.setupEventListeners();
    }

    drawGrid = () => {
        if (!this.ctx) return;
        
        this.ctx.strokeStyle = '#ecf0f1';
        this.ctx.lineWidth = 1;
        
        // Вертикальные линии
        for (let x = 0; x <= this.canvas.width; x += 20) {
            this.ctx.beginPath();
            this.ctx.moveTo(x, 0);
            this.ctx.lineTo(x, this.canvas.height);
            this.ctx.stroke();
        }
        
        // Горизонтальные линии
        for (let y = 0; y <= this.canvas.height; y += 20) {
            this.ctx.beginPath();
            this.ctx.moveTo(0, y);
            this.ctx.lineTo(this.canvas.width, y);
            this.ctx.stroke();
        }
    }

    /**
     * Добавляет маршрут для водителя
     * @param {number} driverId - ID водителя
     * @param {Array} coordinates - массив координат ["x, y", "x, y", ...]
     */
    addDriverRoute = (driverId, coordinates) => {
        if (!coordinates || !Array.isArray(coordinates)) {
            console.error('Некорректные координаты маршрута:', coordinates);
            return;
        }

        // Парсим координаты
        const parsedRoute = coordinates.map(coord => this.parseCoordinates(coord));
        
        // Сохраняем маршрут
        this.routes.set(driverId, {
            points: parsedRoute,
            color: this.getRouteColor(driverId),
            visible: true
        });

        console.log(`Добавлен маршрут для водителя ${driverId}: ${parsedRoute.length} точек`);
        this.redrawMap(); // Перерисовываем карту
    }

    removeDriverRoute = (driverId) => {
        this.routes.delete(driverId);
        this.redrawMap();
    }

    drawRoutes = () => {
        if (!this.ctx || this.routes.size === 0) return;

        this.routes.forEach((route, driverId) => {
            if (route.visible) {
                this.drawRoute(route, driverId);
            }
        });
    }

    drawRoute = (route, driverId) => {
        if (route.points.length < 2) return;

        this.ctx.strokeStyle = route.color;
        this.ctx.lineWidth = this.routeWidth;
        this.ctx.lineCap = 'round';
        this.ctx.lineJoin = 'round';
        this.ctx.setLineDash([]); // Сплошная линия

        // Начинаем путь
        this.ctx.beginPath();
        
        // Первая точка
        const firstPoint = route.points[0];
        const startX = firstPoint.x * this.scale + this.offsetX;
        const startY = firstPoint.y * this.scale + this.offsetY;
        this.ctx.moveTo(startX, startY);

        // Рисуем линии между точками
        for (let i = 1; i < route.points.length; i++) {
            const point = route.points[i];
            const x = this.scale * ((point.x - this.MinX) / (this.MaxX - this.MinX) + 1);
            const y = this.scale * ((this.MaxY - point.y) / (this.MaxY - this.MinY) + 1);
            this.ctx.lineTo(x, y);
        }

        this.ctx.stroke();

        // Рисуем точки маршрута
        this.drawRoutePoints(route.points, route.color);
        
        // Рисуем стрелки направления
        this.drawRouteArrows(route.points, route.color);
        
        // Подписываем маршрут
        this.drawRouteLabel(route.points, driverId, route.color);
    }

    drawRoutePoints = (points, color) => {
        this.ctx.fillStyle = color;
        
        points.forEach(point => {

            const x = this.scale * ((point.x - this.MinX) / (this.MaxX - this.MinX) + 1);
            const y = this.scale * ((this.MaxY - point.y) / (this.MaxY - this.MinY) + 1);
            
            this.ctx.beginPath();
            this.ctx.arc(x, y, 4, 0, Math.PI * 2);
            this.ctx.fill();
            
            // Белая обводка
            this.ctx.strokeStyle = 'white';
            this.ctx.lineWidth = 2;
            this.ctx.stroke();
        });
    }

    drawRouteArrows = (points, color) => {
        if (points.length < 2) return;

        this.ctx.fillStyle = color;
        this.ctx.strokeStyle = 'white';
        this.ctx.lineWidth = 1;

        // Рисуем стрелки через каждые 3 сегмента
        for (let i = 0; i < points.length - 1; i += 3) {
            const start = points[i];
            const end = points[i + 1];
            
            const startX = this.scale * ((start.x - this.MinX) / (this.MaxX - this.MinX) + 1);
            const startY = this.scale * ((this.MaxY - start.y) / (this.MaxY - this.MinY) + 1);
            const endX = this.scale * ((end.x - this.MinX) / (this.MaxX - this.MinX) + 1);
            const endY = this.scale * ((this.MaxY - end.y) / (this.MaxY - this.MinY) + 1);
            
            // Пропускаем слишком короткие сегменты
            const dx = endX - startX;
            const dy = endY - startY;
            //const length = Math.sqrt(dx * dx + dy * dy);
            //if (length < 20) continue;
            
            // Рисуем стрелку в середине сегмента
            const midX = startX + dx * 0.5;
            const midY = startY + dy * 0.5;
            
            this.drawArrow(midX, midY, Math.atan2(dy, dx));
        }
    }

    drawArrow = (x, y, angle) => {
        const size = 8;
        
        this.ctx.save();
        this.ctx.translate(x, y);
        this.ctx.rotate(angle);
        
        this.ctx.beginPath();
        this.ctx.moveTo(-size * 1.5, -size);
        this.ctx.lineTo(0, 0);
        this.ctx.lineTo(-size * 1.5, size);
        this.ctx.closePath();
        
        this.ctx.fill();
        this.ctx.stroke();
        
        this.ctx.restore();
    }
    //111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111
    drawRouteLabel = (points, driverId, color) => {
        if (points.length === 0) return;
        if (this.driverX === -999 || this.driverY === -999)
        {
            this.driverX = points[0].x;
            this.driverY = points[0].y;
        }
        console.log(`${this.driverX} === ${this.driverY}`);
        
        // Берем первую точку для подписи
        const firstPoint = points[0];
        const x = this.scale * ((this.driverX - this.MinX) / (this.MaxX - this.MinX) + 1);
        const y = this.scale * ((this.MaxY - this.driverY) / (this.MaxY - this.MinY) + 1);
        
        this.ctx.fillStyle = 'rgba(255, 255, 255, 0.9)';
        this.ctx.strokeStyle = color;
        this.ctx.lineWidth = 2;
        
        // Фон
        this.ctx.beginPath();
        this.ctx.rect(x - 15, y - 25, 30, 20);
        this.ctx.fill();
        this.ctx.stroke();
        
        // Текст
        this.ctx.fillStyle = color;
        this.ctx.font = 'bold 12px Arial';
        this.ctx.textAlign = 'center';
        this.ctx.textBaseline = 'middle';
        this.ctx.fillText(`🚗 ${driverId}`, x, y - 15);
    }

    getRouteColor = (driverId) => {
        return this.routeColors[driverId % this.routeColors.length];
    }



    // Загрузка точек карты с сервера
    loadMapPoints = async () => {
        try {
            const response_points = await fetch(`${serverUrl}/RoadMap/get_map_points`);
            if (!response_points.ok) throw new Error('Ошибка загрузки точек карты');
            
            const mapPoints = await response_points.json();
            this.processMapPoints(mapPoints);

            const response_roads = await fetch(`${serverUrl}/RoadMap/get_roadmap`)
            if (!response_roads.ok) throw new Error('Ошибка загрузки дорог карты');

            const mapRoads = await response_roads.json();
            this.parseAndAddRoads(mapRoads);

            this.redrawMap();
            
            return mapPoints;
        } catch (error) {
            console.error('Ошибка загрузки точек карты:', error);
            throw error;
        }
    }

    // Обработка полученных точек
    processMapPoints = (mapPoints) => {
        this.mapPoints = mapPoints;
        this.facilities.clear();
        this.crossroads = [];

        mapPoints.forEach(point => {
            const coords = this.parseCoordinates(point.coords);
            this.checkMapBorder(coords)
            
            if (point.facilityId !== 0 && point.name) {
                // Точка с установкой
                this.facilities.set(point.facilityId, {
                    ...point,
                    ...coords,
                    color: this.getFacilityColor(point.facilityId)
                });
            } else {
                // Точка без установки (перекресток)
                this.crossroads.push({
                    ...point,
                    ...coords,
                    color: '#3498db' // Синий для перекрестков
                });
            }
        });
    }

    parseCoordinates = (coordsStr) => {
        if (!coordsStr || typeof coordsStr !== 'string') {
            console.error('Некорректная строка координат:', coordsStr);
            return { x: 0, y: 0 };
        }
        
        // Удаляем пробелы и разбиваем по запятой
        const [xStr, yStr] = coordsStr.replace(/\s/g, '').split(',');
        
        // Преобразуем в числа
        const x = parseFloat(xStr);
        const y = parseFloat(yStr);
        
        // Проверяем, что координаты валидны
        if (isNaN(x) || isNaN(y)) {
            console.error('Не удалось распарсить координаты:', coordsStr);
            return { x: 0, y: 0 };
        }
        
        return { x, y };
    }

    // Отрисовка точки с установкой
    drawFacility = (point) => {
        const x = this.scale * ((point.x - this.MinX) / (this.MaxX - this.MinX) + 1);
        const y = this.scale * ((this.MaxY - point.y) / (this.MaxY - this.MinY) + 1);
        
        
        // Рисуем квадрат для установки
        this.ctx.fillStyle = point.color;
        this.ctx.strokeStyle = '#2c3e50';
        this.ctx.lineWidth = 2;
        
        this.ctx.beginPath();
        this.ctx.rect(x - 6, y - 6, 12, 12);
        this.ctx.fill();
        this.ctx.stroke();
        
        // Подписываем название установки
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.font = '11px Arial';
        this.ctx.textBaseline = 'bottom';
        
        // Разбиваем длинные названия на две строки
        const maxLength = 15;
        let displayName = point.name;
        if (point.name.length > maxLength) {
            displayName = point.name.substring(0, maxLength) + '...';
        }
        
        this.ctx.fillText(displayName, x + 10, y - 5);
        this.ctx.fillText(`ID:${point.facilityId}`, x + 10, y + 5);
    }

    // Отрисовка перекрестка (точки без установки)
    drawCrossroad = (point) => {
        const x = this.scale * ((point.x - this.MinX) / (this.MaxX - this.MinX) + 1);
        const y = this.scale * ((this.MaxY - point.y) / (this.MaxY - this.MinY) + 1);
        
        this.ctx.fillStyle = point.color;
        this.ctx.strokeStyle = '#2c3e50';
        this.ctx.lineWidth = 2;
        
        // Рисуем кружок перекрестка
        this.ctx.beginPath();
        this.ctx.arc(x, y, 5, 0, Math.PI * 2);
        this.ctx.fill();
        this.ctx.stroke();
        
        // Подписываем координаты
        this.ctx.fillStyle = '#7f8c8d';
        this.ctx.font = '10px Arial';
        this.ctx.textBaseline = 'top';
        this.ctx.fillText(`${point.x},${point.y}`, x + 8, y + 5);
    }

    // Отрисовка водителя
    drawDriver = (driverId, driver) => {
        const x = this.scale * ((this.driverX - this.MinX) / (this.MaxX - this.MinX) + 1);
        const y = this.scale * ((this.MaxY - this.driverY) / (this.MaxY - this.MinY) + 1);
        
        this.ctx.fillStyle = driver.color;
        this.ctx.strokeStyle = '#c0392b';
        this.ctx.lineWidth = 2;
        
        // Рисуем машину (треугольник)
        this.ctx.beginPath();
        this.ctx.moveTo(x, y - 6);
        this.ctx.lineTo(x - 5, y + 4);
        this.ctx.lineTo(x + 5, y + 4);
        this.ctx.closePath();
        this.ctx.fill();
        this.ctx.stroke();
        
        // Подписываем ID водителя
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.font = '10px Arial';
        this.ctx.textBaseline = 'bottom';
        this.ctx.fillText(`🚗 ${driverId}`, x + 9, y - 8);
    }

    checkMapBorder = (point) => {
        if (point.x > this.MaxX)
            this.MaxX = point.x;
        if (point.x < this.MinX)
            this.MinX = point.x;
        if (point.y > this.MaxY)
            this.MaxY = point.y;
        if (point.y < this.MinY)
            this.MinY = point.y;
    }

    // Перерисовать всю карту
    redrawMap = () => {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.drawGrid();

        // дорорги
        this.drawRoads();

        // маршруты
        this.drawRoutes();
        
        // перекрестки (подложка)
        this.crossroads.forEach(crossroad => {
            this.drawCrossroad(crossroad);
        });
        
        // Затем установки
        this.facilities.forEach(facility => {
            this.drawFacility(facility);
        });
        
        // Затем водителей (поверх всего)
        this.drivers.forEach((driver, driverId) => {
            this.drawDriver(driverId, driver);
        });
        
        // Легенда
        this.drawLegend();
    }

    // Отрисовка легенды
    drawLegend = () => {
        const legendX = 10;
        const legendY = 10;
        const legendHeight = 115; // Увеличили высоту
        
        this.ctx.fillStyle = 'rgba(255, 255, 255, 0.9)';
        this.ctx.strokeStyle = '#ccc';
        this.ctx.lineWidth = 1;
        this.ctx.beginPath();
        this.ctx.rect(legendX, legendY, 150, legendHeight);
        this.ctx.fill();
        this.ctx.stroke();
        
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.font = '12px Arial';
        this.ctx.textBaseline = 'middle';
        
        this.ctx.fillText('Легенда:', legendX + 5, legendY + 15);
        
        // Маршруты
        this.ctx.strokeStyle = '#e74c3c';
        this.ctx.lineWidth = this.routeWidth;
        this.ctx.beginPath();
        this.ctx.moveTo(legendX + 5, legendY + 30);
        this.ctx.lineTo(legendX + 15, legendY + 30);
        this.ctx.stroke();
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.fillText('Маршруты', legendX + 20, legendY + 30);
        
        // Дороги
        this.ctx.strokeStyle = this.roadColor;
        this.ctx.lineWidth = this.roadWidth;
        this.ctx.beginPath();
        this.ctx.moveTo(legendX + 5, legendY + 45);
        this.ctx.lineTo(legendX + 15, legendY + 45);
        this.ctx.stroke();
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.fillText('Дороги', legendX + 20, legendY + 45);
        
        // Установки
        this.ctx.fillStyle = '#e74c3c';
        this.ctx.beginPath();
        this.ctx.rect(legendX + 5, legendY + 60, 10, 10);
        this.ctx.fill();
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.fillText('Установки', legendX + 20, legendY + 65);
        
        // Перекрестки
        this.ctx.fillStyle = '#3498db';
        this.ctx.beginPath();
        this.ctx.arc(legendX + 10, legendY + 80, 5, 0, Math.PI * 2);
        this.ctx.fill();
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.fillText('Перекрестки', legendX + 20, legendY + 80);
        
        // Водители
        this.ctx.fillStyle = '#27ae60';
        this.ctx.beginPath();
        this.ctx.moveTo(legendX + 5, legendY + 95);
        this.ctx.lineTo(legendX, legendY + 105);
        this.ctx.lineTo(legendX + 10, legendY + 105);
        this.ctx.closePath();
        this.ctx.fill();
        this.ctx.fillStyle = '#2c3e50';
        this.ctx.fillText('Водители', legendX + 20, legendY + 100);
    }

    // Цвета для установок
    getFacilityColor = (facilityId) => {
        const colors = [
            '#e74c3c', '#f39c12', '#27ae60', '#8e44ad', 
            '#16a085', '#d35400', '#c0392b', '#2980b9'
        ];
        return colors[facilityId % colors.length];
    }

    // Поиск точки по координатам
    findPointAt = (x, y) => {
        const canvasX = (x - this.offsetX) / this.scale;
        const canvasY = (y - this.offsetY) / this.scale;
        
        return this.mapPoints.find(point => {
            const coords = this.parseCoordinates(point.coords);
            const distance = Math.sqrt(
                Math.pow(coords.x - canvasX, 2) + 
                Math.pow(coords.y - canvasY, 2)
            );
            return distance < 3; // Радиус клика
        });
    }

    //Парсинг дорог
    parseAndAddRoads = (roadsData) => {
        if (!roadsData || !Array.isArray(roadsData)) {
            console.error('Некорректные данные дорог:', roadsData);
            return;
        }

        this.roads = []; // Очищаем предыдущие дороги

        roadsData.forEach(road => {
            try {
                const start = this.parseCoordinates(road.coorFirst);
                this.checkMapBorder(start);
                const end = this.parseCoordinates(road.coorSecond);
                this.checkMapBorder(end);

                this.roads.push({
                    start: { x: start.x, y: start.y },
                    end: { x: end.x, y: end.y }
                });
            } catch (error) {
                console.error('Ошибка парсинга дороги:', road, error);
            }
        });

        console.log(`Добавлено ${this.roads.length} дорог`);
        this.redrawMap(); // Перерисовываем карту с дорогами
    }

    //Прорисовка дрорг
    drawRoads = () => {
        if (!this.ctx || this.roads.length === 0) return;

        this.ctx.strokeStyle = this.roadColor;
        this.ctx.lineWidth = this.roadWidth;
        this.ctx.lineCap = 'round';

        this.roads.forEach(road => {
            this.drawRoad(road);
        });
    }

    drawRoad = (road) => {
        //const x = this.scale * (point.x - this.MinX) / (this.MaxX - this.MinX);
        //const y = this.scale * (this.MaxY - point.y) / (this.MaxY - this.MinY);

        const startX = this.scale * ((road.start.x - this.MinX) / (this.MaxX - this.MinX) + 1);
        const startY = this.scale * ((this.MaxY - road.start.y) / (this.MaxY - this.MinY) + 1);
        const endX = this.scale * ((road.end.x - this.MinX) / (this.MaxX - this.MinX) + 1);
        const endY = this.scale * ((this.MaxY - road.end.y) / (this.MaxY - this.MinY) + 1);

        this.ctx.beginPath();
        this.ctx.moveTo(startX, startY);
        this.ctx.lineTo(endX, endY);
        this.ctx.stroke();
    }

    //TODO
    //changeDriverLocation = async (driverId, lat, log) => {
    //    
    //}

    setupEventListeners = () => {
        // Клик по точке для информации
        this.canvas.addEventListener('click', (e) => {
            const rect = this.canvas.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            const point = this.findPointAt(x, y);
            if (point) {
                this.showPointInfo(point);
            }
        });

        // Масштабирование колесиком
        this.canvas.addEventListener('wheel', (e) => {
            e.preventDefault();
            const delta = e.deltaY > 0 ? 0.9 : 1.1;
            this.scale = Math.max(10, Math.min(1000, this.scale * delta));
            this.redrawMap();
        });
    }

    showPointInfo = (point) => {
        let info = `Координаты: ${point.coords}`;
        
        if (point.facilityId !== 0) {
            info = `Установка: ${point.name}\nID: ${point.facilityId}\n${info}`;
        } else {
            info = `Перекресток\n${info}`;
        }
        
        alert(info);
    }
}

const mapService = new MapService('mapCanvas');