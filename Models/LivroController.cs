using Microsoft.AspNetCore.Mvc;

namespace API
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new()
        {
            new Livro { Id = 1, Titulo = "Dom Casmurro", Autor = "Machado de Assis" },
            new Livro { Id = 2, Titulo = "O Pequeno Príncipe", Autor = "Antoine de Saint-Exupéry" }
        };

        [HttpPost]
        public IActionResult Adicionar([FromBody] Livro livro)
        {
            livros.Add(livro);

            return CreatedAtAction(
                nameof(Adicionar),
                new { id = livro.Id },
                livro
            );
        }
    }
}