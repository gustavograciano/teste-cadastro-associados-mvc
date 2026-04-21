# Cadastro de Associados — ASP.NET Core MVC

Estudo de ASP.NET Core **MVC 6** com model binding, view composition (Razor) e listagem/cadastro de entidades com relação **N:N** (Associado × Empresa). Persistência **em memória** (estático) — sem banco de dados, o foco é o padrão MVC.

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)

## Stack

- **.NET 6** · ASP.NET Core MVC
- Razor views + layout compartilhado
- Sem banco · dados em `static List<Associado>` / `static List<Empresa>` nos controllers

## Domínio

- `Associado` — Nome, CPF, lista de `Empresas` vinculadas
- `Empresa` — Nome, CNPJ, lista de `Associados`
- Relação **N:N** mantida manualmente nas duas pontas

## Fluxos

- Listar associados / empresas
- Cadastrar novo associado (selecionando empresas) / nova empresa (selecionando associados)
- Remover

Rota default: `/Associado/Index`.

## Como rodar

```bash
dotnet restore
dotnet run
# navegar para https://localhost:<porta>
```

## Dívida técnica (TODO)

- [ ] Tornar os models nullable-safe (warnings `CS8618` nas propriedades `string`)
- [ ] Adicionar EF Core para persistir em SQL Server/SQLite ao invés de lista estática
- [ ] Validação de CPF/CNPJ server-side + AntiForgery tokens explícitos nas views
- [ ] Testes de integração via `WebApplicationFactory<T>`

## Status

Estudo de MVC puro — sem banco, sem autenticação, sem testes. Serve como baseline para evoluir entendendo cada camada antes de adicionar complexidade.
