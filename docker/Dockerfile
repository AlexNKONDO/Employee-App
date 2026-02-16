# ====================================
# Stage 1: Build
# ====================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier le fichier csproj et restaurer
COPY ["EmployeeApp.Web/EmployeeApp.Web.csproj", "EmployeeApp.Web/"]
RUN dotnet restore "EmployeeApp.Web/EmployeeApp.Web.csproj"

# Copier tout le code source
COPY . .
WORKDIR "/src/EmployeeApp.Web"

# Compiler et publier
RUN dotnet build "EmployeeApp.Web.csproj" -c Release -o /app/build
RUN dotnet publish "EmployeeApp.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ====================================
# Stage 2: Runtime (Application uniquement)
# ====================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copier les fichiers publiés
COPY --from=build /app/publish .

# Exposer les ports
EXPOSE 80
EXPOSE 443

# Variables d'environnement par défaut
ENV ASPNETCORE_URLS=http://+:80

# Démarrer l'application (PAS de migrations ici)
ENTRYPOINT ["dotnet", "EmployeeApp.Web.dll"]