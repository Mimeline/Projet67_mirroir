#!/usr/bin/env bash
# Infobulle de la tâche Run : adresse du stream PhoneRemote sur le réseau local (port 8765 de selixy-unity).
set -euo pipefail

address=$(ip -4 route get 192.0.2.1 | grep -oP 'src \K[0-9.]+')
echo "Lancer le jeu et le stream vers le téléphone : http://$address:8765/"
