# Diretrizes Arquiteturais

## 1. Estrutura geral

A aplicação seguirá uma adaptação do padrão MVC para uma interface de console, mantendo a separação de responsabilidades entre as camadas.

- **Program.cs:** responsável exclusivamente pela inicialização e composição das dependências da aplicação, iniciando o sistema através do `MenuController`.
- **Views:** responsáveis pela interação com o usuário, incluindo entradas, exibição de informações e mensagens.
- **Controllers:** responsáveis por coordenar o fluxo da aplicação e intermediar a comunicação entre Views e Services.
- **Services:** responsáveis pela execução das operações, aplicação das regras de negócio e acesso aos dados.

## 2. Organização por contexto

Views, Controllers e Services deverão ser separados por contexto funcional, evitando a concentração de responsabilidades em classes genéricas.

Exemplos:

- `BookView`, `BookController` e `BookService`;
- `ReaderView`, `ReaderController` e `ReaderService`;
- `LoanView`, `LoanController` e `LoanService`.

Os Services não estarão restritos a uma única entidade, podendo manipular diferentes Models quando necessário para atender às responsabilidades do seu contexto funcional.

## 3. Acesso aos dados

Somente a camada de Services terá acesso direto aos Models e ao ApplicationContext.

Controllers e Views não deverão manipular entidades do domínio ou realizar operações de persistência diretamente.

## 4. Comunicação entre camadas

A comunicação entre as camadas deverá ocorrer através de DTOs (Data Transfer Objects).

Os DTOs serão utilizados para transportar informações entre Controllers e Services, evitando a exposição direta das entidades do domínio e dos modelos de persistência.

## 5. Interfaces e contratos

Interfaces deverão ser utilizadas para:

- Estabelecer contratos entre as camadas.
- Definir as operações disponíveis para cada dependência.
- Desacoplar implementações concretas.
- Restringir o acesso às funcionalidades disponibilizadas por cada dependência.

A implementação deverá respeitar o princípio de depender de abstrações quando isso trouxer benefícios reais à organização e manutenção do código.

## 6. Princípio geral

A arquitetura deverá priorizar a separação de responsabilidades, o baixo acoplamento e a simplicidade.

Novas abstrações e estruturas deverão ser introduzidas conforme a necessidade real do projeto, evitando complexidade desnecessária.
