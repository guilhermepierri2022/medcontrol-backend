namespace MeuCrud.Api.Models;

// Histórico médico do paciente
public class Prontuario
{
    public int Id { get; set; }

    // Diagnóstico do médico
    public string Diagnostico { get; set; }

    // Tratamento indicado
    public string Tratamento { get; set; }
}