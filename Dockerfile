FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files for caching restore layer
COPY Ordinace.sln* .
COPY src/Ordinace.Domain/Ordinace.Domain.csproj src/Ordinace.Domain/
COPY src/Ordinace.Application/Ordinace.Application.csproj src/Ordinace.Application/
COPY src/Ordinace.Persistence/Ordinace.Persistence.csproj src/Ordinace.Persistence/
COPY src/Ordinace.Presentation/Ordinace.Presentation.csproj src/Ordinace.Presentation/
COPY tests/Ordinace.UnitTests/Ordinace.UnitTests.csproj tests/Ordinace.UnitTests/

RUN dotnet restore

# Copy entire source
COPY . .

# Run automated tests during Docker build to guarantee build quality
RUN dotnet test tests/Ordinace.UnitTests/Ordinace.UnitTests.csproj -c Release

# Publish web application
WORKDIR /src/src/Ordinace.Presentation
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Ordinace.Presentation.dll"]
