#!/bin/bash
set -e

# One-Command Store Deployment (Isolated DB + API + Web + Auto-SSL Domain)
# Usage: sudo ./deploy-store.sh "Store Name" storekey CURRENCY API_PORT WEB_PORT domain.com

SHOP_NAME="${1:?Shop Name required}"
STORE_KEY="${2:?Store Key required}"
CURRENCY="${3:-INR}"
API_PORT="${4:-5281}"
WEB_PORT="${5:-4201}"
DOMAIN="${6:-}"
DB_PASS="${DB_PASSWORD:-StrongPass@123}"

BASE_DIR="/opt/retail-ordering/RetailOrderingSystem"
INSTANCE_DIR="$BASE_DIR/instances/$STORE_KEY"
mkdir -p "$INSTANCE_DIR"

cat > "$INSTANCE_DIR/docker-compose.yml" <<EOF
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    restart: always
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "${DB_PASS}"
    volumes:
      - db_data:/var/opt/mssql

  api:
    build:
      context: ../../Backend
      dockerfile: Dockerfile
    restart: always
    environment:
      ASPNETCORE_ENVIRONMENT: "Production"
      ASPNETCORE_URLS: "http://+:8080"
      ConnectionStrings__DefaultConnection: "Server=sqlserver;Database=RetailOrderDb_${STORE_KEY};User Id=sa;Password=${DB_PASS};TrustServerCertificate=True;"
      AllowedOrigin: "https://${DOMAIN:-localhost:${WEB_PORT}}"
      StoreConfig__ShopName: "${SHOP_NAME}"
      StoreConfig__CurrencyCode: "${CURRENCY}"
    ports:
      - "${API_PORT}:8080"
    depends_on:
      - sqlserver

  web:
    build:
      context: ../../Frontend/retail-order-app
      dockerfile: Dockerfile
    restart: always
    ports:
      - "${WEB_PORT}:80"
    depends_on:
      - api

volumes:
  db_data:
EOF

cd "$INSTANCE_DIR"
docker compose -p "$STORE_KEY" up -d --build

if [ -n "$DOMAIN" ]; then
  if ! grep -q "$DOMAIN" /etc/caddy/Caddyfile; then
    cat >> /etc/caddy/Caddyfile <<EOF

$DOMAIN {
    handle /api/* {
        reverse_proxy localhost:$API_PORT
    }
    handle /hubs/* {
        reverse_proxy localhost:$API_PORT
    }
    handle {
        reverse_proxy localhost:$WEB_PORT
    }
}
EOF
    systemctl reload caddy
  fi
  echo "Live at: https://$DOMAIN"
else
  echo "Live at: http://localhost:$WEB_PORT (API: http://localhost:$API_PORT)"
fi
