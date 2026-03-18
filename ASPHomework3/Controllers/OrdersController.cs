using ASPHomework3.DTO;
using ASPHomework3.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPHomework3.Controllers
{
    /// <summary>
    /// JOJO Referens controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        /// <summary>
        /// Maybe this will work here?
        /// </summary>
        private static List<Order> orders = new List<Order>
        {
            new Order { Id = 1, Number = "ORD-001", Total = 100, CreatedAt = DateTime.UtcNow },
            new Order { Id = 2, Number = "ORD-002", Total = 250, CreatedAt = DateTime.UtcNow },
            new Order { Id = 3, Number = "ORD-003", Total = 500, CreatedAt = DateTime.UtcNow }
        };
        /// <summary>
        /// HEHHEEEHHH
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(orders);
        }
        /// <summary>
        /// OHOHOHOHOHO
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Order))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetById(int id)
        {
            var order = orders.FirstOrDefault(x => x.Id == id);

            if (order == null)
            {
                return NotFound("Order not found");
            }

            return Ok(order);
        }
        /// <summary>
        /// FEFEFFEFEEFFEE
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Order))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] OrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Number) || dto.Total <= 0)
            {
                return BadRequest("Invalid order data");
            }

            var order = new Order
            {
                Id = orders.Count == 0 ? 1 : orders.Max(x => x.Id) + 1,
                Number = dto.Number,
                Total = dto.Total,
                CreatedAt = DateTime.UtcNow
            };

            orders.Add(order);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        /// <summary>
        /// HIHIHIHIHIH
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] OrderDto dto)
        {
            var existing = orders.FirstOrDefault(x => x.Id == id);

            if (existing == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(dto.Number) || dto.Total <= 0)
            {
                return BadRequest("Invalid order data");
            }                

            existing.Number = dto.Number;
            existing.Total = dto.Total;

            return Ok(existing);
        }
        /// <summary>
        /// AHAHAHAHAHAHAH
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var order = orders.FirstOrDefault(x => x.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            orders.Remove(order);

            return NoContent();
        }
        /// <summary>
        /// NEYHEHHEHHHHE
        /// </summary>
        /// <param name="number"></param>
        /// <param name="minTotal"></param>
        /// <returns></returns>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Order>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Search([FromQuery] string? number, [FromQuery] decimal? minTotal)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return BadRequest("Parameter 'number' is required");
            }

            var query = orders.Where(o => o.Number.Contains(number, StringComparison.OrdinalIgnoreCase));

            if (minTotal.HasValue)
            {
                query = query.Where(o => o.Total >= minTotal.Value);
            }

            return Ok(query.ToList());
        }
    }
}
