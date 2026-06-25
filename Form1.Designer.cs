namespace ElevatorControl
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer_lift_down = new System.Windows.Forms.Timer(this.components);
            this.timer_lift_up = new System.Windows.Forms.Timer(this.components);
            this.timer_door_open_down = new System.Windows.Forms.Timer(this.components);
            this.timer_door_close_down = new System.Windows.Forms.Timer(this.components);
            this.timer_door_open_up = new System.Windows.Forms.Timer(this.components);
            this.timer_door_close_up = new System.Windows.Forms.Timer(this.components);
            this.door_left_up = new System.Windows.Forms.PictureBox();
            this.door_right_up = new System.Windows.Forms.PictureBox();
            this.door_left_down = new System.Windows.Forms.PictureBox();
            this.door_right_down = new System.Windows.Forms.PictureBox();
            this.btn_alarm = new System.Windows.Forms.Button();
            this.btn_open = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_G = new System.Windows.Forms.Button();
            this.btn_1 = new System.Windows.Forms.Button();
            this.display_bottom = new System.Windows.Forms.PictureBox();
            this.display_panel = new System.Windows.Forms.PictureBox();
            this.display_top = new System.Windows.Forms.PictureBox();
            this.btn_down = new System.Windows.Forms.Button();
            this.btn_up = new System.Windows.Forms.Button();
            this.bg_panel = new System.Windows.Forms.PictureBox();
            this.picture_lift = new System.Windows.Forms.PictureBox();
            this.concrete = new System.Windows.Forms.PictureBox();
            this.bg_firstfloor = new System.Windows.Forms.PictureBox();
            this.bg_groundfloor = new System.Windows.Forms.PictureBox();
            this.database_listbox = new System.Windows.Forms.ListBox();
            this.btn_displaylog = new System.Windows.Forms.Button();
            this.btn_clearlog = new System.Windows.Forms.Button();
            this.btn_exit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.door_left_up)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_right_up)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_left_down)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_right_down)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_bottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_panel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_top)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_panel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_lift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.concrete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_firstfloor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_groundfloor)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer_lift_down
            // 
            this.timer_lift_down.Interval = 15;
            this.timer_lift_down.Tick += new System.EventHandler(this.timer_lift_down_Tick);
            // 
            // timer_lift_up
            // 
            this.timer_lift_up.Interval = 15;
            this.timer_lift_up.Tick += new System.EventHandler(this.timer_lift_up_Tick);
            // 
            // timer_door_open_down
            // 
            this.timer_door_open_down.Interval = 5;
            this.timer_door_open_down.Tick += new System.EventHandler(this.door_open_down_Tick);
            // 
            // timer_door_close_down
            // 
            this.timer_door_close_down.Interval = 5;
            this.timer_door_close_down.Tick += new System.EventHandler(this.door_close_down_Tick);
            // 
            // timer_door_open_up
            // 
            this.timer_door_open_up.Interval = 5;
            this.timer_door_open_up.Tick += new System.EventHandler(this.timer_door_open_up_Tick);
            // 
            // timer_door_close_up
            // 
            this.timer_door_close_up.Interval = 5;
            this.timer_door_close_up.Tick += new System.EventHandler(this.timer_door_close_up_Tick);
            // 
            // door_left_up
            // 
            this.door_left_up.BackColor = System.Drawing.SystemColors.Control;
            this.door_left_up.Image = global::ElevatorControl.Properties.Resources.lift_door_left;
            this.door_left_up.Location = new System.Drawing.Point(111, 98);
            this.door_left_up.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.door_left_up.Name = "door_left_up";
            this.door_left_up.Size = new System.Drawing.Size(99, 301);
            this.door_left_up.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.door_left_up.TabIndex = 18;
            this.door_left_up.TabStop = false;
            // 
            // door_right_up
            // 
            this.door_right_up.Image = global::ElevatorControl.Properties.Resources.lift_door_right;
            this.door_right_up.Location = new System.Drawing.Point(208, 98);
            this.door_right_up.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.door_right_up.Name = "door_right_up";
            this.door_right_up.Size = new System.Drawing.Size(98, 301);
            this.door_right_up.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.door_right_up.TabIndex = 19;
            this.door_right_up.TabStop = false;
            // 
            // door_left_down
            // 
            this.door_left_down.BackColor = System.Drawing.SystemColors.Control;
            this.door_left_down.Image = global::ElevatorControl.Properties.Resources.lift_door_left;
            this.door_left_down.Location = new System.Drawing.Point(111, 580);
            this.door_left_down.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.door_left_down.Name = "door_left_down";
            this.door_left_down.Size = new System.Drawing.Size(99, 301);
            this.door_left_down.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.door_left_down.TabIndex = 16;
            this.door_left_down.TabStop = false;
            // 
            // door_right_down
            // 
            this.door_right_down.Image = global::ElevatorControl.Properties.Resources.lift_door_right;
            this.door_right_down.Location = new System.Drawing.Point(208, 580);
            this.door_right_down.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.door_right_down.Name = "door_right_down";
            this.door_right_down.Size = new System.Drawing.Size(98, 301);
            this.door_right_down.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.door_right_down.TabIndex = 17;
            this.door_right_down.TabStop = false;
            // 
            // btn_alarm
            // 
            this.btn_alarm.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_alarm.BackgroundImage")));
            this.btn_alarm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_alarm.Location = new System.Drawing.Point(557, 712);
            this.btn_alarm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_alarm.Name = "btn_alarm";
            this.btn_alarm.Size = new System.Drawing.Size(55, 55);
            this.btn_alarm.TabIndex = 15;
            this.btn_alarm.UseVisualStyleBackColor = true;
            this.btn_alarm.Click += new System.EventHandler(this.btn_alarm_Click);
            // 
            // btn_open
            // 
            this.btn_open.BackColor = System.Drawing.Color.White;
            this.btn_open.BackgroundImage = global::ElevatorControl.Properties.Resources.opendoorbutton;
            this.btn_open.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_open.Location = new System.Drawing.Point(594, 606);
            this.btn_open.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_open.Name = "btn_open";
            this.btn_open.Size = new System.Drawing.Size(69, 65);
            this.btn_open.TabIndex = 14;
            this.btn_open.UseVisualStyleBackColor = false;
            this.btn_open.Click += new System.EventHandler(this.btn_open_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImage = global::ElevatorControl.Properties.Resources.closedoorsbutton;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_close.Location = new System.Drawing.Point(508, 606);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(69, 65);
            this.btn_close.TabIndex = 13;
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_G
            // 
            this.btn_G.BackColor = System.Drawing.Color.White;
            this.btn_G.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_G.BackgroundImage")));
            this.btn_G.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_G.Location = new System.Drawing.Point(546, 488);
            this.btn_G.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_G.Name = "btn_G";
            this.btn_G.Size = new System.Drawing.Size(76, 74);
            this.btn_G.TabIndex = 12;
            this.btn_G.UseVisualStyleBackColor = false;
            this.btn_G.Click += new System.EventHandler(this.btn_G_Click);
            // 
            // btn_1
            // 
            this.btn_1.BackColor = System.Drawing.Color.White;
            this.btn_1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_1.BackgroundImage")));
            this.btn_1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_1.Location = new System.Drawing.Point(546, 405);
            this.btn_1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_1.Name = "btn_1";
            this.btn_1.Size = new System.Drawing.Size(76, 74);
            this.btn_1.TabIndex = 11;
            this.btn_1.UseVisualStyleBackColor = false;
            this.btn_1.Click += new System.EventHandler(this.btn_1_Click);
            // 
            // display_bottom
            // 
            this.display_bottom.BackColor = System.Drawing.Color.Transparent;
            this.display_bottom.BackgroundImage = global::ElevatorControl.Properties.Resources.black;
            this.display_bottom.Location = new System.Drawing.Point(198, 521);
            this.display_bottom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.display_bottom.Name = "display_bottom";
            this.display_bottom.Size = new System.Drawing.Size(19, 21);
            this.display_bottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.display_bottom.TabIndex = 9;
            this.display_bottom.TabStop = false;
            // 
            // display_panel
            // 
            this.display_panel.BackColor = System.Drawing.Color.Black;
            this.display_panel.BackgroundImage = global::ElevatorControl.Properties.Resources.black;
            this.display_panel.Location = new System.Drawing.Point(536, 208);
            this.display_panel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.display_panel.Name = "display_panel";
            this.display_panel.Size = new System.Drawing.Size(96, 109);
            this.display_panel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.display_panel.TabIndex = 10;
            this.display_panel.TabStop = false;
            // 
            // display_top
            // 
            this.display_top.BackColor = System.Drawing.Color.Black;
            this.display_top.BackgroundImage = global::ElevatorControl.Properties.Resources.black;
            this.display_top.Location = new System.Drawing.Point(198, 42);
            this.display_top.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.display_top.Name = "display_top";
            this.display_top.Size = new System.Drawing.Size(19, 21);
            this.display_top.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.display_top.TabIndex = 8;
            this.display_top.TabStop = false;
            // 
            // btn_down
            // 
            this.btn_down.BackColor = System.Drawing.Color.Transparent;
            this.btn_down.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_down.BackgroundImage")));
            this.btn_down.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_down.Location = new System.Drawing.Point(334, 699);
            this.btn_down.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_down.Name = "btn_down";
            this.btn_down.Size = new System.Drawing.Size(60, 60);
            this.btn_down.TabIndex = 7;
            this.btn_down.UseVisualStyleBackColor = false;
            this.btn_down.Click += new System.EventHandler(this.btn_up_Click);
            // 
            // btn_up
            // 
            this.btn_up.BackColor = System.Drawing.Color.Transparent;
            this.btn_up.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_up.BackgroundImage")));
            this.btn_up.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_up.Location = new System.Drawing.Point(334, 228);
            this.btn_up.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_up.Name = "btn_up";
            this.btn_up.Size = new System.Drawing.Size(60, 60);
            this.btn_up.TabIndex = 6;
            this.btn_up.UseVisualStyleBackColor = false;
            this.btn_up.Click += new System.EventHandler(this.btn_down_Click);
            // 
            // bg_panel
            // 
            this.bg_panel.Image = global::ElevatorControl.Properties.Resources.panel;
            this.bg_panel.Location = new System.Drawing.Point(476, 151);
            this.bg_panel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bg_panel.Name = "bg_panel";
            this.bg_panel.Size = new System.Drawing.Size(215, 699);
            this.bg_panel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bg_panel.TabIndex = 4;
            this.bg_panel.TabStop = false;
            this.bg_panel.Click += new System.EventHandler(this.bg_panel_Click);
            // 
            // picture_lift
            // 
            this.picture_lift.BackColor = System.Drawing.Color.Transparent;
            this.picture_lift.Image = global::ElevatorControl.Properties.Resources.Inside_of_the_lift;
            this.picture_lift.Location = new System.Drawing.Point(111, 98);
            this.picture_lift.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picture_lift.Name = "picture_lift";
            this.picture_lift.Size = new System.Drawing.Size(195, 295);
            this.picture_lift.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picture_lift.TabIndex = 3;
            this.picture_lift.TabStop = false;
            // 
            // concrete
            // 
            this.concrete.Image = global::ElevatorControl.Properties.Resources.concrete;
            this.concrete.Location = new System.Drawing.Point(1, 446);
            this.concrete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.concrete.Name = "concrete";
            this.concrete.Size = new System.Drawing.Size(414, 41);
            this.concrete.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.concrete.TabIndex = 2;
            this.concrete.TabStop = false;
            // 
            // bg_firstfloor
            // 
            this.bg_firstfloor.BackColor = System.Drawing.Color.Transparent;
            this.bg_firstfloor.Image = global::ElevatorControl.Properties.Resources.First_Floor;
            this.bg_firstfloor.Location = new System.Drawing.Point(-54, -29);
            this.bg_firstfloor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bg_firstfloor.Name = "bg_firstfloor";
            this.bg_firstfloor.Size = new System.Drawing.Size(414, 488);
            this.bg_firstfloor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bg_firstfloor.TabIndex = 0;
            this.bg_firstfloor.TabStop = false;
            this.bg_firstfloor.Click += new System.EventHandler(this.bg_firstfloor_Click);
            // 
            // bg_groundfloor
            // 
            this.bg_groundfloor.BackColor = System.Drawing.Color.Transparent;
            this.bg_groundfloor.Image = global::ElevatorControl.Properties.Resources.Ground_Floor;
            this.bg_groundfloor.Location = new System.Drawing.Point(1, 479);
            this.bg_groundfloor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bg_groundfloor.Name = "bg_groundfloor";
            this.bg_groundfloor.Size = new System.Drawing.Size(414, 488);
            this.bg_groundfloor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bg_groundfloor.TabIndex = 1;
            this.bg_groundfloor.TabStop = false;
            // 
            // database_listbox
            // 
            this.database_listbox.FormattingEnabled = true;
            this.database_listbox.ItemHeight = 20;
            this.database_listbox.Location = new System.Drawing.Point(750, 79);
            this.database_listbox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.database_listbox.Name = "database_listbox";
            this.database_listbox.Size = new System.Drawing.Size(696, 844);
            this.database_listbox.TabIndex = 20;
            // 
            // btn_displaylog
            // 
            this.btn_displaylog.Location = new System.Drawing.Point(1470, 118);
            this.btn_displaylog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_displaylog.Name = "btn_displaylog";
            this.btn_displaylog.Size = new System.Drawing.Size(194, 54);
            this.btn_displaylog.TabIndex = 21;
            this.btn_displaylog.Text = "Display Log";
            this.btn_displaylog.UseVisualStyleBackColor = true;
            this.btn_displaylog.Click += new System.EventHandler(this.btn_displaylog_Click);
            // 
            // btn_clearlog
            // 
            this.btn_clearlog.Location = new System.Drawing.Point(1470, 194);
            this.btn_clearlog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_clearlog.Name = "btn_clearlog";
            this.btn_clearlog.Size = new System.Drawing.Size(192, 51);
            this.btn_clearlog.TabIndex = 22;
            this.btn_clearlog.Text = "Clear Log";
            this.btn_clearlog.UseVisualStyleBackColor = true;
            this.btn_clearlog.Click += new System.EventHandler(this.btn_clearlog_Click);
            // 
            // btn_exit
            // 
            this.btn_exit.Location = new System.Drawing.Point(1470, 899);
            this.btn_exit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(192, 46);
            this.btn_exit.TabIndex = 23;
            this.btn_exit.Text = "Exit";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 29);
            this.label1.TabIndex = 24;
            this.label1.Text = "Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(246, 25);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 29);
            this.label2.TabIndex = 25;
            this.label2.Text = "Time";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(514, 25);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 29);
            this.label3.TabIndex = 26;
            this.label3.Text = "Action";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(734, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(728, 929);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Elevator Log";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.groupBox2.Location = new System.Drawing.Point(464, 118);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(240, 746);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Elevator Panel Controls";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.ClientSize = new System.Drawing.Size(1682, 962);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.btn_clearlog);
            this.Controls.Add(this.btn_displaylog);
            this.Controls.Add(this.database_listbox);
            this.Controls.Add(this.door_left_up);
            this.Controls.Add(this.door_right_up);
            this.Controls.Add(this.door_left_down);
            this.Controls.Add(this.door_right_down);
            this.Controls.Add(this.btn_alarm);
            this.Controls.Add(this.btn_open);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_G);
            this.Controls.Add(this.btn_1);
            this.Controls.Add(this.display_bottom);
            this.Controls.Add(this.display_panel);
            this.Controls.Add(this.display_top);
            this.Controls.Add(this.btn_down);
            this.Controls.Add(this.btn_up);
            this.Controls.Add(this.bg_panel);
            this.Controls.Add(this.picture_lift);
            this.Controls.Add(this.concrete);
            this.Controls.Add(this.bg_firstfloor);
            this.Controls.Add(this.bg_groundfloor);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Elevator Control ";
            ((System.ComponentModel.ISupportInitialize)(this.door_left_up)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_right_up)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_left_down)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.door_right_down)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_bottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_panel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.display_top)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_panel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picture_lift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.concrete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_firstfloor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bg_groundfloor)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox bg_firstfloor;
        private System.Windows.Forms.PictureBox bg_groundfloor;
        private System.Windows.Forms.PictureBox concrete;
        private System.Windows.Forms.PictureBox picture_lift;
        private System.Windows.Forms.Timer timer_lift_down;
        private System.Windows.Forms.PictureBox bg_panel;
        private System.Windows.Forms.Button btn_up;
        private System.Windows.Forms.Button btn_down;
        private System.Windows.Forms.Timer timer_lift_up;
        private System.Windows.Forms.PictureBox display_top;
        private System.Windows.Forms.PictureBox display_bottom;
        private System.Windows.Forms.PictureBox display_panel;
        private System.Windows.Forms.Button btn_1;
        private System.Windows.Forms.Button btn_G;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_open;
        private System.Windows.Forms.Button btn_alarm;
        private System.Windows.Forms.PictureBox door_left_down;
        private System.Windows.Forms.PictureBox door_right_down;
        private System.Windows.Forms.Timer timer_door_open_down;
        private System.Windows.Forms.Timer timer_door_close_down;
        private System.Windows.Forms.PictureBox door_left_up;
        private System.Windows.Forms.PictureBox door_right_up;
        private System.Windows.Forms.Timer timer_door_open_up;
        private System.Windows.Forms.Timer timer_door_close_up;
        private System.Windows.Forms.ListBox database_listbox;
        private System.Windows.Forms.Button btn_displaylog;
        private System.Windows.Forms.Button btn_clearlog;
        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

