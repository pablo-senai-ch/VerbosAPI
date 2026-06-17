using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace API
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoCController : ControllerBase
    {
        private static List<Aluno> alunos = new()
        {
            new Aluno { Id = 1, Nome = "João" },
            new Aluno { Id = 2, Nome = "Maria" }
        };

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Aluno aluno)
        {
            alunos.Add(aluno);
            return Ok(aluno);
        }
    }
}