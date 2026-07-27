FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["MiniERP.Api.csproj", "./"]
RUN dotnet restore "MiniERP.Api.csproj"

COPY . .
RUN dotnet build "MiniERP.Api.csproj" -c Release -o /app/build --no-restore

FROM build AS publish
RUN dotnet publish "MiniERP.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MiniERP.Api.dll"]
