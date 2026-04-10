namespace MeuCrud.Api.Models;

// Cadastro de medicamentos
public class Remedio
{
    // Chave primária
    public int Id { get; set; }

    // Nome do remédio
    public string Nome { get; set; }

    // Ex: 500mg, 1 comprimido
    public string Dosagem { get; set; }
}