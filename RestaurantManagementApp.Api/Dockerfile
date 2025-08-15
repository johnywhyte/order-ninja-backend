# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["RestaurantManagementApp.Api/RestaurantManagementApp.Api.csproj", "RestaurantManagementApp.Api/"]
COPY ["RestaurantManagementApp.DbService/RestaurantManagementApp.DbService.csproj", "RestaurantManagementApp.DbService/"]
COPY ["RestaurantManagementApp.Modules/RestaurantManagementApp.Modules.csproj", "RestaurantManagementApp.Modules/"]
COPY ["RestaurantManagementApp.Dtos/RestaurantManagementApp.Dtos.csproj", "RestaurantManagementApp.Dtos/"]
COPY ["RestaurantManagementApp.Utils/RestaurantManagementApp.Utils.csproj", "RestaurantManagementApp.Utils/"]
COPY ["RestaurantManagementApp.Extension/RestaurantManagementApp.Extension.csproj", "RestaurantManagementApp.Extension/"]
COPY ["RestaurantManagementApp.Shared/RestaurantManagementApp.Shared.csproj", "RestaurantManagementApp.Shared/"]
RUN dotnet restore "./RestaurantManagementApp.Api/RestaurantManagementApp.Api.csproj"
COPY . .
WORKDIR "/src/RestaurantManagementApp.Api"
RUN dotnet build "./RestaurantManagementApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./RestaurantManagementApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantManagementApp.Api.dll"]