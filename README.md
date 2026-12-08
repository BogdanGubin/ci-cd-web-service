# User Management REST API

## Опис сервісу
RESTful вебсервіс для управління даними користувачів (CRUD-операції: створення, отримання списку та конкретного запису, оновлення та видалення). Дані зберігаються в оперативній пам'яті (In-Memory) за допомогою сховища зі статусом Singleton.

## Технології та фреймворк
* **Мова програмування:** C#
* **Платформа та фреймворк:** .NET 10 / ASP.NET Core Web API
* **Тестування:** xUnit, Moq
* **Контейнеризація:** Docker

## Збірка та запуск Docker-образу

1. Зібрати Docker-образ (з кореневої директорії проєкту):
   docker build -t webapplication1-api .

2. Запустити контейнер:
   docker run -d -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development --name my-web-api webapplication1-api

3. Документація Swagger доступна за адресою: http://localhost:8080/swagger

## Запуск unit-тестів
Для запуску тестів виконайте команду з кореневої директорії проєкту:
   dotnet test
test
test
