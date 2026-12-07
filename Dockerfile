FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EsportsLeague.API/EsportsLeague.API.csproj", "EsportsLeague.API/"]
RUN dotnet restore "EsportsLeague.API/EsportsLeague.API.csproj"

COPY . .
WORKDIR "/src/EsportsLeague.API"
RUN dotnet publish "EsportsLeague.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EsportsLeague.API.dll"]
