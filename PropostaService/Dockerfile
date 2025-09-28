# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY src/Bmg.Proposta.Api/Bmg.Proposta.Api.csproj ./Bmg.Proposta.Api/
COPY src/Bmg.Proposta.Application/Bmg.Proposta.Application.csproj ./Bmg.Proposta.Application/
COPY src/Bmg.Proposta.Domain/Bmg.Proposta.Domain.csproj ./Bmg.Proposta.Domain/
COPY src/Bmg.Proposta.Infra.Config/Bmg.Proposta.Infra.Config.csproj ./Bmg.Proposta.Infra.Config/
COPY src/Bmg.Proposta.Infra.Data/Bmg.Proposta.Infra.Data.csproj ./Bmg.Proposta.Infra.Data/
COPY src/Bmg.Proposta.CrossCutting/Bmg.Proposta.CrossCutting.csproj ./Bmg.Proposta.CrossCutting/

# Restore dependencies
RUN dotnet restore ./Bmg.Proposta.Api/Bmg.Proposta.Api.csproj

# Copy source code (excluding .vs and other temp directories)
COPY src/Bmg.Proposta.Api/ ./Bmg.Proposta.Api/
COPY src/Bmg.Proposta.Application/ ./Bmg.Proposta.Application/
COPY src/Bmg.Proposta.Domain/ ./Bmg.Proposta.Domain/
COPY src/Bmg.Proposta.Infra.Config/ ./Bmg.Proposta.Infra.Config/
COPY src/Bmg.Proposta.Infra.Data/ ./Bmg.Proposta.Infra.Data/
COPY src/Bmg.Proposta.CrossCutting/ ./Bmg.Proposta.CrossCutting/

# Build the application
RUN dotnet build ./Bmg.Proposta.Api/Bmg.Proposta.Api.csproj -c Release --no-restore

# Publish the application
RUN dotnet publish ./Bmg.Proposta.Api/Bmg.Proposta.Api.csproj -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN groupadd -r appgroup && useradd -r -g appgroup appuser

# Copy published application
COPY --from=build /app/publish .

# Change ownership to non-root user
RUN chown -R appuser:appgroup /app
USER appuser

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Start the application
ENTRYPOINT ["dotnet", "Bmg.Proposta.Api.dll"]