# 📊 SmartQuote - Sistema Inteligente de Cotações

> **Projeto acadêmico apresentado para a disciplina de Desenvolvimento Web 2 (Avaliação N2).**
> Desenvolvido com o objetivo de simular um ecossistema real de compras e cotações corporativas, integrando administradores de compras e fornecedores parceiros em uma plataforma dinâmica, segura e responsiva.

---

## 💻 Sobre o Projeto

O **SmartQuote** é uma aplicação web desenvolvida em **ASP.NET Core MVC** que resolve a complexidade de processos de compras e cotações em empresas. Ele centraliza a comunicação entre o setor de suprimentos (Administradores) e os fornecedores homologados (Fornecedores).

Com uma interface moderna, responsiva e segura, o sistema automatiza o envio de solicitações de preços, o recebimento de propostas e o ranqueamento automático das melhores ofertas por item de cotação.

---

## 🚀 Principais Funcionalidades

### 🔐 Autenticação e Segurança
* **Autenticação Baseada em Cookies (`CookieAuthentication`):** Sessões seguras controladas diretamente pelo servidor.
* **Autorização por Níveis de Acesso (Roles):** Rotas protegidas de acordo com o perfil (`Admin` ou `Fornecedor`).
* **Criptografia de Senhas:** Hashes gerados com algoritmo robusto derivado de chave (**PBKDF2 com SHA256**), garantindo que senhas nunca sejam armazenadas em texto plano.
* **Tela de Login Unificada:** Login dinâmico e animado com painel deslizante para divisão de perfis.

---

### 👑 Módulo do Administrador
O painel administrativo oferece controle completo sobre as entidades do sistema:

1. **Dashboard Operacional:** Visualização consolidada de estatísticas (total de administradores, fornecedores cadastrados, produtos ativos e cotações realizadas).
2. **Gestão de Cadastros (CRUDs completos):**
   * **Administradores:** Controle de usuários da equipe interna.
   * **Fornecedores:** Gestão de parceiros comerciais habilitados a cotar.
   * **Produtos:** Catálogo unificado de itens que podem ser cotados.
3. **Gestão de Cotações:**
   * Abertura de novas cotações, associando múltiplos produtos e definindo prazos de vigência.
   * Monitoramento do status das cotações.
4. **Análise de Propostas (Análise Comercial):**
   * Ranqueamento automático das **3 melhores propostas** de preços enviadas pelos fornecedores para cada item da cotação.
   * Facilidade visual para tomada de decisão e seleção do fornecedor vencedor.

---

### 🤝 Módulo do Fornecedor (Portal do Fornecedor)
Área exclusiva para que fornecedores visualizem oportunidades de vendas e gerenciem seus dados:

1. **Cotações Disponíveis:** Visualização de todas as cotações que estão ativas e dentro do prazo.
2. **Envio de Propostas:** Formulário interativo para inserção de preços unitários para cada item solicitado na cotação.
3. **Edição de Perfil:** Atualização rápida de dados cadastrais como Nome, CNPJ, E-mail e Telefone.

---

## 🛠️ Tecnologias Utilizadas

O projeto foi construído utilizando as melhores práticas do ecossistema .NET:

