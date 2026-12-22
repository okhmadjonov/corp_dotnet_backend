using DS.Application.Operations.Lookups.Queries.GetAgeCategories;
using DS.Application.Operations.Lookups.Queries.GetClothingTypes;
using DS.Application.Operations.Lookups.Queries.GetGenders;
using DS.Application.Operations.Lookups.Queries.GetLanguages;
using DS.Application.Operations.Lookups.Queries.GetSeasons;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>
    /// Ochiq ma'lumotnomalar (filtrlar uchun). Nomlar Accept-Language tilida
    /// (uz | uz-Cyrl | ru | en), tarjima bo'lmasa o'zbekchasi qaytadi.
    /// </summary>
    [AllowAnonymous]
    [Route("api/v{version:apiVersion}")]
    public class LookupsController : BaseController
    {
        /// <summary>Sayt tillari</summary>
        [HttpGet("languages")]
        public async Task<ActionResult<List<LanguageVm>>> Languages() => Ok(await Mediator.Send(new GetLanguagesQuery()));

        /// <summary>Jinslar (ayollar, erkaklar, bolalar) va ularning faol yosh kategoriyalari</summary>
        [HttpGet("genders")]
        public async Task<ActionResult<List<GenderVm>>> Genders() => Ok(await Mediator.Send(new GetGendersQuery()));

        /// <summary>Fasllar</summary>
        [HttpGet("seasons")]
        public async Task<ActionResult<List<SeasonVm>>> Seasons() => Ok(await Mediator.Send(new GetSeasonsQuery()));

        /// <summary>Faol yosh kategoriyalari (ixtiyoriy: jins bo'yicha)</summary>
        [HttpGet("age-categories")]
        public async Task<ActionResult<List<AgeCategoryVm>>> AgeCategories([FromQuery] Guid? genderId) =>
            Ok(await Mediator.Send(new GetAgeCategoriesQuery(genderId)));

        /// <summary>Faol kiyim turlari</summary>
        [HttpGet("clothing-types")]
        public async Task<ActionResult<List<ClothingTypeVm>>> ClothingTypes() => Ok(await Mediator.Send(new GetClothingTypesQuery()));
    }
}
