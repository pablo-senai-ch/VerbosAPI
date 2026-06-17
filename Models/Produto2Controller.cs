// using Microsoft.AspNetCore.Mvc;

// namespace API
// {
//     [ApiController]
//     [Route("[controller]")]
//     public class Produto2Controller : ControllerBase
//     {
//         private static List<Produto> produtos = new()
//         {
//             new Produto { Id = 1, Nome = "Mouse" },
//             new Produto { Id = 2, Nome = "Teclado" }
//         };

//         [HttpGet("{id}")]
//         public IActionResult Buscar(int id)
//         {
//             Produto? produto = produtos.FirstOrDefault(p => p.Id == id);

//             if (produto == null)
//                 return NotFound();

//             return Ok(produto);
//         }

//         [HttpPost]
//         public IActionResult Cadastrar([FromBody] Produto produto)
//         {
//             produtos.Add(produto);

//             return CreatedAtAction(
//                 nameof(Buscar),
//                 new { id = produto.Id },
//                 produto
//             );
//         }
//     }
// }