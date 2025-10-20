# OS-Lite

OS-Lite é um modelo de domínio em .NET para ordens de serviço, criado seguindo TDD e práticas de objetos de valor, agregados e invariantes fail-fast.

## Decisões de Design

- **Cliente** e **OrdemDeServico** são `class` porque representam entidades com identidade própria, ciclo de vida prolongado e precisam manter referências bidirecionais. A identidade (por exemplo, `Id`) permanece estável independentemente de mudanças nas demais propriedades, algo que tipos por valor não ofereceriam.
- **Money** é um `record struct` imutável que captura apenas o valor monetário. Sendo um tipo de valor, comparar duas quantias deve levar em conta apenas o número. O `struct` elimina alocações extras e o `record` fornece igualdade por valor. A validação no construtor garante o invariante de não aceitar valores negativos.
- **Email** é um `record` porque carrega semântica de valor, precisa de comparação por conteúdo (`Address`) e beneficia-se da imutabilidade automática. Uma expressão regular simples valida o formato para evitar endereços inválidos.
- **StatusOS** é um `enum` que torna o fluxo de status explícito, evita strings mágicas e impede valores inválidos em tempo de compilação. A enumeração facilita a criação de regras de transição claras no agregado `OrdemDeServico`.
- **CategoriaItem** é um `enum` adicional que classifica os itens em Diagnóstico, Peças e Mão de Obra, deixando os relatórios mais expressivos.
- Exceções de domínio (`DomainException` e derivadas) encapsulam as regras de negócio e deixam o fail-fast mais descritivo, diferenciando violações como estado inválido, alteração de itens proibida ou inconsistências na associação Cliente ↔ Ordem.

## Como executar os testes

Execute os testes automatizados para verificar o comportamento do domínio:

```
dotnet test
```
