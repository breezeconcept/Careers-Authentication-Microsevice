# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution file
COPY AuthSystem.sln ./

# Copy csproj files into the same structure as your repo
COPY src/AuthSystem.API/*.csproj ./src/AuthSystem.API/
COPY src/AuthSystem.Domain/*.csproj ./src/AuthSystem.Domain/
COPY src/AuthSystem.Infrastructure/*.csproj ./src/AuthSystem.Infrastructure/
COPY src/AuthSystem.Application/*.csproj ./src/AuthSystem.Application/

# Restore dependencies
RUN dotnet restore AuthSystem.sln

# Copy everything else
COPY . .

# Publish
RUN dotnet publish src/AuthSystem.API/AuthSystem.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:$PORT
EXPOSE 8080

ENTRYPOINT ["dotnet", "AuthSystem.API.dll"]
