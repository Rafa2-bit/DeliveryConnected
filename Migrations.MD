# Guia de Migrations — DeliveryConnected

## Pré-requisitos

```bash
# Instalar a ferramenta do EF Core globalmente (só uma vez)
dotnet tool install --global dotnet-ef

# Verificar se instalou
dotnet ef --version
```

---

## 1. Subir o banco antes de tudo

```bash
# Na raiz do projeto (onde está o docker-compose.yml)
docker-compose up -d postgres redis

# Verificar se está saudável
docker-compose ps
```

---

## 2. Criar a primeira Migration

```bash
# Rodar a partir da raiz do repositório
dotnet ef migrations add InitialCreate \
  --project src/DeliveryConnected.Infrastructure \
  --startup-project src/DeliveryConnected.API \
  --output-dir Persistence/Migrations
```

Isso gera 3 arquivos em `Infrastructure/Persistence/Migrations/`:
- `{timestamp}_InitialCreate.cs`       → o que criar/alterar
- `{timestamp}_InitialCreate.Designer.cs` → snapshot interno do EF
- `AppDbContextModelSnapshot.cs`       → estado atual do modelo

---

## 3. Aplicar a Migration no banco

```bash
dotnet ef database update \
  --project src/DeliveryConnected.Infrastructure \
  --startup-project src/DeliveryConnected.API
```

---

## 4. Fluxo para mudanças futuras

Sempre que você alterar uma entidade (adicionar campo, mudar tipo, etc.):

```bash
# 1. Criar a migration com nome descritivo
dotnet ef migrations add AdicionarCampoPasswordHashEmUser \
  --project src/DeliveryConnected.Infrastructure \
  --startup-project src/DeliveryConnected.API \
  --output-dir Persistence/Migrations

# 2. Revisar o arquivo gerado antes de aplicar!
#    Abra o arquivo e verifique se o que foi gerado faz sentido.

# 3. Aplicar
dotnet ef database update \
  --project src/DeliveryConnected.Infrastructure \
  --startup-project src/DeliveryConnected.API
```

---

## 5. Desfazer uma migration (antes de aplicar)

```bash
# Remove o último arquivo de migration gerado
dotnet ef migrations remove \
  --project src/DeliveryConnected.Infrastructure \
  --startup-project src/DeliveryConnected.API
```

---

## 6. Verificar o banco depois

Conecte com DBeaver, pgAdmin ou psql:

```
Host:     localhost
Porta:    5432
Banco:    deliveryconnected
Usuário:  postgres
Senha:    postgres
```

Ou via terminal:
```bash
docker exec -it deliveryconnected_db psql -U postgres -d deliveryconnected -c "\dt"
```

---

## Regras importantes

- **Nunca edite** um arquivo de migration já aplicado em produção.
  Se errou, crie uma nova migration corrigindo.

- **Sempre revise** o arquivo gerado antes de aplicar.
  O EF Core às vezes interpreta mudanças de forma inesperada
  (ex: renomear uma propriedade pode virar drop + create ao invés de rename).

- **Commite** os arquivos de migration no Git.
  Outros devs e o CI/CD precisam deles para sincronizar o banco.