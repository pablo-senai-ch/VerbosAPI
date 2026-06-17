using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace verbos___API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        [HttpGet]
        public IActionResult ObterClientes()
        {
            var clientes = new List<object>
            {
                new { Id = 1, Nome = "Ana" },
                new { Id = 2, Nome = "Carlos" }
            };

            return Ok(clientes);
        }
    }
}