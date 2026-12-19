# ⚔️ Mini RPG de Terminal

Um jogo de combate por turnos desenvolvido em **C#** via Console App, focado em sobrevivência, progressão contínua, mecânicas de sorte crítica (RNG) e gerenciamento de hordas com múltiplos inimigos simultâneos.

---

## 🚧 Status do Projeto

Em desenvolvimento ativo, mas já **jogável de ponta a ponta**. O `Main` chama `IniciarJogo()`, que roda `CriarPersonagem()` (escolha de classe e nome via console) e depois entra num laço `do...while` que repete automaticamente: criação de inimigos do turno, combate golpe a golpe, recuperação de vida / recompensa de chefe ao concluir o turno, escolha de bônus (vida ou dano) e verificação de game over — até o jogador morrer. A tela de boas-vindas (`Menu()`, com escolha de classe antes mesmo de pedir o nome) existe no código mas ainda não é chamada a partir do `Main`.

---

## 📑 Sobre o Projeto

O objetivo do jogador é sobreviver ao maior número de turnos possível. O jogo conta com um sistema de evolução por sorte (RNG), progressão baseada em ciclos de 5 turnos e combates estratégicos contra hordas que ficam progressivamente mais resistentes e populosas. O projeto adota os princípios de Orientação a Objetos (POO), herança, polimorfismo e o padrão de projeto **Factory Method** para a criação de personagens e inimigos.

---

## 🛡️ Classes Jogáveis

O jogador escolhe a classe na criação do personagem. Todas herdam de `Personagem` e usam o mesmo ataque base: um valor sorteado entre `max(1, Dano - X)` e `Dano`, dobrado em caso de crítico.

| Classe | Vida | Dano | Crítico | Evasão | Recuperação | Intervalo do ataque |
|---|---|---|---|---|---|---|
| 🛡️ Guerreiro | 40 | 7 | 10% | 5% | 55% | `Dano - 3` a `Dano` |
| 🏹 Arqueiro | 27 | 5 | 40% | 35% | 55% | `Dano - 2` a `Dano` |
| 🔮 Mago | 26 | 9 | 15% | 5% | 65% | `Dano - 1` a `Dano` |
| 🗡️ Assassino | 26 | 6 | 55% | 25% | 45% | `Dano - 2` a `Dano` |

- **Guerreiro:** o mais resistente, com muita vida e pouca esquiva ou crítico.
- **Arqueiro:** frágil, mas muito ágil, com alta evasão e crítico.
- **Mago:** o maior dano base e a melhor recuperação de vida, mas com pouca defesa.
- **Assassino:** o que mais depende do crítico (55%) e da evasão para sobreviver, com vida parecida com a do Mago.
- **Recuperação:** porcentagem da vida máxima restaurada quando todos os inimigos do turno são derrotados.

---

## ⚖️ Mecânicas de Jogo & Escalabilidade

- **Evolução do Jogador:** O jogador escolhe entre aprimorar **Vida Máxima** ou **Dano** (`EscolherBonus`). O ganho de **Dano** tem valor base **+1**, e o de **Vida Máxima** vale o **dobro** (cada ponto de vida ganho é multiplicado por 2). Há chances de sorte crítica (*RNG*):
  - **Ganho Padrão:** +1 de Dano ou +2 de Vida Máxima
  - **Sorte Rara (5% de chance - `0.05`):** +2 de Dano ou +4 de Vida Máxima
  - **Sorte Lendária (0.01% de chance - `0.0001`):** +3 de Dano ou +6 de Vida Máxima

- **Regeneração de Vida:** Ao derrotar todos os inimigos de um turno, o personagem tenta recuperar vida:
  - **Padrão:** Restaura a porcentagem da Vida Máxima definida pela classe (de 45% no Assassino a 65% no Mago).
  - **Cura Milagrosa (0.01% de chance - `0.0001`):** Restaura **100% da Vida Máxima**!

