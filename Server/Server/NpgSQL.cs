using Npgsql;

namespace Server
{
    public class NpgSQL
    {
        public static string str = "";
        public static async Task KiemTraDangNhap(string tenDN, string matKhau)
        {
            NpgsqlConnection conn = new NpgsqlConnection(str);
        }
    }
}
