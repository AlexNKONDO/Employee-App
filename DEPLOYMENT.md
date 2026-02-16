# 🚀 Guide de Déploiement - EmployeeApp

Ce document détaille toutes les procédures de déploiement pour les environnements de développement, test, et production.

---

## Prérequis

### Tous les Environnements
- .NET 8 Runtime
- SQL Server 2022 (ou Azure SQL Database)
- Git

### Docker (Développement)
- Docker Desktop

---

## Développement Local

### Configuration Initiale
```bash
# 1. Cloner le repository
git clone https://github.com/votre-org/EmployeeApp.git
cd EmployeeApp

# 2. Restaurer les packages
dotnet restore

# 3. Configurer la base de données
cd EmployeeApp.Web
cp appsettings.json appsettings.Development.json
```

**Éditer `appsettings.Development.json` :**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmployeeAppDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "PasswordPolicy": {
    "MinLength": 6,
    "RequiredSpecialChars": 1
  }
}
```

### Migrations EF Core
```bash
# Créer une nouvelle migration
dotnet ef migrations add InitialCreate

# Appliquer les migrations
dotnet ef database update

```

### Démarrer l'application
```bash
dotnet run --launch-profile https
```

**URL :**
-  HTTPS : https://localhost:5001
-  HTTP : http://localhost:5004

---

## Docker Local

### Démarrage Rapide
```bash
cd docker
docker-compose up -d
```

### Configuration HTTPS (Certificat de Développement)
```bash
# Générer le certificat
dotnet dev-certs https -ep ./https/aspnetapp.pfx -p GebSt4rsCert

# Faire confiance au certificat (Windows)
dotnet dev-certs https --trust

# Vérifier
ls ./https/aspnetapp.pfx
```

### Démarrage Complet (Avec Build)
```bash
# Nettoyer l'environnement
docker-compose down -v

# Rebuild les images
docker-compose build --no-cache

# Lancer
docker-compose up -d

# Suivre les logs
docker-compose logs -f

# En cas d'erreur essayer les commandes à tour de role
docker-compose logs -f webapp
docker-compose logs -f migration

```

### Démarrage Séquentiel (Debugging)
```bash
# 1. SQL Server seulement
docker-compose up -d sqlserver
sleep 60

# 2. Vérifier SQL Server
docker exec employeeapp-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P Pwd2ex_Sp@rk -Q "SELECT 1"

# 3. Migration
docker-compose up migration
docker wait employeeapp-migration

# 4. WebApp
docker-compose up -d webapp
```

### Accès aux Services

| Service | URL | Credentials |
|---------|-----|-------------|
| **Application HTTP** | http://localhost:8080 | - |
| **Application HTTPS** | https://localhost:8443 | - |
| **SQL Server** | localhost:1433 | sa / Pwd2ex_Sp@rk |

### Supprimer tout
```bash
docker-compose down -v
docker system prune -a
```

---

## CI/CD

### Azure DevOps Pipeline

**Fichier :** `.azure-pipelines/azure-pipelines.yml`
```yaml
trigger:
  branches:
    include:
      - main
      - develop

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'
  dockerRegistry: 'yourregistry.azurecr.io'
  imageName: 'employeeapp'

