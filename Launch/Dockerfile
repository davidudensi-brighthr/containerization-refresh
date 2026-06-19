# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and all project files
COPY Store.Api/Store.Api.csproj Store.Api/
COPY Users.Api/Users.Api.csproj Users.Api/
COPY Launch/Launch.csproj Launch/

# Restore dependencies for Launch project (will restore all referenced projects)
WORKDIR /src/Launch
RUN dotnet restore

# Copy all source files
WORKDIR /src
COPY Store.Api/ Store.Api/
COPY Users.Api/ Users.Api/
COPY Launch/ Launch/

# Build and publish
WORKDIR /src/Launch
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Expose ports
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "Launch.dll"]