* **Framework Principal:** [ASP.NET Core 9.0 (MVC)](https://learn.microsoft.com/pt-br/aspnet/core/mvc/overview?view=aspnetcore-9.0)
* **Persistência de Dados:** [Entity Framework Core 9.0](https://learn.microsoft.com/pt-br/ef/core/) com abordagem *Code-First*
* **Banco de Dados:** Microsoft SQL Server
* **Interface do Usuário:**
  * HTML5, CSS3 (Customizado) e Javascript
  * [Bootstrap 5](https://getbootstrap.com/) para responsividade
  * jQuery para interações assíncronas e manipulação de DOM
* **Ferramenta de Migrations:** Gerenciamento do ciclo de vida da base de dados através de EF Core Migrations.

---

## 📁 Estrutura de Pastas do Projeto

O projeto segue a estrutura padrão do padrão arquitetural **MVC** de forma organizada:

```text
prova_web2/
│
├── Controllers/            # Controladores de fluxo e regras de negócio das rotas
├── Migrations/             # Histórico de alterações do banco de dados (EF Core)
├── Models/                 # Entidades e ViewModels do sistema
│   ├── Data/               # Contexto do banco (DbContext) e sementes de dados (SeedData)
│   ├── Entidades/          # Classes de representação de banco (Produto, Cotacao, etc.)
│   └── ViewModel/          # Modelos de visualização para validação de formulários
├── Properties/             # Configurações de inicialização do servidor (launchSettings.json)
├── Views/                  # Páginas HTML divididas por controladores
│   └── Shared/             # Layouts globais e componentes compartilhados (_Layout.cshtml)
├── wwwroot/                # Arquivos estáticos (imagens, arquivos CSS customizados, scripts JS e libs)
│   ├── css/                # Folhas de estilo da aplicação
│   └── js/                 # Scripts e interações dinâmicas
├── appsettings.json        # Configuração de conexão com banco de dados e variáveis de ambiente
├── prova_web2.sln          # Arquivo de Solução do Visual Studio
├── script_banco.sql        # Script SQL para geração direta do banco de dados (alternativo)
└── README.md               # Documentação principal do repositório
```

---

## 🚀 Como Executar o Projeto Localmente

### Pré-requisitos
Antes de iniciar, certifique-se de ter instalado em sua máquina:
* **SDK do .NET 9.0** ([Download aqui](https://dotnet.microsoft.com/pt-br/download/dotnet/9.0))
* **Microsoft SQL Server** (LocalDB ou Express)
* **Git** (Para controle de versão)
* IDE de sua preferência (Visual Studio 2022, VS Code ou Rider)

### Passo 1: Clonar o Repositório
No seu terminal de comando, execute:
```bash
git clone <URL_DO_SEU_REPOSITORIO>
cd prova_web2
```

### Passo 2: Configurar a Connection String do Banco de Dados
Abra o arquivo `appsettings.json` e configure a connection string de acordo com a sua instância do SQL Server:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR_SQL;Database=WEB2;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Passo 3: Criar o Banco de Dados e as Tabelas
Você pode criar a estrutura da base de dados de duas formas:

#### Opção A: Executar via Terminal .NET (Recomendado - Code-First)
No diretório do projeto, execute o comando abaixo para aplicar as migrações:
```bash
dotnet ef database update
```

#### Opção B: Executar via SQL Server Management Studio (SSMS)
Se preferir, execute o script SQL contido no arquivo `script_banco.sql` na raiz do projeto diretamente no seu banco de dados SQL Server para gerar todas as tabelas e dados iniciais.

### Passo 4: Executar a Aplicação
Execute o comando abaixo para iniciar o servidor de desenvolvimento:
```bash
dotnet run
```
Acesse o endereço fornecido no terminal (geralmente `https://localhost:5001` ou `http://localhost:5000`) no seu navegador web.

---

## 🔑 Credenciais para Teste Rápido

O sistema possui uma semente de dados (`SeedData.cs`) que pré-carrega usuários de teste assim que o banco é gerado pela primeira vez. Use as seguintes credenciais para navegar pelas duas áreas:

### 👑 Perfil Administrador (Admin)
* **E-mail:** `admin@smartquote.com`
* **Senha:** `123456`

### 🤝 Perfil Fornecedor (Supplier)
* **E-mail:** `fornecedor@teste.com`
* **Senha:** `123456`
*(Outros fornecedores podem ser criados pelo painel administrativo)*

---

> 📝 **Nota Acadêmica:** Este projeto foi desenvolvido como critério avaliativo e demonstração prática do uso de rotas, controle de estados, persistência com ORM, segurança criptográfica e separação de conceitos na disciplina de **Desenvolvimento Web 2**.
