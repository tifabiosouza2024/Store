using FS.Store.Core.Interfaces;
using FS.Store.Model.Dtos.API;
using FS.Store.Model.Dtos.API.Supplier;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FS.Store.WebAPI.Areas.API.Controllers
{
    [Route("[area]/[controller]")]
    [ApiController]
    [Authorize]
    [Area("api")]
    public class SupplierController(ISupplierInvoiceService supplierInvoiceService) : ControllerBase
    {
        [HttpPost("GetTotalOpenInvoicesAmount")]
        [ProducesResponseType(typeof(ApiResponseDto<decimal>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponseDto<decimal>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTotalOpenInvoicesAmount([FromBody] GetTotalOpenInvoicesAmountRequestDto request)
        {
            decimal totalOpenInvoicesAmount = await supplierInvoiceService.GetTotalOpenInvoicesAmountAsync(request.SupplierId);

            var totalOpenInvoicesAmountDto = new TotalOpenInvoicesAmountDto
            {
                TotalOpenInvoicesAmount = totalOpenInvoicesAmount.ToString("C")
            };

            return Ok(ApiResponseDto<TotalOpenInvoicesAmountDto>.Ok(totalOpenInvoicesAmountDto, "Saldo Devedor"));
        }
    }
}