stages:
  - stage: Build
    displayName: 'Build and Test'
    jobs:
      - job: Build
        steps:
          - task: UseDotNet@2
            inputs:
              version: '8.0.x'

          - task: DotNetCoreCLI@2
            displayName: 'Restore'
            inputs:
              command: 'restore'

          - task: DotNetCoreCLI@2
            displayName: 'Build'
            inputs:
              command: 'build'
              arguments: '--configuration $(buildConfiguration)'

          - task: Docker@2
            displayName: 'Build Docker Images'
            inputs:
              command: 'build'
              dockerfile: 'docker/Dockerfile'
              tags: |
                $(Build.BuildId)
                latest

  - stage: DeployDev
    displayName: 'Deploy to Development'
    dependsOn: Build
    condition: succeeded()
    jobs:
      - job: RunMigrations
        steps:
          - task: Docker@2
            displayName: 'Run Migration Job'
            inputs:
              command: 'run'
              arguments: '--rm --network employeeapp-network -e ConnectionStrings__DefaultConnection="$(DevConnectionString)" $(dockerRegistry)/$(imageName)-migration:$(Build.BuildId)'

      - job: DeployApp
        dependsOn: RunMigrations
        steps:
          - task: Docker@2
            displayName: 'Deploy WebApp'
            inputs:
              command: 'run'
              arguments: '-d -p 80:80 -e ASPNETCORE_ENVIRONMENT=Development -e ConnectionStrings__DefaultConnection="$(DevConnectionString)" $(dockerRegistry)/$(imageName):$(Build.BuildId)'

  - stage: DeployProduction
    displayName: 'Deploy to Production'
    dependsOn: DeployDev
    condition: and(succeeded(), eq(variables['Build.SourceBranch'], 'refs/heads/main'))
    jobs:
      - deployment: DeployProd
        environment: 'Production'
        strategy:
          runOnce:
            deploy:
              steps:
                - task: Docker@2
                  displayName: 'Backup Database'
                  inputs:
                    command: 'run'
                    arguments: 'your-backup-script'

                - task: Docker@2
                  displayName: 'Run Migration Job'
                  inputs:
                    command: 'run'
                    arguments: '--rm -e ConnectionStrings__DefaultConnection="$(ProdConnectionString)" $(dockerRegistry)/$(imageName)-migration:$(Build.BuildId)'

                - task: Docker@2
                  displayName: 'Deploy WebApp'
                  inputs:
                    command: 'run'
                    arguments: '-d -p 443:443 -e ASPNETCORE_ENVIRONMENT=Production -e ConnectionStrings__DefaultConnection="$(ProdConnectionString)" $(dockerRegistry)/$(imageName):$(Build.BuildId)'
```

##  Environnements

### Développement (Dev)
---

### Intégration/Staging
---

### Production
---

##  Monitoring

### Logs

**Voir les logs en temps réel :**
```bash
# Docker
docker-compose logs -f webapp

# Linux (systemd)
journalctl -u employeeapp -f

# Windows (Event Viewer)
# Applications and Services Logs > Microsoft > Windows > ASP.NET Core
```

---

## 🔧 Troubleshooting

### Problème : L'application ne démarre pas

**Pistes :**

1. **Vérifier les logs :**
```bash
docker logs employeeapp-webapp --tail 100
```

2. **Vérifier la connexion SQL :**
```bash
docker exec employeeapp-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P VotreMotDePasse -Q "SELECT 1"
```

3. **Vérifier les variables d'environnement :**
```bash
docker exec employeeapp-webapp printenv | grep ASPNETCORE
```

---

### Problème : Migrations Échouent

**Pistes :**

1. **Vérifier que SQL Server est prêt :**
```bash
docker logs employeeapp-sqlserver | grep "SQL Server is now ready"
```

2. **Vérifier le mot de passe :**
```yaml
# Dans docker-compose.yml
SA_PASSWORD: Pwd2ex_Sp@rk  # ← Doit correspondre partout
```

3. **Relancer la migration manuellement :**
```bash
docker-compose up migration
```

---

### Problème : HTTPS Ne Fonctionne Pas

**Symptômes :**
```
Unable to configure HTTPS endpoint
Certificate file not found
```

**Solutions :**

1. **Régénérer le certificat :**
```bash
dotnet dev-certs https -ep ./https/aspnetapp.pfx -p GebSt4rsCert --trust
```

2. **Vérifier le volume :**
```bash
docker exec employeeapp-webapp ls -la /https/
```

3. **Tester en HTTP seulement :**
```yaml
# Utiliser docker-compose-http-only.yml temporairement
docker-compose -f docker-compose-http-only.yml up -d
```

---

**Dernière mise à jour :** 2025-02-15