using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Application.DTOs;
using OnlineBookStore.Application.Services;

namespace OnlineBookStore.Presentation.Controllers
{
    [Route("api/sellers")]
    [ApiController]
    public class SellerController(SellerService sellerService) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<SellerDTO>> GetAllSellers()
        {
            var sellers = sellerService.GetAllSellers();

            return Ok(sellers);
        }

        [HttpGet("{id}")]
        public ActionResult<SellerDTO> GetSellerById(int id)
        {
            var seller = sellerService.GetSellerById(id);

            if (seller == null)
            {
                return NotFound();
            }

            return Ok(seller);
        }

        [HttpGet("{id}/books")]
        public ActionResult<List<SellerBookDTO>> GetBooksBySellerId(int id)
        {
            var books = sellerService.GetBooksBySellerId(id);

            if (books == null)
            {
                return NotFound();
            }

            return Ok(books);
        }

        [HttpPost("{id}/books")]
        public ActionResult CreateSellerItem(int id, SellerItemCreateDTO dto)
        {
            var result = sellerService.CreateSellerItem(id, dto);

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

            return CreatedAtAction(nameof(GetBooksBySellerId),
                new { id }, dto);
        }

        [HttpPut("{id}/books/{bookId}")]
        public ActionResult UpdateSellerItem(int id, int bookId, SellerItemUpdateDTO dto)
        {
            if (dto.QuantityStock < 0)
            {
                return BadRequest();
            }

            var updated = sellerService.UpdateSellerItem(id, bookId, dto);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}/books/{bookId}")]
        public ActionResult DeleteSellerItem(int id, int bookId)
        {
            var deleted = sellerService.DeleteSellerItem(id, bookId);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost]
        public ActionResult<SellerDTO> CreateSeller([FromBody] SellerCreateDTO dto)
        {
            if (!sellerService.IsValidSeller(dto))
            {
                return BadRequest();
            }

            if (sellerService.TvaExists(dto.TVA))
            {
                return Conflict();
            }

            var createdSeller = sellerService.CreateSeller(dto);

            return CreatedAtAction(nameof(GetSellerById),
                new { id = createdSeller.Id }, createdSeller);
        }
    }
}
