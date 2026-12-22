using System; using System.Drawing; using System.Windows.Forms; using System.ComponentModel; namespace IRCAMThermalViewer {
public class MainGUI : Form {
private System.ComponentModel.IContainer components;
private System.Windows.Forms.ColorDialog GlobalColorDialog;
private System.Windows.Forms.ToolTip GlobalInfoToolTip;
private System.Windows.Forms.Panel LeftGUIPanel;
private System.Windows.Forms.Button ThermalCAMMenuButton;
private System.Windows.Forms.Panel TopLeftGUIPanel;
private System.Windows.Forms.Button LiveViewMenuButton;
private System.Windows.Forms.Panel MainViewTopPanel;
private System.Windows.Forms.Timer MainGUIUpdateTimer;
private System.Windows.Forms.RichTextBox GUIInfoTextArea;
private System.Windows.Forms.Panel MainMenuButtonsPanel;
private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
private System.Windows.Forms.SplitContainer splitContainer1;
private System.ComponentModel.BackgroundWorker SecondaryProcessingThread;
private System.ComponentModel.BackgroundWorker VideoStreamThread;
private void MainGUI_FormClosing(object sender, FormClosingEventArgs e) {}
private void VideoStreamThread_DoWork(object sender, DoWorkEventArgs e) {}
private void MainGUIUpdateTimer_Tick(object sender, EventArgs e) {}
private void MainGUI_Shown(object sender, EventArgs e) {}
private void MainGUI_KeyPress(object sender, KeyPressEventArgs e) {}
private void ThermalCAMMenuButton_Click(object sender, EventArgs e) {}
private void LiveViewMenuButton_Click(object sender, EventArgs e) {}
private void SecondaryProcessingThread_DoWork(object sender, DoWorkEventArgs e) {}
private void InitializeComponent() {
				this.components = (new System.ComponentModel.Container());
				System.ComponentModel.ComponentResourceManager resources = (new System.ComponentModel.ComponentResourceManager(typeof(MainGUI)));
				this.splitContainer1 = (new System.Windows.Forms.SplitContainer());
				this.MainViewTopPanel = (new System.Windows.Forms.Panel());
				this.GUIInfoTextArea = (new System.Windows.Forms.RichTextBox());
				this.VideoStreamThread = (new System.ComponentModel.BackgroundWorker());
				this.GlobalColorDialog = (new System.Windows.Forms.ColorDialog());
				this.GlobalInfoToolTip = (new System.Windows.Forms.ToolTip(this.components));
				this.MainGUIUpdateTimer = (new System.Windows.Forms.Timer(this.components));
				this.LeftGUIPanel = (new System.Windows.Forms.Panel());
				this.MainMenuButtonsPanel = (new System.Windows.Forms.Panel());
				this.tableLayoutPanel1 = (new System.Windows.Forms.TableLayoutPanel());
				this.ThermalCAMMenuButton = (new System.Windows.Forms.Button());
				this.TopLeftGUIPanel = (new System.Windows.Forms.Panel());
				this.LiveViewMenuButton = (new System.Windows.Forms.Button());
				this.SecondaryProcessingThread = (new System.ComponentModel.BackgroundWorker());
				((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
				this.splitContainer1.Panel1.SuspendLayout();
				this.splitContainer1.Panel2.SuspendLayout();
				this.splitContainer1.SuspendLayout();
				this.LeftGUIPanel.SuspendLayout();
				this.MainMenuButtonsPanel.SuspendLayout();
				this.tableLayoutPanel1.SuspendLayout();
				this.SuspendLayout();
				
				
				
				resources.ApplyResources(this.splitContainer1, "splitContainer1");
				this.splitContainer1.Name = "splitContainer1";
				
				
				
				this.splitContainer1.Panel1.Controls.Add(this.MainViewTopPanel);
				
				
				
				this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(35,
					35, 35);
				this.splitContainer1.Panel2.Controls.Add(this.GUIInfoTextArea);
				resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
				
				
				
				this.MainViewTopPanel.BackColor = System.Drawing.Color.FromArgb(35, 35,
					35);
				resources.ApplyResources(this.MainViewTopPanel, "MainViewTopPanel");
				this.MainViewTopPanel.Name = "MainViewTopPanel";
				
				
				
				this.GUIInfoTextArea.BackColor = System.Drawing.Color.FromArgb(35, 35,
					35);
				this.GUIInfoTextArea.BorderStyle = System.Windows.Forms.BorderStyle.None;
				this.GUIInfoTextArea.DetectUrls = false;
				resources.ApplyResources(this.GUIInfoTextArea, "GUIInfoTextArea");
				this.GUIInfoTextArea.ForeColor = System.Drawing.Color.White;
				this.GUIInfoTextArea.HideSelection = false;
				this.GUIInfoTextArea.Name = "GUIInfoTextArea";
				
				
				
				this.VideoStreamThread.WorkerReportsProgress = true;
				this.VideoStreamThread.WorkerSupportsCancellation = true;
				this.VideoStreamThread.DoWork += this.VideoStreamThread_DoWork;
				
				
				
				this.GlobalColorDialog.FullOpen = true;
				
				
				
				this.GlobalInfoToolTip.AutomaticDelay = 1000;
				this.GlobalInfoToolTip.AutoPopDelay = 5000;
				this.GlobalInfoToolTip.InitialDelay = 500;
				this.GlobalInfoToolTip.ReshowDelay = 200;
				this.GlobalInfoToolTip.ToolTipTitle = "Information:";
				this.GlobalInfoToolTip.UseAnimation = false;
				this.GlobalInfoToolTip.UseFading = false;
				
				
				
				this.MainGUIUpdateTimer.Interval = 5;
				this.MainGUIUpdateTimer.Tick += this.MainGUIUpdateTimer_Tick;
				
				
				
				this.LeftGUIPanel.BackColor = System.Drawing.Color.FromArgb(32, 32,
					32);
				this.LeftGUIPanel.Controls.Add(this.MainMenuButtonsPanel);
				resources.ApplyResources(this.LeftGUIPanel, "LeftGUIPanel");
				this.LeftGUIPanel.Name = "LeftGUIPanel";
				
				
				
				this.MainMenuButtonsPanel.Controls.Add(this.tableLayoutPanel1);
				resources.ApplyResources(this.MainMenuButtonsPanel, "MainMenuButtonsPanel");
this.MainMenuButtonsPanel.Size=new Size(184, 288);
this.MainMenuButtonsPanel.TabIndex=14;
				this.MainMenuButtonsPanel.Name = "MainMenuButtonsPanel";
				
				
				
				this.tableLayoutPanel1.ColumnCount = 1;
    this.tableLayoutPanel1.RowCount = 3;
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f));
    for(int i=0;i<3;i++) this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 1f));
    this.tableLayoutPanel1.Dock=DockStyle.Fill;
    this.tableLayoutPanel1.Margin=Padding.Empty;
    this.tableLayoutPanel1.Size=new Size(184, 288);
    this.tableLayoutPanel1.TabIndex=15;
				this.tableLayoutPanel1.Controls.Add(this.TopLeftGUIPanel, 0, 0);
				this.tableLayoutPanel1.Controls.Add(this.LiveViewMenuButton, 0, 1);
				this.tableLayoutPanel1.Controls.Add(this.ThermalCAMMenuButton, 0, 2);
				this.tableLayoutPanel1.Name = "tableLayoutPanel1";
				
				
				
				resources.ApplyResources(this.ThermalCAMMenuButton, "ThermalCAMMenuButton");
this.ThermalCAMMenuButton.Size=new Size(184, 96);
this.ThermalCAMMenuButton.TabIndex=2;
				this.ThermalCAMMenuButton.BackColor = System.Drawing.Color.Transparent;
				this.ThermalCAMMenuButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(35,
					35, 35);
				this.ThermalCAMMenuButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(70,
					70, 70);
				this.ThermalCAMMenuButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50,
					50, 50);
				this.ThermalCAMMenuButton.ForeColor = System.Drawing.Color.White;
				this.ThermalCAMMenuButton.Name = "ThermalCAMMenuButton";
				this.ThermalCAMMenuButton.UseVisualStyleBackColor = false;
				this.ThermalCAMMenuButton.Click += this.ThermalCAMMenuButton_Click;
				
				
				
				this.TopLeftGUIPanel.BackColor = System.Drawing.Color.Transparent;
				resources.ApplyResources(this.TopLeftGUIPanel, "TopLeftGUIPanel");
				this.TopLeftGUIPanel.Name = "TopLeftGUIPanel";
				
				
				
				resources.ApplyResources(this.LiveViewMenuButton, "LiveViewMenuButton");