- **Identidade e Escalonamento dos Inimigos:**
  - 👺 **Goblin (Tank):** Foco em evasão (20%). Vida base 15 (+8 por ciclo), dano base 3 (cerca de +0,6 por ciclo, arredondado), 10% de crítico.
  - 💀 **Esqueleto (Ataque/DPS):** Foco em dano. Vida base 25 (+6 por ciclo), dano base 6 (+1 por ciclo), 5% de crítico e 10% de evasão.
  - 👑 **Goblin Hero (Chefe):** Surge sozinho a cada turno múltiplo de 5, substituindo a horda comum daquele turno. Vida base 25 (+12 por ciclo), dano base 7 (cerca de +0,7 por ciclo, arredondado), 15% de crítico e 25% de evasão.
  - A vida e o dano de todos os mobs escalam tanto pelo **ciclo de 5 turnos** em que se encontram quanto pela posição dentro do ciclo (`GeraVida` / `GeraDano`), ficando progressivamente mais difíceis. Dentro de cada ciclo a vida ainda ganha um extra que cresce a cada turno (+0, +1, +3 e +5 nos turnos 1 a 4 do ciclo; o turno de chefe não recebe esse extra). O bônus de dano por ciclo é calculado com arredondamento (`Math.Round`) em vez de divisão inteira truncada, garantindo um crescimento gradual em vez de ficar travado por dezenas de turnos.

- **Multiplicação de Inimigos (Horda):** Fora dos turnos de chefe, a quantidade de inimigos simultâneos cresce a cada 10 turnos, com um teto de **5 monstros por combate**.

- **Recompensa de Chefe:** 🎁 Ao derrotar o Goblin Hero, o personagem recebe **ambos os aprimoramentos no mesmo turno** (+Vida Máxima E +Dano), aplicados automaticamente via `BonusDerrotaBoss()`, sem pedir escolha ao jogador (no `Program.cs`, o `EscolherBonus()` chama esse método nos turnos múltiplos de 5).

---

## 👾 Elenco de Inimigos

- **Monstros Comuns:** 💀 **Esqueleto** e 👺 **Goblin**.
- **Chefe (a cada 5 turnos):** 👑 **Goblin Hero** — substitui a horda comum e concede o maior desafio do ciclo.

---

## 📐 Estrutura de Classes (UML)

![Diagrama de Classes](docs/diagramas/diagrama-classes-v3.png)

### `Entidade` (Classe Abstrata Base)
Classe fundamental que centraliza os atributos e regras de combate compartilhados por todas as criaturas do jogo.
- **Atributos Protegidos (`protected`):**
  - `_nome : string`
  - `_vida : int`
  - `_dano : int`
  - `_chanCritico : double`
  - `_chanEvasao : double`
- **Métodos:**
  - `Atacar() : (int dano, bool critico)` — Calcula o dano base, indicando também se o golpe foi crítico (e, nesse caso, dobrando o valor).
  - `ReceberDano(dano : int) : bool` — Processa o dano recebido após testar a evasão (retorna `true` se foi atingido ou `false` se desviou).
  - `Vida : int` / `Nome : string` — Propriedades somente leitura expondo o estado da entidade.
  - `ToString() : string` — Retorna os dados formatados da entidade via `StringBuilder`, delegando trechos específicos para os métodos virtuais `AdicionarNome`, `AdicionarClass` e `AdicionarMaxHp`.

---

### 🛡️ Hierarquia do Jogador

#### `Personagem : Entidade` (Classe Abstrata de Heróis)
Especialização de `Entidade` voltada exclusivamente para o jogador, contendo mecânicas de sustentação e evolução contínua.
- **Atributos Protegidos (`protected`):**
  - `_Class : string`
  - `_vidaMax : int`
  - `_recuperaVida : double`
  - `_CuraMilagrosa : double` (0.0001)
- **Métodos:**
  - `RecuperarVida() : (bool Recuperou, int Cura)` — Regenera a vida atual com base em `_recuperaVida`, ou 100% em caso de cura milagrosa.
  - `AumentarVida(upVida : int) : bool` — Incrementa a vida máxima do personagem.
  - `AumentarDano(upDano : int) : bool` — Incrementa o dano base do personagem.

