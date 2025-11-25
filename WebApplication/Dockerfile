# Используем SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файлы проектов
COPY ./ClassLibrary/ClassLibrary.csproj ./ClassLibrary/
COPY ./WebApplication/WebApplication.csproj ./WebApplication/

# Восстанавливаем зависимости только для веб-приложения
RUN dotnet restore ./WebApplication/WebApplication.csproj

# Копируем остальной код
COPY . .

# Собираем проект
RUN dotnet publish ./WebApplication/WebApplication.csproj -c Release -o /app/out

# Этап запуска
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "WebApplication.dll"]
