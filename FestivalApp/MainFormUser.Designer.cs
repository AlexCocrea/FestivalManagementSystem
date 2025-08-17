namespace FestivalApp
{
    partial class MainFormUser
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxFestivaluri;
        private System.Windows.Forms.ListBox listBoxEvenimente;
        private System.Windows.Forms.Button btnRezerva;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxFestivaluri = new System.Windows.Forms.ListBox();
            this.listBoxEvenimente = new System.Windows.Forms.ListBox();
            this.btnRezerva = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.listBoxFestivaluri.FormattingEnabled = true;
            this.listBoxFestivaluri.ItemHeight = 16;
            this.listBoxFestivaluri.Location = new System.Drawing.Point(30, 30);
            this.listBoxFestivaluri.Name = "listBoxFestivaluri";
            this.listBoxFestivaluri.Size = new System.Drawing.Size(250, 340);
            this.listBoxFestivaluri.TabIndex = 0;
            this.listBoxFestivaluri.SelectedIndexChanged += new System.EventHandler(this.listBoxFestivaluri_SelectedIndexChanged);

            this.listBoxEvenimente.FormattingEnabled = true;
            this.listBoxEvenimente.ItemHeight = 16;
            this.listBoxEvenimente.Location = new System.Drawing.Point(310, 30);
            this.listBoxEvenimente.Name = "listBoxEvenimente";
            this.listBoxEvenimente.Size = new System.Drawing.Size(320, 340);
            this.listBoxEvenimente.TabIndex = 1;

            this.btnRezerva.Location = new System.Drawing.Point(310, 390);
            this.btnRezerva.Name = "btnRezerva";
            this.btnRezerva.Size = new System.Drawing.Size(320, 35);
            this.btnRezerva.TabIndex = 2;
            this.btnRezerva.Text = "Rezerva la evenimentul selectat";
            this.btnRezerva.UseVisualStyleBackColor = true;
            this.btnRezerva.Click += new System.EventHandler(this.btnRezerva_Click);

            this.ClientSize = new System.Drawing.Size(670, 450);
            this.Controls.Add(this.listBoxFestivaluri);
            this.Controls.Add(this.listBoxEvenimente);
            this.Controls.Add(this.btnRezerva);
            this.Name = "MainFormUser";
            this.Text = "Utilizator - Festivaluri si Evenimente";
            this.Load += new System.EventHandler(this.MainFormUser_Load);
            this.ResumeLayout(false);
        }
    }
}