this.LiveViewMenuButton.Size=new Size(184, 96);
this.LiveViewMenuButton.TabIndex=1;
				this.LiveViewMenuButton.BackColor = System.Drawing.Color.Transparent;
				this.LiveViewMenuButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(35,
					35, 35);
				this.LiveViewMenuButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(70,
					70, 70);
				this.LiveViewMenuButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50,
					50, 50);
				this.LiveViewMenuButton.ForeColor = System.Drawing.Color.White;
				this.LiveViewMenuButton.Name = "LiveViewMenuButton";
				this.LiveViewMenuButton.UseVisualStyleBackColor = false;
				this.LiveViewMenuButton.Click += this.LiveViewMenuButton_Click;
				
				
				
				this.SecondaryProcessingThread.WorkerReportsProgress = true;
				this.SecondaryProcessingThread.WorkerSupportsCancellation = true;
				this.SecondaryProcessingThread.DoWork += this.SecondaryProcessingThread_DoWork;
				
				
				
				resources.ApplyResources(this, "$this");
				this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
				this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
				this.BackColor = System.Drawing.Color.Black;
				this.Controls.Add(this.splitContainer1);
				this.Controls.Add(this.LeftGUIPanel);
				this.KeyPreview = true;
				this.Name = "MainGUI";
				this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
				this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
				this.FormClosing += this.MainGUI_FormClosing;
				this.Shown += this.MainGUI_Shown;
				this.KeyPress += this.MainGUI_KeyPress;
				this.splitContainer1.Panel1.ResumeLayout(false);
				this.splitContainer1.Panel2.ResumeLayout(false);
				((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
				this.splitContainer1.ResumeLayout(false);
				this.LeftGUIPanel.ResumeLayout(false);
				this.MainMenuButtonsPanel.ResumeLayout(false);
				this.tableLayoutPanel1.ResumeLayout(false);
				this.ResumeLayout(false);

			}

	}
