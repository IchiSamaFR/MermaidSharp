using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MermaidSharp.EntityFrameworkCore.Tests.EfCore.DatabaseColumnTypes.Mocks
{
    /// <summary>
    /// Builds one model per configured column types, as the model of a context type is cached otherwise.
    /// </summary>
    internal class FacetedColumnTypeModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime)
        {
            var mock = (FacetedColumnTypeContextMock)context;
            return (context.GetType(), mock.StringColumnType, mock.DecimalColumnType, designTime);
        }
    }
}
