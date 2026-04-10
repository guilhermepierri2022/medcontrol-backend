namespace MeuCrud.Api.Models;

// Representa a tabela de médicos
public class Medico
{
    // Chave primária
    public int Id { get; set; }

    // Nome do médico
    public string Nome { get; set; }

    // Área de atuação
    public string Especialidade { get; set; }

    // Registro profissional
    public string CRM { get; set; }
}