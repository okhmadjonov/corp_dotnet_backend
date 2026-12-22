using DS.Application.Common.Models;
using DS.Application.Operations.Products.Commands.DeleteProduct;
using DS.Application.Operations.Products.Commands.Files;
using DS.Application.Operations.Products.Commands.Images;
using DS.Application.Operations.Products.Commands.SaveProduct;
using DS.Application.Operations.Products.Common;
using DS.Application.Operations.Products.Queries.GetAdminProduct;
using DS.Application.Operations.Products.Queries.GetAdminProducts;
using DS.Application.Operations.Products.Queries.GetProductFile;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: lekalolar, ularning rasmlari (ochiq) va lekalo fayllari (yopiq)</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/products")]
    public class AdminProductsController : BaseController
    {
        private const long ImagesRequestLimit = 45L * 1024 * 1024;
        private const long FilesRequestLimit = 210L * 1024 * 1024;

        /// <summary>Ro'yxat: qidiruv, filtrlar, saralash, sahifalash. Nomlar Accept-Language tilida.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AdminProductListItemVm>>> List([FromQuery] GetAdminProductsQuery query) =>
            Ok(await Mediator.Send(query));

        /// <summary>To'liq ma'lumot (4 tildagi nom/tavsif, fasllar, rasmlar, fayllar)</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AdminProductVm>> Get(Guid id) => Ok(await Mediator.Send(new GetAdminProductQuery(id)));

        /// <summary>Yaratish. Rasm va fayllar keyin alohida yuklanadi.</summary>
        [HttpPost]
        public async Task<ActionResult<AdminProductVm>> Create([FromBody] SaveProductDto dto)
        {
            var item = await Mediator.Send(dto.ToCommand());
            return CreatedAtAction(nameof(Get), new { id = item.Id, version = "1" }, item);
        }

        /// <summary>Tahrirlash</summary>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<AdminProductVm>> Update(Guid id, [FromBody] SaveProductDto dto) =>
            Ok(await Mediator.Send(dto.ToCommand(id)));

        /// <summary>O'chirish (soft). Sotib olganlar yuklab olishda davom etadi.</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await Mediator.Send(new DeleteProductCommand(id));
            return NoContent();
        }

        /// <summary>Rasm yuklash (multipart, maydon nomi <c>files</c>). JPG/PNG/WEBP, har biri ≤ 10 MB, jami ≤ 4 ta.</summary>
        [HttpPost("{id:guid}/images")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(ImagesRequestLimit)]
        [RequestFormLimits(MultipartBodyLengthLimit = ImagesRequestLimit)]
        public async Task<ActionResult<List<ProductImageVm>>> AddImages(Guid id, [FromForm] List<IFormFile> files) =>
            Ok(await Mediator.Send(new AddProductImagesCommand(id, ToUploads(files))));

        /// <summary>Asosiy rasm qilish</summary>
        [HttpPut("{id:guid}/images/{imageId:guid}/main")]
        public async Task<ActionResult<List<ProductImageVm>>> SetMainImage(Guid id, Guid imageId) =>
            Ok(await Mediator.Send(new SetMainProductImageCommand(id, imageId)));

        /// <summary>Rasmlar tartibi: <c>{ imageIds: [...] }</c> — barcha rasmlar</summary>
        [HttpPut("{id:guid}/images/order")]
        public async Task<ActionResult<List<ProductImageVm>>> ReorderImages(Guid id, [FromBody] ReorderImagesDto dto) =>
            Ok(await Mediator.Send(new ReorderProductImagesCommand(id, dto.ImageIds)));

        /// <summary>Rasmni o'chirish (diskdan ham)</summary>
        [HttpDelete("{id:guid}/images/{imageId:guid}")]
        public async Task<ActionResult<List<ProductImageVm>>> DeleteImage(Guid id, Guid imageId) =>
            Ok(await Mediator.Send(new DeleteProductImageCommand(id, imageId)));

        /// <summary>Lekalo fayllarini yuklash (multipart, <c>files</c>). PDF/JPG/PNG/WEBP, har biri ≤ 50 MB.</summary>
        [HttpPost("{id:guid}/files")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(FilesRequestLimit)]
        [RequestFormLimits(MultipartBodyLengthLimit = FilesRequestLimit)]
        public async Task<ActionResult<List<ProductFileVm>>> AddFiles(Guid id, [FromForm] List<IFormFile> files) =>
            Ok(await Mediator.Send(new AddProductFilesCommand(id, ToUploads(files))));

        /// <summary>Lekalo faylini yuklab olish (admin)</summary>
        [HttpGet("{id:guid}/files/{fileId:guid}")]
        [Produces("application/octet-stream")]
        public async Task<IActionResult> DownloadFile(Guid id, Guid fileId)
        {
            var file = await Mediator.Send(new GetAdminProductFileQuery(id, fileId));
            return File(file.Content, file.ContentType, file.FileName, enableRangeProcessing: true);
        }

        /// <summary>Lekalo faylini o'chirish (diskdan ham)</summary>
        [HttpDelete("{id:guid}/files/{fileId:guid}")]
        public async Task<ActionResult<List<ProductFileVm>>> DeleteFile(Guid id, Guid fileId) =>
            Ok(await Mediator.Send(new DeleteProductFileCommand(id, fileId)));

        internal static List<UploadFile> ToUploads(IEnumerable<IFormFile>? files) =>
            (files ?? Enumerable.Empty<IFormFile>())
                .Select(f => new UploadFile(f.FileName, f.ContentType, f.Length, f.OpenReadStream))
                .ToList();
    }
}