#### Classes filhas: `Guerreiro`, `Arqueiro`, `Mago` e `Assassino`
Cada uma herda de `Personagem` e define seus atributos base no construtor (ver a tabela na seção Classes Jogáveis).
- **Construtor:** `Guerreiro(nome : string)`, `Arqueiro(nome : string)`, `Mago(nome : string)` e `Assassino(nome : string)` — cada um chama `base(...)` com sua vida, dano, chance de crítico, chance de evasão e taxa de recuperação, e define o nome da classe em `_Class`.
- **Métodos:**
  - `Atacar() : (int dano, bool critico)` — Sobrescreve o método sorteando um valor entre `max(1, _dano - X)` e `_dano` (X é 3 no Guerreiro, 2 no Arqueiro e no Assassino e 1 no Mago), dobrando o valor e sinalizando `critico = true` quando o golpe crítico ocorre.

---

### 👾 Hierarquia dos Monstros

#### `Mob : Entidade` (Classe Abstrata dos Inimigos)
Especialização de `Entidade` para criaturas hostis, centralizando os cálculos matemáticos de escalonamento.
- **Construtor:** `Mob(nome : string, vida : int, dano : int, chanCritico : double, chanEvasao : double)`
- **Métodos Protegidos Estáticos:**
  - `GeraVida(turnoAtual : int, vidaBase : int, bonusVida : int) : int` — Calcula a vida escalonada por ciclo de 5 turnos e pela posição dentro do ciclo.
  - `GeraDano(turnoAtual : int, danoBase : int, bonusDano : int) : int` — Calcula o dano progressivo por ciclo.

#### `Goblin : Mob` (Classe Filha)
- **Construtor:** `Goblin(turnoAtual : int, num : int)` — Instancia um monstro focado em evasão (20%), com vida e dano escalonados por ciclo. O nome inclui o número do mob na horda (ex.: `Goblin 1`).

#### `Esqueleto : Mob` (Classe Filha)
- **Construtor:** `Esqueleto(turnoAtual : int, num : int)` — Instancia um monstro equilibrado e ofensivo (25 HP Base, 6 Dano Base).

#### `GoblinHero : Mob` (Classe Filha - Chefe)
- **Construtor:** `GoblinHero(turnoAtual : int, num : int)` — Instancia o chefe da horda com vida e dano elevados (25 HP Base, 7 Dano Base).

---

### 🏭 Factories

#### `PersonagemFactory`
- `CriarPersonagem(tipo : string, nome : string) : Personagem` — Instancia o personagem correto a partir do tipo informado (suporta `"Guerreiro"`, `"Arqueiro"`, `"Mago"` e `"Assassino"`; qualquer outro tipo lança `ArgumentException`).

#### `MobFactory`
- `CriarMob(tipo : string, turno : int, num : int) : Mob` — Instancia o mob correto (`"Goblin"`, `"Esqueleto"` ou `"Goblin Hero"`) a partir do tipo, do turno atual e do número do mob na horda.

---

### 🎮 Controle de Jogo

#### `GerenciadorJogo` (Controlador da Partida)
Responsável por gerenciar o ciclo de vida do jogo, agregação das entidades e execução dos turnos.
- **Atributos Privados (`private`):**
  - `_personagem : Personagem`
  - `_hordaInimigo : List<Mob>`
  - `_turno : int`
