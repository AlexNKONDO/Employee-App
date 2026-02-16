#!/bin/bash
set -e

echo "======================================"
echo "Migration Job - Début"
echo "======================================"

# Fonction d'attente SQL Server
wait_for_sqlserver() {
    echo ""
    echo "=== Vérification de la connexion SQL Server ==="
    
    # Vérifier la variable d'environnement
    if [ -z "$ConnectionStrings__DefaultConnection" ]; then
        echo " ERREUR: Variable ConnectionStrings__DefaultConnection non définie"
        exit 1
    fi
    
    echo "Variable ConnectionStrings__DefaultConnection définie"
    
    # Extraire le host (méthode compatible)
    host=$(echo "$ConnectionStrings__DefaultConnection" | sed -n 's/.*Server=\([^;]*\).*/\1/p')
    
    if [ -z "$host" ]; then
        echo " ERREUR: Impossible d'extraire le host de la connection string"
        echo "Connection string: $ConnectionStrings__DefaultConnection"
        exit 1
    fi
    
    echo "Host SQL Server extrait: [$host]"
    
    # Test de résolution DNS
    echo ""
    echo "Test de résolution DNS..."
    if ping -c 1 "$host" &> /dev/null; then
        echo "DNS résolu : $host est accessible"
    else
        echo "Ping échoué (peut être normal si ICMP désactivé)"
    fi
    
    # Attente du port 1433
    timeout=300
    counter=0
    
    echo ""
    echo "Attente que le port 1433 soit accessible sur $host..."
    
    while ! timeout 2 bash -c "cat < /dev/null > /dev/tcp/$host/1433" 2>/dev/null
    do
        counter=$((counter+1))
        if [ $counter -gt $timeout ]; then
            echo ""
            echo " TIMEOUT: SQL Server n'a pas répondu sur le port 1433 après ${timeout} secondes"
            echo ""
            echo "=== Informations de debug ==="
            echo "Host: $host"
            echo "Connection string: $ConnectionStrings__DefaultConnection"
            exit 1
        fi
        
        if [ $((counter % 10)) -eq 0 ]; then
            echo "  [${counter}s/${timeout}s] Toujours en attente..."
        fi
        
        sleep 1
    done
    
    echo "Port 1433 accessible sur $host"
    
    # Attente supplémentaire pour que SQL Server soit vraiment prêt
    echo ""
    echo "Attente supplémentaire pour stabilisation de SQL Server..."
    for i in $(seq 1 20); do
        echo "  ${i}s/20s..."
        sleep 1
    done
    
    echo ""
    echo "SQL Server devrait être complètement prêt"
}

# Exécuter l'attente
wait_for_sqlserver

# Appliquer les migrations
echo ""
echo "======================================"
echo "Application des migrations EF Core"
echo "======================================"

cd /src/EmployeeApp.Web

# Afficher les informations de l'environnement
echo ""
echo "=== Informations de l'environnement ==="
echo "Répertoire courant: $(pwd)"
echo "Fichiers présents:"
ls -la *.csproj 2>/dev/null || echo "Aucun fichier .csproj trouvé"
echo ""

MAX_RETRIES=3
retry=0

while [ $retry -lt $MAX_RETRIES ]; do
    retry=$((retry+1))
    echo ""
    echo "=== Tentative $retry/$MAX_RETRIES ==="
    
    if dotnet ef database update --verbose; then
        echo ""
        echo "======================================"
        echo "Migrations appliquées avec succès"
        echo "======================================"
        exit 0
    else
        exit_code=$?
        echo ""
        echo "Tentative $retry échouée (exit code: $exit_code)"
        
        if [ $retry -lt $MAX_RETRIES ]; then
            wait_time=10
            echo "Nouvelle tentative dans ${wait_time} secondes..."
            sleep $wait_time
        fi
    fi
done

echo ""
echo "======================================"
echo " Échec après $MAX_RETRIES tentatives"
echo "======================================"
exit 1