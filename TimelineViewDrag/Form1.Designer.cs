
namespace TimelineViewDrag
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ultraTimelineView1 = new Infragistics.Win.UltraWinSchedule.UltraTimelineView();
            this.ultraCalendarInfo1 = new Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(this.components);
            this.ultraCalendarLook1 = new Infragistics.Win.UltraWinSchedule.UltraCalendarLook(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ultraTimelineView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ultraTimelineView1
            // 
            this.ultraTimelineView1.Location = new System.Drawing.Point(12, 12);
            this.ultraTimelineView1.Name = "ultraTimelineView1";
            this.ultraTimelineView1.Size = new System.Drawing.Size(1186, 531);
            this.ultraTimelineView1.TabIndex = 0;
            this.ultraTimelineView1.AppointmentsDragging += new Infragistics.Win.UltraWinSchedule.AppointmentsDraggingHandler(this.ultraTimelineView1_AppointmentsDragging);
            this.ultraTimelineView1.DragDrop += new System.Windows.Forms.DragEventHandler(this.ultraTimelineView1_DragDrop);
            this.ultraTimelineView1.DragEnter += new System.Windows.Forms.DragEventHandler(this.ultraTimelineView1_DragEnter);
            this.ultraTimelineView1.DragOver += new System.Windows.Forms.DragEventHandler(this.ultraTimelineView1_DragOver);
            this.ultraTimelineView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ultraTimelineView1_MouseClick);
            this.ultraTimelineView1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ultraTimelineView1_MouseDown);
            // 
            // ultraCalendarInfo1
            // 
            this.ultraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = this;
            this.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = this;
            this.ultraCalendarInfo1.SettingsKey = "Form1.ultraCalendarInfo1";
            // 
            // ultraCalendarLook1
            // 
            this.ultraCalendarLook1.SettingsKey = "Form1.ultraCalendarLook1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1212, 590);
            this.Controls.Add(this.ultraTimelineView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.ultraTimelineView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.UltraWinSchedule.UltraTimelineView ultraTimelineView1;
        private Infragistics.Win.UltraWinSchedule.UltraCalendarInfo ultraCalendarInfo1;
        private Infragistics.Win.UltraWinSchedule.UltraCalendarLook ultraCalendarLook1;
    }
}

