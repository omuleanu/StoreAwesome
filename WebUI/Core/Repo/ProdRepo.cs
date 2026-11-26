using Microsoft.EntityFrameworkCore;
using Omu.StoreAwesome.WebUI.Core.Model;
using Omu.StoreAwesome.WebUI.Utils;

namespace Omu.StoreAwesome.WebUI.Core.Repo
{
    public class ProdRepo
    {
        protected virtual DbContext DbCx { get; set; }

        public virtual async Task<IEnumerable<ProductOption>> GetActiveProductsByWords(string[] words)
        {
            var coll = DbCx.Set<Product>().AsQueryable();
            var res = await coll.FilterByWordsAnd(p => p.Name, words)
                .Where(o => o.IsActive)
                .Select(p => new ProductOption(p.Id.Value, p.Name))
                .ToArrayAsync();

            return res;
        }
    }
}