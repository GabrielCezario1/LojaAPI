namespace LojaAPI.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty; // Inicializa vazio para evitar avisos
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}