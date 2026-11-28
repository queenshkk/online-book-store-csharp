using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/clients")]
    [ApiController]
    public class ClientController(ClientService clientService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<ClientDTO>> GetAllClients()
        {
            var clients = clientService.GetAllClients();

            return Ok(clients);
        }

        [HttpGet("{id}")]
        public ActionResult<ClientDTO> GetClientById(int id)
        {
            var client = clientService.GetClientById(id);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(client);
        }

        [HttpGet("{id}/caddies")]
        public ActionResult<List<CaddyDTO>> GetCaddiesByClientId(int id, DateTime? from = null, DateTime? to = null, bool? payed = null)
        {
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return BadRequest();
            }

            var caddies = clientService.GetCaddiesByClientId(id, from, to, payed);

            if (caddies == null)
            {
                return NotFound();
            }

            return Ok(caddies);
        }

        [HttpPost("{id}/caddies")]
        public ActionResult<CaddyDTO> CreateCaddy(int id)
        {
            var caddy = clientService.CreateCaddy(id);

            if (caddy == null)
            {
                return NotFound();
            }

            return CreatedAtAction("GetCaddyById", "Caddy", new { id = caddy.Id }, caddy);
        }

        [HttpGet("{id}/books")]
        public ActionResult<List<BookDTO>> GetBooksByClientId(int id)
        {
            var books = clientService.GetBooksByClientId(id);

            if (books == null)
            {
                return NotFound();
            }

            return Ok(books);
        }
    }
}
