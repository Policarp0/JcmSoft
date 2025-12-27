namespace JscmSoft.EFCore.Context
{
    public class AppConfig
    {
        public static string GetConnectionString()
        {
            return "Data source=desktop-policar; Initial Catalog=JcmSoftDatabase;Integrated Security=True;TrustServerCertificate=True";
        }
    }
}
