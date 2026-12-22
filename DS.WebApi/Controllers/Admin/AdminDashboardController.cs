using DS.Application.Operations.Admin.Dashboard;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: bosh sahifa statistikasi</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/dashboard")]
    public class AdminDashboardController : BaseController
    {
        /// <summary>Lekalolar, xaridorlar, buyurtmalar, tushum, 30 kunlik grafik, top lekalolar</summary>
        [HttpGet]
        public async Task<ActionResult<DashboardVm>> Get() => Ok(await Mediator.Send(new GetDashboardQuery()));
    }
}
