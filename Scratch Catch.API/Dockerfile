#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Scratch Catch.API/Scratch Catch.API.csproj", "Scratch Catch.API/"]
COPY ["Scratch Catch.Application/Scratch Catch.Application.csproj", "Scratch Catch.Application/"]
COPY ["Scratch Catch.Domain/Scratch Catch.Domain.csproj", "Scratch Catch.Domain/"]
COPY ["Scratch Catch.Infrastructure/Scratch Catch.Infrastructure.csproj", "Scratch Catch.Infrastructure/"]
COPY ["Scratch Catch.Persistence/Scratch Catch.Persistence.csproj", "Scratch Catch.Persistence/"]
COPY ["Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "./Scratch Catch.API/Scratch Catch.API.csproj"
COPY . .
WORKDIR "/src/Scratch Catch.API"
RUN dotnet build "./Scratch Catch.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Scratch Catch.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN mkdir -p /app/uploads && chown -R app:app /app/uploads
COPY ["SCRATCH.png", "/app/uploads/SCRATCH.png"]

USER app

ENTRYPOINT ["dotnet", "Scratch Catch.API.dll"]