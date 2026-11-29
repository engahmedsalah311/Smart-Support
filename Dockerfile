
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY SmartSupport.Api/SmartSupport.Api.csproj SmartSupport.Api/

RUN dotnet restore SmartSupport.Api/SmartSupport.Api.csproj

COPY . .

RUN dotnet publish SmartSupport.Api/SmartSupport.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "SmartSupport.Api.dll"]
