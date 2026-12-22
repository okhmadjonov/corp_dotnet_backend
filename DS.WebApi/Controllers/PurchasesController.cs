using DS.Application.Operations.Purchases;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>Mening lekalolarim (xaridlar) va fayllarni yuklab olish</summary>
    [Authorize]
    public class PurchasesController : BaseController
    {
        /// <summary>Xarid qilingan / olingan lekalolar, fayllari bilan</summary>
        [HttpGet]
        public async Task<ActionResult<List<MyPurchaseVm>>> List() => Ok(await Mediator.Send(new GetMyPurchasesQuery()));

        /// <summary>Tekin lekaloni olish</summary>
        [HttpPost("free/{productId:guid}")]
        public async Task<ActionResult<MyPurchaseVm>> ClaimFree(Guid productId) => Ok(await Mediator.Send(new ClaimFreeProductCommand(productId)));

        /// <summary>Lekalo faylini yuklab olish (faqat xarid qilingan bo'lsa)</summary>
        [HttpGet("/api/v{version:apiVersion}/downloads/{fileId:guid}")]
        [Produces("application/octet-stream")]
        public async Task<IActionResult> Download(Guid fileId)
        {
            var file = await Mediator.Send(new DownloadFileQuery(fileId));
            return File(file.Content, file.ContentType, file.FileName, enableRangeProcessing: true);
        }
    }
}
