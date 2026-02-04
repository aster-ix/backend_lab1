var builder = WebApplication.CreateBuilder(args); // билдер приложения



var app = builder.Build(); // билдим приложение


app.UseHttpsRedirection(); // редирект http на https

app.MapGet("/", () =>
{
    // главная страница / с заголовком и кнопкой на page2
    var response = "<h1>Василенко Наталия 241-333</h1>\nТестовая стартовая страница\n<a href=\"/page2\"><button>Перейти на другую страницу</button></a>";
    return Results.Content(response, "text/html; charset=utf-8"); // возвращение текста в виде html текста с кодировкой
});


app.MapGet("/page2", () =>
{
    // аналогично / тут страница page2 но уже с картинкой дополнительно
    var response = "<h1>2-ая страница</h1> <img src=https://i.pinimg.com/736x/8f/4d/b4/8f4db4e31ec9e20a753d63ff1edd4c8b.jpg> \n <a href=\"/\"><button>Перейти на другую страницу</button></a>";
    return Results.Content(response, "text/html; charset=utf-8");
});

app.Run(); // запуск приложения
