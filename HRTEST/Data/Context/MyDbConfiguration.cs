using Microsoft.Data.SqlClient;
using System.Data.Entity;
using System.Data.Entity.Core.Common;
using System.Data.Entity.SqlServer;
using System.Data.Entity.Infrastructure; // Add this using directive to resolve 'IDbProviderServices'

public class MyDbConfiguration : DbConfiguration
{
    public MyDbConfiguration()
    {
        // Set the provider for Microsoft.Data.SqlClient
        SetProviderFactory("Microsoft.Data.SqlClient", SqlClientFactory.Instance);

        // Use the specialized EF6 services for Microsoft.Data.SqlClient
        SetProviderServices("Microsoft.Data.SqlClient", (DbProviderServices)MicrosoftSqlProviderServices.Instance);
    }
}
