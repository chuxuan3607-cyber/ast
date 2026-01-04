public partial class AdvanceSearch : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AdvanceSearch));
		this.listBoxKeywords = new global::System.Windows.Forms.ListView();
		this.txtKeyWordBox = new global::System.Windows.Forms.RichTextBox();
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.groupBox2 = new global::System.Windows.Forms.GroupBox();
		this.button1 = new global::System.Windows.Forms.Button();
		this.label1 = new global::System.Windows.Forms.Label();
		this.cmbSOperators = new global::System.Windows.Forms.ComboBox();
		this.label2 = new global::System.Windows.Forms.Label();
		this.cmbPuncSym = new global::System.Windows.Forms.ComboBox();
		this.btnDelSelected = new global::System.Windows.Forms.Button();
		this.btnRemove = new global::System.Windows.Forms.Button();
		this.lblKeywordExample = new global::System.Windows.Forms.Label();
		this.label3 = new global::System.Windows.Forms.Label();
		this.btnAddKeyword = new global::System.Windows.Forms.Button();
		this.lblEnterKeywords = new global::System.Windows.Forms.Label();
		this.lblSymbolMeaning = new global::System.Windows.Forms.Label();
		this.label6 = new global::System.Windows.Forms.Label();
		this.lblOperatorMeaning = new global::System.Windows.Forms.Label();
		this.label8 = new global::System.Windows.Forms.Label();
		this.button2 = new global::System.Windows.Forms.Button();
		this.button3 = new global::System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		this.listBoxKeywords.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.listBoxKeywords.BackColor = global::System.Drawing.Color.Azure;
		this.listBoxKeywords.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.listBoxKeywords.HideSelection = false;
		this.listBoxKeywords.Location = new global::System.Drawing.Point(432, 24);
		this.listBoxKeywords.Name = "listBoxKeywords";
		this.listBoxKeywords.Size = new global::System.Drawing.Size(343, 165);
		this.listBoxKeywords.TabIndex = 6;
		this.listBoxKeywords.UseCompatibleStateImageBehavior = false;
		this.listBoxKeywords.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.listBoxKeywords_KeyDown);
		this.txtKeyWordBox.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.txtKeyWordBox.BackColor = global::System.Drawing.Color.Azure;
		this.txtKeyWordBox.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtKeyWordBox.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.txtKeyWordBox.Location = new global::System.Drawing.Point(176, 40);
		this.txtKeyWordBox.Name = "txtKeyWordBox";
		this.txtKeyWordBox.Size = new global::System.Drawing.Size(228, 149);
		this.txtKeyWordBox.TabIndex = 4;
		this.txtKeyWordBox.Text = "";
		this.groupBox1.Controls.Add(this.groupBox2);
		this.groupBox1.Controls.Add(this.btnDelSelected);
		this.groupBox1.Controls.Add(this.btnRemove);
		this.groupBox1.Controls.Add(this.lblKeywordExample);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.btnAddKeyword);
		this.groupBox1.Controls.Add(this.listBoxKeywords);
		this.groupBox1.Controls.Add(this.txtKeyWordBox);
		this.groupBox1.Controls.Add(this.lblEnterKeywords);
		this.groupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 178);
		this.groupBox1.Location = new global::System.Drawing.Point(2, 3);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(781, 233);
		this.groupBox1.TabIndex = 7;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Search Keyword";
		this.groupBox2.Controls.Add(this.button1);
		this.groupBox2.Controls.Add(this.label1);
		this.groupBox2.Controls.Add(this.cmbSOperators);
		this.groupBox2.Controls.Add(this.label2);
		this.groupBox2.Controls.Add(this.cmbPuncSym);
		this.groupBox2.ForeColor = global::System.Drawing.Color.Maroon;
		this.groupBox2.Location = new global::System.Drawing.Point(6, 24);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new global::System.Drawing.Size(167, 165);
		this.groupBox2.TabIndex = 16;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Search Operators";
		this.button1.BackColor = global::System.Drawing.Color.FromArgb(226, 242, 250);
		this.button1.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
		this.button1.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.button1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 178);
		this.button1.ForeColor = global::System.Drawing.Color.Green;
		this.button1.Location = new global::System.Drawing.Point(8, 115);
		this.button1.Name = "button1";
		this.button1.Size = new global::System.Drawing.Size(150, 41);
		this.button1.TabIndex = 11;
		this.button1.Text = "Click to See Help for Search Operators";
		this.button1.UseVisualStyleBackColor = false;
		this.button1.Click += new global::System.EventHandler(this.button1_Click);
		this.label1.AutoSize = true;
		this.label1.BackColor = global::System.Drawing.Color.Transparent;
		this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = global::System.Drawing.Color.Black;
		this.label1.Location = new global::System.Drawing.Point(8, 67);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(90, 13);
		this.label1.TabIndex = 8;
		this.label1.Text = "Search Operators";
		this.cmbSOperators.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSOperators.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.cmbSOperators.FormattingEnabled = true;
		this.cmbSOperators.Location = new global::System.Drawing.Point(8, 83);
		this.cmbSOperators.Name = "cmbSOperators";
		this.cmbSOperators.Size = new global::System.Drawing.Size(150, 21);
		this.cmbSOperators.TabIndex = 8;
		this.cmbSOperators.SelectedIndexChanged += new global::System.EventHandler(this.cmbPuncSym_SelectedIndexChanged);
		this.label2.AutoSize = true;
		this.label2.BackColor = global::System.Drawing.Color.Transparent;
		this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = global::System.Drawing.Color.Black;
		this.label2.Location = new global::System.Drawing.Point(8, 22);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(127, 13);
		this.label2.TabIndex = 9;
		this.label2.Text = "Punctuation and Symbols";
		this.cmbPuncSym.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPuncSym.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.cmbPuncSym.FormattingEnabled = true;
		this.cmbPuncSym.Location = new global::System.Drawing.Point(8, 38);
		this.cmbPuncSym.Name = "cmbPuncSym";
		this.cmbPuncSym.Size = new global::System.Drawing.Size(150, 21);
		this.cmbPuncSym.TabIndex = 10;
		this.cmbPuncSym.SelectedIndexChanged += new global::System.EventHandler(this.cmbPuncSym_SelectedIndexChanged);
		this.btnDelSelected.BackColor = global::System.Drawing.Color.FromArgb(226, 242, 250);
		this.btnDelSelected.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
		this.btnDelSelected.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.btnDelSelected.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.btnDelSelected.Location = new global::System.Drawing.Point(660, 192);
		this.btnDelSelected.Name = "btnDelSelected";
		this.btnDelSelected.Size = new global::System.Drawing.Size(116, 36);
		this.btnDelSelected.TabIndex = 15;
		this.btnDelSelected.Text = "Delete Selected";
		this.btnDelSelected.UseVisualStyleBackColor = false;
		this.btnDelSelected.Click += new global::System.EventHandler(this.btnDelSelected_Click);
		this.btnRemove.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.btnRemove.BackColor = global::System.Drawing.Color.FromArgb(185, 227, 249);
		this.btnRemove.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.btnRemove.Font = new global::System.Drawing.Font("Verdana", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnRemove.ForeColor = global::System.Drawing.Color.FromArgb(185, 227, 249);
		this.btnRemove.Image = global::ASLeadExtactor.Properties.Resources.remove;
		this.btnRemove.Location = new global::System.Drawing.Point(405, 109);
		this.btnRemove.Name = "btnRemove";
		this.btnRemove.Size = new global::System.Drawing.Size(27, 30);
		this.btnRemove.TabIndex = 14;
		this.btnRemove.UseVisualStyleBackColor = false;
		this.btnRemove.Click += new global::System.EventHandler(this.btnRemove_Click);
		this.lblKeywordExample.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.lblKeywordExample.ForeColor = global::System.Drawing.Color.Blue;
		this.lblKeywordExample.Location = new global::System.Drawing.Point(121, 200);
		this.lblKeywordExample.Name = "lblKeywordExample";
		this.lblKeywordExample.Padding = new global::System.Windows.Forms.Padding(0, 5, 5, 5);
		this.lblKeywordExample.Size = new global::System.Drawing.Size(532, 25);
		this.lblKeywordExample.TabIndex = 13;
		this.lblKeywordExample.Text = "allintitle:UK Banks";
		this.label3.AutoSize = true;
		this.label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 178);
		this.label3.Location = new global::System.Drawing.Point(10, 205);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(110, 13);
		this.label3.TabIndex = 12;
		this.label3.Text = "Example Keyword:";
		this.btnAddKeyword.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.btnAddKeyword.BackColor = global::System.Drawing.Color.FromArgb(185, 227, 249);
		this.btnAddKeyword.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.btnAddKeyword.Font = new global::System.Drawing.Font("Verdana", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddKeyword.ForeColor = global::System.Drawing.Color.FromArgb(185, 227, 249);
		this.btnAddKeyword.Image = global::ASLeadExtactor.Properties.Resources.right;
		this.btnAddKeyword.Location = new global::System.Drawing.Point(405, 73);
		this.btnAddKeyword.Name = "btnAddKeyword";
		this.btnAddKeyword.Size = new global::System.Drawing.Size(27, 30);
		this.btnAddKeyword.TabIndex = 5;
		this.btnAddKeyword.UseVisualStyleBackColor = false;
		this.btnAddKeyword.Click += new global::System.EventHandler(this.btnAddKeyword_Click);
		this.lblEnterKeywords.AutoSize = true;
		this.lblEnterKeywords.BackColor = global::System.Drawing.Color.Transparent;
		this.lblEnterKeywords.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblEnterKeywords.ForeColor = global::System.Drawing.Color.Maroon;
		this.lblEnterKeywords.Location = new global::System.Drawing.Point(179, 23);
		this.lblEnterKeywords.Name = "lblEnterKeywords";
		this.lblEnterKeywords.Size = new global::System.Drawing.Size(95, 13);
		this.lblEnterKeywords.TabIndex = 7;
		this.lblEnterKeywords.Text = "Enter Keywords";
		this.lblSymbolMeaning.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblSymbolMeaning.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.lblSymbolMeaning.ForeColor = global::System.Drawing.Color.MediumVioletRed;
		this.lblSymbolMeaning.Location = new global::System.Drawing.Point(2, 265);
		this.lblSymbolMeaning.Name = "lblSymbolMeaning";
		this.lblSymbolMeaning.Padding = new global::System.Windows.Forms.Padding(5);
		this.lblSymbolMeaning.Size = new global::System.Drawing.Size(776, 64);
		this.lblSymbolMeaning.TabIndex = 15;
		this.label6.AutoSize = true;
		this.label6.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 178);
		this.label6.ForeColor = global::System.Drawing.Color.Blue;
		this.label6.Location = new global::System.Drawing.Point(-1, 250);
		this.label6.Name = "label6";
		this.label6.Size = new global::System.Drawing.Size(254, 13);
		this.label6.TabIndex = 14;
		this.label6.Text = "Selected Punctuation and Symbol Meaning:";
		this.lblOperatorMeaning.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblOperatorMeaning.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.lblOperatorMeaning.ForeColor = global::System.Drawing.Color.MediumVioletRed;
		this.lblOperatorMeaning.Location = new global::System.Drawing.Point(2, 358);
		this.lblOperatorMeaning.Name = "lblOperatorMeaning";
		this.lblOperatorMeaning.Padding = new global::System.Windows.Forms.Padding(5);
		this.lblOperatorMeaning.Size = new global::System.Drawing.Size(775, 88);
		this.lblOperatorMeaning.TabIndex = 17;
		this.label8.AutoSize = true;
		this.label8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 178);
		this.label8.ForeColor = global::System.Drawing.Color.Blue;
		this.label8.Location = new global::System.Drawing.Point(-1, 344);
		this.label8.Name = "label8";
		this.label8.Size = new global::System.Drawing.Size(210, 13);
		this.label8.TabIndex = 16;
		this.label8.Text = "Selected Search Operator Meaning:";
		this.button2.BackColor = global::System.Drawing.Color.Transparent;
		this.button2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("button2.BackgroundImage");
		this.button2.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
		this.button2.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.button2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.button2.Location = new global::System.Drawing.Point(504, 451);
		this.button2.Name = "button2";
		this.button2.Size = new global::System.Drawing.Size(133, 42);
		this.button2.TabIndex = 18;
		this.button2.Text = "Add to Search";
		this.button2.UseVisualStyleBackColor = false;
		this.button2.Click += new global::System.EventHandler(this.button2_Click);
		this.button3.BackColor = global::System.Drawing.Color.Transparent;
		this.button3.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("button3.BackgroundImage");
		this.button3.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
		this.button3.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.button3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.button3.Location = new global::System.Drawing.Point(645, 451);
		this.button3.Name = "button3";
		this.button3.Size = new global::System.Drawing.Size(133, 42);
		this.button3.TabIndex = 19;
		this.button3.Text = "Cancel";
		this.button3.UseVisualStyleBackColor = false;
		this.button3.Click += new global::System.EventHandler(this.button3_Click);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(782, 498);
		base.Controls.Add(this.button3);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.lblOperatorMeaning);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.lblSymbolMeaning);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.groupBox1);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "AdvanceSearch";
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Google Advance Search";
		base.Load += new global::System.EventHandler(this.AdvanceSearch_Load);
		base.Resize += new global::System.EventHandler(this.AdvanceSearch_Resize);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.ListView listBoxKeywords;

	private global::System.Windows.Forms.Button btnAddKeyword;

	private global::System.Windows.Forms.RichTextBox txtKeyWordBox;

	private global::System.Windows.Forms.GroupBox groupBox1;

	private global::System.Windows.Forms.ComboBox cmbPuncSym;

	private global::System.Windows.Forms.Label label2;

	private global::System.Windows.Forms.ComboBox cmbSOperators;

	private global::System.Windows.Forms.Label lblEnterKeywords;

	private global::System.Windows.Forms.Label label1;

	private global::System.Windows.Forms.Label lblKeywordExample;

	private global::System.Windows.Forms.Label label3;

	private global::System.Windows.Forms.Button button1;

	private global::System.Windows.Forms.Label lblSymbolMeaning;

	private global::System.Windows.Forms.Label label6;

	private global::System.Windows.Forms.Label lblOperatorMeaning;

	private global::System.Windows.Forms.Label label8;

	private global::System.Windows.Forms.Button button2;

	private global::System.Windows.Forms.Button button3;

	private global::System.Windows.Forms.Button btnRemove;

	private global::System.Windows.Forms.Button btnDelSelected;

	private global::System.Windows.Forms.GroupBox groupBox2;
}
