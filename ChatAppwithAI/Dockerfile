# ---------- BUILD STAGE ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file first (cache-friendly)
COPY ChatAppwithAI/ChatAppwithAI.csproj ChatAppwithAI/
RUN dotnet restore ChatAppwithAI/ChatAppwithAI.csproj

# Copy everything else
COPY . .

# Publish
WORKDIR /src/ChatAppwithAI
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# ---------- RUNTIME STAGE ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ChatAppwithAI.dll"]
