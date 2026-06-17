using Microsoft.AspNetCore.Mvc;

[ApiController
[Route("[controller]")]
public class ProdutoNomeController : ControllerBase
{
    private static List<ProdutoNome> produtos = new()
    {
        new ProdutoNome { Id = 1, Nome = "Mouse" },
        new ProdutoNome { Id = 2, Nome = "Teclado" }
    };

[HttpPut("{id}")]
public IActionResult AlterarNome(int id, [FromBody] ProdutoNome produtoAtualizado)
{
    ProdutoNome? produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        return NotFound();
    }

    produto.Nome = produtoAtualizado.Nome;

    return Ok(produto);
}