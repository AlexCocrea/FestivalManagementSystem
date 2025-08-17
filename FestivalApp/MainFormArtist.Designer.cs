namespace FestivalApp
{
    partial class MainFormArtist
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxEvenimente;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxEvenimente = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            this.listBoxEvenimente.FormattingEnabled = true;
            this.listBoxEvenimente.ItemHeight = 16;
            this.listBoxEvenimente.Location = new System.Drawing.Point(30, 30);
            this.listBoxEvenimente.Name = "listBoxEvenimente";
            this.listBoxEvenimente.Size = new System.Drawing.Size(400, 340);
            this.listBoxEvenimente.TabIndex = 0;

            this.ClientSize = new System.Drawing.Size(480, 420);
            this.Controls.Add(this.listBoxEvenimente);
            this.Name = "MainFormArtist";
            this.Text = "Evenimentele mele";
            this.Load += new System.EventHandler(this.MainFormArtist_Load);
            this.ResumeLayout(false);
        }
    }
}
