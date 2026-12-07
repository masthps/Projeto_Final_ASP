# Sistema para Locação de Mídias

Projeto web em **C# (ASP.NET Core 8 MVC)** com **MariaDB**.

> **Importante:** este projeto é em **C#**, portanto **não usa NetBeans** e **não usa o Apache (`htdocs`) do XAMPP**.

---

## O que você precisa ter instalado

1. **.NET 8 SDK**: https://dotnet.microsoft.com/pt-br/download/dotnet/8.0 *(baixe o instalador ".NET 8.0 SDK" para Windows x64)*.
2. **MariaDB ou MySQL** (pode ser o **XAMPP** ou o **MariaDB** instalado direto no Windows).

Para conferir se o .NET 8 está pronto no seu PC, abra o terminal e rode:
```powershell
dotnet --list-sdks
```
Se aparecer `8.0.xxx`, está tudo certo.

---

## Passo 1: Ligar o Banco de Dados

> Se você usar a **Opção 1 (`iniciar.bat`)** abaixo, ela tenta ligar o MariaDB/MySQL sozinha e você pode pular este passo.

Para ligar manualmente, faça **apenas uma** das opções:

- **Se você usa XAMPP:** abra o **XAMPP Control Panel** e clique em **Start** somente na linha **MySQL** *(não ligue o Apache)*.
- **Se você já tem MariaDB/MySQL rodando no Windows:** não precisa abrir o XAMPP (se tentar abrir o MySQL do XAMPP com o outro rodando, ele vai dar erro de porta ocupada).

> Na primeira vez que o projeto rodar, ele cria o banco `locacao_midias` e os dados de exemplo automaticamente.

---

## Passo 2: Inicializar o Projeto

Escolha **uma** das 4 formas abaixo para rodar:

### Opção 1: Script automático (`iniciar.bat` — mais fácil)
1. Dê um duplo clique no arquivo **`iniciar.bat`** na pasta `LocacaoMidiasASP` (ou rode `.\iniciar.bat` no terminal).
2. Ele verifica/inicia o MariaDB, abre o projeto no terminal e abre `http://localhost:5000` no navegador automaticamente.
3. Para parar o sistema, pressione `Ctrl + C` na janela do terminal.

---

### Opção 2: Pelo Terminal manualmente
1. Abra o **PowerShell** (ou CMD) e entre na pasta do projeto:
   ```powershell
   cd caminho\para\LocacaoMidiasASP
   ```
2. Execute:
   ```powershell
   dotnet run
   ```
3. Quando aparecer `Now listening on: http://localhost:5000`, abra esse link no navegador.
4. Para parar o sistema, pressione `Ctrl + C` no terminal.

---

### Opção 3: Pelo VS Code
1. Abra o **VS Code**.
2. Clique em **File → Open Folder...** e selecione a pasta **`LocacaoMidiasASP`**.
3. Instale a extensão **C# Dev Kit** (da Microsoft) na aba de extensões (`Ctrl + Shift + X`).
4. Inicie o projeto de um dos dois jeitos:
   - Aperte **`F5`** e selecione **C#** → **Default Configuration (`LocacaoMidias`)**.
   - **Ou** abra o terminal do VS Code (``Ctrl + ` ``) e rode `dotnet run` (ou `.\iniciar.bat`).
5. Abra **`http://localhost:5000`** no navegador.

---

### Opção 4: Pelo Visual Studio 2022
1. Dê um duplo clique no arquivo **`LocacaoMidiasASP.sln`** (ou abra pelo Visual Studio).
2. Clique no botão verde **Executar (▶)** ou aperte **`F5`**.
3. Abra **`http://localhost:5000`** no navegador (se o Visual Studio não abrir sozinho).

---

## Se der algum erro ao iniciar

- **Erro de senha no banco:** o projeto já tenta conectar automaticamente sem senha (XAMPP) e com a senha `1234`. Se o seu banco usar outra senha:
  1. Copie o arquivo `appsettings.Development.example.json` e renomeie a cópia para `appsettings.Development.json`.
  2. Abra `appsettings.Development.json` e coloque sua senha em `Password=SUA_SENHA;`.
- **Porta 5000 ocupada:** rode usando outra porta pelo terminal:
  ```powershell
  dotnet run --urls http://localhost:5050
  ```
