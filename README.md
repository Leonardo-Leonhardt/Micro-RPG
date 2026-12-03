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

O jogador escolhe a classe na criação do personagem. Ambas herdam de `Personagem`.

### Guerreiro

Classe resistente, com mais vida e dano base:

- **Vida Máxima Inicial:** 40 HP.
- **Dano Base:** 7 (calcula um valor dinâmico entre `max(1, Dano - 3)` e `Dano` a cada ataque).
- **Recuperação Base:** Restaura 50% da vida máxima quando todos os inimigos do turno são derrotados.
- **Atributos Especiais:**
  - **Chance de Crítico (`_chanCritico`):** 10% de chance de dobrar o dano final desferido.
  - **Chance de Evasão (`_chanEvasao`):** 5% de chance de esquiva completa de um golpe recebido.

### Arqueiro

Classe frágil, mas ágil e com muito mais chance de crítico:

- **Vida Máxima Inicial:** 25 HP.
- **Dano Base:** 5 (mesmo intervalo dinâmico entre `max(1, Dano - 2)` e `Dano` a cada ataque).
- **Recuperação Base:** Restaura 60% da vida máxima quando todos os inimigos do turno são derrotados.
- **Atributos Especiais:**
  - **Chance de Crítico (`_chanCritico`):** 35% de chance de dobrar o dano final desferido.
  - **Chance de Evasão (`_chanEvasao`):** 23% de chance de esquiva completa de um golpe recebido.

---

## ⚖️ Mecânicas de Jogo & Escalabilidade

- **Evolução do Jogador:** O jogador escolhe entre aprimorar **Vida Máxima** ou **Dano** (`EscolherBonus`). O valor base é **+1**, com chances de sorte crítica (*RNG*):
  - **Ganho Padrão:** +1 (Base)
  - **Sorte Rara (5% de chance - `0.05`):** +2
  - **Sorte Lendária (0.01% de chance - `0.0001`):** +3

- **Regeneração de Vida:** Ao derrotar todos os inimigos de um turno, o personagem tenta recuperar vida:
  - **Padrão:** Restaura **50% da Vida Máxima**.
  - **Cura Milagrosa (0.01% de chance - `0.0001`):** Restaura **100% da Vida Máxima**!

- **Identidade e Escalonamento dos Inimigos:**
  - 👺 **Goblin (Tank):** Foco em evasão (20%). Vida base 15 (+8 por ciclo), dano base 3 (+4 por ciclo), 10% de crítico.
  - 💀 **Esqueleto (Ataque/DPS):** Foco em dano. Vida base 25 (+5 por ciclo), dano base 6 (+7 por ciclo), 5% de crítico e 10% de evasão.
  - 👑 **Goblin Hero (Chefe):** Surge sozinho a cada turno múltiplo de 5, substituindo a horda comum daquele turno. Vida base 50 (+10 por ciclo), dano base 10 (+5 por ciclo), 15% de crítico e 25% de evasão.
  - A vida e o dano de todos os mobs escalam tanto pelo **ciclo de 5 turnos** em que se encontram quanto pela posição dentro do ciclo (`GeraVida` / `GeraDano`), ficando progressivamente mais difíceis. O bônus de dano por ciclo é calculado com arredondamento (`Math.Round`) em vez de divisão inteira truncada, garantindo um crescimento gradual em vez de ficar travado por dezenas de turnos.

- **Multiplicação de Inimigos (Horda):** Fora dos turnos de chefe, a quantidade de inimigos simultâneos cresce a cada 10 turnos, com um teto de **5 monstros por combate**.

- **Recompensa de Chefe:** 🎁 Ao derrotar o Goblin Hero, o personagem recebe **ambos os aprimoramentos no mesmo turno** (+Vida Máxima E +Dano), aplicados via `BonusDerrotaBoss()`.

---

## 👾 Elenco de Inimigos

- **Monstros Comuns:** 💀 **Esqueleto** e 👺 **Goblin**.
- **Chefe (a cada 5 turnos):** 👑 **Goblin Hero** — substitui a horda comum e concede o maior desafio do ciclo.

---

## 📐 Estrutura de Classes (UML)

