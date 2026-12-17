FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY ["src/FoodHub.API/FoodHub.API.csproj", "src/FoodHub.API/"]
COPY ["src/FoodHub.Application/FoodHub.Application.csproj", "src/FoodHub.Application/"]
COPY ["src/FoodHub.Domain/FoodHub.Domain.csproj", "src/FoodHub.Domain/"]
COPY ["src/FoodHub.Infrastructure/FoodHub.Infrastructure.csproj", "src/FoodHub.Infrastructure/"]
RUN dotnet restore "src/FoodHub.API/FoodHub.API.csproj"

COPY src/ src/
RUN dotnet publish "src/FoodHub.API/FoodHub.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "FoodHub.API.dll"]
