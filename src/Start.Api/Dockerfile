# 1. Estágio de Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# 2. Estágio de Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia e restaura dependências
COPY ["Start.Api.csproj", "./"]
RUN dotnet restore "Start.Api.csproj"

# Copia os arquivos da aplicação
COPY . .
RUN dotnet build "Start.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 3. Estágio de Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Start.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 4. Estágio Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Start.Api.dll"]