- **Métodos:**
  - `EscolherBonus(escolha : string) : (int pontosGanhos, bool critico)` — Aplica o bônus de evolução (vida ou dano) escolhido pelo jogador, retornando os pontos ganhos (já dobrados quando a escolha é vida) e se a sorte crítica (Rara ou Lendária) foi acionada.
  - `BonusDerrotaBoss() : (int vida, int dano)` — Concede os dois aprimoramentos (vida e dano) de uma vez e retorna os pontos ganhos em cada um. É chamado pelo `Program.cs` nos turnos de chefe.
  - `CriarMobs() : int` — Avança o turno e instancia os inimigos correspondentes (horda comum ou o Goblin Hero nos turnos de chefe), retornando a quantidade de mobs comuns criados.
  - `AtacarMob() : (bool Acertou, int Dano, bool Critico)` — Executa o ataque do jogador contra o primeiro mob da horda.
  - `AtacarPersonagem() : (bool Acertou, int Dano, bool Critico)` — Executa o ataque do primeiro mob da horda contra o jogador.
  - `VerificarMobDerrotado() : Mob?` — Verifica se o mob no topo da horda foi derrotado; em caso positivo, o remove da lista e o retorna (caso contrário, retorna `null`).
  - `TurnoConcluido() : (bool concluido, int vidaRecuperada)` — Verifica se a horda ficou vazia; em caso positivo, aciona a recuperação de vida do jogador (retornando o quanto foi recuperado) e retorna `true`.
  - `GameOver() : bool` — Retorna `true` caso o HP do jogador seja `≤ 0`.
  - `Turno`, `NomePersonagem`, `Personagem`, `HordaInimigo` — Propriedades de leitura para o estado atual da partida.

