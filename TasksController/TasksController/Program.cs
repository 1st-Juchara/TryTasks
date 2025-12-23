using BusinessLogic.Auth.Jwt;
using BusinessLogic.Auth;
using DataAccess;
using DataAccess.Repositories;
using Microsoft.OpenApi.Models;
using BusinessLogic.Services;
using TasksController;

var builder = WebApplication.CreateBuilder(args);
//работа с БД
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<DriverTasksRepository>();
builder.Services.AddScoped<RoadMapRepository>();
//Сервисы
builder.Services.AddScoped<WorkTaskService>();
builder.Services.AddScoped<RoadMapService>();
//Аутентификация 
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<JwtService>();
builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection("AuthSettings"));
builder.Services.AddAuth(builder.Configuration);

// Зарегестрировали контекст в DI
builder.Services.AddDataAccess();

builder.Services.AddControllers();
//builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(c => {
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

	// Добавляем поддержку JWT в Swagger
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
		Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
		Name = "Authorization",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT"
	});

	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});

//Web Sockets
builder.Services.AddCors(options => {
	options.AddPolicy("AllowAll", policy => {
		policy.WithOrigins(
				"http://localhost:8080",      // Live Server
				"http://127.0.0.1:5500",      // Live Server альтернативный
				"http://localhost:5500",      // Live Server
				"https://localhost:7295",
				"http://localhost:7295",
				"http://localhost:5173",
				"https://localhost:5173")
			  .AllowCredentials()
			  .AllowAnyMethod()
			  .AllowAnyHeader();
	});
});
builder.Services.AddSignalR();
builder.Services.AddScoped<DriverHub>();



var app = builder.Build();

// Включаем CORS ДО MapHub
app.UseCors("AllowAll");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

// Настройка маршрутов
app.MapControllers();
app.MapHub<DriverHub>("/driver-hub");

//healthcheck
app.MapGet("/api/health", () => "Server is healt" +
"hy!");
app.MapGet("/driver-hub/health", () => "SignalR Hub is available!");

app.Run();
