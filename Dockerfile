FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ApiProductosDocker.csproj", "./"]
RUN dotnet restore "ApiProductosDocker.csproj"

COPY . .
RUN dotnet publish "ApiProductosDocker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiProductosDocker.dll"]