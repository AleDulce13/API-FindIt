
# ETAPA 1: COMPILACION
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copiar todo el repositorio
COPY . .

# Restaurar dependencias del proyecto API
RUN dotnet restore "FindItAPI/FindItAPI.csproj"

# Compilar y publicar
RUN dotnet publish "FindItAPI/FindItAPI.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ETAPA 2: EJECUCION
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "FindItAPI.dll"]