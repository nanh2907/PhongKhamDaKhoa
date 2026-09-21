namespace PhongKhamDaKhoa.Models
{
    public class ChuyenKhoa
    {
        public int MaChuyenKhoa { get; set; }

        public required string TenChuyenKhoa { get; set; }   // NOT NULL, UNIQUE — VD: Nội tổng quát, Nhi, Da liễu
    }
}
