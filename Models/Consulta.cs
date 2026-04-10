namespace MeuCrud.Api.Models;

// Guarda as consultas agendadas
public class Consulta
{
    public int Id { get; set; }

    // Data e hora da consulta
    public DateTime Data { get; set; }

    // Observações gerais
    public string Observacoes { get; set; }
}