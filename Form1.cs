using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Baitaptuan3_cau2
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, List<SanPham>> _danhMuc = new Dictionary<string, List<SanPham>>();


        public Form1()
        {
            InitializeComponent();
            KhoiTaoDuLieu();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TreeNode root = new TreeNode("Danh mục sản phẩm");
            root.Nodes.Add("Thực phẩm");
            root.Nodes.Add("Đồ uống");
            root.Nodes.Add("Gia vị");
            root.Nodes.Add("Đồ gia dụng");
            treeViewDanhMuc.Nodes.Add(root);
            root.Expand();
        }

        private void KhoiTaoDuLieu()
        {
            _danhMuc["Thực phẩm"] = new List<SanPham>()
            {
                new SanPham("TP01","Bánh mì",15000,120),
                new SanPham("TP02","Trứng gà",30000,80),
                new SanPham("TP03","Cơm hộp",25000,60)
            };

            _danhMuc["Đồ uống"] = new List<SanPham>()
            {
                new SanPham("DU01","Coca-Cola",12000,100),
                new SanPham("DU02","Trà xanh",10000,80),
                new SanPham("DU03","Nước suối",7000,150)
            };

            _danhMuc["Gia vị"] = new List<SanPham>()
            {
                new SanPham("GV01","Muối ăn",5000,200),
                new SanPham("GV02","Đường",10000,180),
                new SanPham("GV03","Tiêu xay",12000,90)
            };

            _danhMuc["Đồ gia dụng"] = new List<SanPham>()
            {
                new SanPham("GD01","Chảo chống dính",250000,40),
                new SanPham("GD02","Bếp gas mini",350000,25),
                new SanPham("GD03","Bình nước",80000,70)
            };
        }

        private void treeViewDanhMuc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string danhMuc = e.Node.Text;
            if (!_danhMuc.ContainsKey(danhMuc))
            {
                listViewSanPham.Items.Clear();
                return;
            }

            listViewSanPham.Items.Clear();
            foreach (var sp in _danhMuc[danhMuc])
            {
                var item = new ListViewItem(sp.Ma);
                item.SubItems.Add(sp.Ten);
                item.SubItems.Add(sp.Gia.ToString("N0", CultureInfo.InvariantCulture));
                item.SubItems.Add(sp.TonKho.ToString());
                item.Tag = sp;
                listViewSanPham.Items.Add(item);
            }
        }

        private void xemChiTietToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemChiTiet();
        }

        private void listViewSanPham_DoubleClick(object sender, EventArgs e)
        {
            XemChiTiet();
        }

        private void xoaSanPhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listViewSanPham.SelectedItems.Count == 0) return;
            var item = listViewSanPham.SelectedItems[0];
            if (!(item.Tag is SanPham sp)) return;


            var result = MessageBox.Show($"Bạn có chắc muốn xóa '{sp.Ten}' không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string danhMuc = treeViewDanhMuc.SelectedNode?.Text ?? "";
                if (_danhMuc.ContainsKey(danhMuc))
                    _danhMuc[danhMuc].Remove(sp);

                listViewSanPham.Items.Remove(item);
            }
        }

        private void XemChiTiet()
        {
            if (listViewSanPham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = listViewSanPham.SelectedItems[0];
            if (item.Tag is SanPham sp)
            {
                MessageBox.Show(
                    $"Mã: {sp.Ma}\nTên: {sp.Ten}\nGiá: {sp.Gia:N0} VNĐ\nTồn kho: {sp.TonKho}",
                    "Chi tiết sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private class SanPham
        {
            public string Ma { get; }
            public string Ten { get; }
            public decimal Gia { get; }
            public int TonKho { get; set; }

            public SanPham(string ma, string ten, decimal gia, int tonKho)
            {
                Ma = ma;
                Ten = ten;
                Gia = gia;
                TonKho = tonKho;
            }
        }
    }
}