---

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C#
* **Plataforma:** .NET 10.0
* **Ambiente:** Console Application

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
* [.NET SDK 10.0+](https://dotnet.microsoft.com/download) instalado.

### Passo a Passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/Leonardo-Leonhardt/Micro-RPG.git
   ```

2. **Acesse a pasta do projeto:**
   ```bash
   cd Micro-RPG/Micro_RPG
   ```

3. **Restaure as dependências:**
   ```bash
   dotnet restore
   ```

4. **Execute o jogo:**
   ```bash
   dotnet run
   ```

---

## 📂 Estrutura de Pastas

```
Micro-RPG/
├── docs/
│   └── diagramas/
│       ├── diagrama-classes-v2.png
│       └── historico/
│           └── diagrama-classes-v1.png
├── LICENSE
└── Micro_RPG/
    ├── Controllers/
    │   └── GerenciadorJogo.cs
    ├── Models/
    │   ├── Entidade.cs
    │   ├── Factory/
    │   │   ├── PersonagemFactory.cs
    │   │   └── MobFactory.cs
    │   ├── Mobs/
    │   │   ├── Mob.cs
    │   │   ├── Goblin.cs
    │   │   ├── Esqueleto.cs
    │   │   └── GoblinHero.cs
    │   └── Personagens/
    │       ├── Personagem.cs
    │       ├── Guerreiro.cs
    │       ├── Arqueiro.cs
    │       ├── Mago.cs
    │       └── Assassino.cs
    ├── Program.cs
    └── Micro_RPG.csproj
```

---

## 🗺️ Roadmap

- [x] Corrigir o valor inicial do contador de turnos (`_turno` começava em 25 por engano; agora começa em 0)
- [x] Fazer `Atacar()` informar se o golpe foi crítico, para uso na exibição do combate
- [x] Corrigir a escalada de dano dos inimigos (`GeraDano` usava divisão inteira e ficava travada por muitos turnos)
- [x] Ajustar o ganho de evolução do jogador (`EscolherBonus`) para não escalar rápido demais em relação aos inimigos
- [x] Colocar o `Main` em um laço que avance automaticamente pelos turnos
- [x] Ligar a criação do personagem (`CriarPersonagem`) ao fluxo do jogo
- [x] Adicionar Drop Duplo: o jogador recebe ambos os aprimoramentos (+HP Máximo E +Dano) ao derrotar o Goblin Hero
- [x] Atualizar o diagrama de classes com as factories
- [x] Identificar cada inimigo quando houver mais de um na horda (ex.: "Goblin 1", "Goblin 2")
- [x] Exibir uma mensagem na tela a cada inimigo derrotado (ex.: "Goblin 1 morreu") e mostrar as recompensas (recuperação de vida e escolha de bônus) somente depois que toda a horda for eliminada
- [x] Adicionar novas classes jogáveis: Arqueiro, Mago e Assassino
- [x] Remover o arquivo solto `Micro_RPG/Arqueiro.cs`
- [x] Atualizar o diagrama de classes (nova versão): as classes `Arqueiro`, `Mago` e `Assassino`, construtores dos mobs com o parâmetro `num`, `MobFactory.CriarMob(tipo, turno, num)`, `TurnoConcluido()` sem parâmetros e `BonusDerrotaBoss()` público
- [x] **Bug:** ao derrotar o Goblin Hero o jogador recupera vida e ganha os dois bônus automaticamente, mas o jogo ainda pede para escolher entre vida e dano — pular essa escolha nos turnos de chefe
- [x] Remover o parâmetro `ehTurnoEspecial` de `TurnoConcluido`, que não é mais usado
- [x] Tratar entrada inválida no `EscolherBonus()` do `Program.cs`: `Convert.ToInt32` lança exceção com texto e uma opção diferente de 1 ou 2 faz o jogador perder o bônus sem aviso
- [x] **Bug:** a opção 4 do menu de classes retorna `"Assisso"` em vez de `"Assassino"`, então escolher o Assassino lança `ArgumentException` na factory
- [x] Corrigir detalhes do diagrama v3 em relação ao código: no `Program`, o campo é `jogo` (não `Joga`), o `Menu()` não existe mais e faltam `ShowLoading`, `ShowCabecalho`, `MenuBonus` e `Escolhar`; no `GerenciadorJogo`, o campo é `_personagem` (não `_jogador`); os construtores de `Goblin`, `Esqueleto` e `GoblinHero` recebem `(turnoAtual : int, num : int)`; `AumentarVida` e `AumentarDano` retornam `bool` (não `int`)
- [x] Revisar o balanceamento das quatro classes e dos mobs por simulação: ganho de vida dobrado, mobs mais duros, Goblin Hero com 25 HP e dano 7 e ajustes nos atributos das classes (com a estratégia de alternar vida e dano, todas as classes passam a mediana de morte entre os turnos 8 e 12)
- [ ] Equilibrar a escolha de bônus: com os valores atuais, escolher só Dano ainda é a melhor estratégia em todas as classes, e a chance de passar do turno 15 fica abaixo de 30%

### ⚔️ Sistema de Habilidades (planejado)

Ideia: dar de 2 a 3 habilidades aos heróis, com o jogador escolhendo a ação a cada golpe.

- [ ] Criar um menu de ação por golpe no combate (ex.: `1 - Ataque básico`, `2 - Ataque rápido`, `3 - Especial`) e adaptar o `ExecutarCombate`
- [ ] **Ataque básico:** o `Atacar()` atual, sem custo
- [ ] **Ataque rápido:** 100% de acerto (ignora a evasão do alvo) com o dano reduzido — adicionar um parâmetro como `ignorarEvasao` no `ReceberDano`
- [ ] Definir o dano do ataque rápido de forma que ele compense usar (50% do dano deixa o ataque rápido pior que o básico contra a evasão atual dos inimigos; testar algo entre 70% e 80% ou fazê-lo carregar o especial em dobro)
- [ ] **Ataque especial:** só pode ser usado depois de 5 a 10 ataques — criar um contador de carga (`_cargaEspecial`) em `Personagem`, que sobe a cada ataque e zera após o uso
- [ ] Criar o método virtual `AtaqueEspecial()` em `Personagem` e sobrescrever em cada classe (ex.: Guerreiro com golpe de 2,5x de dano; Arqueiro com tiro de crítico garantido)
- [ ] Exibir a carga do especial na tela de status do personagem
- [ ] Atualizar o diagrama de classes e a documentação com as habilidades

Ordem sugerida: (1) menu de ação com só o ataque básico, (2) ataque rápido, (3) contador de carga e ataque especial.

---

## 📄 Licença

Este projeto está licenciado sob a [Licença MIT](LICENSE).