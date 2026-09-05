using System;
using System.Windows.Forms;
using AntdUI;

namespace PropertyManagement
{
    public static class TableContextMenu
    {
        public static void Show(Control target, Action onView, Action onEdit, Action onDelete)
        {
            var items = new IContextMenuStripItem[]
            {
                new ContextMenuStripItem("View") { ID = "view", IconSvg = Helpers.AppIcons.View },
                new ContextMenuStripItem("Edit") { ID = "edit", IconSvg = Helpers.AppIcons.Edit },
                new ContextMenuStripItemDivider(),
                new ContextMenuStripItem("Delete")
                {
                    ID = "delete",
                    IconSvg = Helpers.AppIcons.Delete,
                },
            };

            AntdUI.ContextMenuStrip.open(
                target,
                item =>
                {
                    switch (item.ID)
                    {
                        case "view":
                            onView?.Invoke();
                            break;

                        case "edit":
                            onEdit?.Invoke();
                            break;

                        case "delete":
                            onDelete?.Invoke();
                            break;
                    }
                },
                items
            );
        }
    }
}
