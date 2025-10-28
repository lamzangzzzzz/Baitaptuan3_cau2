namespace Baitaptuan3_cau2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView treeViewDanhMuc;
        private System.Windows.Forms.ListView listViewSanPham;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colTen;
        private System.Windows.Forms.ColumnHeader colGia;
        private System.Windows.Forms.ColumnHeader colTon;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xemChiTietToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xoaSanPhamToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.treeViewDanhMuc = new System.Windows.Forms.TreeView();
            this.listViewSanPham = new System.Windows.Forms.ListView();
            this.colMa = new System.Windows.Forms.ColumnHeader();
            this.colTen = new System.Windows.Forms.ColumnHeader();
            this.colGia = new System.Windows.Forms.ColumnHeader();
            this.colTon = new System.Windows.Forms.ColumnHeader();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xemChiTietToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xoaSanPhamToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();

            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel1.Controls.Add(this.treeViewDanhMuc); 
            this.splitContainer1.Panel2.Controls.Add(this.listViewSanPham);
            this.splitContainer1.Size = new System.Drawing.Size(800, 450);
            this.splitContainer1.SplitterDistance = 250;
            this.splitContainer1.TabIndex = 0;

            this.treeViewDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.treeViewDanhMuc.Name = "treeViewDanhMuc";
            this.treeViewDanhMuc.Size = new System.Drawing.Size(250, 450);
            this.treeViewDanhMuc.TabIndex = 0;
            this.treeViewDanhMuc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewDanhMuc_AfterSelect);

            this.listViewSanPham.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colMa,
                this.colTen,
                this.colGia,
                this.colTon});
            this.listViewSanPham.ContextMenuStrip = this.contextMenuStrip1;
            this.listViewSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewSanPham.FullRowSelect = true;
            this.listViewSanPham.GridLines = true;
            this.listViewSanPham.HideSelection = false;
            this.listViewSanPham.Location = new System.Drawing.Point(0, 0);
            this.listViewSanPham.MultiSelect = false;
            this.listViewSanPham.Name = "listViewSanPham";
            this.listViewSanPham.Size = new System.Drawing.Size(546, 450);
            this.listViewSanPham.TabIndex = 0;
            this.listViewSanPham.UseCompatibleStateImageBehavior = false;
            this.listViewSanPham.View = System.Windows.Forms.View.Details;
            this.listViewSanPham.DoubleClick += new System.EventHandler(this.listViewSanPham_DoubleClick);

            // 
            // Columns
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 80;
            this.colTen.Text = "Tên sản phẩm";
            this.colTen.Width = 220;
            this.colGia.Text = "Giá (VNĐ)";
            this.colGia.Width = 120;
            this.colTon.Text = "Tồn kho";
            this.colTon.Width = 100;

            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.xemChiTietToolStripMenuItem,
                this.xoaSanPhamToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 70);

            // 
            // xemChiTietToolStripMenuItem
            // 
            this.xemChiTietToolStripMenuItem.Name = "xemChiTietToolStripMenuItem";
            this.xemChiTietToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.xemChiTietToolStripMenuItem.Text = "Xem chi tiết";
            this.xemChiTietToolStripMenuItem.Click += new System.EventHandler(this.xemChiTietToolStripMenuItem_Click);

            // 
            // xoaSanPhamToolStripMenuItem
            // 
            this.xoaSanPhamToolStripMenuItem.Name = "xoaSanPhamToolStripMenuItem";
            this.xoaSanPhamToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.xoaSanPhamToolStripMenuItem.Text = "Xóa sản phẩm";
            this.xoaSanPhamToolStripMenuItem.Click += new System.EventHandler(this.xoaSanPhamToolStripMenuItem_Click);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Name = "Form1";
            this.Text = "Quản lý sản phẩm";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
