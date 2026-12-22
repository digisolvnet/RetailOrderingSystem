#!/bin/bash
set -e

# One-time Ubuntu VPS Setup Script (Docker + Caddy Auto-SSL + Git Repo)
# Usage: curl -fsSL <raw-url> | sudo bash  OR  sudo bash setup-server.sh

echo "=== Updating system ==="
apt-get update -y && apt-get upgrade -y

echo "=== Installing Docker & Docker Compose ==="
apt-get install -y ca-certificates curl gnupg git
install -m 0755 -d /etc/apt/keyrings
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | gpg --dearmor -o /etc/apt/keyrings/docker.gpg
chmod a+r /etc/apt/keyrings/docker.gpg
echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" > /etc/apt/sources.list.d/docker.list
apt-get update -y
apt-get install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin

echo "=== Installing Caddy (Automatic HTTPS SSL Reverse Proxy) ==="
apt-get install -y debian-keyring debian-archive-keyring apt-transport-https
curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' > /etc/apt/sources.list.d/caddy-stable.list
apt-get update -y
apt-get install -y caddy

echo "=== Cloning RetailOrderingSystem ==="
mkdir -p /opt/retail-ordering
if [ ! -d "/opt/retail-ordering/.git" ]; then
  git clone https://github.com/digisolvnet/RetailOrderingSystem.git /opt/retail-ordering
else
  git -C /opt/retail-ordering pull origin main
fi

chmod +x /opt/retail-ordering/RetailOrderingSystem/deploy/deploy-store.sh

echo "=== Server Ready! ==="
echo "Deploy any store with one command:"
echo "  sudo /opt/retail-ordering/RetailOrderingSystem/deploy/deploy-store.sh \"Annapurna\" annapurna INR 5282 4202 annapurna.yourdomain.com"
