using System;
using System.Text;
using Micro_RPG.Models.Personagens;

namespace Micro_RPG.Models.Personagens;

public class Arqueiro : Personagem
{
    /// <summary>
    /// inicializa uma nova instância do Arqueiro.
    /// </summary>
    /// <param name="nome">O nome do arqueiro.</param>
    public Arqueiro(string nome)
        : base(
            nome: nome,
            vida: 25,
            dano: 5,
            chanCritico: 0.35,
            chanEvasao: 0.23,
            recuperaVida: 0.60)
    {
        _Class = "Arqueiro";
    }

    /// <summary>
    /// Faz o arqueiro atacar.
    /// </summary>
    /// <returns>O dano causado pelo ataque.</returns>
    public override (int dano, bool critico) Atacar()
    {
        int danoMinimo = Math.Max(1, _dano - 3);
        int danoMaximo = _dano + 1;
        int danoDoTurno = Random.Shared.Next(danoMinimo, danoMaximo);

        if (Critico())
        {
            return ((danoDoTurno + danoDoTurno), true);
        }

        return (danoDoTurno, false);
    }
}
