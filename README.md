# ApiGames

Aplicação web ASP.NET Core MVC que exibe ofertas de jogos obtidas da API pública da [CheapShark](https://apidocs.cheapshark.com/). A página inicial mostra título, preço promocional, preço normal e percentual de desconto. A interface usa Bootstrap.

## Requisitos

- .NET SDK 10.0
- Acesso à internet para consultar a API da CheapShark

## Executar

No terminal, entre na pasta do projeto (a pasta que contém `ApiGames.csproj`) e execute:

```bash
dotnet restore
dotnet watch run
```

O `dotnet watch run` inicia a aplicação e recarrega o processo quando arquivos do projeto são alterados. O terminal informa o endereço local; abra esse endereço no navegador. Para iniciar sem recarga automática, use `dotnet run`.

## Rotas

- `/` — página inicial com ofertas.
- `/deals?pageNumber=0` — ofertas de uma página específica; a numeração começa em zero.
- `/Home/Privacy` — página de privacidade padrão do template MVC.

As ofertas dependem da disponibilidade da API externa da CheapShark.
