# Configuração do Azure SQL no projeto Biblioteca

Resumo da configuração inicial: instalação do Azure CLI pelo Homebrew, login, armazenamento da connection string com User Secrets e leitura no `ApplicationContext` (EF Core).

---

## 1. Instalação do Azure CLI (macOS, Homebrew)

Atualize o Homebrew e instale o pacote:

```bash
brew update
brew install azure-cli
```

Verifique a instalação:

```bash
az --version
```

Se aparecer `azure-cli 2.x.x`, a instalação está correta. O binário fica em `/opt/homebrew/bin/az`.

Se aparecer `zsh: command not found: az`, o terminal não encontrou o comando. Reabra o terminal ou confirme que o Homebrew está no PATH.

---

## 2. Login no Azure

```bash
az login
```

O navegador abre a página oficial `https://login.microsoftonline.com`. Entre com a conta Microsoft que é administradora do servidor Azure SQL.

Na seleção de assinatura que aparece no terminal, pressione **Enter** para manter a assinatura padrão (marcada com `*`), ou escolha outra pelo número.

Confira a conta autenticada:

```bash
az account show --output table
```

**Importante:** fazer login no Azure CLI não dá acesso automático ao banco. A conta precisa estar configurada como administradora do Microsoft Entra no servidor, ou ter um usuário criado no banco com permissões.

---

## 3. Inicialização do User Secrets

Dentro da pasta do projeto (onde está o `biblioteca.csproj`):

```bash
cd ~/my_projects/projetos_pessoais/Sistema_de_biblioteca/Application/biblioteca
dotnet user-secrets init
```

Esse comando adiciona o `UserSecretsId` no `.csproj`. Ele precisa ser executado uma única vez por projeto.

Se o comando `set` falhar com `Could not find the global property 'UserSecretsId'`, significa que o `init` ainda não foi executado.

---

## 4. Cadastro da connection string

Execute tudo em **uma única linha**, para evitar problemas com aspas e quebras de linha no terminal:

```bash
dotnet user-secrets set "ConnectionString" "Server=tcp:freecore.database.windows.net,1433;Initial Catalog=freedb;Encrypt=True;TrustServerCertificate=False;Authentication=Active Directory Default;"
```

Nesse modelo não há `User ID` nem `Password`: a autenticação usa a identidade obtida pelo `az login`.

Comandos de apoio:

```bash
dotnet user-secrets list                      # lista os segredos do projeto
dotnet user-secrets set "ConnectionString" "NOVA_STRING"   # altera (substitui o valor)
dotnet user-secrets remove "ConnectionString" # remove uma chave
dotnet user-secrets clear                     # remove todos os segredos do projeto
```

Os segredos ficam em `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`, fora da pasta do projeto e fora do Git.

**Observação:** User Secrets não criptografa os dados. Ele apenas os mantém fora do código e do controle de versão.

---

## 5. Leitura da variável no ApplicationContext

Código no `ApplicationContext` (método `OnConfiguring`):

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

        string connectionString = configuration["ConnectionString"]
            ?? throw new InvalidOperationException("Connection string não encontrada.");

        optionsBuilder.UseSqlServer(connectionString);
    }
}
```

Pacotes necessários:

```bash
dotnet add package Microsoft.Extensions.Configuration.UserSecrets
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

O `Microsoft.Data.SqlClient` (usado pelo `UseSqlServer`) precisa de versão que suporte `Authentication=Active Directory Default`. Versões recentes suportam.

---

## 6. Teste de conexão

No `Program.cs`, temporariamente:

```csharp
try
{
    using (var db = new ApplicationContext())
    {
        db.Database.OpenConnection();
        Console.WriteLine("Conexão com Azure SQL estabelecida!");
        db.Database.CloseConnection();
    }
}
catch (Exception ex)
{
    Console.WriteLine("Falha na conexão:");
    Console.WriteLine(ex.Message);
}
```

Execute:

```bash
dotnet run
```

Se aparecer "Conexão com Azure SQL estabelecida!", a connection string foi carregada, a autenticação funcionou e a identidade tem permissão no banco.

---

## 7. Solução de problemas

| Erro | Causa provável | O que fazer |
|---|---|---|
| `zsh: command not found: az` | Azure CLI não instalado ou fora do PATH | Reinstalar com `brew install azure-cli` e reabrir o terminal |
| `Could not find the global property 'UserSecretsId'` | `user-secrets init` não foi executado | Executar `dotnet user-secrets init` na pasta do projeto |
| `Connection string não encontrada` | Segredo não cadastrado ou nome da chave diferente | Rodar `dotnet user-secrets list` e conferir a chave `ConnectionString` |
| `Login failed for user` | Identidade sem permissão no banco | Conferir o administrador Microsoft Entra do servidor e as permissões do usuário no `freedb` |
| `Cannot open server ... requested by the login` / erro de firewall | IP não liberado no servidor | Liberar o IP em Networking / Firewall do servidor Azure SQL |
| Falha em `Active Directory Default` | Sessão do Azure CLI expirada ou ausente | Executar `az login` novamente |

---

## 8. Cuidados de segurança

- Não coloque a connection string no código-fonte nem no GitHub.
- Não digite senhas diretamente no terminal ou no código.
- Mantenha `Encrypt=True` e `TrustServerCertificate=False`.
- Antes de publicar a aplicação, considere Azure Key Vault ou Managed Identity.
- Confira periodicamente as sessões ativas em `myaccount.microsoft.com`.