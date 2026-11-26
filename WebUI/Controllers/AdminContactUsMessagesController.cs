using Microsoft.AspNetCore.Mvc;
using Omu.AwesomeMvc;
using Omu.StoreAwesome.WebUI.Core.Model;
using Omu.StoreAwesome.WebUI.Core.Repo;
using Omu.StoreAwesome.WebUI.Utils;
using Omu.StoreAwesome.WebUI.Utils.Attributes;

namespace Omu.StoreAwesome.WebUI.Core.Controllers
{
    [Admin]
    public class AdminContactUsMessagesController(GenericBaseRepo<ContactUsMessage> repo) : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GridGetData(GridParams g, CancellationToken ct)
        {
            var query = repo.GetAll();

            var gmb = new GridModelBuilder<ContactUsMessage>(query, g)
            {
                KeyProp = o => o.Id
            };

            gmb.Prop(o => o.DateCreated, render: o => o.ToShortDateString());
            gmb.Prop(o => o.IsRead);
            gmb.Prop(o => o.Email);
            gmb.Prop(o => o.Message, "FullMessage");

            gmb.ComputeProp(o => ((dynamic)o).IsRead ? string.Empty : "notRead", "IsReadClass");

            gmb.ComputeProp(o =>
            {
                var msg = ((dynamic)o).FullMessage ?? string.Empty;
                if (msg.Length > 50)
                {
                    msg = msg.Substring(0, 50) + "...";
                }
                return msg;
            }, "Message");

            var model = await gmb.BuildAsync(ct);

            return this.AweJson(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var prod = await repo.FindAsync(id);

            return PartialView(prod);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(IEnumerable<int> ids)
        {
            await repo.BatchRemoveAsync(ids.Cast<object>());

            return Json(new { });
        }

        [HttpPost]
        public async Task<IActionResult> MarkRead(int[] ids)
        {
            await repo.BatchUpdateAsync(ids.Cast<object>(), o =>
            {
                o.IsRead = true;
            });

            return Json(new { });
        }

        [HttpPost]
        public async Task<IActionResult> MarkUnread(int[] ids)
        {
            await repo.BatchUpdateAsync(ids.Cast<object>(), o =>
            {
                o.IsRead = false;
            });

            return Json(new { });
        }

        //public async Task<IActionResult> TestAdd()
        //{
        //    await repo.AddAsync(new ContactUsMessage { 
        //        DateCreated = DateTime.Now,
        //        Email = "test@email.com",
        //        Message = "testing message"
        //    });

        //    return Json(new { });
        //}
    }
}