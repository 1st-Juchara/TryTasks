using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess;

// Класс для внедрения контекста в DI-контейнер
/* 
DI-контейнер — это инструмент для автоматического управления зависимостями в приложении. 
Он создает и предоставляет экземпляры классов, которые требуются другим классам, 
избавляя разработчика от ручного создания объектов через new.
*/
public static class Extensions
{
	public static IServiceCollection AddDataAccess(this IServiceCollection serviceCollection)
	{
		//serviceCollection.AddScoped<INoteRepository, NoteRepository>();
		//Регестрируем контекст с данными, указываем connection string к БД
		serviceCollection.AddDbContext<AppContext>(x => {
			x.UseNpgsql(connectionString: "Host=localhost;Database=TasksDb;Username=postgres;Password=1234");
		});
		return serviceCollection;
	}
}