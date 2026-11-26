using Microsoft.EntityFrameworkCore;
using Omu.StoreAwesome.WebUI.Core.Data;

namespace Omu.StoreAwesome.WebUI.Core.Repo
{
    public class ProdSqlRepo : ProdRepo, IProdRepo
    {
        private SqlDbContext mcx;

        public ProdSqlRepo(SqlDbContext mcx)
        {
            this.mcx = mcx;
        }

        protected override DbContext DbCx { get => mcx; }
    }
}