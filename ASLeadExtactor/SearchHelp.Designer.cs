public partial class SearchHelp : global::System.Windows.Forms.Form
{
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.label13 = new global::System.Windows.Forms.Label();
		this.buttonClose = new global::System.Windows.Forms.Button();
		this.label12 = new global::System.Windows.Forms.Label();
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.richTextBox = new global::System.Windows.Forms.RichTextBox();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.label13.BackColor = global::System.Drawing.Color.Transparent;
		this.label13.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.label13.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.label13.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.label13.Font = new global::System.Drawing.Font("Calibri", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = global::System.Drawing.Color.Blue;
		this.label13.Location = new global::System.Drawing.Point(213, 450);
		this.label13.Name = "label13";
		this.label13.Size = new global::System.Drawing.Size(209, 40);
		this.label13.TabIndex = 9;
		this.label13.Text = "Advanced Search Operators Guide";
		this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
		this.label13.Click += new global::System.EventHandler(this.label13_Click);
		this.buttonClose.BackColor = global::System.Drawing.Color.FromArgb(14, 139, 190);
		this.buttonClose.BackgroundImage = global::ASLeadExtactor.Properties.Resources.Optionsbar;
		this.buttonClose.FlatAppearance.BorderColor = global::System.Drawing.Color.Black;
		this.buttonClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.buttonClose.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonClose.ForeColor = global::System.Drawing.Color.Black;
		this.buttonClose.Location = new global::System.Drawing.Point(1019, 446);
		this.buttonClose.Name = "buttonClose";
		this.buttonClose.Size = new global::System.Drawing.Size(182, 41);
		this.buttonClose.TabIndex = 10;
		this.buttonClose.Text = "Close";
		this.buttonClose.UseVisualStyleBackColor = false;
		this.buttonClose.Click += new global::System.EventHandler(this.buttonClose_Click);
		this.label12.BackColor = global::System.Drawing.Color.Transparent;
		this.label12.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.label12.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.label12.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.label12.Font = new global::System.Drawing.Font("Calibri", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = global::System.Drawing.Color.Blue;
		this.label12.Location = new global::System.Drawing.Point(7, 450);
		this.label12.Name = "label12";
		this.label12.Size = new global::System.Drawing.Size(200, 40);
		this.label12.TabIndex = 8;
		this.label12.Text = "Google Search operators";
		this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
		this.label12.Click += new global::System.EventHandler(this.label12_Click);
		this.groupBox1.BackColor = global::System.Drawing.Color.Transparent;
		this.groupBox1.Controls.Add(this.richTextBox);
		this.groupBox1.Controls.Add(this.buttonClose);
		this.groupBox1.Controls.Add(this.label13);
		this.groupBox1.Controls.Add(this.label12);
		this.groupBox1.ForeColor = global::System.Drawing.Color.DarkGreen;
		this.groupBox1.Location = new global::System.Drawing.Point(8, 7);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(1208, 496);
		this.groupBox1.TabIndex = 14;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "For result-oriented search please follow below instructions";
		this.richTextBox.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.richTextBox.Location = new global::System.Drawing.Point(7, 33);
		this.richTextBox.Name = "richTextBox";
		this.richTextBox.ReadOnly = true;
		this.richTextBox.Size = new global::System.Drawing.Size(1194, 407);
		this.richTextBox.TabIndex = 11;
		this.richTextBox.Text = "How to refine your search query results using Google searching operators: \n1.\tUse Location operator to search results from   a specific country or city.\nSearch by Country:";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(1221, 506);
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SearchHelp";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Refine Your Search";
		this.groupBox1.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Label label13;

	private global::System.Windows.Forms.Button buttonClose;

	private global::System.Windows.Forms.Label label12;

	private global::System.Windows.Forms.GroupBox groupBox1;

	private global::System.Windows.Forms.RichTextBox richTextBox;
}
