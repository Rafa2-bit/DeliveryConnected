# 🚀 Stack Tecnológico - Delivery Connected

Esta é a definição oficial do *stack* de desenvolvimento, projetado para suportar **tempo real (Realtime)** e permitir a evolução fluida de Site para Aplicativo Móvel (abordagem *Cross-Platform*).

---

## 1. 🌐 Camada de Apresentação (Frontend)

O foco é em performance, desenvolvimento rápido e reutilização de código para o futuro aplicativo.

| Componente | Tecnologia | Detalhes e Justificativa |
| :--- | :--- | :--- |
| **Framework Web** | **Next.js 14+ (App Router)** | Essencial para performance, SEO e roteamento robusto. O App Router simplifica o *server-side rendering* e a gestão de dados. |
| **UI Principal** | **React** | Biblioteca base para construção da interface de usuário. |
| **Estilização** | **Tailwind CSS** | Desenvolvimento ultrarrápido de interfaces, garantindo designs responsivos e consistentes no site e no futuro app mobile (com bibliotecas como NativeWind ou similar). |
| **Componentes** | **Shadcn/UI** | Coleção de componentes acessíveis e elegantes construídos sobre Tailwind/Radix, acelerando a criação de painéis e formulários. |
| **Gerenciamento de Dados** | **React Query (TanStack Query)** | Fundamental para gerenciar o estado assíncrono (fetching, cache, sincronização e *retry* de requisições REST). |
| **Geolocalização** | **Google Maps JS SDK** | Necessário para visualização de rotas, localização de lojas e, futuramente, rastreamento de motoboys em tempo real (US-12). |
| **Mobile (Futuro)** | **React Native + Expo** | Permite reutilizar a lógica de React e acelerar o desenvolvimento do aplicativo mobile para iOS e Android. |

---

## 2. 🧠 Camada de Lógica (Backend & Realtime)

Devido ao requisito de **tempo real (US-08, US-11)**, é recomendado um backend dedicado e desacoplado, focado em alta disponibilidade e comunicação bidirecional.

| Componente | Tecnologia | Detalhes e Justificativa |
| :--- | :--- | :--- |
| **Framework Principal** | **Node.js + NestJS** | **Recomendado para escalabilidade.** NestJS oferece uma arquitetura robusta (*enterprise-grade*) com TypeScript e módulos, ideal para a complexidade de múltiplos perfis (Motoboy, Loja, Admin) e regras de negócio. |
| **Comunicação Realtime** | **Socket.IO** | Solução padrão para comunicação bidirecional de baixa latência, fundamental para enviar chamados e atualizações de *status* instantaneamente. |
| **Alternativa (MVP Inicial)** | **API Routes (Next.js)** | Pode ser usada *apenas* para funcionalidades puramente REST no início, mas o servidor Socket.IO deve ser dedicado e separado para o ambiente de produção. |

---

## 3. 💾 Camada de Dados (Persistência e Arquivos)

| Componente | Tecnologia | Detalhes e Justificativa |
| :--- | :--- | :--- |
| **Banco de Dados** | **PostgreSQL** | Banco de dados relacional robusto e maduro, ideal para a integridade de dados transacionais (usuários, chamados, histórico de entregas). |
| **ORM (Mapeamento)** | **Prisma** | Moderno *Object Relational Mapper* que facilita a modelagem do banco de dados (schema) e o acesso aos dados em TypeScript/Node.js, mantendo a segurança de tipos. |
| **Storage (Arquivos)** | **Supabase Storage / S3 (AWS)** | Necessário para armazenar documentos de motoboys (US-01) e outros arquivos grandes, desacoplando o armazenamento do banco de dados principal. |

---

## 4. 🔒 Segurança, Pagamentos e Hospedagem

| Componente | Tecnologia | Detalhes e Justificativa |
| :--- | :--- | :--- |
| **Autenticação** | **JWT + Cookies (Padrão)** | **Recomendado com NestJS.** Criação de tokens JWT no backend para autenticar o frontend Web e o App Mobile, mantendo a autenticação centralizada e desacoplada. |
| **Gateway de Pagamento** | **Pagar.me / Stripe** | Escolher um gateway que ofereça uma API moderna e boas taxas. O Pagar.me ou Stripe são líderes de mercado com SDKs bem documentados. |
| **Hospedagem (Frontend)** | **Vercel** | Ideal para hospedagem de aplicações Next.js, oferecendo *deploy* simplificado e excelente performance de CDN. |
| **Hospedagem (Backend/DB)** | **Railway / Render / Supabase** | Plataformas *cloud* que simplificam a implantação e escalabilidade de aplicações Node.js e bancos de dados (PostgreSQL), sendo perfeitas para o Backend dedicado. |
