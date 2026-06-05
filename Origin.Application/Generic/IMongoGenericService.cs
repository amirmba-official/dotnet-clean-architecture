using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;

namespace Origin.Application.Generic;

public interface IMongoGenericService<TEntity> : IMongoGenericRepository<TEntity> where TEntity : class
{
}
