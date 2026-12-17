namespace Lab03_NguyenCaoQuyen_24800600805
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChinh));
            menuStrip1 = new MenuStrip();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            mnuQuanlysinhvien = new ToolStripMenuItem();
            mnuQuanlykhoahoc = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            windowToolStripMenuItem = new ToolStripMenuItem();
            sắpXếpTầngToolStripMenuItem = new ToolStripMenuItem();
            sắpXếpNgangToolStripMenuItem = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, windowToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanlysinhvien, mnuQuanlykhoahoc, mnuThoat });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(69, 20);
            hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // mnuQuanlysinhvien
            // 
            mnuQuanlysinhvien.Image = (Image)resources.GetObject("mnuQuanlysinhvien.Image");
            mnuQuanlysinhvien.Name = "mnuQuanlysinhvien";
            mnuQuanlysinhvien.Size = new Size(167, 22);
            mnuQuanlysinhvien.Text = "Quản lý sinh viên";
            mnuQuanlysinhvien.Click += mnuQuanlysinhvien_Click;
            // 
            // mnuQuanlykhoahoc
            // 
            mnuQuanlykhoahoc.Image = (Image)resources.GetObject("mnuQuanlykhoahoc.Image");
            mnuQuanlykhoahoc.Name = "mnuQuanlykhoahoc";
            mnuQuanlykhoahoc.Size = new Size(167, 22);
            mnuQuanlykhoahoc.Text = "Quản lý khóa học";
            mnuQuanlykhoahoc.Click += mnuQuanlykhoahoc_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Image = (Image)resources.GetObject("mnuThoat.Image");
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Shift | Keys.F4;
            mnuThoat.Size = new Size(167, 22);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // windowToolStripMenuItem
            // 
            windowToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sắpXếpTầngToolStripMenuItem, sắpXếpNgangToolStripMenuItem, mnuSapXepDoc, toolStripSeparator1, mnuDongTatCa });
            windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            windowToolStripMenuItem.Size = new Size(63, 20);
            windowToolStripMenuItem.Text = "Window";
            // 
            // sắpXếpTầngToolStripMenuItem
            // 
            sắpXếpTầngToolStripMenuItem.Name = "sắpXếpTầngToolStripMenuItem";
            sắpXếpTầngToolStripMenuItem.Size = new Size(180, 22);
            sắpXếpTầngToolStripMenuItem.Text = "Sắp xếp tầng";
            sắpXếpTầngToolStripMenuItem.Click += sắpXếpTầngToolStripMenuItem_Click;
            // 
            // sắpXếpNgangToolStripMenuItem
            // 
            sắpXếpNgangToolStripMenuItem.Name = "sắpXếpNgangToolStripMenuItem";
            sắpXếpNgangToolStripMenuItem.Size = new Size(180, 22);
            sắpXếpNgangToolStripMenuItem.Text = "Sắp xếp ngang";
            sắpXếpNgangToolStripMenuItem.Click += sắpXếpNgangToolStripMenuItem_Click;
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(180, 22);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // mnuDongTatCa
            // 
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Size = new Size(180, 22);
            mnuDongTatCa.Text = "Đóng tất cả";
            mnuDongTatCa.Click += mnuDongTatCa_Click;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý - Hutech";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem mnuQuanlysinhvien;
        private ToolStripMenuItem mnuQuanlykhoahoc;
        private ToolStripMenuItem quảnLýToolStripMenuItem;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem windowToolStripMenuItem;
        private ToolStripMenuItem sắpXếpTầngToolStripMenuItem;
        private ToolStripMenuItem sắpXếpNgangToolStripMenuItem;
        private ToolStripMenuItem mnuSapXepDoc;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuDongTatCa;
    }
}
