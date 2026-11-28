# Sistema para Locação de Mídias (C# ASP.NET Core MVC)

Projeto web em **C# com ASP.NET Core 8 MVC**, **Entity Framework Core 8** e **MariaDB**.

---

## 1. Banco de Dados e Configuração Local

Antes de executar a aplicação pela primeira vez:

1. Abra o **XAMPP Control Panel** e clique em **Start** na linha do **MySQL**.

---

## 2. Como executar sem IDE (direto pelo Terminal)

1. Abra o **PowerShell** na pasta `LocacaoMidiasASP/` (onde ficam `LocacaoMidias.csproj` e `LocacaoMidiasASP.sln`):

```powershell
cd LocacaoMidiasASP
```

2. Execute a aplicação:

```powershell
dotnet run
```

> Requer o **.NET 8 SDK**. Para conferir, rode `dotnet --list-sdks` (deve listar `8.0.x`). Se não listar, instale o SDK em https://dotnet.microsoft.com/pt-br/download/dotnet/8.0.

3. Quando aparecer `Now listening on: http://localhost:5000`, abra o endereço no navegador.
4. Para encerrar o servidor, pressione `Ctrl + C` no terminal.

---

## 3. Como executar no VS Code ou Visual Studio / Rider

### VS Code
1. Instale o **.NET 8 SDK (Windows x64)** pelo site oficial da Microsoft, caso ainda não tenha.
2. Abra o **VS Code** e selecione **File → Open Folder...**, escolhendo a pasta **`LocacaoMidiasASP`**.
3. Na aba **Extensions**, instale a extensão **C# Dev Kit** (Microsoft).
4. Para executar:
   - **Pela extensão (com depuração):** pressione **`F5`** e selecione **C#** → **Default Configuration (`LocacaoMidias`)**.
   - **Ou pelo terminal integrado (``Ctrl + ` ``):** rode `dotnet run` (seção 2).

### Visual Studio / JetBrains Rider
- Abra diretamente o arquivo de solução **`LocacaoMidiasASP.sln`** e execute o projeto.

---

