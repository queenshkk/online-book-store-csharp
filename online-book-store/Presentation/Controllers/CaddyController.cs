using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/caddies")]
    [ApiController]
    public class CaddyController(CaddyService caddyService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<CaddyDTO>> GetAllCaddies(int? clientId = null, DateTime? from = null, DateTime? to = null, bool? payed = null)
        {
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return BadRequest();
            }

            var caddies = caddyService.GetAllCaddies(clientId, from, to, payed);

            return Ok(caddies);
        }

        [HttpGet("{id}")]
        public ActionResult<CaddyDetailDTO> GetCaddyById(int id)
        {
            var caddy = caddyService.GetCaddyById(id);

            if (caddy == null)
            {
                return NotFound();
            }

            return Ok(caddy);
        }

        [HttpGet("{id}/client")]
        public ActionResult<ClientDTO> GetClientByCaddyId(int id)
        {
            var client = caddyService.GetClientByCaddyId(id);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(client);
        }

        [HttpGet("{id}/items")]
        public ActionResult<List<CaddyItemDTO>> GetItems(int id)
        {
            var items = caddyService.GetItems(id);

            if (items == null)
            {
                return NotFound();
            }

            return Ok(items);
        }

        [HttpGet("{id}/items/{itemId}")]
        public ActionResult<CaddyItemDTO> GetItem(int id, int itemId)
        {
            var item = caddyService.GetItem(id, itemId);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost("{id}/items")]
        public ActionResult AddItems(int id, List<CaddyItemCreateDTO> dtos)
        {
            var result = caddyService.AddItems(id, dtos);

            if (result == "NotFound")
            {
                return NotFound();
            }

            if (result == "BadRequest")
            {
                return BadRequest();
            }

            if (result == "Conflict")
            {
                return Conflict();
            }

            return CreatedAtAction(nameof(GetItems), new { id }, dtos);
        }

        [HttpPut("{id}/items/{itemId}")]
        public ActionResult UpdateItem(int id, int itemId,
            CaddyItemUpdateDTO dto)
        {
            var result = caddyService.UpdateItem(id, itemId, dto);

            if (result == "NotFound")
            {
                return NotFound();
            }

            if (result == "BadRequest")
            {
                return BadRequest();
            }

            if (result == "Conflict")
            {
                return Conflict();
            }

            return NoContent();
        }

        [HttpDelete("{id}/items/{itemId}")]
        public ActionResult DeleteItem(int id, int itemId)
        {
            var result = caddyService.DeleteItem(id, itemId);

            if (result == "NotFound")
            {
                return NotFound();
            }

            if (result == "Conflict")
            {
                return Conflict();
            }

            return NoContent();
        }

        [HttpPost]
        public ActionResult<CaddyDTO> CreateCaddy([FromBody] CaddyCreateDTO dto)
        {
            var caddy = caddyService.CreateCaddy(dto.ClientId);

            if (caddy == null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(GetCaddyById),
                new { id = caddy.Id }, caddy);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteCaddy(int id)
        {
            var result = caddyService.DeleteCaddy(id);

            if (result == "NotFound")
            {
                return NotFound();
            }

            if (result == "Conflict")
            {
                return Conflict();
            }

            return NoContent();
        }
    }
}
