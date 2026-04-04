# ─────────────────────────────────────────────────────────────────────────────
# DOCKERFILE MULTI-STAGE
#
# Por que multi-stage?
# Se usarmos uma só imagem com o SDK completo, a imagem final fica ~800MB.
# Com multi-stage: build acontece no SDK, mas a imagem final usa só o
# ASP.NET runtime (~200MB). Menor imagem = deploy mais rápido e menos
# superfície de ataque em produção.
#
# Stage 1 (build): compila e publica o projeto
# Stage 2 (final): copia só o binário publicado, sem o SDK
# ─────────────────────────────────────────────────────────────────────────────

# ── Stage 1: Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# Copia os arquivos de projeto PRIMEIRO e restaura as dependências.
# Motivo: o Docker cacheia cada layer. Se só o código mudou (não o .csproj),
# o `dotnet restore` não roda de novo — economiza muito tempo no CI/CD.
COPY src/DeliveryConnected.API/DeliveryConnected.API.csproj                           src/DeliveryConnected.API/
COPY src/DeliveryConnected.Application/DeliveryConnected.Application.csproj           src/DeliveryConnected.Application/
COPY src/DeliveryConnected.Domain/DeliveryConnected.Domain.csproj                     src/DeliveryConnected.Domain/
COPY src/DeliveryConnected.Infrastructure/DeliveryConnected.Infrastructure.csproj     src/DeliveryConnected.Infrastructure/
COPY src/DeliveryConnected.Shared/DeliveryConnected.Shared.csproj                     src/DeliveryConnected.Shared/

RUN dotnet restore src/DeliveryConnected.API/DeliveryConnected.API.csproj

# Agora copia o restante do código e publica
COPY . .
RUN dotnet publish src/DeliveryConnected.API/DeliveryConnected.API.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app

# Cria usuário não-root para rodar a API.
# Rodar como root em container é má prática de segurança.
RUN addgroup -S appgroup && adduser -S appuser -G appgroup
USER appuser

# Copia apenas o binário publicado do stage de build
COPY --from=build /app/publish .

# Porta que a API vai escutar (configurada também no docker-compose)
EXPOSE 8080

ENTRYPOINT ["dotnet", "DeliveryConnected.API.dll"]
