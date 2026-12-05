using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LCLC_Functionality.My;
using LCLC_Functionality.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace LCLC_Functionality;

[DesignerGenerated]
public class frmNotification : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblNotifyMessage")]
	private Label _lblNotifyMessage;

	[AccessedThroughProperty("myTimer")]
	private Timer _myTimer;

	[AccessedThroughProperty("closeNotifyButton")]
	private PictureBox _closeNotifyButton;

	[AccessedThroughProperty("NotifyMsgIcon")]
	private PictureBox _NotifyMsgIcon;

	private bool IsLoading;

	private bool IsVisible;

	private bool IsClosing;

	private const int myNOTIFYFADE = 100;

	public int myNOTIFYSHOW;

	internal virtual Label lblNotifyMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNotifyMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNotifyMessage = value;
		}
	}

	internal virtual Timer myTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _myTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = myTimer_Tick;
			if (_myTimer != null)
			{
				_myTimer.Tick -= value2;
			}
			_myTimer = value;
			if (_myTimer != null)
			{
				_myTimer.Tick += value2;
			}
		}
	}

	internal virtual PictureBox closeNotifyButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _closeNotifyButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = closeNotifyButton_MouseLeave;
			MouseEventHandler value3 = closeNotifyButton_MouseUp;
			MouseEventHandler value4 = closeNotifyButton_MouseDown;
			EventHandler value5 = closeNotifyButton_MouseEnter;
			MouseEventHandler value6 = closeNotifyButton_Click;
			if (_closeNotifyButton != null)
			{
				_closeNotifyButton.MouseLeave -= value2;
				_closeNotifyButton.MouseUp -= value3;
				_closeNotifyButton.MouseDown -= value4;
				_closeNotifyButton.MouseEnter -= value5;
				_closeNotifyButton.MouseClick -= value6;
			}
			_closeNotifyButton = value;
			if (_closeNotifyButton != null)
			{
				_closeNotifyButton.MouseLeave += value2;
				_closeNotifyButton.MouseUp += value3;
				_closeNotifyButton.MouseDown += value4;
				_closeNotifyButton.MouseEnter += value5;
				_closeNotifyButton.MouseClick += value6;
			}
		}
	}

	internal virtual PictureBox NotifyMsgIcon
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyMsgIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NotifyMsgIcon = value;
		}
	}

	public frmNotification()
	{
		base.Load += frmNotification_Load;
		__ENCAddToList(this);
		IsLoading = true;
		IsVisible = false;
		IsClosing = false;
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
		this.components = new System.ComponentModel.Container();
		this.lblNotifyMessage = new System.Windows.Forms.Label();
		this.myTimer = new System.Windows.Forms.Timer(this.components);
		this.closeNotifyButton = new System.Windows.Forms.PictureBox();
		this.NotifyMsgIcon = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.closeNotifyButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.NotifyMsgIcon).BeginInit();
		this.SuspendLayout();
		this.lblNotifyMessage.BackColor = System.Drawing.Color.Transparent;
		this.lblNotifyMessage.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Label label = this.lblNotifyMessage;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.lblNotifyMessage.Name = "lblNotifyMessage";
		System.Windows.Forms.Label label2 = this.lblNotifyMessage;
		System.Drawing.Size size = new System.Drawing.Size(250, 125);
		label2.Size = size;
		this.lblNotifyMessage.TabIndex = 0;
		this.lblNotifyMessage.Text = "lblMessage";
		this.lblNotifyMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.closeNotifyButton.BackColor = System.Drawing.Color.Transparent;
		this.closeNotifyButton.BackgroundImage = LCLC_Functionality.My.Resources.Resources.Night_Close_Notify;
		this.closeNotifyButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.PictureBox pictureBox = this.closeNotifyButton;
		location = new System.Drawing.Point(230, 5);
		pictureBox.Location = location;
		this.closeNotifyButton.Name = "closeNotifyButton";
		System.Windows.Forms.PictureBox pictureBox2 = this.closeNotifyButton;
		size = new System.Drawing.Size(15, 15);
		pictureBox2.Size = size;
		this.closeNotifyButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.closeNotifyButton.TabIndex = 24;
		this.closeNotifyButton.TabStop = false;
		this.NotifyMsgIcon.BackColor = System.Drawing.Color.Transparent;
		this.NotifyMsgIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.NotifyMsgIcon.Image = LCLC_Functionality.My.Resources.Resources.iconError;
		System.Windows.Forms.PictureBox notifyMsgIcon = this.NotifyMsgIcon;
		location = new System.Drawing.Point(5, 5);
		notifyMsgIcon.Location = location;
		this.NotifyMsgIcon.Name = "NotifyMsgIcon";
		System.Windows.Forms.PictureBox notifyMsgIcon2 = this.NotifyMsgIcon;
		size = new System.Drawing.Size(32, 32);
		notifyMsgIcon2.Size = size;
		this.NotifyMsgIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.NotifyMsgIcon.TabIndex = 25;
		this.NotifyMsgIcon.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(250, 125);
		this.ClientSize = size;
		this.Controls.Add(this.NotifyMsgIcon);
		this.Controls.Add(this.closeNotifyButton);
		this.Controls.Add(this.lblNotifyMessage);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmNotification";
		this.Opacity = 0.0;
		this.ShowInTaskbar = false;
		this.TopMost = true;
		((System.ComponentModel.ISupportInitialize)this.closeNotifyButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this.NotifyMsgIcon).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmNotification_Load(object sender, EventArgs e)
	{
		checked
		{
			Left = SystemInformation.WorkingArea.Size.Width - Size.Width;
			Top = SystemInformation.WorkingArea.Size.Height - Size.Height;
			closeNotifyButton.BackgroundImage = MyProject.Forms.frmMain.myGraphics.Buttons.Notify;
			lblNotifyMessage.ForeColor = Color.White;
			myTimer.Enabled = true;
			myTimer.Interval = 100;
		}
	}

	private void myTimer_Tick(object sender, EventArgs e)
	{
		if (IsLoading)
		{
			FadeIn();
		}
		else if (IsVisible)
		{
			IsVisible = false;
			IsClosing = true;
			myTimer.Interval = 100;
		}
		else if (IsClosing)
		{
			FadeDown();
		}
	}

	private void FadeIn()
	{
		if (Opacity < 0.99)
		{
			Opacity += 0.05;
			Update();
		}
		else
		{
			IsLoading = false;
			IsVisible = true;
			myTimer.Interval = myNOTIFYSHOW;
		}
	}

	private void FadeDown()
	{
		if (Opacity > 0.01)
		{
			Opacity -= 0.05;
			Update();
		}
		else
		{
			Close();
		}
	}

	private void closeNotifyButton_Click(object sender, EventArgs e)
	{
		myTimer.Interval = 100;
		myTimer.Enabled = true;
		Close();
	}

	private void closeNotifyButton_MouseEnter(object sender, EventArgs e)
	{
		NewLateBinding.LateSet(sender, null, "image", new object[1] { Resources.Close_Notify_Hover }, null, null);
	}

	private void closeNotifyButton_MouseDown(object sender, EventArgs e)
	{
		NewLateBinding.LateSet(sender, null, "image", new object[1] { Resources.Close_Notify_Click }, null, null);
	}

	private void closeNotifyButton_MouseUp(object sender, EventArgs e)
	{
		NewLateBinding.LateSet(sender, null, "image", new object[1] { Resources.Close_Notify_Hover }, null, null);
	}

	private void closeNotifyButton_MouseLeave(object sender, EventArgs e)
	{
		NewLateBinding.LateSet(sender, null, "image", new object[1] { null }, null, null);
	}
}
