namespace MeuCrud.Api.Models;

// Representa os pacientes/clientes
public class Cliente
{
    public int Id { get; set; }

    // Nome do paciente
    public string Nome { get; set; }

    // Documento
    public string CPF { get; set; }

    // Contato
    public string Telefone { get; set; }
}