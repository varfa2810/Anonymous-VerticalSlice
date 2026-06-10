using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Infrastructure
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
