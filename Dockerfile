# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution file
COPY AuthSystem.sln ./

# Copy project files first (better for Docker layer caching)
COPY src/AuthSystem.API/*.csproj ./AuthSystem.API/
COPY src/AuthSystem.Domain/*.csproj ./AuthSystem.Domain/
COPY src/AuthSystem.Infrastructure/*.csproj ./AuthSystem.Infrastructure/
COPY src/AuthSystem.Application/*.csproj ./AuthSystem.Application/

# Restore dependencies
RUN dotnet restore AuthSystem.sln

# Copy everything else
COPY . ./

# Publish only the API project (entrypoint)
RUN dotnet publish ./src/AuthSystem.API -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copy published output
COPY --from=build /app/publish .

# Render uses $PORT, so we configure it dynamically
ENV ASPNETCORE_URLS=http://+:$PORT
EXPOSE 8080

ENTRYPOINT ["dotnet", "AuthSystem.API.dll"]
