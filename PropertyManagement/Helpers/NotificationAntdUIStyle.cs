using System.Windows.Forms;

namespace PropertyManagement.Helpers
{
    public class NotificationAntdUIStyle
    {
        public static void Show(Form frm, string msg, string title)
        {
            AntdUI.Config.ShowInWindowByNotification = true;

            AntdUI.Notification.info(frm, title, msg, align: AntdUI.TAlignFrom.BR);
        }
    }
}
