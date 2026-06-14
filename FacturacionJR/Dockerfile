#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["FacturacionJR/FacturacionJR.csproj", "FacturacionJR/"]
RUN dotnet restore "FacturacionJR/FacturacionJR.csproj"
COPY . .
WORKDIR "/src/FacturacionJR"
RUN dotnet build "FacturacionJR.csproj" -c Release -o /app/build

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "FacturacionJR.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Apply migrations and update database
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS migrate
WORKDIR /src
COPY ["FacturacionJR/FacturacionJR.csproj", "FacturacionJR/"]
RUN dotnet restore "FacturacionJR/FacturacionJR.csproj"
COPY --from=publish /app/publish .  # Copy the published app
WORKDIR "/src/FacturacionJR"
RUN dotnet ef database update --context ApplicationContext --startup-project ../ -c FacturacionJRContext

# Stage 4: Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FacturacionJR.dll"]
