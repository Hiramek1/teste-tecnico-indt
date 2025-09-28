# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY src/Bmg.Contratacao.Api/Bmg.Contratacao.Api.csproj ./Bmg.Contratacao.Api/
COPY src/Bmg.Contratacao.Application/Bmg.Contratacao.Application.csproj ./Bmg.Contratacao.Application/
COPY src/Bmg.Contratacao.Domain/Bmg.Contratacao.Domain.csproj ./Bmg.Contratacao.Domain/
COPY src/Bmg.Contratacao.Infra.Config/Bmg.Contratacao.Infra.Config.csproj ./Bmg.Contratacao.Infra.Config/
COPY src/Bmg.Contratacao.Infra.Data/Bmg.Contratacao.Infra.Data.csproj ./Bmg.Contratacao.Infra.Data/
COPY src/Bmg.Contratacao.CrossCutting/Bmg.Contratacao.CrossCutting.csproj ./Bmg.Contratacao.CrossCutting/

# Restore dependencies
RUN dotnet restore ./Bmg.Contratacao.Api/Bmg.Contratacao.Api.csproj

# Copy source code (excluding .vs and other temp directories)
COPY src/Bmg.Contratacao.Api/ ./Bmg.Contratacao.Api/
COPY src/Bmg.Contratacao.Application/ ./Bmg.Contratacao.Application/
COPY src/Bmg.Contratacao.Domain/ ./Bmg.Contratacao.Domain/
COPY src/Bmg.Contratacao.Infra.Config/ ./Bmg.Contratacao.Infra.Config/
COPY src/Bmg.Contratacao.Infra.Data/ ./Bmg.Contratacao.Infra.Data/
COPY src/Bmg.Contratacao.CrossCutting/ ./Bmg.Contratacao.CrossCutting/

# Build the application
RUN dotnet build ./Bmg.Contratacao.Api/Bmg.Contratacao.Api.csproj -c Release --no-restore

# Publish the application
RUN dotnet publish ./Bmg.Contratacao.Api/Bmg.Contratacao.Api.csproj -c Release -o /app/publish --no-build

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
ENTRYPOINT ["dotnet", "Bmg.Contratacao.Api.dll"]