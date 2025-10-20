A distinção entre classes e tipos de valor direcionou o design desde o início.
Ter entidades como Cliente e OrdemDeServico permitiu preservar identidade e histórico.
Já Money e Email, agora com validação por regex, se comportam como valores comparáveis sem ambiguidade.

Essa separação simplificou os testes ao focar em invariantes específicos de cada tipo.
Foi mais fácil montar cenários consistentes porque os value objects eram autocontidos.
Ao mesmo tempo, a clareza de identidade evitou falsos positivos em asserts de referência.

Os enums deixaram explícitos os estados possíveis e ajudaram a guiar as regras de transição.
Além de StatusOS, CategoriaItem reforçou a leitura dos itens e evitou strings mágicas nas categorias.
Isso também melhorou a legibilidade dos testes e da lógica de domínio.

A abordagem TDD com invariantes fail-fast reduziu o ciclo de feedback.
As DomainException especializadas exibem mensagens claras sempre que uma regra é violada.
Por fim, a associação bidirecional exigiu encapsular a navegação para manter consistência.
Remover e adicionar ordens através de métodos internos garantiu que os dois lados ficassem sincronizados.
Isso trouxe benefícios de consulta imediata, mas exigiu disciplina para evitar manipulações externas.
