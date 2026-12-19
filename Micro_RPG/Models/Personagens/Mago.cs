using System;
using System.Text;
using Micro_RPG.Models.Personagens;

namespace Micro_RPG.Models.Personagens;

public class Mago : Personagem
{
    /// <summary>
    /// inicializa uma nova instância do Mago.
    /// </summary>
    /// <param name="nome">O nome do Mago.</param>
    public Mago(string nome)
        : base(
            nome: nome,
            vida: 26,
            dano: 9,
            chanCritico: 0.15,
            chanEvasao: 0.05,
            recuperaVida: 0.65)
    {
        _Class = "Mago";
    }

    /// <summary>
    /// Faz o Mago atacar.
    /// </summary>
    /// <returns>O dano causado pelo ataque.</returns>
    public override (int dano, bool critico) Atacar()
    {
        int danoMinimo = Math.Max(1, _dano - 1);
        int danoMaximo = _dano + 1;
        int danoDoTurno = Random.Shared.Next(danoMinimo, danoMaximo);

        if (Critico())
        {
            return ((danoDoTurno + danoDoTurno), true);
        }

        return (danoDoTurno, false);
    }
}
