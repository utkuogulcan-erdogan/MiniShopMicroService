FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MiniShop.CatalogService.WebApi/MiniShop.CatalogService.WebApi.csproj", "MiniShop.CatalogService.WebApi/"]
COPY ["MiniShop.CatalogService.Infrastructure/MiniShop.CatalogService.Infrastructure.csproj", "MiniShop.CatalogService.Infrastructure/"]
COPY ["MiniShop.CatalogService.Business/MiniShop.CatalogService.Business.csproj", "MiniShop.CatalogService.Business/"]
COPY ["MiniShop.CatalogService.Domain/MiniShop.CatalogService.Domain.csproj", "MiniShop.CatalogService.Domain/"]
COPY ["MiniShop.CatalogService.Contracts/MiniShop.CatalogService.Contracts.csproj", "MiniShop.CatalogService.Contracts/"]
RUN dotnet restore "MiniShop.CatalogService.WebApi/MiniShop.CatalogService.WebApi.csproj"
COPY . .
WORKDIR "/src/MiniShop.CatalogService.WebApi"
RUN dotnet build "./MiniShop.CatalogService.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MiniShop.CatalogService.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MiniShop.CatalogService.WebApi.dll"]
