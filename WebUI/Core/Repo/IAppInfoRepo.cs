using Omu.StoreAwesome.WebUI.Core.Model;

namespace Omu.StoreAwesome.WebUI.Core.Repo
{
    public interface IAppInfoRepo
    {
        Task<AppInfo> GetAsync();
        Task<AppInfo> IncProductsListVersion();
    }
}