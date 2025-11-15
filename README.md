# 🚀 Delivery Connected

## 🌐 Visão Geral do Projeto

O **Delivery Connected** é uma plataforma de conexão entre Lojas e Motoboys, permitindo a gestão de entregas em tempo real. O projeto se inicia como um site web e evoluirá para aplicativos móveis (iOS e Android).

---

## ✨ Nosso MVP (Foco Imediato)

O Produto Mínimo Viável (MVP) tem como foco as funcionalidades de alta prioridade para permitir o registro de usuários, a criação e a operação de chamados em tempo real.

### Backlog Principal (Alta Prioridade)

| Épico | User Story | Pontos |
| :--- | :--- | :--- |
| **Autenticação** | US-01: Motoboy cria conta informando documentos. | 5 |
| **Autenticação** | US-02: Loja cria conta com CNPJ e dados básicos. | 5 |
| **Chamados** | US-07: Loja cria chamado (endereço, entrega, valor). | 8 |
| **Chamados** | US-08: Motoboy recebe chamados em tempo real. | 8 |
| **Chamados** | US-09: Motoboy aceita ou recusa chamado. | 5 |
| **Chamados** | US-11: Motoboy altera status (A caminho/ Retirada / Entregue). | 6 |
| **Gestão** | US-13: Motoboy controla disponibilidade. | 5 |
| **Gestão** | US-14: Loja visualiza motoboys disponíveis. | 6 |
| **Qualidade** | US-22: Testes unitários e de integração. | 8 |

---

## 🛠️ Stack Tecnológico

Utilizamos uma arquitetura desacoplada (Monorepo) focada em performance e tempo real.

* **Backend & Realtime:** Node.js (com NestJS) + Socket.IO
* **Banco de Dados:** PostgreSQL (com Prisma ORM)
* **Frontend (Web):** Next.js (React) + Tailwind CSS
* **Futuro Frontend (Mobile):** React Native + Expo

---

## 📂 Estrutura do Repositório (Monorepo)

O projeto é organizado em três aplicações principais e uma pasta de infraestrutura.

/delivery-connected |-- /backend # API RESTful, Lógica de Negócios e Servidor Socket.IO. |-- /frontend-web # Site Principal (Next.js/React). |-- /frontend-app # Código base para o futuro aplicativo mobile (React Native/Expo). |-- /infra # Arquivos de configuração (docker-compose.yml, .env, etc.). |-- .gitignore # Arquivos ignorados (node_modules, builds, etc.).

---

## ⚙️ Guia de Configuração (Desenvolvimento)

Para rodar o projeto localmente, siga estes passos:

1. **Clone o Repositório:**

    ```bash
    git clone [https://www.youtube.com/watch?v=m_6f3r-fwsE](https://www.youtube.com/watch?v=m_6f3r-fwsE)
    ```

2. **Configurar o Ambiente (Docker):**
    * Navegue até a pasta `/infra`.
    * Crie o arquivo `.env` com as variáveis do banco de dados (ver `docker-compose.yml`).
    * Suba os serviços de Banco de Dados e Backend:

        ```bash
        docker-compose up -d db backend
        ```

3. **Instalar Dependências:**
    * Instale as dependências do Backend: `cd backend && npm install`
    * Instale as dependências do Frontend Web: `cd ../frontend-web && npm install`

4. **Rodar Aplicações:**
    * Inicie o Backend (com hot-reload): `cd backend && npm run start:dev`
    * Inicie o Frontend Web: `cd frontend-web && npm run dev`

O frontend estará disponível em `http://localhost:3000` (porta padrão do Next.js) e a API em `http://localhost:3000` (porta padrão do Backend).
