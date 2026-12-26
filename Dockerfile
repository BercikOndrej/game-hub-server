# ---- Build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /source

# Copy project files first so the restore layer is reused until dependencies change
COPY src/GameHub.Api/GameHub.Api.csproj src/GameHub.Api/
COPY src/GameHub.Application/GameHub.Application.csproj src/GameHub.Application/
COPY src/GameHub.Domain/GameHub.Domain.csproj src/GameHub.Domain/
COPY src/GameHub.Infrastructure/GameHub.Infrastructure.csproj src/GameHub.Infrastructure/
RUN dotnet restore src/GameHub.Api/GameHub.Api.csproj

COPY src/ src/
RUN dotnet publish src/GameHub.Api/GameHub.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# ---- Runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .

# Non-root user provided by the base image
USER $APP_UID

# Default port of the ASP.NET Core base image
EXPOSE 8080

# Requires ConnectionStrings__DefaultConnection at runtime (user secrets are not in the image)
# Run with `docker run --init` (compose: `init: true`): as PID 1, dotnet hangs at 100% CPU
# instead of exiting when startup throws, so restart policies would never kick in
ENTRYPOINT ["dotnet", "GameHub.Api.dll"]
