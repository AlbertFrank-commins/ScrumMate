# Módulo C (Ezequiel). Se construye desde la raíz del repo: docker build -f backend/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY backend/ ./backend/
RUN dotnet restore backend/src/ScrumMate.Api/ScrumMate.Api.csproj
RUN dotnet publish backend/src/ScrumMate.Api/ScrumMate.Api.csproj -c Release -o /app/publish --no-restore

# Imagen de migraciones (bundle de EF Core). Se construye con: docker build --target migraciones -f backend/Dockerfile .
# La usa el Job "migraciones" de Kubernetes antes de actualizar la API.
FROM build AS migraciones-build
RUN dotnet tool install --global dotnet-ef --version 8.0.11
ENV PATH="${PATH}:/root/.dotnet/tools"
RUN dotnet ef migrations bundle \
    --project backend/src/ScrumMate.Infrastructure/ScrumMate.Infrastructure.csproj \
    --startup-project backend/src/ScrumMate.Api/ScrumMate.Api.csproj \
    --configuration Release --self-contained -r linux-x64 \
    -o /app/efbundle

FROM mcr.microsoft.com/dotnet/runtime-deps:8.0 AS migraciones
WORKDIR /app
COPY --from=migraciones-build /app/efbundle ./efbundle
USER app
ENTRYPOINT ["/bin/sh", "-c", "./efbundle --connection \"$ConnectionStrings__Default\""]

# Imagen de la API (es la etapa por defecto porque va al final)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
COPY prompts/ ./prompts/
ENV ASPNETCORE_URLS=http://+:8080 \
    Ollama__RutaPrompts=/app/prompts
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "ScrumMate.Api.dll"]
