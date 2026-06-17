using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace verbos___API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosNController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 80 }
        };

        // 7 - POST cadastrar produto
        [HttpPost]
        public IActionResult CadastrarProduto(Produto produto)
        {
            produtos.Add(produto);

            return Ok(produto);
        }
    }
}