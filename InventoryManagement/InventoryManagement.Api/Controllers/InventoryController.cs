using InventoryOS.Application.Inventory.Command.StockIn;
using Microsoft.AspNetCore.Mvc;

namespace InventoryOS.Api.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController:ControllerBase
    {
       private readonly StockInCommandHandler _handler;
        public InventoryController(StockInCommandHandler handler)
        {
            _handler = handler;
        }
        [HttpPost("stockin")]
        public async Task<IActionResult> StockIn([FromBody] StockInCommand command, CancellationToken token)
        {
           
                var transactionId = await _handler.Handle(command, token);
                return Ok(new { Message = "Stock recieved succesfully",TransactionId = transactionId });
        }   

    }
}
