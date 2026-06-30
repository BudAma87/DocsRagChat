# Multi-stage build for the .NET API (architecture §13).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore (copy csproj files first for layer caching).
COPY global.json Directory.Build.props ./
COPY src/FoundryDocsChat.Api/FoundryDocsChat.Api.csproj src/FoundryDocsChat.Api/
COPY src/FoundryDocsChat.Application/FoundryDocsChat.Application.csproj src/FoundryDocsChat.Application/
COPY src/FoundryDocsChat.Domain/FoundryDocsChat.Domain.csproj src/FoundryDocsChat.Domain/
COPY src/FoundryDocsChat.Infrastructure/FoundryDocsChat.Infrastructure.csproj src/FoundryDocsChat.Infrastructure/
RUN dotnet restore src/FoundryDocsChat.Api/FoundryDocsChat.Api.csproj

# Build + publish.
COPY . .
RUN dotnet publish src/FoundryDocsChat.Api/FoundryDocsChat.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FoundryDocsChat.Api.dll"]
