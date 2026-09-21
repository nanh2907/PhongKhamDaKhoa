namespace PhongKhamDaKhoa.Models
{
    public class CauHinhHeThong
    {
        public int MaCauHinh { get; set; }                      // Bảng singleton, chỉ 1 dòng

        public decimal NguongCanhBao { get; set; } = 80.00m;     // NOT NULL, mặc định 80.00

        public int ThoiHanHuyToiThieu { get; set; }              // NOT NULL, số giờ tối thiểu trước giờ khám để được hủy
    }
}
