using Microsoft.AspNetCore.Mvc;
using Omu.StoreAwesome.WebUI.Core.Model;
using Omu.StoreAwesome.WebUI.Utils;
using Omu.AwesomeMvc;
using Omu.StoreAwesome.WebUI.Utils.Attributes;
using Microsoft.EntityFrameworkCore;
using Omu.StoreAwesome.WebUI.Core.Repo;
using Omu.StoreAwesome.WebUI.Core.Data;

namespace Omu.StoreAwesome.WebUI.Controllers
{
    [Admin]
    public class AdminOrdersController(GenericBaseRepo<Order> repo) : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GridGetData(GridParams g, CancellationToken ct)
        {
            var query = repo.GetAll();

            var gmb = new GridModelBuilder<Order>(query, g)
            {
                KeyProp = o => o.Id
            };

            gmb.Prop(o => o.DateCreated, render: o => o.ToShortDateString());
            gmb.Prop(o => o.SubTotal, render: UiUtils.FormatPrice);
            gmb.Prop(o => o.State, render: o => MemDb.GetStateName(o));

            var model = await gmb.BuildAsync(ct);

            return this.AweJson(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await repo.FindAsync(id);

            return PartialView(order);
        }

        public async Task<IActionResult> OrderItemsGridGetData(GridParams g, int orderId, CancellationToken ct)
        {
            var query = repo.GetAll<OrderItem>()
                .Where(ordItem => (int)ordItem.OrderId == orderId);

            var gmb = new GridModelBuilder<OrderItem>(query, g)
            {
                KeyProp = o => o.Id
            };

            gmb.Prop(o => o.UnitPrice, render: UiUtils.FormatPrice);

            var model = await gmb.BuildAsync(ct);

            return this.AweJson(model);
        }
    }
}