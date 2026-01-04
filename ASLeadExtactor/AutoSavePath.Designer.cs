public partial class AutoSavePath : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AutoSavePath));
		this.listViewAutosaveFolders = new global::System.Windows.Forms.ListView();
		this.labelSelectAutoSave = new global::System.Windows.Forms.Label();
		this.txtNewFolderName = new global::System.Windows.Forms.TextBox();
		this.btnOK = new global::System.Windows.Forms.Button();
		this.btnDelAutoSaveDir = new global::System.Windows.Forms.Button();
		this.btnAddNewdirecory = new global::System.Windows.Forms.Button();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.label1 = new global::System.Windows.Forms.Label();
		this.chkNeverShowAgain = new global::System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.listViewAutosaveFolders.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.listViewAutosaveFolders.BackColor = global::System.Drawing.Color.Azure;
		this.listViewAutosaveFolders.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.listViewAutosaveFolders.HideSelection = false;
		this.listViewAutosaveFolders.Location = new global::System.Drawing.Point(10, 119);
		this.listViewAutosaveFolders.Name = "listViewAutosaveFolders";
		this.listViewAutosaveFolders.Size = new global::System.Drawing.Size(577, 157);
		this.listViewAutosaveFolders.TabIndex = 43;
		this.listViewAutosaveFolders.UseCompatibleStateImageBehavior = false;
		this.listViewAutosaveFolders.SelectedIndexChanged += new global::System.EventHandler(this.listViewAutosaveFolders_SelectedIndexChanged);
		this.listViewAutosaveFolders.DoubleClick += new global::System.EventHandler(this.btnOK_Click);
		this.labelSelectAutoSave.AutoSize = true;
		this.labelSelectAutoSave.ForeColor = global::System.Drawing.Color.Blue;
		this.labelSelectAutoSave.Location = new global::System.Drawing.Point(11, 100);
		this.labelSelectAutoSave.Name = "labelSelectAutoSave";
		this.labelSelectAutoSave.Size = new global::System.Drawing.Size(160, 13);
		this.labelSelectAutoSave.TabIndex = 44;
		this.labelSelectAutoSave.Text = "Select Auto-save directory name";
		this.txtNewFolderName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtNewFolderName.Location = new global::System.Drawing.Point(10, 283);
		this.txtNewFolderName.Name = "txtNewFolderName";
		this.txtNewFolderName.Size = new global::System.Drawing.Size(370, 20);
		this.txtNewFolderName.TabIndex = 45;
		this.txtNewFolderName.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtNewFolderName_KeyPress);
		this.btnOK.AutoSize = true;
		this.btnOK.BackColor = global::System.Drawing.Color.FromArgb(213, 130, 227);
		this.btnOK.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnOK.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = global::System.Drawing.Color.Black;
		this.btnOK.Location = new global::System.Drawing.Point(386, 311);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new global::System.Drawing.Size(103, 29);
		this.btnOK.TabIndex = 46;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = false;
		this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
		this.btnDelAutoSaveDir.AutoSize = true;
		this.btnDelAutoSaveDir.BackColor = global::System.Drawing.SystemColors.Control;
		this.btnDelAutoSaveDir.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnDelAutoSaveDir.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnDelAutoSaveDir.ForeColor = global::System.Drawing.Color.Blue;
		this.btnDelAutoSaveDir.Location = new global::System.Drawing.Point(386, 88);
		this.btnDelAutoSaveDir.Name = "btnDelAutoSaveDir";
		this.btnDelAutoSaveDir.Size = new global::System.Drawing.Size(201, 29);
		this.btnDelAutoSaveDir.TabIndex = 48;
		this.btnDelAutoSaveDir.Text = "Delete Selected Directory";
		this.btnDelAutoSaveDir.UseVisualStyleBackColor = false;
		this.btnDelAutoSaveDir.Click += new global::System.EventHandler(this.btnDelAutoSaveDir_Click);
		this.btnAddNewdirecory.AutoSize = true;
		this.btnAddNewdirecory.BackColor = global::System.Drawing.SystemColors.Control;
		this.btnAddNewdirecory.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnAddNewdirecory.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddNewdirecory.ForeColor = global::System.Drawing.Color.Blue;
		this.btnAddNewdirecory.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
		this.btnAddNewdirecory.Location = new global::System.Drawing.Point(386, 278);
		this.btnAddNewdirecory.Name = "btnAddNewdirecory";
		this.btnAddNewdirecory.Size = new global::System.Drawing.Size(201, 29);
		this.btnAddNewdirecory.TabIndex = 49;
		this.btnAddNewdirecory.Text = "Add new directory";
		this.btnAddNewdirecory.UseVisualStyleBackColor = false;
		this.btnAddNewdirecory.Click += new global::System.EventHandler(this.btnAddNewdirecory_Click);
		this.btnCancel.AutoSize = true;
		this.btnCancel.BackColor = global::System.Drawing.Color.FromArgb(213, 130, 227);
		this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnCancel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = global::System.Drawing.Color.Black;
		this.btnCancel.Location = new global::System.Drawing.Point(495, 311);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(92, 29);
		this.btnCancel.TabIndex = 50;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = false;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.label1.Font = new global::System.Drawing.Font("Calibri", 11.25f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = global::System.Drawing.Color.Maroon;
		this.label1.Location = new global::System.Drawing.Point(10, 3);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(577, 80);
		this.label1.TabIndex = 51;
		this.label1.Text = componentResourceManager.GetString("label1.Text");
		this.chkNeverShowAgain.AutoSize = true;
		this.chkNeverShowAgain.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkNeverShowAgain.ForeColor = global::System.Drawing.Color.Maroon;
		this.chkNeverShowAgain.Location = new global::System.Drawing.Point(10, 315);
		this.chkNeverShowAgain.Name = "chkNeverShowAgain";
		this.chkNeverShowAgain.Size = new global::System.Drawing.Size(342, 19);
		this.chkNeverShowAgain.TabIndex = 52;
		this.chkNeverShowAgain.Text = "Never show again and use the detault auto-save directory";
		this.chkNeverShowAgain.UseVisualStyleBackColor = true;
		this.chkNeverShowAgain.CheckedChanged += new global::System.EventHandler(this.chkNeverShowAgain_CheckedChanged);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.AutoSize = true;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(593, 367);
		base.Controls.Add(this.chkNeverShowAgain);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnAddNewdirecory);
		base.Controls.Add(this.btnDelAutoSaveDir);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.txtNewFolderName);
		base.Controls.Add(this.labelSelectAutoSave);
		base.Controls.Add(this.listViewAutosaveFolders);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.MaximizeBox = false;
		base.Name = "AutoSavePath";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Auto Save Directories";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.ListView listViewAutosaveFolders;

	private global::System.Windows.Forms.Label labelSelectAutoSave;

	private global::System.Windows.Forms.TextBox txtNewFolderName;

	private global::System.Windows.Forms.Button btnOK;

	private global::System.Windows.Forms.Button btnDelAutoSaveDir;

	private global::System.Windows.Forms.Button btnAddNewdirecory;

	private global::System.Windows.Forms.Button btnCancel;

	private global::System.Windows.Forms.Label label1;

	private global::System.Windows.Forms.CheckBox chkNeverShowAgain;
}
