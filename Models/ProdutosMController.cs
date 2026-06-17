using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace verbos___API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosMController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 80 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150 },
            new Produto { Id = 4, Nome = "Cabo USB", Preco = 50 }
        };

        [HttpGet("caros")]
        public IActionResult ProdutosAcimaDe100()
        {
            var resultado = produtos.Where(p => p.Preco > 100);

            return Ok(resultado);
        }
    }
}