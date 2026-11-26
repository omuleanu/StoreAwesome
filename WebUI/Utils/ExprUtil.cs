using System.Linq.Expressions;

namespace Omu.StoreAwesome.WebUI.Utils
{
    public static class ExprUtil
    {
        private static Expression<Func<TModel, bool>> MakeContainsToLower<TModel>(
            IEnumerable<ParameterExpression> parameters, // lambda param
            Expression argument, // contains method arguments
            MemberExpression prop)
        {
            var containsMethodInfo = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var toLowerMethodInfo = typeof(string).GetMethod("ToLower", System.Type.EmptyTypes);

            var mainExpr = Expression.Call(prop, toLowerMethodInfo);
            mainExpr = Expression.Call(mainExpr, containsMethodInfo, argument);

            return Expression.Lambda<Func<TModel, bool>>(mainExpr, parameters);
        }

        public static Expression<Func<TModel, bool>> ContainsWordsToLowerAndExpr<TModel>(
            string[] keywords,
            Expression<Func<TModel, string>> propExpr,
            Expression<Func<TModel, bool>> customAndExpr = null)
        {
            Expression<Func<TModel, bool>> res = null;

            foreach (var keyword in keywords)
            {
                var propAcc = propExpr.Body as MemberExpression;
                var contLambda = MakeContainsToLower<TModel>(propExpr.Parameters, Expression.Constant(keyword, typeof(string)), propAcc);

                if (res == null)
                {
                    res = contLambda;
                }
                else
                {
                    res = res.And(contLambda);
                }
            }

            if (customAndExpr != null)
            {
                res = res.And(customAndExpr);
            }

            return res;
        }
    }
}