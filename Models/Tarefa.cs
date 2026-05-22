using System;
using System.Collections.Generic;

namespace GerenciadorTarefasAPI.Models;

public partial class Tarefa
{
    public int Idtipo { get; set; }

    public string Título { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public string StatusTarefa { get; set; } = null!;

    public DateTime DataCriacao { get; set; }
}
