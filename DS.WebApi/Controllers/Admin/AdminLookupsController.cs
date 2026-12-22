using DS.Application.Operations.Lookups.Queries.GetAdminGenders;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: o'zgarmas ma'lumotnomalar (jins, fasl) — barcha tillardagi nomlari bilan</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin")]
    public class AdminLookupsController : BaseController
    {
        /// <summary>Jinslar</summary>
        [HttpGet("genders")]
        public async Task<ActionResult<List<FixedLookupVm>>> Genders() => Ok(await Mediator.Send(new GetAdminGendersQuery()));

        /// <summary>Fasllar</summary>
        [HttpGet("seasons")]
        public async Task<ActionResult<List<FixedLookupVm>>> Seasons() => Ok(await Mediator.Send(new GetAdminSeasonsQuery()));
    }
}
