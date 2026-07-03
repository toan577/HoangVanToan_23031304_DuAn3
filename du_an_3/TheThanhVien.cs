using System;
using System.Collections.Generic;
using System.Text;

namespace du_an_3
{
    abstract class TheThanhVien
    {
        private string maThe;
        private string tenHoiVien;
        public string MaThe
        {
            get { return maThe; }
            set { maThe = value; }
        }

        public string TenHoiVien
        {
            get { return tenHoiVien; }
            set { tenHoiVien = value; }
        }
        public TheThanhVien(string maThe, string tenHoiVien)
        {
            this.maThe = maThe;
            this.tenHoiVien = tenHoiVien;
        }
        public virtual void KiemTraQuyenLoi()
        {
            Console.WriteLine("Quyền lợi cơ bản: Sử dụng dịch vụ chung của trung tâm.");
        }

        public abstract double TinhTienThe();
    }
}
