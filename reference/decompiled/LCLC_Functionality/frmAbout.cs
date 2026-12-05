using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LCLC_Functionality.My;
using LCLC_Functionality.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LCLC_Functionality;

[DesignerGenerated]
public sealed class frmAbout : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("LabelProductName")]
	private Label _LabelProductName;

	[AccessedThroughProperty("LabelVersion")]
	private Label _LabelVersion;

	[AccessedThroughProperty("LabelCopyright")]
	private Label _LabelCopyright;

	[AccessedThroughProperty("LabelCompanyName")]
	private Label _LabelCompanyName;

	[AccessedThroughProperty("CapRight")]
	private PictureBox _CapRight;

	[AccessedThroughProperty("CloseButton")]
	private PictureBox _CloseButton;

	[AccessedThroughProperty("CapLeft")]
	private PictureBox _CapLeft;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	private Point mouseOffset;

	private bool isMouseDown;

	internal virtual Label LabelProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelProductName = value;
		}
	}

	internal virtual Label LabelVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelVersion = value;
		}
	}

	internal virtual Label LabelCopyright
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelCopyright;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelCopyright = value;
		}
	}

	internal virtual Label LabelCompanyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelCompanyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelCompanyName = value;
		}
	}

	internal virtual PictureBox CapRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _CapRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CapRight = value;
		}
	}

	internal virtual PictureBox CloseButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _CloseButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = Buttons_Click;
			EventHandler value3 = Buttons_MouseLeave;
			MouseEventHandler value4 = Buttons_MouseDown;
			EventHandler value5 = Buttons_MouseEnter;
			if (_CloseButton != null)
			{
				_CloseButton.MouseClick -= value2;
				_CloseButton.MouseLeave -= value3;
				_CloseButton.MouseDown -= value4;
				_CloseButton.MouseEnter -= value5;
			}
			_CloseButton = value;
			if (_CloseButton != null)
			{
				_CloseButton.MouseClick += value2;
				_CloseButton.MouseLeave += value3;
				_CloseButton.MouseDown += value4;
				_CloseButton.MouseEnter += value5;
			}
		}
	}

	internal virtual PictureBox CapLeft
	{
		[DebuggerNonUserCode]
		get
		{
			return _CapLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CapLeft = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	public frmAbout()
	{
		base.MouseUp += frmAbout_MouseUp;
		base.MouseDown += frmAbout_MouseDown;
		base.Load += frmAbout_Load;
		base.MouseMove += frmAbout_MouseMove;
		__ENCAddToList(this);
		isMouseDown = false;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LCLC_Functionality.frmAbout));
		this.LabelProductName = new System.Windows.Forms.Label();
		this.LabelVersion = new System.Windows.Forms.Label();
		this.LabelCopyright = new System.Windows.Forms.Label();
		this.LabelCompanyName = new System.Windows.Forms.Label();
		this.CapRight = new System.Windows.Forms.PictureBox();
		this.CloseButton = new System.Windows.Forms.PictureBox();
		this.CapLeft = new System.Windows.Forms.PictureBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.CapRight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CloseButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CapLeft).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.LabelProductName.AutoSize = true;
		this.LabelProductName.BackColor = System.Drawing.SystemColors.Control;
		this.LabelProductName.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label labelProductName = this.LabelProductName;
		System.Drawing.Point location = new System.Drawing.Point(15, 40);
		labelProductName.Location = location;
		System.Windows.Forms.Label labelProductName2 = this.LabelProductName;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
		labelProductName2.Margin = margin;
		System.Windows.Forms.Label labelProductName3 = this.LabelProductName;
		System.Drawing.Size maximumSize = new System.Drawing.Size(0, 17);
		labelProductName3.MaximumSize = maximumSize;
		this.LabelProductName.Name = "LabelProductName";
		System.Windows.Forms.Label labelProductName4 = this.LabelProductName;
		maximumSize = new System.Drawing.Size(75, 13);
		labelProductName4.Size = maximumSize;
		this.LabelProductName.TabIndex = 1;
		this.LabelProductName.Text = "Product Name";
		this.LabelProductName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.LabelVersion.AutoSize = true;
		this.LabelVersion.BackColor = System.Drawing.SystemColors.Control;
		this.LabelVersion.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label labelVersion = this.LabelVersion;
		location = new System.Drawing.Point(15, 60);
		labelVersion.Location = location;
		System.Windows.Forms.Label labelVersion2 = this.LabelVersion;
		margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
		labelVersion2.Margin = margin;
		System.Windows.Forms.Label labelVersion3 = this.LabelVersion;
		maximumSize = new System.Drawing.Size(0, 17);
		labelVersion3.MaximumSize = maximumSize;
		this.LabelVersion.Name = "LabelVersion";
		System.Windows.Forms.Label labelVersion4 = this.LabelVersion;
		maximumSize = new System.Drawing.Size(42, 13);
		labelVersion4.Size = maximumSize;
		this.LabelVersion.TabIndex = 2;
		this.LabelVersion.Text = "Version";
		this.LabelVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.LabelCopyright.AutoSize = true;
		this.LabelCopyright.BackColor = System.Drawing.SystemColors.Control;
		this.LabelCopyright.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelCopyright = this.LabelCopyright;
		location = new System.Drawing.Point(15, 120);
		labelCopyright.Location = location;
		System.Windows.Forms.Label labelCopyright2 = this.LabelCopyright;
		margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
		labelCopyright2.Margin = margin;
		System.Windows.Forms.Label labelCopyright3 = this.LabelCopyright;
		maximumSize = new System.Drawing.Size(0, 17);
		labelCopyright3.MaximumSize = maximumSize;
		this.LabelCopyright.Name = "LabelCopyright";
		System.Windows.Forms.Label labelCopyright4 = this.LabelCopyright;
		maximumSize = new System.Drawing.Size(51, 13);
		labelCopyright4.Size = maximumSize;
		this.LabelCopyright.TabIndex = 3;
		this.LabelCopyright.Text = "Copyright";
		this.LabelCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.LabelCompanyName.AutoSize = true;
		this.LabelCompanyName.BackColor = System.Drawing.SystemColors.Control;
		this.LabelCompanyName.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelCompanyName = this.LabelCompanyName;
		location = new System.Drawing.Point(15, 100);
		labelCompanyName.Location = location;
		System.Windows.Forms.Label labelCompanyName2 = this.LabelCompanyName;
		margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
		labelCompanyName2.Margin = margin;
		System.Windows.Forms.Label labelCompanyName3 = this.LabelCompanyName;
		maximumSize = new System.Drawing.Size(0, 17);
		labelCompanyName3.MaximumSize = maximumSize;
		this.LabelCompanyName.Name = "LabelCompanyName";
		System.Windows.Forms.Label labelCompanyName4 = this.LabelCompanyName;
		maximumSize = new System.Drawing.Size(82, 13);
		labelCompanyName4.Size = maximumSize;
		this.LabelCompanyName.TabIndex = 4;
		this.LabelCompanyName.Text = "Company Name";
		this.LabelCompanyName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.CapRight.BackColor = System.Drawing.Color.Transparent;
		this.CapRight.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton_RightCap;
		this.CapRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.PictureBox capRight = this.CapRight;
		location = new System.Drawing.Point(261, -1);
		capRight.Location = location;
		this.CapRight.Name = "CapRight";
		System.Windows.Forms.PictureBox capRight2 = this.CapRight;
		maximumSize = new System.Drawing.Size(9, 16);
		capRight2.Size = maximumSize;
		this.CapRight.TabIndex = 8;
		this.CapRight.TabStop = false;
		this.CloseButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.CloseButton.BackColor = System.Drawing.Color.Transparent;
		this.CloseButton.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton;
		this.CloseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.PictureBox closeButton = this.CloseButton;
		location = new System.Drawing.Point(235, -1);
		closeButton.Location = location;
		this.CloseButton.Name = "CloseButton";
		System.Windows.Forms.PictureBox closeButton2 = this.CloseButton;
		maximumSize = new System.Drawing.Size(20, 16);
		closeButton2.Size = maximumSize;
		this.CloseButton.TabIndex = 7;
		this.CloseButton.TabStop = false;
		this.CapLeft.BackColor = System.Drawing.Color.Transparent;
		this.CapLeft.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_CloseButton_LeftCap;
		this.CapLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.PictureBox capLeft = this.CapLeft;
		location = new System.Drawing.Point(220, -1);
		capLeft.Location = location;
		this.CapLeft.Name = "CapLeft";
		System.Windows.Forms.PictureBox capLeft2 = this.CapLeft;
		maximumSize = new System.Drawing.Size(9, 16);
		capLeft2.Size = maximumSize;
		this.CapLeft.TabIndex = 6;
		this.CapLeft.TabStop = false;
		this.PictureBox1.BackColor = System.Drawing.Color.Transparent;
		this.PictureBox1.BackgroundImage = LCLC_Functionality.My.Resources.Resources.watermark_antec;
		this.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(191, 24);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		maximumSize = new System.Drawing.Size(106, 125);
		pictureBox2.Size = maximumSize;
		this.PictureBox1.TabIndex = 9;
		this.PictureBox1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		maximumSize = new System.Drawing.Size(300, 162);
		this.ClientSize = maximumSize;
		this.Controls.Add(this.CapRight);
		this.Controls.Add(this.CloseButton);
		this.Controls.Add(this.CapLeft);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.LabelCompanyName);
		this.Controls.Add(this.LabelCopyright);
		this.Controls.Add(this.LabelVersion);
		this.Controls.Add(this.LabelProductName);
		this.DoubleBuffered = true;
		this.ForeColor = System.Drawing.SystemColors.Control;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAbout";
		margin = new System.Windows.Forms.Padding(9);
		this.Padding = margin;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmAbout";
		this.TransparencyKey = System.Drawing.Color.FromArgb(255, 170, 170);
		((System.ComponentModel.ISupportInitialize)this.CapRight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CloseButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CapLeft).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAbout_MouseDown(object sender, MouseEventArgs e)
	{
		checked
		{
			if (e.Button == MouseButtons.Left)
			{
				int num = -e.X - SystemInformation.FrameBorderSize.Width;
				int num2 = -e.Y - SystemInformation.CaptionHeight - SystemInformation.FrameBorderSize.Height;
				ref Point reference = ref mouseOffset;
				reference = new Point(num, num2);
				isMouseDown = true;
			}
		}
	}

	private void frmAbout_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			if (isMouseDown)
			{
				Point mousePosition = Control.MousePosition;
				mousePosition.Offset(mouseOffset.X + 4, mouseOffset.Y + 30);
				Location = mousePosition;
			}
		}
	}

	private void frmAbout_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isMouseDown = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void frmAbout_Load(object sender, EventArgs e)
	{
		InitializeGraphics();
		InitializeLabels();
		BackgroundImage = MyProject.Forms.frmMain.myGraphics.FrameAbout;
		string arg = ((Operators.CompareString(MyProject.Application.Info.Title, "", TextCompare: false) == 0) ? Path.GetFileNameWithoutExtension(MyProject.Application.Info.AssemblyName) : MyProject.Application.Info.Title);
		Text = $"About {arg}";
		LabelProductName.Text = MyProject.Application.Info.ProductName;
		LabelVersion.Text = $"Version {MyProject.Application.Info.Version.ToString()}";
		LabelCopyright.Text = MyProject.Application.Info.Copyright;
		LabelCompanyName.Text = MyProject.Application.Info.CompanyName;
	}

	private void InitializeGraphics()
	{
		Point location = default(Point);
		frmAbout frmAbout2 = this;
		frmAbout2.BackgroundImageLayout = ImageLayout.Center;
		frmAbout2.BackgroundImage = MyProject.Forms.frmMain.myGraphics.FrameAbout;
		frmAbout2.FormBorderStyle = FormBorderStyle.None;
		frmAbout2.TransparencyKey = Color.FromArgb(-21846);
		frmAbout2.Height = 160;
		frmAbout2.Width = 300;
		frmAbout2 = null;
		location.X = 225;
		location.Y = 2;
		PictureBox capLeft = CapLeft;
		capLeft.BackgroundImage = MyProject.Forms.frmMain.myGraphics.Buttons.LeftCapTransparency;
		capLeft.Height = 20;
		capLeft.Location = location;
		checked
		{
			location.X += capLeft.Width - 1;
			capLeft = null;
			PictureBox closeButton = CloseButton;
			closeButton.BackgroundImage = MyProject.Forms.frmMain.myGraphics.Buttons.Close;
			closeButton.Height = 20;
			closeButton.Location = location;
			location.X += closeButton.Width - 1;
			closeButton = null;
			PictureBox capRight = CapRight;
			capRight.BackgroundImage = MyProject.Forms.frmMain.myGraphics.Buttons.RightCapTransparency;
			capRight.Height = 20;
			capRight.Location = location;
			capRight = null;
		}
	}

	private void InitializeLabels()
	{
		Font font = new Font("Verdana", 10f, FontStyle.Regular);
		Label labelCompanyName = LabelCompanyName;
		labelCompanyName.Font = font;
		labelCompanyName.ForeColor = MyProject.Forms.frmMain.myGraphics.ColorScheme.General.Text.Color;
		labelCompanyName.BackColor = Color.Transparent;
		labelCompanyName = null;
		Label labelCopyright = LabelCopyright;
		labelCopyright.Font = font;
		labelCopyright.ForeColor = MyProject.Forms.frmMain.myGraphics.ColorScheme.General.Text.Color;
		labelCopyright.BackColor = Color.Transparent;
		labelCopyright = null;
		Label labelProductName = LabelProductName;
		labelProductName.Font = font;
		labelProductName.ForeColor = MyProject.Forms.frmMain.myGraphics.ColorScheme.General.Text.Color;
		labelProductName.BackColor = Color.Transparent;
		labelProductName = null;
		Label labelVersion = LabelVersion;
		labelVersion.Font = font;
		labelVersion.ForeColor = MyProject.Forms.frmMain.myGraphics.ColorScheme.General.Text.Color;
		labelVersion.BackColor = Color.Transparent;
		labelVersion = null;
	}

	private void Buttons_Click(object sender, EventArgs e)
	{
		if (sender.Equals(CloseButton))
		{
			Close();
		}
	}

	private void Buttons_MouseEnter(object sender, EventArgs e)
	{
		CloseButton.Image = (Image)Interaction.IIf(sender.Equals(CloseButton), MyProject.Forms.frmMain.myGraphics.Buttons.Hover, null);
	}

	private void Buttons_MouseDown(object sender, EventArgs e)
	{
		CloseButton.Image = (Image)Interaction.IIf(sender.Equals(CloseButton), MyProject.Forms.frmMain.myGraphics.Buttons.ClickClose, MyProject.Forms.frmMain.myGraphics.Buttons.Hover);
	}

	private void Buttons_MouseLeave(object sender, EventArgs e)
	{
		CloseButton.Image = null;
	}
}
