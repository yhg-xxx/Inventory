namespace Inventory
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tsmFile = new ToolStripMenuItem();
            tsmLogout = new ToolStripMenuItem();
            tsmExit = new ToolStripMenuItem();
            tsmInventory = new ToolStripMenuItem();
            tsmProductManagement = new ToolStripMenuItem();
            tsmInventoryStatus = new ToolStripMenuItem();
            tsmPurchase = new ToolStripMenuItem();
            tsmPurchaseOrder = new ToolStripMenuItem();
            tsmSupplierManagement = new ToolStripMenuItem();
            tsmSales = new ToolStripMenuItem();
            tsmSalesOrder = new ToolStripMenuItem();
            tsmSalesReport = new ToolStripMenuItem();
            tsmFinance = new ToolStripMenuItem();
            tsmCapitalFlow = new ToolStripMenuItem();
            tsmReport = new ToolStripMenuItem();
            tsmSystem = new ToolStripMenuItem();
            tsmUserManagement = new ToolStripMenuItem();
            tsmWarehouseManagement = new ToolStripMenuItem();
            tsmCategoryManagement = new ToolStripMenuItem();
            tsmHelp = new ToolStripMenuItem();
            tsmAbout = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblWelcome = new ToolStripStatusLabel();
            splitContainer1 = new SplitContainer();
            btnLogout = new Button();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmFile, tsmInventory, tsmPurchase, tsmSales, tsmFinance, tsmReport, tsmSystem, tsmHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1008, 32);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsmFile
            // 
            tsmFile.DropDownItems.AddRange(new ToolStripItem[] { tsmLogout, tsmExit });
            tsmFile.Name = "tsmFile";
            tsmFile.Size = new Size(62, 28);
            tsmFile.Text = "文件";
            // 
            // tsmLogout
            // 
            tsmLogout.Name = "tsmLogout";
            tsmLogout.Size = new Size(270, 34);
            tsmLogout.Text = "退出登录";
            tsmLogout.Click += btnLogout_Click;
            // 
            // tsmExit
            // 
            tsmExit.Name = "tsmExit";
            tsmExit.Size = new Size(270, 34);
            tsmExit.Text = "退出系统";
            tsmExit.Click += btnLogout_Click;
            // 
            // tsmInventory
            // 
            tsmInventory.DropDownItems.AddRange(new ToolStripItem[] { tsmProductManagement, tsmInventoryStatus });
            tsmInventory.Name = "tsmInventory";
            tsmInventory.Size = new Size(62, 28);
            tsmInventory.Text = "库存";
            // 
            // tsmProductManagement
            // 
            tsmProductManagement.Name = "tsmProductManagement";
            tsmProductManagement.Size = new Size(270, 34);
            tsmProductManagement.Text = "商品管理";
            // 
            // tsmInventoryStatus
            // 
            tsmInventoryStatus.Name = "tsmInventoryStatus";
            tsmInventoryStatus.Size = new Size(270, 34);
            tsmInventoryStatus.Text = "库存状态";
            // 
            // tsmPurchase
            // 
            tsmPurchase.DropDownItems.AddRange(new ToolStripItem[] { tsmPurchaseOrder, tsmSupplierManagement });
            tsmPurchase.Name = "tsmPurchase";
            tsmPurchase.Size = new Size(62, 28);
            tsmPurchase.Text = "进货";
            // 
            // tsmPurchaseOrder
            // 
            tsmPurchaseOrder.Name = "tsmPurchaseOrder";
            tsmPurchaseOrder.Size = new Size(270, 34);
            tsmPurchaseOrder.Text = "进货订单";
            // 
            // tsmSupplierManagement
            // 
            tsmSupplierManagement.Name = "tsmSupplierManagement";
            tsmSupplierManagement.Size = new Size(270, 34);
            tsmSupplierManagement.Text = "供应商管理";
            // 
            // tsmSales
            // 
            tsmSales.DropDownItems.AddRange(new ToolStripItem[] { tsmSalesOrder, tsmSalesReport });
            tsmSales.Name = "tsmSales";
            tsmSales.Size = new Size(62, 28);
            tsmSales.Text = "销售";
            // 
            // tsmSalesOrder
            // 
            tsmSalesOrder.Name = "tsmSalesOrder";
            tsmSalesOrder.Size = new Size(270, 34);
            tsmSalesOrder.Text = "销售订单";
            // 
            // tsmSalesReport
            // 
            tsmSalesReport.Name = "tsmSalesReport";
            tsmSalesReport.Size = new Size(270, 34);
            tsmSalesReport.Text = "销售报表";
            // 
            // tsmFinance
            // 
            tsmFinance.DropDownItems.AddRange(new ToolStripItem[] { tsmCapitalFlow });
            tsmFinance.Name = "tsmFinance";
            tsmFinance.Size = new Size(62, 28);
            tsmFinance.Text = "资金";
            // 
            // tsmCapitalFlow
            // 
            tsmCapitalFlow.Name = "tsmCapitalFlow";
            tsmCapitalFlow.Size = new Size(270, 34);
            tsmCapitalFlow.Text = "资金流水";
            // 
            // tsmReport
            // 
            tsmReport.Name = "tsmReport";
            tsmReport.Size = new Size(62, 28);
            tsmReport.Text = "报表";
            // 
            // tsmSystem
            // 
            tsmSystem.DropDownItems.AddRange(new ToolStripItem[] { tsmUserManagement, tsmWarehouseManagement, tsmCategoryManagement });
            tsmSystem.Name = "tsmSystem";
            tsmSystem.Size = new Size(62, 28);
            tsmSystem.Text = "系统";
            // 
            // tsmUserManagement
            // 
            tsmUserManagement.Name = "tsmUserManagement";
            tsmUserManagement.Size = new Size(270, 34);
            tsmUserManagement.Text = "用户管理";
            // 
            // tsmWarehouseManagement
            // 
            tsmWarehouseManagement.Name = "tsmWarehouseManagement";
            tsmWarehouseManagement.Size = new Size(270, 34);
            tsmWarehouseManagement.Text = "仓库管理";
            // 
            // tsmCategoryManagement
            // 
            tsmCategoryManagement.Name = "tsmCategoryManagement";
            tsmCategoryManagement.Size = new Size(270, 34);
            tsmCategoryManagement.Text = "分类管理";
            // 
            // tsmHelp
            // 
            tsmHelp.DropDownItems.AddRange(new ToolStripItem[] { tsmAbout });
            tsmHelp.Name = "tsmHelp";
            tsmHelp.Size = new Size(62, 28);
            tsmHelp.Text = "帮助";
            // 
            // tsmAbout
            // 
            tsmAbout.Name = "tsmAbout";
            tsmAbout.Size = new Size(270, 34);
            tsmAbout.Text = "关于";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lblWelcome });
            statusStrip1.Location = new Point(0, 529);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1008, 31);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 24);
            // 
            // lblWelcome
            // 
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(118, 24);
            lblWelcome.Text = "欢迎使用系统";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 32);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnLogout);
            splitContainer1.Size = new Size(1008, 497);
            splitContainer1.SplitterDistance = 200;
            splitContainer1.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            btnLogout.Location = new Point(12, 457);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(174, 37);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "退出登录";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(200, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(808, 514);
            panel1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 560);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "家具城进销存系统 - 主界面";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmFile;
        private System.Windows.Forms.ToolStripMenuItem tsmLogout;
        private System.Windows.Forms.ToolStripMenuItem tsmExit;
        private System.Windows.Forms.ToolStripMenuItem tsmInventory;
        private System.Windows.Forms.ToolStripMenuItem tsmProductManagement;
        private System.Windows.Forms.ToolStripMenuItem tsmInventoryStatus;
        private System.Windows.Forms.ToolStripMenuItem tsmPurchase;
        private System.Windows.Forms.ToolStripMenuItem tsmPurchaseOrder;
        private System.Windows.Forms.ToolStripMenuItem tsmSupplierManagement;
        private System.Windows.Forms.ToolStripMenuItem tsmSales;
        private System.Windows.Forms.ToolStripMenuItem tsmSalesOrder;
        private System.Windows.Forms.ToolStripMenuItem tsmSalesReport;
        private System.Windows.Forms.ToolStripMenuItem tsmFinance;
        private System.Windows.Forms.ToolStripMenuItem tsmCapitalFlow;
        private System.Windows.Forms.ToolStripMenuItem tsmReport;
        private System.Windows.Forms.ToolStripMenuItem tsmSystem;
        private System.Windows.Forms.ToolStripMenuItem tsmUserManagement;
        private System.Windows.Forms.ToolStripMenuItem tsmWarehouseManagement;
        private System.Windows.Forms.ToolStripMenuItem tsmCategoryManagement;
        private System.Windows.Forms.ToolStripMenuItem tsmHelp;
        private System.Windows.Forms.ToolStripMenuItem tsmAbout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lblWelcome;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel1;
    }
}