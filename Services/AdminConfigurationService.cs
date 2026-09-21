using PhongKhamDaKhoa.Data;
using PhongKhamDaKhoa.Models;

namespace PhongKhamDaKhoa.Services
{
    public class AdminConfigurationService
    {
        private readonly ApplicationDbContext _context;

        public AdminConfigurationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // LẤY CẤU HÌNH HIỆN TẠI
        // ==========================================

        public CauHinhHeThong GetConfiguration()
        {
            var config = _context.CauHinhHeThongs.FirstOrDefault();

            // Nếu database chưa có cấu hình
            // thì tạo cấu hình mặc định
            if (config == null)
            {
                config = new CauHinhHeThong
                {
                    NguongCanhBao = 80.00m,
                    ThoiHanHuyToiThieu = 2
                };

                _context.CauHinhHeThongs.Add(config);
                _context.SaveChanges();
            }

            return config;
        }


        // ==========================================
        // CẬP NHẬT CẤU HÌNH
        // ==========================================

        public bool UpdateConfiguration(
            decimal nguongCanhBao,
            int thoiHanHuyToiThieu,
            out string error)
        {
            error = "";

            // Kiểm tra ngưỡng cảnh báo
            if (nguongCanhBao <= 0 || nguongCanhBao > 100)
            {
                error =
                    "Ngưỡng cảnh báo phải lớn hơn 0% và không vượt quá 100%.";

                return false;
            }


            // Kiểm tra thời hạn hủy
            if (thoiHanHuyToiThieu < 0)
            {
                error =
                    "Thời hạn hủy tối thiểu không được nhỏ hơn 0 giờ.";

                return false;
            }


            var config =
                _context.CauHinhHeThongs.FirstOrDefault();

            // Nếu chưa có cấu hình
            if (config == null)
            {
                config = new CauHinhHeThong
                {
                    NguongCanhBao = nguongCanhBao,
                    ThoiHanHuyToiThieu = thoiHanHuyToiThieu
                };

                _context.CauHinhHeThongs.Add(config);
            }
            else
            {
                // Cập nhật cấu hình hiện tại
                config.NguongCanhBao = nguongCanhBao;

                config.ThoiHanHuyToiThieu =
                    thoiHanHuyToiThieu;
            }

            try
            {
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                error =
                    "Không thể lưu cấu hình: " + ex.Message;

                return false;
            }
        }
    }
}
