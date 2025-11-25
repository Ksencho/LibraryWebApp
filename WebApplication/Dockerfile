# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Копируем решение и восстанавливаем зависимости
COPY *.sln ./
COPY ClassLibrary/*.csproj ./ClassLibrary/
COPY WebApplication/*.csproj ./WebApplication/
RUN dotnet restore

# Копируем остальной код
COPY . ./
RUN dotnet publish WebApplication/WebApplication.csproj -c Release -o out

# Этап запуска
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApplication.dll"]
