using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace verbos___API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>
        {
            new Aluno { Id = 1, Nome = "João" },
            new Aluno { Id = 2, Nome = "Maria" },
            new Aluno { Id = 3, Nome = "Pedro" }
        };

       
        [HttpGet("{id}")]
        public IActionResult ObterAlunoPorId(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound();

            return Ok(aluno);
        }
    }
}