using System;
using System.Collections.Generic;
using System.Text;

namespace du_an_3
{
    class TheVang : TheThanhVien
    {
        private double mucGiamGia;

        public double MucGiamGia
        {
            get { return mucGiamGia; }
            set { mucGiamGia = value; }
        }
        public TheVang(string maThe, string tenHoiVien, double mucGiamGia)
            : base(maThe, tenHoiVien)
        {
            this.mucGiamGia = mucGiamGia;
        }
        public override void KiemTraQuyenLoi()
        {
            Console.WriteLine("Quyền lợi Thẻ Vàng: Được dùng phòng VIP, miễn phí nước uống.");
        }

        public override double TinhTienThe()
        {
            double giaGoc = 5000000;
            return giaGoc * (1 - mucGiamGia);
        }
    }
}
