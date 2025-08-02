FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine-amd64 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine-amd64 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["rinha2025/rinha2025.csproj", "rinha2025/"]
COPY ["rinha2025.shared/rinha2025.shared.csproj", "rinha2025.shared/"]
RUN dotnet restore "./rinha2025/rinha2025.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "./rinha2025/rinha2025.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./rinha2025/rinha2025.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
USER root
RUN apk add --no-cache curl

WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "rinha2025.dll"]