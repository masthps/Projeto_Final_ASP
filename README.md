# Sistema para Locação de Mídias (C# ASP.NET)

Projeto web em **C# com ASP.NET Core 8 MVC**, **Entity Framework Core 8** e **MariaDB**.

---

## 1. Banco de Dados

Antes de executar a aplicação, garanta que o **MariaDB/MySQL** esteja rodando:

1. Abra o **XAMPP Control Panel** e clique em **Start** na linha do **MySQL**.

---

## 2. Como executar sem IDE (direto pelo Terminal)

1. Abra o **PowerShell** na pasta `LocacaoMidias/`:

```powershell
cd LocacaoMidias
```

2. Execute a aplicação:

```powershell
dotnet run
```

> Requer o **.NET 8 SDK**. Para conferir, rode `dotnet --list-sdks` (deve listar `8.0.x`). Se não listar, instale o SDK em https://dotnet.microsoft.com/pt-br/download/dotnet/8.0.

3. Quando aparecer `Now listening on: http://localhost:...`, abra o endereço no navegador.
4. Para encerrar o servidor, pressione `Ctrl + C` no terminal.

---

## 3. Como executar no VS Code (com extensão)

1. Instale o **.NET 8 SDK (Windows x64)** pelo site oficial da Microsoft, caso ainda não tenha.
2. Abra o **VS Code** e selecione **File → Open Folder...**, escolhendo a pasta **`LocacaoMidias`**.
3. Na aba **Extensions**, instale a extensão **C# Dev Kit** (Microsoft).
4. Para executar:
   - **Pela extensão (com depuração):** pressione **`F5`** e selecione **C#** → **Default Configuration (`LocacaoMidias`)**.
   - **Ou pelo terminal integrado (``Ctrl + ` ``):** rode `dotnet run` (seção 2).

---

## 4. Observações

- A aplicação sobe em `http://localhost:5000` (definido em `LocacaoMidias/Properties/launchSettings.json`). Se a porta estiver ocupada, use `dotnet run --urls http://localhost:5050`.
- Usuário/senha do banco: `root` sem senha (padrão do XAMPP). Se o seu MariaDB tiver senha, altere `Password=` em `LocacaoMidias/appsettings.json`.
- Status de uma locação: **Ativa** (exemplares ainda com o cliente), **Devolvida** (todos os exemplares devolvidos) ou **Cancelada**. O banco só guarda `cancelada`; "Devolvida" é calculada a partir da disponibilidade dos exemplares.
