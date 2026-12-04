# Image of the Angular UI. Build context: finance-app-ui/.
#   docker build -t finance-ui .
# Stage 1 compiles the production bundle; stage 2 serves it with nginx, which also proxies /api to the
# API container, so the browser talks to one origin (same as proxy.conf.json in development).

FROM node:24-alpine AS build
WORKDIR /app
# Dependencies first: this layer stays cached while package*.json do not change.
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npx ng build --configuration production

# Unprivileged nginx: runs as a non-root user and listens on 8080.
FROM nginxinc/nginx-unprivileged:stable-alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/finance-app-web-ui/browser /usr/share/nginx/html
EXPOSE 8080
