using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GlassesStoreManager.Helpers
{
    public static class DatabaseHelper
    {
        // Chuỗi kết nối SQL Server mặc định tới CSDL GlassesStoreDB
        public static string ConnectionString = "Data Source=.;Initial Catalog=GlassesStoreDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        // *** PHƯƠNG THỨC NỘI BỘ: Clone tham số để tránh lỗi "already contained by another SqlParameterCollection" ***
        // Mỗi SqlParameter chỉ được thuộc về 1 SqlCommand. Nếu dùng lại mảng pars cho nhiều lệnh,
        // ta phải tạo bản sao mới cho mỗi lần thực thi.
        private static void AddClonedParameters(SqlCommand cmd, SqlParameter[]? parameters)
        {
            if (parameters == null) return;
            foreach (var p in parameters)
            {
                SqlParameter clone = new SqlParameter();
                clone.ParameterName = p.ParameterName;
                clone.Value = p.Value ?? DBNull.Value;
                clone.SqlDbType = p.SqlDbType;
                clone.Size = p.Size;
                clone.Precision = p.Precision;
                clone.Scale = p.Scale;
                clone.Direction = p.Direction;
                cmd.Parameters.Add(clone);
            }
        }

        // Phương thức kiểm tra kết nối tới cơ sở dữ liệu
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối CSDL: {ex.Message}\nVui lòng kiểm tra lại SQL Server đã chạy chưa và chuỗi kết nối trong DatabaseHelper.cs.", 
                                "Lỗi Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Thực thi truy vấn SELECT và trả về một DataTable
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddClonedParameters(cmd, parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Thực thi các câu lệnh INSERT, UPDATE, DELETE và trả về số lượng dòng bị tác động
        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            int rowsAffected = -1;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddClonedParameters(cmd, parameters);
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }

        // Thực thi truy vấn và trả về giá trị đơn lẻ (Scalar)
        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            object? result = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddClonedParameters(cmd, parameters);
                    result = cmd.ExecuteScalar();
                }
            }
            return result;
        }

        // Thực thi một Stored Procedure trả về bảng dữ liệu (DataTable)
        public static DataTable ExecuteStoreProcedure(string procName, SqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddClonedParameters(cmd, parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Thực thi một Stored Procedure dạng NonQuery
        public static int ExecuteStoreProcedureNonQuery(string procName, SqlParameter[]? parameters = null)
        {
            int result = -1;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddClonedParameters(cmd, parameters);
                    result = cmd.ExecuteNonQuery();
                }
            }
            return result;
        }
    }
}
