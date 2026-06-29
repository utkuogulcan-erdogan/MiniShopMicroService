FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MiniShop.ApiGateway/MiniShop.ApiGateway.csproj", "MiniShop.ApiGateway/"]
RUN dotnet restore "MiniShop.ApiGateway/MiniShop.ApiGateway.csproj"
COPY . .
WORKDIR "/src/MiniShop.ApiGateway"
RUN dotnet build "./MiniShop.ApiGateway.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MiniShop.ApiGateway.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MiniShop.ApiGateway.dll"]
