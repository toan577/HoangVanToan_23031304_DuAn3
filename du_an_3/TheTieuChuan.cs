using System;
using System.Collections.Generic;
using System.Text;

namespace du_an_3
{
    class TheTieuChuan : TheThanhVien
    {
        private int soLuotTap;

        public int SoLuotTap
        {
            get { return soLuotTap; }
            set { soLuotTap = value; }
        }
        public TheTieuChuan(string maThe, string tenHoiVien, int soLuotTap)
            : base(maThe, tenHoiVien)
        {
            this.soLuotTap = soLuotTap;
        }
        public static TheTieuChuan operator ++(TheTieuChuan the)
        {
            the.SoLuotTap++;
            return the;
        }
        public override void KiemTraQuyenLoi()
        {
            Console.WriteLine($"Quyền lợi Thẻ Tiêu Chuẩn: Được tập ở khu vực chung. Đã tập: {soLuotTap} lượt.");
        }
        public override double TinhTienThe()
        {
            return soLuotTap * 50000;
        }
    }
}
