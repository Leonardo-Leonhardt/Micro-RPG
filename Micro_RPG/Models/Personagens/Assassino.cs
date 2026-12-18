using System;
using System.Text;
using Micro_RPG.Models.Personagens;

namespace Micro_RPG.Models.Personagens;
    public class Assassino : Personagem
{
    /// <summary>
    /// inicializa uma nova instância do Assassino.
    /// </summary>
    /// <param name="nome">O nome do Assassino.</param>
    public Assassino(string nome)
        : base(
            nome: nome,
            vida: 20,
        dano: 6,
        chanCritico: 0.55,
        chanEvasao: 0.25,
        recuperaVida: 0.40)
    {
        _Class = "Assassino";
    }

    /// <summary>
    /// Faz o Assassino atacar.
    /// </summary>
    /// <returns>O dano causado pelo ataque.</returns>
    public override (int dano, bool critico) Atacar()
    {
        int danoMinimo = Math.Max(1, _dano - 2);
        int danoMaximo = _dano + 1;
        int danoDoTurno = Random.Shared.Next(danoMinimo, danoMaximo);

        if (Critico())
        {
            return ((danoDoTurno + danoDoTurno), true);
        }

        return (danoDoTurno, false);
    }
}
