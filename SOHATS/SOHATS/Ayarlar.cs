using System.Configuration;
using System.Data.SqlClient;

public static class Ayarlar
{
    public static SqlConnection Baglanti()
    {
        return new SqlConnection(
            ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString
        );
    }
}
