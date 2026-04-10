namespace MeuCrud.Api.Models;

// Receita médica emitida após consulta
public class Receita
{
    public int Id { get; set; }

    // Texto da receita
    public string Descricao { get; set; }
}