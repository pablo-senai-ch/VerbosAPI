using Microsoft.AspNetCore.Mvc;

namespace API
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new()
        {
            new Funcionario
            {
                Id = 1,
                Nome = "João",
                Cargo = "Analista"
            }
        };

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Funcionario funcionario)
        {
            funcionarios.Add(funcionario);

            return Ok(funcionario);
        }
    }
}