![Diagrama de Classes](docs/diagramas/diagrama-classes-v2.png)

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

#### `Guerreiro : Personagem` (Classe Filha)
- **Construtor:** `Guerreiro(nome : string)` — Inicializa os atributos base (40 HP, 7 Dano, 10% Crítico, 5% Evasão e 50% de Recuperação).
- **Métodos:**
  - `Atacar() : (int dano, bool critico)` — Sobrescreve o método sorteando um valor entre `max(1, _dano - 3)` e `_dano`, dobrando o valor e sinalizando `critico = true` quando o golpe crítico ocorre.

#### `Arqueiro : Personagem` (Classe Filha)
- **Construtor:** `Arqueiro(nome : string)` — Inicializa os atributos base (25 HP, 5 Dano, 35% Crítico, 23% Evasão e 60% de Recuperação).
- **Métodos:**
  - `Atacar() : (int dano, bool critico)` — Mesmo cálculo do Guerreiro (valor entre `max(1, _dano - 3)` e `_dano`, dobrado em caso de crítico), mas com uma chance de crítico bem maior.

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
- **Construtor:** `GoblinHero(turnoAtual : int, num : int)` — Instancia o chefe da horda com vida e dano elevados (50 HP Base, 10 Dano Base).

---

### 🏭 Factories

#### `PersonagemFactory`
- `CriarPersonagem(tipo : string, nome : string) : Personagem` — Instancia o personagem correto a partir do tipo informado (atualmente suporta `"Guerreiro"` e `"Arqueiro"`).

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
  - `EscolherBonus(escolha : string) : (int pontosGanhos, bool critico)` — Aplica o bônus de evolução (vida ou dano) escolhido pelo jogador, retornando os pontos ganhos e se a sorte crítica (Rara ou Lendária) foi acionada.
  - `BonusDerrotaBoss() : (int vida, int dano)` *(privado)* — Concede os dois aprimoramentos (vida e dano) de uma vez, usado ao derrotar o Goblin Hero.
  - `CriarMobs() : int` — Avança o turno e instancia os inimigos correspondentes (horda comum ou o Goblin Hero nos turnos de chefe), retornando a quantidade de mobs comuns criados.
  - `AtacarMob() : (bool Acertou, int Dano, bool Critico)` — Executa o ataque do jogador contra o primeiro mob da horda.
  - `AtacarPersonagem() : (bool Acertou, int Dano, bool Critico)` — Executa o ataque do primeiro mob da horda contra o jogador.
  - `VerificarMobDerrotado() : Mob?` — Verifica se o mob no topo da horda foi derrotado; em caso positivo, o remove da lista e o retorna (caso contrário, retorna `null`).
  - `TurnoConcluido(ehTurnoEspecial : bool) : (bool concluido, int vidaRecuperada)` — Verifica se a horda ficou vazia; em caso positivo, aciona a recuperação de vida do jogador (retornando o quanto foi recuperado), concede a recompensa dupla (`BonusDerrotaBoss()`) quando `ehTurnoEspecial` for `true` (turno de chefe) e retorna `true`.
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
    │       └── Arqueiro.cs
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
- [x] Adicionar o Arqueiro como segunda classe jogável
- [ ] Adicionar mais classes jogáveis além de Guerreiro e Arqueiro
- [ ] Atualizar o diagrama de classes (nova versão): a classe `Arqueiro`, construtores dos mobs com o parâmetro `num`, `MobFactory.CriarMob(tipo, turno, num)` e `TurnoConcluido(ehTurnoEspecial : bool)`
- [ ] **Bug:** ao derrotar o Goblin Hero o jogador recupera vida e ganha os dois bônus automaticamente, mas o jogo ainda pede para escolher entre vida e dano — pular essa escolha nos turnos de chefe
- [ ] Remover o arquivo solto `Micro_RPG/Arqueiro.cs` (modelo vazio com `Class1`); a classe de verdade está em `Models/Personagens/Arqueiro.cs`
- [ ] Revisar o balanceamento do Arqueiro (25 HP, 5 de dano, 35% de crítico, 23% de evasão) em relação ao Guerreiro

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
