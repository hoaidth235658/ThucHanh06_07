using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuanLyBanHang.Reports.QLBHDataSet;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.ThongKeDoanhThuDataTable thongKeDoanhThuDataTable = new QLBHDataSet.ThongKeDoanhThuDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var result = from hd in context.HoaDon
                         join ct in context.HoaDon_ChiTiet on hd.ID equals ct.HoaDonID
                         group ct by new
                         {
                             Nam = hd.NgayLap.Year,
                             Thang = hd.NgayLap.Month
                         } into g
                         select new
                         {
                             Nam = g.Key.Nam,
                             Thang = g.Key.Thang,
                             TongDoanhThu = g.Sum(x => x.DonGiaBan)
                         };

            thongKeDoanhThuDataTable.Clear();
            int i = 1;
            foreach (var row in result)
            {
                
                thongKeDoanhThuDataTable.AddThongKeDoanhThuRow(
                    i,
                    row.Thang,
                    row.Nam,
                    row.TongDoanhThu
                    );
                i++;
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "ThongKeDoanhThu";
            reportDataSource.Value = thongKeDoanhThuDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }
    }
}
