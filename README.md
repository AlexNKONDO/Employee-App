# 🏢 EmployeeApp - Système de Gestion des Employés

Application ASP.NET Core 8 de gestion d'authentification d'employés avec architecture en couches, CQRS et patterns professionnels.

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)](https://www.docker.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-red.svg)](https://www.microsoft.com/sql-server)

---

## Fonctionnalités

### Authentification Sécurisée
- **Inscription** avec validation robuste (username, email, nom)
- **Connexion** avec username OU email
- **Gestion de session** avec cookies sécurisés (HttpOnly, SameSite, Secure)
- **Déconnexion** avec suppression de session

### Gestion de Profil
- Page de profil protégée (authentification requise)
- Modification du nom et du mot de passe
- Username et Email en lecture seule (non modifiables)

### Sécurité
- **Politique de mot de passe configurable** (longueur min, caractères spéciaux)
- **Hashing BCrypt** avec salt automatique
- **Protection CSRF** avec tokens anti-forgery
- **HTTPS** obligatoire (redirection HTTP → HTTPS)
- **Validation email** (format)
- **Messages d'erreur génériques** (prévention de l'énumération d'utilisateurs)

### Validation
- **Pattern Strategy** pour validation du mot de passe (extensible)
- **FluentValidation** côté serveur
- **jQuery Validation** côté client
- **Indicateur de force du mot de passe** en temps réel

---

## 🏗️ Architecture

### Patterns Implémentés

#### **1. CQRS (Command Query Responsibility Segregation)**
```
Commands (Write)           Queries (Read)
├─ CreateEmployee          ├─ GetEmployeeById
├─ LoginEmployee           
├─ UpdateEmployee          
└─ (via MediatR)           └─ (via MediatR)
```

#### **2. Mediator Pattern (MediatR)**
- Découplage entre Controllers et Handlers
- Pipeline de validation automatique (optionnel)
- Separation of Concerns

#### **3. Strategy Pattern (Validation Mot de Passe)**
```
IPasswordValidationStrategy
├─ LengthValidationStrategy      (min 8 caractères)
├─ SpecialCharValidationStrategy (min 2 caractères spéciaux)
└─ [Extensible : ajouter facilement de nouvelles règles]
```

#### **4. Repository Pattern**
- Abstraction de l'accès aux données via Entity Framework Core
- DbContext agit comme Unit of Work

#### **5. Result Pattern**
- Gestion d'erreurs sans exceptions
- `Result<T>` pour opérations avec données
- `Result` pour opérations sans données

---

##  Prérequis

### Développement Local
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2022](https://www.microsoft.com/sql-server) ou SQL Server LocalDB
- [Visual Studio 2022](Ou VS Code avec extensions)
- [Git]

### Déploiement Docker
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (avec Docker Compose dans Docker Desktop)

---

##  Installation Locale

###  Cloner le Repository
```bash
git clone https://github.com/votre-username/EmployeeApp.git
cd EmployeeApp
```

###  Configurer la Base de Données () 

**Modifier `appsettings.json` :**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmployeeAppDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

###  Appliquer les Migrations
```bash
cd EmployeeApp.Web
dotnet ef database update
```

### Lancer l'Application
```bash
dotnet run ou lancez dans Visual studio
```

**Ouvrir dans le navigateur :**
```
https://localhost:5001 ou le port que vous avez défini dans le fichier Properties\launchSettings.json
```

---

## 🐳 Déploiement Docker

### Démarrage Rapide (One-Command)
```bash
cd docker
docker-compose up -d
```

**Accéder à l'application :**
- 🌐 **HTTP** : http://localhost:8080
- 🔒 **HTTPS** : https://localhost:8443

### Commandes Docker Utiles
```bash
# Arrêter tous les conteneurs
docker-compose down

# Arrêter et supprimer les volumes (⚠️ perte de données)
docker-compose down -v

# Rebuild les images
docker-compose build --no-cache

# Voir les logs
docker-compose logs -f

# Voir les logs d'un service spécifique
docker-compose logs -f webapp
docker-compose logs -f migration
docker-compose logs -f sqlserver

# Redémarrer un service
docker-compose restart webapp
```

### Architecture Docker
- Sql server
- Job de migration (Il se lance une fois que la BD est prête, et s'arrête après avoir roulé les migrations)
- L'application Web qui tourne sur le port 8080 pour http et sur le port 8443 pour https


**Voir la documentation détaillée de déploiement :** [DEPLOYMENT.md](DEPLOYMENT.md)

---

## Configuration

### Politique de Mot de Passe

**Fichier :** `appsettings.json`
```json
{
  "PasswordPolicy": {
    "MinLength": 8,
    "RequiredSpecialChars": 2,
    "AllowedSpecialChars": "@#!%&"
  }
}
```

---

** Ce projet est un test technique**