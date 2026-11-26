using Omu.StoreAwesome.WebUI.Core.Model;

namespace Omu.StoreAwesome.WebUI.Core.Repo
{
    public interface IProdRepo
    {
        Task<IEnumerable<ProductOption>> GetActiveProductsByWords(string[] words);
    }
}