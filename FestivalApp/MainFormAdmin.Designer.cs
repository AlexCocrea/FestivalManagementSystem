namespace FestivalApp
{
    partial class MainFormAdmin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxFestivaluri;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtLocatie;
        private System.Windows.Forms.DateTimePicker dateTimeStart;
        private System.Windows.Forms.DateTimePicker dateTimeEnd;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxFestivaluri = new System.Windows.Forms.ListBox();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtLocatie = new System.Windows.Forms.TextBox();
            this.dateTimeStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimeEnd = new System.Windows.Forms.DateTimePicker();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.listBoxFestivaluri.FormattingEnabled = true;
            this.listBoxFestivaluri.ItemHeight = 16;
            this.listBoxFestivaluri.Location = new System.Drawing.Point(30, 30);
            this.listBoxFestivaluri.Name = "listBoxFestivaluri";
            this.listBoxFestivaluri.Size = new System.Drawing.Size(300, 340);
            this.listBoxFestivaluri.TabIndex = 0;
            this.listBoxFestivaluri.SelectedIndexChanged += new System.EventHandler(this.listBoxFestivaluri_SelectedIndexChanged);

            this.txtNume.Location = new System.Drawing.Point(360, 30);
            this.txtNume.Name = "txtNume";
            this.txtNume.PlaceholderText = "Nume Festival";
            this.txtNume.Size = new System.Drawing.Size(250, 22);

            this.txtLocatie.Location = new System.Drawing.Point(360, 70);
            this.txtLocatie.Name = "txtLocatie";
            this.txtLocatie.PlaceholderText = "Locatie";
            this.txtLocatie.Size = new System.Drawing.Size(250, 22);

            this.dateTimeStart.Location = new System.Drawing.Point(360, 110);
            this.dateTimeStart.Name = "dateTimeStart";
            this.dateTimeStart.Size = new System.Drawing.Size(250, 22);

            this.dateTimeEnd.Location = new System.Drawing.Point(360, 150);
            this.dateTimeEnd.Name = "dateTimeEnd";
            this.dateTimeEnd.Size = new System.Drawing.Size(250, 22);

            this.btnAdauga.Location = new System.Drawing.Point(360, 200);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(250, 30);
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);

            this.btnModifica.Location = new System.Drawing.Point(360, 240);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(250, 30);
            this.btnModifica.Text = "Modifica";
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);

            this.btnSterge.Location = new System.Drawing.Point(360, 280);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(250, 30);
            this.btnSterge.Text = "Sterge";
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);

            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.listBoxFestivaluri);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.txtLocatie);
            this.Controls.Add(this.dateTimeStart);
            this.Controls.Add(this.dateTimeEnd);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Name = "MainFormAdmin";
            this.Text = "Administrator - Festivaluri";
            this.Load += new System.EventHandler(this.MainFormAdmin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
