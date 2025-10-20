# 🧠 SafeScribe API — Gestão Segura de Notas e Documentos Sensíveis

API RESTful desenvolvida em .NET 9 para garantir segurança, autenticação e controle de acesso a documentos corporativos da startup **SafeScribe**.

---

## ⚙️ Tecnologias Utilizadas
- **.NET 9.0**
- **ASP.NET Core Web API**
- **JWT (JSON Web Tokens)** — Autenticação segura com `Microsoft.AspNetCore.Authentication.JwtBearer`
- **Swagger (Swashbuckle.AspNetCore)** — Documentação e testes da API
- **BCrypt.Net** — Hash seguro de senhas

---

## 🔐 Funcionalidades
- Registro e login de usuários com geração de token JWT  
- Papéis e permissões (Admin, Editor, Viewer)  
- Endpoints protegidos por `[Authorize]` e políticas customizadas (`CanWrite`)  
- Documentação interativa no Swagger com botão **Authorize (JWT)**  
- Repositório em memória simulando um banco de dados corporativo  

---

## 🔗 Endpoints Principais

### 🔸 Autenticação
| Método | Rota | Descrição | Acesso |
|--------|------|------------|---------|
| POST | `/api/auth/login` | Gera token JWT | Público |
| POST | `/api/auth/register` | Cria novo usuário | Admin |
| GET | `/api/auth/me` | Retorna usuário logado | Autenticado |

### 🔸 Notas
| Método | Rota | Descrição | Acesso |
|--------|------|------------|---------|
| GET | `/api/notes` | Lista todas as notas | Autenticado |
| POST | `/api/notes` | Cria uma nova nota | Editor/Admin |
| DELETE | `/api/notes/{id}` | Exclui nota | Admin |

---

## 🧑‍💻 Papéis e Permissões
| Papel | Permissão |
|-------|------------|
| **Admin** | Pode tudo (registrar, criar e apagar notas) |
| **Editor** | Pode criar e visualizar notas |
| **Viewer** | Apenas leitura |

---

## 🚀 Como Rodar o Projeto

```bash
dotnet restore
dotnet run
```

Acesse no navegador:

```bash
👉 https://localhost:5157/swagger
```

## 🧩 Configuração do JWT

Defina no appsettings.json:

```bash
"Jwt": {
  "Issuer": "SafeScribe.Issuer",
  "Audience": "SafeScribe.Audience",
  "Key": "sua_chave_segura_com_mais_de_32_caracteres",
  "AccessTokenMinutes": 60
}
```

## 👥 Membros do Grupo

- Henrique Maciel RM556480
- Gabriela Moguinho Gonçalves RM556143
- Mariana Christina Fernandes Rodrigues RM554773
 