public class LiveViewTools : Form {
private System.ComponentModel.IContainer components;
private System.Windows.Forms.Button TempUnitKButton;
private System.Windows.Forms.Button SnapshotButton;
private System.Windows.Forms.Button TempUnitFButton;
private System.Windows.Forms.Button RecordButton;
private System.Windows.Forms.Button TempUnitCButton;
private System.Windows.Forms.Button FixedAspectRatioButton;
private System.Windows.Forms.Button ImageSharpButton;
private System.Windows.Forms.Button EnhancedResButton;
private System.Windows.Forms.Button LiveViewRunStopButton;
private System.Windows.Forms.Button CalibrateCameraButton;
private System.Windows.Forms.Button TempRangeButton;
private System.Windows.Forms.Button ShowLineHistButton;
private System.Windows.Forms.Button AddTempSpecLineButton;
private System.Windows.Forms.Button MinTempTrackButton;
private System.Windows.Forms.Button MaxTempTrackButton;
private System.Windows.Forms.Button AddTempMeasButton;
private System.Windows.Forms.Button CenterTempTrackButton;
private System.Windows.Forms.Button DualColorPaletteButton;
private System.Windows.Forms.Button CursorTempTrackButton;
private System.Windows.Forms.Button AddROIMeasButton;
private System.Windows.Forms.Label label1;
private System.Windows.Forms.ComboBox ColorPaletteComboBox;
private System.Windows.Forms.ComboBox DualColorPaletteComboBox;
private System.Windows.Forms.ComboBox ColorBarBackPaletteComboBox;
private System.Windows.Forms.ToolTip LiveViewTooTips;
private System.Windows.Forms.Button RecordingButton;
private System.Windows.Forms.Button SaveTempFrameDataButton;
private System.Windows.Forms.Button UltraResolutionButton;
private System.Windows.Forms.Button PeriodicTimerTriggerButton;
private void RecordButton_Click(object sender, EventArgs e) {}
private void CalibrateCameraButton_Click(object sender, EventArgs e) {}
private void LiveViewRunStopButton_Click(object sender, EventArgs e) {}
private void EnhancedResButton_Click(object sender, EventArgs e) {}
private void LiveViewTools_FormClosing(object sender, FormClosingEventArgs e) {}
private void CenterTempTrackButton_Click(object sender, EventArgs e) {}
private void MinTempTrackButton_Click(object sender, EventArgs e) {}
private void ColorBarBackPaletteComboBox_SelectedIndexChanged(object sender, EventArgs e) {}
private void RecordingButton_Click(object sender, EventArgs e) {}
private void LiveViewTools_Shown(object sender, EventArgs e) {}
private void ColorPaletteComboBox_SelectedIndexChanged(object sender, EventArgs e) {}
private void FixedAspectRatioButton_Click(object sender, EventArgs e) {}
private void TempUnitCButton_Click(object sender, EventArgs e) {}
private void CursorTempTrackButton_Click(object sender, EventArgs e) {}
private void SnapshotButton_Click(object sender, EventArgs e) {}
private void ImageSharpButton_Click(object sender, EventArgs e) {}
private void UltraResolutionButton_Click(object sender, EventArgs e) {}
private void DualColorPaletteComboBox_SelectedIndexChanged(object sender, EventArgs e) {}
private void MaxTempTrackButton_Click(object sender, EventArgs e) {}
private void InitializeComponent()
		{
			this.components = (new System.ComponentModel.Container());
			System.ComponentModel.ComponentResourceManager resources = (new System.ComponentModel.ComponentResourceManager(typeof(LiveViewTools)));
			this.TempUnitKButton = (new System.Windows.Forms.Button());
			this.SnapshotButton = (new System.Windows.Forms.Button());
			this.TempUnitFButton = (new System.Windows.Forms.Button());
			this.RecordButton = (new System.Windows.Forms.Button());
			this.TempUnitCButton = (new System.Windows.Forms.Button());
			this.FixedAspectRatioButton = (new System.Windows.Forms.Button());
			this.ImageSharpButton = (new System.Windows.Forms.Button());
			this.EnhancedResButton = (new System.Windows.Forms.Button());
			this.LiveViewRunStopButton = (new System.Windows.Forms.Button());
			this.CalibrateCameraButton = (new System.Windows.Forms.Button());
			this.TempRangeButton = (new System.Windows.Forms.Button());
			this.ShowLineHistButton = (new System.Windows.Forms.Button());
			this.AddTempSpecLineButton = (new System.Windows.Forms.Button());
			this.MinTempTrackButton = (new System.Windows.Forms.Button());
			this.MaxTempTrackButton = (new System.Windows.Forms.Button());
			this.AddTempMeasButton = (new System.Windows.Forms.Button());
			this.CenterTempTrackButton = (new System.Windows.Forms.Button());
			this.DualColorPaletteButton = (new System.Windows.Forms.Button());
			this.CursorTempTrackButton = (new System.Windows.Forms.Button());
			this.AddROIMeasButton = (new System.Windows.Forms.Button());
			this.label1 = (new System.Windows.Forms.Label());
			this.ColorPaletteComboBox = (new System.Windows.Forms.ComboBox());
			this.DualColorPaletteComboBox = (new System.Windows.Forms.ComboBox());
			this.ColorBarBackPaletteComboBox = (new System.Windows.Forms.ComboBox());
			this.LiveViewTooTips = (new System.Windows.Forms.ToolTip(this.components));
			this.RecordingButton = (new System.Windows.Forms.Button());
			this.SaveTempFrameDataButton = (new System.Windows.Forms.Button());
			this.UltraResolutionButton = (new System.Windows.Forms.Button());
			this.PeriodicTimerTriggerButton = (new System.Windows.Forms.Button());
			this.SuspendLayout();
			
			
			this.components.Add(this.SaveTempFrameDataButton);
			this.SaveTempFrameDataButton.Enabled = false;
			this.components.Add(this.TempUnitKButton);
			this.TempUnitKButton.Tag = "3";
			this.components.Add(this.TempUnitFButton);
			this.TempUnitFButton.Tag = "2";
			this.components.Add(this.TempRangeButton);
			this.TempRangeButton.Enabled = false;
			this.components.Add(this.ShowLineHistButton);
			this.ShowLineHistButton.Enabled = false;
			this.components.Add(this.AddTempSpecLineButton);
			this.AddTempSpecLineButton.Enabled = false;
			this.components.Add(this.AddTempMeasButton);
			this.AddTempMeasButton.Enabled = false;
			this.components.Add(this.AddROIMeasButton);
			this.AddROIMeasButton.Enabled = false;
			this.components.Add(this.DualColorPaletteButton);
			this.DualColorPaletteButton.Enabled = false;
			this.components.Add(this.PeriodicTimerTriggerButton);
			this.PeriodicTimerTriggerButton.Enabled = false;
			this.components.Add(this.DualColorPaletteComboBox);
			this.DualColorPaletteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.DualColorPaletteComboBox.SelectedIndexChanged += this.DualColorPaletteComboBox_SelectedIndexChanged;
			this.components.Add(this.ColorBarBackPaletteComboBox);
			this.ColorBarBackPaletteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.ColorBarBackPaletteComboBox.SelectedIndexChanged += this.ColorBarBackPaletteComboBox_SelectedIndexChanged;
			
			
			
			this.SnapshotButton.BackColor = System.Drawing.Color.FromArgb(40, 40,
				40);
			this.SnapshotButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.SnapshotButton.Enabled = false;
			this.SnapshotButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.SnapshotButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.SnapshotButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.SnapshotButton.ForeColor = System.Drawing.Color.White;
			this.SnapshotButton.Image = ((System.Drawing.Image)(resources.GetObject("SnapshotButton.Image")));
			this.SnapshotButton.Location = new System.Drawing.Point(9, 387);
			this.SnapshotButton.Name = "SnapshotButton";
			this.SnapshotButton.Size = new System.Drawing.Size(134, 48);
			this.SnapshotButton.TabIndex = 13;
			this.SnapshotButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.SnapshotButton, "Take Live View\r\nSnapshot\r\nHotKey: S");
			this.SnapshotButton.UseVisualStyleBackColor = false;
			this.SnapshotButton.Click += this.SnapshotButton_Click;
			
			
			
