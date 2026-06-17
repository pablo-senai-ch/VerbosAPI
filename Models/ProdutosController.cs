using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace verbos___API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        [HttpGet("{id}")]
public IActionResult ObterProduto(int id)
{
    var produtos = new List<Produto>
    {
        new Produto { Id = 1, Nome = "Notebook", Preco = 3500.00 },
        new Produto { Id = 2, Nome = "Mouse", Preco = 80.00 },
        new Produto { Id = 3, Nome = "Teclado", Preco = 150.00 }
    };

    var produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
        return NotFound();

    return Ok(produto);
}
    }
}