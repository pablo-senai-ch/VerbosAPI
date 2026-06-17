using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace API
{
    [ApiController]
    [Route("[controller]")]
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new()
        {
            new Cliente { Id = 1, Nome = "João" },
            new Cliente { Id = 2, Nome = "Maria" }
        };

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Cliente cliente)
        {
            clientes.Add(cliente);
            return Ok(cliente);
        }
    }
}