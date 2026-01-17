FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем проект
COPY *.csproj ./
RUN dotnet restore

# Копируем все файлы
COPY . ./

# Собираем с указанием имени проекта
RUN dotnet build -c Release --no-restore
RUN dotnet publish -c Release -o /app/publish

# Финальный образ
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Проверяем, что файлы есть
RUN ls -la

ENTRYPOINT ["dotnet", "vsad3.dll"]