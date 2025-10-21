using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinSchedule;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimelineViewDrag
{
    public partial class Form1 : Form
    {
        List<Appointment> selectedApps = new List<Appointment>();

        public Form1()
        {
            InitializeComponent();

            //UltraCalendarInfo
            ultraCalendarInfo1.Owners.Add("Charlie");
            ultraCalendarInfo1.Owners.Add("Jamie");
            ultraCalendarInfo1.Owners.Add("Leah");
            ultraCalendarInfo1.Owners.UnassignedOwner.Visible = false;

            //UltraCalendarLook
            ultraCalendarLook1.SelectedAppointmentAppearance.BackColor = Color.Red;

            //UltraTimelineView
            ultraTimelineView1.AllowDrop = true;
            ultraTimelineView1.MaximumOwnersInView = 3;
            ultraTimelineView1.CalendarInfo = this.ultraCalendarInfo1;
            ultraTimelineView1.CalendarLook = this.ultraCalendarLook1;

            //Appointment
            Appointment app1 = new Appointment(DateTime.Now.AddHours(.5), DateTime.Now.AddHours(2));
            app1.Owner = ultraCalendarInfo1.Owners["Charlie"];
            app1.Subject = "Appoitment1";

            Appointment app2 = new Appointment(DateTime.Now, DateTime.Now.AddMinutes(60));
            app2.Owner = ultraCalendarInfo1.Owners["Jamie"];
            app2.Subject = "Appoitment2";

            ultraCalendarInfo1.Appointments.AddRange(new Appointment[] { app1, app2 });

            ultraTimelineView1.EnsureDateTimeVisible(DateTime.Now);
        }

        private void ultraTimelineView1_MouseDown(object sender, MouseEventArgs e)
        {
            Point p = ultraTimelineView1.PointToClient(Cursor.Position);
            UIElement el = ultraTimelineView1.UIElement.ElementFromPoint(p);
            //Appointmentを選択する
            SelectAppointment(el);
        }

        private void SelectAppointment(UIElement element)
        {
            if (element == null || element.Parent == null)
                return;

            if (element is Infragistics.Win.UltraWinSchedule.TimelineView.AppointmentUIElement)
            {
                if ((Control.ModifierKeys & (Keys.Shift | Keys.Control)) != 0)
                {
                    ((Infragistics.Win.UltraWinSchedule.TimelineView.AppointmentUIElement)element).Appointment.Selected = !((Infragistics.Win.UltraWinSchedule.TimelineView.AppointmentUIElement)element).Appointment.Selected;
                }
                else
                {
                    ((Infragistics.Win.UltraWinSchedule.TimelineView.AppointmentUIElement)element).Appointment.Selected = true;
                }
            }
            else
            {
                SelectAppointment(element.Parent);
            }
        }

        private void ultraTimelineView1_MouseClick(object sender, MouseEventArgs e)
        {
            selectedApps.Clear();
            //選択されたAppointmentを保存する
            foreach (Appointment app in ultraCalendarInfo1.SelectedAppointments)
            {
                selectedApps.Add(app);
            }
        }

        DateTime startDateTime;
        private void ultraTimelineView1_AppointmentsDragging(object sender, AppointmentsDraggingEventArgs e)
        {
            startDateTime = e.InitialDateTime;
            //規定のドラッグ操作をキャンセルする
            e.Cancel = true;
            ultraCalendarInfo1.SelectedAppointments.Clear();

            //選択されたAppointmentを復元する
            foreach (Appointment app in selectedApps)
            {
                ultraCalendarInfo1.SelectedAppointments.Add(app);
            }

            //ドラッグを実行する
            if (ultraCalendarInfo1.SelectedAppointments.Count > 0)
            {
                ultraTimelineView1.DoDragDrop(ultraCalendarInfo1.SelectedAppointments, DragDropEffects.Move);
            }
        }

        private void ultraTimelineView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(SelectedAppointmentsCollection)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void ultraTimelineView1_DragDrop(object sender, DragEventArgs e)
        {
            //ドロップ位置の時間とオーナーを取得する
            Point point = ultraTimelineView1.PointToClient(new Point(e.X, e.Y));
            DateTime dt = (DateTime)ultraTimelineView1.DateTimeFromPoint(point);
            Owner owner = ultraTimelineView1.OwnerFromPoint(point);

            SelectedAppointmentsCollection selectedApps = (SelectedAppointmentsCollection)e.Data.GetData(typeof(SelectedAppointmentsCollection));
            ultraTimelineView1.SuspendLayout();

            //複数のAppointmentの場合
            if (isMultipleOwners(selectedApps))
            {
                foreach (Appointment app in selectedApps)
                {
                    //追加するAppointmentを作成する
                    Appointment newApp = new Appointment(dt, dt + app.Span);
                    newApp.Subject = app.Subject;
                    newApp.Owner = owner;
                    //Appointmentを追加する
                    ultraCalendarInfo1.Appointments.Add(newApp);
                }
            }
            //単一のAppointmentの場合
            else
            {
                foreach (Appointment app in selectedApps)
                {
                    //追加するAppointmentを作成する
                    Appointment newApp = new Appointment(app.StartDateTime, app.EndDateTime);
                    newApp.Subject = app.Subject;
                    newApp.Owner = owner;
                    //Appointmentを追加する
                    ultraCalendarInfo1.Appointments.Add(newApp);
                }
            }


            //もとのAppointmentを削除する
            for (int i = selectedApps.Count - 1; i >= 0; i--)
            {
                ultraCalendarInfo1.Appointments.Remove(selectedApps[i]);
            }
            ultraTimelineView1.ResumeLayout();
        }

        DateTime? lastDt = null;
        private void ultraTimelineView1_DragOver(object sender, DragEventArgs e)
        {
            Point point = ultraTimelineView1.PointToClient(new Point(e.X, e.Y));
            DateTime dt = (DateTime)ultraTimelineView1.DateTimeFromPoint(point);
            Owner owner = ultraTimelineView1.OwnerFromPoint(point);

            SelectedAppointmentsCollection selectedApps = (SelectedAppointmentsCollection)e.Data.GetData(typeof(SelectedAppointmentsCollection));

            if (dt != lastDt)
            {
                //マウスの移動に合わせてAppointmentの位置を移動する
                TimeSpan duration = startDateTime - dt;
                foreach (Appointment app in selectedApps)
                {
                    app.StartDateTime -= duration;
                    app.EndDateTime -= duration;
                }
                startDateTime = dt;
                lastDt = new DateTime(dt.Ticks);
            }

            //単一のAppointmentの場合はOwnerを変更する
            if (!isMultipleOwners(selectedApps))
            {
                foreach (Appointment app in selectedApps)
                {
                   app.Owner = owner;
                }
            }
        }

        private bool isMultipleOwners(SelectedAppointmentsCollection apps)
        {
            Owner thisOwner = null;
            foreach (Appointment app in selectedApps)
            {
                if (thisOwner == null)
                {
                    thisOwner = app.Owner;
                }
                else
                {
                    if (thisOwner != app.Owner)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
