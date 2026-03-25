FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["TravelPlanner.slnx", "./"]
COPY ["src/TravelPlanner.Api/TravelPlanner.Api.csproj", "src/TravelPlanner.Api/"]
COPY ["src/TravelPlanner.Application/TravelPlanner.Application.csproj", "src/TravelPlanner.Application/"]
COPY ["src/TravelPlanner.Infrastructure/TravelPlanner.Infrastructure.csproj", "src/TravelPlanner.Infrastructure/"]
RUN dotnet restore "src/TravelPlanner.Api/TravelPlanner.Api.csproj"

COPY . .
RUN dotnet publish "src/TravelPlanner.Api/TravelPlanner.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TravelPlanner.Api.dll"]

