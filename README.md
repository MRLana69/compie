# offlinekzn WebSocket signaling host

Este repositório contém somente o servidor Node.js de sinalização WebRTC para o QQpenguin. Ele não hospeda a build Unity.

## Railway

Use a raiz deste repositório, sem Root Directory adicional:

```text
Build Command: npm install --omit=dev
Start Command: npm start
Healthcheck Path: /healthz
MAX_GUESTS=9
```

Depois de gerar o domínio Railway, use o endereço como:

```text
wss://SEU-DOMINIO.up.railway.app
```

O servidor permite uma sala com um host e até nove convidados, exige token de convite e não registra recompensas de vitória.
