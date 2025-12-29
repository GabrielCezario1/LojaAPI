using Microsoft.AspNetCore.Mvc;
using LojaAPI.Data;
using LojaAPI.Models;

namespace LojaAPI.Controllers;

[Route("api/[controller]")] // Define a rota: localhost:xxxx/api/produtos
[ApiController]
public class ProdutosController : ControllerBase
{
    private readonly LojaContext _context;

    // INJEÇÃO DE DEPENDÊNCIA
    // O sistema entrega o banco de dados pronto para o Controller usar.
    public ProdutosController(LojaContext context)
    {
        _context = context;
    }

    // 🟢 GET: api/produtos (Lista tudo)
    [HttpGet]
    public IActionResult GetProdutos()
    {
        var lista = _context.Produtos.ToList();
        return Ok(lista); // Retorna Status 200 OK + JSON
    }

    // 🟢 GET: api/produtos/5 (Busca um pelo ID)
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var produto = _context.Produtos.Find(id);

        if (produto == null)
        {
            return NotFound(); // Retorna Status 404 (Não achei)
        }

        return Ok(produto);
    }

    // 🟡 POST: api/produtos (Cadastra novo)
    [HttpPost]
    public IActionResult Post([FromBody] Produto produto)
    {
        _context.Produtos.Add(produto);
        _context.SaveChanges();
        
        // Retorna Status 201 Created e mostra onde consultar o item criado
        return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
    }

    // 🔵 PUT: api/produtos/5 (Atualiza existente)
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Produto produtoAtualizado)
    {
        var produtoNoBanco = _context.Produtos.Find(id);

        if (produtoNoBanco == null) return NotFound();

        // Atualiza os dados
        produtoNoBanco.Nome = produtoAtualizado.Nome;
        produtoNoBanco.Preco = produtoAtualizado.Preco;
        produtoNoBanco.Estoque = produtoAtualizado.Estoque;

        _context.SaveChanges();
        return NoContent(); // Retorna 204 (Deu certo, sem conteúdo para mostrar)
    }

    // 🔴 DELETE: api/produtos/5 (Remove)
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var produto = _context.Produtos.Find(id);
        
        if (produto == null) return NotFound();

        _context.Produtos.Remove(produto);
        _context.SaveChanges();
        return NoContent();
    }
}