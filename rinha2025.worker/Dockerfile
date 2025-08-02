FROM mcr.microsoft.com/dotnet/runtime:9.0-alpine-amd64 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine-amd64 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["rinha2025.worker/rinha2025.worker.csproj", "rinha2025.worker/"]
COPY ["rinha2025.shared/rinha2025.shared.csproj", "rinha2025.shared/"]
RUN dotnet restore "./rinha2025.worker/rinha2025.worker.csproj"
COPY . .
WORKDIR "/src/rinha2025.worker"
RUN dotnet build "./rinha2025.worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./rinha2025.worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "rinha2025.worker.dll"]