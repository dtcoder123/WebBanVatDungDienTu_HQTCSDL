//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Data.SqlClient;
//using System.Diagnostics;
//using System.IO;
//using System.Linq;
//using System.Web;

//namespace WebDoAnHQTCSDL.Models
//{
//    public class BackupService:IBackupService
//    {
//        // Lấy đường dẫn từ Web.config
//        private readonly string _backupPath = ConfigurationManager.AppSettings["BackupPath"];
//        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

//        // Chuỗi kết nối đến master DB để có thể ngắt kết nối database đang dùng
//        private readonly string _masterConnectionString = ConfigurationManager.ConnectionStrings["MasterConnection"].ConnectionString;

//        public List<string> GetAvailableBackupFiles()
//        {
//            if (!Directory.Exists(_backupPath))
//            {
//                // Tạo thư mục nếu chưa tồn tại
//                Directory.CreateDirectory(_backupPath);
//                return new List<string>();
//            }

//            // Lấy danh sách tất cả các file .bak
//            return Directory.GetFiles(_backupPath, "*.bak")
//                            .Select(Path.GetFileName)
//                            .ToList();
//        }

//        public bool BackupDatabase(string databaseName, string backupFileName, out string errorMessage)
//        {
//            errorMessage = string.Empty;
//            try
//            {
//                string fullPath = Path.Combine(_backupPath,

//                // Lệnh SQL Backup
//                string backupQuery = 

//                using (SqlConnection connection = new SqlConnection(_connectionString))
//                {
//                    SqlCommand command = new SqlCommand(backupQuery, connection);
//                    connection.Open();
//                    command.ExecuteNonQuery();
//                    connection.Close();
//                }

//                return true;
//            }
//            catch (SqlException ex)
//            {
//                errorMessage =
//                Debug.WriteLine(errorMessage);
//                return false;
//            }
//            catch (Exception ex)
//            {
//                errorMessage = 
//                Debug.WriteLine(errorMessage);
//                return false;
//            }
//        }

//        public bool RestoreDatabase(string databaseName, string backupFilePath, out string errorMessage)
//        {
//            errorMessage = string.Empty;
//            try
//            {
//                // 1. Chuyển database sang chế độ Single-User để ngắt các kết nối


//                using (SqlConnection connection = new SqlConnection(_masterConnectionString))
//                {
//                    connection.Open();

//                    // Thực thi lệnh Single-User
//                    new SqlCommand(setSingleUser, connection).ExecuteNonQuery();

//                    // Thực thi lệnh Restore
//                    new SqlCommand(restoreQuery, connection).ExecuteNonQuery();

//                    // Thực thi lệnh Multi-User
//                    new SqlCommand(setMultiUser, connection).ExecuteNonQuery();

//                    connection.Close();
//                }

//                return true;
//            }
//            catch (SqlException ex)
//            {
//                errorMessage = 
//                Debug.WriteLine(errorMessage);
//                return false;
//            }
//            catch (Exception ex)
//            {
//                errorMessage = 
//                Debug.WriteLine(errorMessage);
//                return false;
//            }
//        }
//    }
//}