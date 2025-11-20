using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PurchaseService.Data;

namespace PurchaseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        //private readonly PurchaseDbContext _db;

        //public PurchaseController(PurchaseDbContext db)
        //{
        //    _db = db;
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    var data = await _db.Purchases.ToListAsync();
        //    return Ok(data);
        //}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(new { Message = "This is a placeholder response for Purchase ID: " + id });
        }
    }
}
