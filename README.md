# Containerization Solution - Monolithic Architecture

This solution runs as a monolith using the **Launch** project as the entry point.

## Project Structure

- **Launch/** - Main entry point that hosts the entire application
- **Store.Api/** - Store API components (controllers, services)
- **Users.Api/** - Users API components (controllers, services)

## Running the Application

### Local Development

Run the entire application from the Launch project:

```bash
cd Launch
dotnet run
```

The application will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

### Docker

Build and run using Docker Compose:

```bash
docker-compose up --build
```

The containerized application will be available at:
- HTTP: http://localhost:5000

Or build and run the Docker image directly:

```bash
docker build -t launch-app -f Launch/Dockerfile .
docker run -p 5000:8080 launch-app
```

## API Endpoints

All controllers from both Store.Api and Users.Api are available:

- `GET /api/store/weatherforecast` - Store API weather forecast
- `GET /api/users/weatherforecast` - Users API weather forecast

Access the OpenAPI documentation in development mode at:
- http://localhost:5000/openapi/v1.json

## Architecture

The Launch project uses ASP.NET Core's `AddApplicationPart` to load controllers from both Store.Api and Users.Api assemblies, hosting them in a single process as a monolithic application.