			this.RecordButton.BackColor = System.Drawing.Color.FromArgb(40, 40,
				40);
			this.RecordButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.RecordButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.RecordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.RecordButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.RecordButton.ForeColor = System.Drawing.Color.White;
			this.RecordButton.Image = ((System.Drawing.Image)(resources.GetObject("RecordButton.Image")));
			this.RecordButton.Location = new System.Drawing.Point(9, 441);
			this.RecordButton.Name = "RecordButton";
			this.RecordButton.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.RecordButton.Size = new System.Drawing.Size(64, 48);
			this.RecordButton.TabIndex = 14;
			this.RecordButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.RecordButton, "Open Screen Capture Tool\r\nHotKey: V");
			this.RecordButton.UseVisualStyleBackColor = false;
			this.RecordButton.Click += this.RecordButton_Click;
			
			
			
			this.TempUnitCButton.BackColor = System.Drawing.Color.FromArgb(40, 40,
				40);
			this.TempUnitCButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.TempUnitCButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.TempUnitCButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.TempUnitCButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.TempUnitCButton.ForeColor = System.Drawing.Color.White;
			this.TempUnitCButton.Image = ((System.Drawing.Image)(resources.GetObject("TempUnitCButton.Image")));
			this.TempUnitCButton.Location = new System.Drawing.Point(79, 117);
			this.TempUnitCButton.Name = "TempUnitCButton";
			this.TempUnitCButton.Size = new System.Drawing.Size(64, 48);
			this.TempUnitCButton.TabIndex = 4;
			this.TempUnitCButton.Tag = "1";
			this.TempUnitCButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.TempUnitCButton, "Change Temperature Unit: Celsius\r\nHotKey: C");
			this.TempUnitCButton.UseVisualStyleBackColor = false;
			this.TempUnitCButton.Click += this.TempUnitCButton_Click;
			
			
			
			this.FixedAspectRatioButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.FixedAspectRatioButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.FixedAspectRatioButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.FixedAspectRatioButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.FixedAspectRatioButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.FixedAspectRatioButton.ForeColor = System.Drawing.Color.White;
			this.FixedAspectRatioButton.Image = ((System.Drawing.Image)(resources.GetObject("FixedAspectRatioButton.Image")));
			this.FixedAspectRatioButton.Location = new System.Drawing.Point(79, 279);
			this.FixedAspectRatioButton.Name = "FixedAspectRatioButton";
			this.FixedAspectRatioButton.Size = new System.Drawing.Size(64, 48);
			this.FixedAspectRatioButton.TabIndex = 10;
			this.FixedAspectRatioButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.FixedAspectRatioButton, "Toggle Live View \r\nFixed Aspect Ratio\r\nHotKey: A\r\n");
			this.FixedAspectRatioButton.UseVisualStyleBackColor = false;
			this.FixedAspectRatioButton.Click += this.FixedAspectRatioButton_Click;
			
			
			
			this.ImageSharpButton.BackColor = System.Drawing.Color.FromArgb(40, 40,
				40);
			this.ImageSharpButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.ImageSharpButton.Enabled = false;
			this.ImageSharpButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 40, 40);
			this.ImageSharpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.ImageSharpButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.ImageSharpButton.ForeColor = System.Drawing.Color.White;
			this.ImageSharpButton.Image = ((System.Drawing.Image)(resources.GetObject("ImageSharpButton.Image")));
			this.ImageSharpButton.Location = new System.Drawing.Point(9, 279);
			this.ImageSharpButton.Name = "ImageSharpButton";
			this.ImageSharpButton.Size = new System.Drawing.Size(64, 48);
			this.ImageSharpButton.TabIndex = 9;
			this.ImageSharpButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.ImageSharpButton, "Toggle Live View \r\nImage Sharpening\r\nHotKey: Y");
			this.ImageSharpButton.UseVisualStyleBackColor = false;
			this.ImageSharpButton.Click += this.ImageSharpButton_Click;
			
			
			
			this.EnhancedResButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.EnhancedResButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.EnhancedResButton.Enabled = false;
			this.EnhancedResButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.EnhancedResButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.EnhancedResButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.EnhancedResButton.ForeColor = System.Drawing.Color.White;
			this.EnhancedResButton.Image = ((System.Drawing.Image)(resources.GetObject("EnhancedResButton.Image")));
			this.EnhancedResButton.Location = new System.Drawing.Point(9, 333);
			this.EnhancedResButton.Name = "EnhancedResButton";
			this.EnhancedResButton.Size = new System.Drawing.Size(64, 48);
			this.EnhancedResButton.TabIndex = 11;
			this.EnhancedResButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.EnhancedResButton, "Toggle Enhanced \r\nResolution Mode\r\nHotKey: X");
			this.EnhancedResButton.UseVisualStyleBackColor = false;
			this.EnhancedResButton.Click += this.EnhancedResButton_Click;
			
			
			
			this.LiveViewRunStopButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.LiveViewRunStopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.LiveViewRunStopButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.LiveViewRunStopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.LiveViewRunStopButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.LiveViewRunStopButton.ForeColor = System.Drawing.Color.White;
			this.LiveViewRunStopButton.Image = ((System.Drawing.Image)(resources.GetObject("LiveViewRunStopButton.Image")));
			this.LiveViewRunStopButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.LiveViewRunStopButton.Location = new System.Drawing.Point(9, 12);
			this.LiveViewRunStopButton.Name = "LiveViewRunStopButton";
			this.LiveViewRunStopButton.Size = new System.Drawing.Size(134, 48);
			this.LiveViewRunStopButton.TabIndex = 0;
			this.LiveViewRunStopButton.Text = "  Live View\r\n  Run/Stop";
			this.LiveViewRunStopButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.LiveViewRunStopButton, "Live Vew Run/Stop\r\nRun/Stop HotKey: H\r\nSingle Trigger HotKey: O");
			this.LiveViewRunStopButton.UseVisualStyleBackColor = false;
			this.LiveViewRunStopButton.Click += this.LiveViewRunStopButton_Click;
			
			
			
			this.CalibrateCameraButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.CalibrateCameraButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.CalibrateCameraButton.Enabled = false;
			this.CalibrateCameraButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.CalibrateCameraButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.CalibrateCameraButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.CalibrateCameraButton.ForeColor = System.Drawing.Color.White;
			this.CalibrateCameraButton.Image = ((System.Drawing.Image)(resources.GetObject("CalibrateCameraButton.Image")));
			this.CalibrateCameraButton.Location = new System.Drawing.Point(9, 117);
			this.CalibrateCameraButton.Name = "CalibrateCameraButton";
			this.CalibrateCameraButton.Size = new System.Drawing.Size(134, 48);
			this.CalibrateCameraButton.TabIndex = 3;
			this.LiveViewTooTips.SetToolTip(this.CalibrateCameraButton, "Calibrate Camera\r\nHotKey: Q");
			this.CalibrateCameraButton.UseVisualStyleBackColor = false;
			this.CalibrateCameraButton.Click += this.CalibrateCameraButton_Click;
			
			
			
			this.MinTempTrackButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.MinTempTrackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.MinTempTrackButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.MinTempTrackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.MinTempTrackButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.MinTempTrackButton.ForeColor = System.Drawing.Color.White;
			this.MinTempTrackButton.Image = ((System.Drawing.Image)(resources.GetObject("MinTempTrackButton.Image")));
			this.MinTempTrackButton.Location = new System.Drawing.Point(79, 171);
			this.MinTempTrackButton.Name = "MinTempTrackButton";
			this.MinTempTrackButton.Size = new System.Drawing.Size(64, 48);
			this.MinTempTrackButton.TabIndex = 6;
			this.MinTempTrackButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.MinTempTrackButton, "Track Minimum Temperature\r\nHotKey: 2\r\n");
			this.MinTempTrackButton.UseVisualStyleBackColor = false;
			this.MinTempTrackButton.Click += this.MinTempTrackButton_Click;
			
			
			
			this.MaxTempTrackButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.MaxTempTrackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.MaxTempTrackButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.MaxTempTrackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.MaxTempTrackButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.MaxTempTrackButton.ForeColor = System.Drawing.Color.White;
			this.MaxTempTrackButton.Image = ((System.Drawing.Image)(resources.GetObject("MaxTempTrackButton.Image")));
			this.MaxTempTrackButton.Location = new System.Drawing.Point(9, 171);
			this.MaxTempTrackButton.Name = "MaxTempTrackButton";
			this.MaxTempTrackButton.Size = new System.Drawing.Size(64, 48);
			this.MaxTempTrackButton.TabIndex = 5;
			this.MaxTempTrackButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.MaxTempTrackButton, "Track Maximum Temperature\r\nHotKey: 1");
			this.MaxTempTrackButton.UseVisualStyleBackColor = false;
			this.MaxTempTrackButton.Click += this.MaxTempTrackButton_Click;
			
			
			
			this.CenterTempTrackButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.CenterTempTrackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.CenterTempTrackButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.CenterTempTrackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.CenterTempTrackButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.CenterTempTrackButton.ForeColor = System.Drawing.Color.White;
			this.CenterTempTrackButton.Image = ((System.Drawing.Image)(resources.GetObject("CenterTempTrackButton.Image")));
			this.CenterTempTrackButton.Location = new System.Drawing.Point(9, 225);
			this.CenterTempTrackButton.Name = "CenterTempTrackButton";
			this.CenterTempTrackButton.Size = new System.Drawing.Size(64, 48);
			this.CenterTempTrackButton.TabIndex = 7;
			this.CenterTempTrackButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.CenterTempTrackButton, "Track Center Temperature\r\nHotKey: 3");
			this.CenterTempTrackButton.UseVisualStyleBackColor = false;
			this.CenterTempTrackButton.Click += this.CenterTempTrackButton_Click;
			
			
			
			this.CursorTempTrackButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.CursorTempTrackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.CursorTempTrackButton.Enabled = false;
			this.CursorTempTrackButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.CursorTempTrackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.CursorTempTrackButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.CursorTempTrackButton.ForeColor = System.Drawing.Color.White;
			this.CursorTempTrackButton.Image = ((System.Drawing.Image)(resources.GetObject("CursorTempTrackButton.Image")));
			this.CursorTempTrackButton.Location = new System.Drawing.Point(79, 225);
			this.CursorTempTrackButton.Name = "CursorTempTrackButton";
			this.CursorTempTrackButton.Size = new System.Drawing.Size(64, 48);
			this.CursorTempTrackButton.TabIndex = 8;
			this.CursorTempTrackButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.CursorTempTrackButton, "Track Mouse Cursor \r\nTemperature\r\nHotKey: 8");
			this.CursorTempTrackButton.UseVisualStyleBackColor = false;
			this.CursorTempTrackButton.Click += this.CursorTempTrackButton_Click;
			
			
			
			this.label1.AutoSize = true;
			this.label1.Font = (new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(9, 66);
			this.label1.Margin = new System.Windows.Forms.Padding(0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(109, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Live Color Palette:";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			
			
			
			this.ColorPaletteComboBox.BackColor = System.Drawing.Color.FromArgb(35,
				35, 35);
			this.ColorPaletteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.ColorPaletteComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.ColorPaletteComboBox.Font = (new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold));
			this.ColorPaletteComboBox.ForeColor = System.Drawing.Color.White;
			this.ColorPaletteComboBox.FormattingEnabled = true;
			this.ColorPaletteComboBox.Location = new System.Drawing.Point(9, 81);
			this.ColorPaletteComboBox.Margin = new System.Windows.Forms.Padding(0);
			this.ColorPaletteComboBox.Name = "ColorPaletteComboBox";
			this.ColorPaletteComboBox.Size = new System.Drawing.Size(134, 24);
			this.ColorPaletteComboBox.TabIndex = 2;
			this.ColorPaletteComboBox.SelectedIndexChanged += this.ColorPaletteComboBox_SelectedIndexChanged;
			
			
			
			this.LiveViewTooTips.AutomaticDelay = 100;
			this.LiveViewTooTips.AutoPopDelay = 5000;
			this.LiveViewTooTips.BackColor = System.Drawing.Color.FromArgb(50, 50,
				50);
			this.LiveViewTooTips.ForeColor = System.Drawing.Color.White;
			this.LiveViewTooTips.InitialDelay = 100;
			this.LiveViewTooTips.ReshowDelay = 20;
			
			
			
			this.RecordingButton.BackColor = System.Drawing.Color.FromArgb(40, 40,
				40);
			this.RecordingButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.RecordingButton.Enabled = false;
			this.RecordingButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.RecordingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.RecordingButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.RecordingButton.ForeColor = System.Drawing.Color.White;
			this.RecordingButton.Image = ((System.Drawing.Image)(resources.GetObject("RecordingButton.Image")));
			this.RecordingButton.Location = new System.Drawing.Point(9, 441);
			this.RecordingButton.Name = "RecordingButton";
			this.RecordingButton.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.RecordingButton.Size = new System.Drawing.Size(134, 48);
			this.RecordingButton.TabIndex = 15;
			this.RecordingButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.RecordingButton, "Record Live View Data\r\nFor Post-Analysis.\r\nClick To Toggle Start/Stop");
			this.RecordingButton.UseVisualStyleBackColor = false;
			this.RecordingButton.Click += this.RecordingButton_Click;
			
			
			
			this.UltraResolutionButton.BackColor = System.Drawing.Color.FromArgb(40,
				40, 40);
			this.UltraResolutionButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.UltraResolutionButton.Enabled = false;
			this.UltraResolutionButton.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
			this.UltraResolutionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.UltraResolutionButton.Font = (new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold));
			this.UltraResolutionButton.ForeColor = System.Drawing.Color.White;
			this.UltraResolutionButton.Image = ((System.Drawing.Image)(resources.GetObject("UltraResolutionButton.Image")));
			this.UltraResolutionButton.Location = new System.Drawing.Point(79, 333);
			this.UltraResolutionButton.Name = "UltraResolutionButton";
			this.UltraResolutionButton.Size = new System.Drawing.Size(64, 48);
			this.UltraResolutionButton.TabIndex = 12;
			this.UltraResolutionButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.LiveViewTooTips.SetToolTip(this.UltraResolutionButton, "Toggle Ultra \r\nResolution Mode\r\nHotKey: U");
			this.UltraResolutionButton.UseVisualStyleBackColor = false;
			this.UltraResolutionButton.Click += this.UltraResolutionButton_Click;
			
			
			
			this.AutoScaleDimensions = new System.Drawing.SizeF(6, 13);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35,
				35);
			this.ClientSize = new System.Drawing.Size(151, 501);
			this.Controls.Add(this.UltraResolutionButton);
			this.Controls.Add(this.RecordingButton);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.ColorPaletteComboBox);
			this.Controls.Add(this.MinTempTrackButton);
			this.Controls.Add(this.MaxTempTrackButton);
			this.Controls.Add(this.CenterTempTrackButton);
			this.Controls.Add(this.CursorTempTrackButton);
			this.Controls.Add(this.SnapshotButton);
			this.RecordButton.Visible=false;
			this.TempUnitCButton.Visible=false;
			this.Controls.Add(this.FixedAspectRatioButton);
			this.Controls.Add(this.ImageSharpButton);
			this.Controls.Add(this.EnhancedResButton);
			this.Controls.Add(this.LiveViewRunStopButton);
			this.Controls.Add(this.CalibrateCameraButton);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximumSize = new System.Drawing.Size(170, 540);
			this.MinimumSize = new System.Drawing.Size(151, 0);
			this.Name = "LiveViewTools";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LiveViewTools";
			this.FormClosing += this.LiveViewTools_FormClosing;
			this.Shown += this.LiveViewTools_Shown;
			this.ResumeLayout(false);
			this.PerformLayout();

		}

}
}