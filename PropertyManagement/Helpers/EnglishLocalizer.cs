namespace PropertyManagement
{
    internal class EnglishLocalizer : AntdUI.ILocalization
    {
        public string GetLocalizedString(string key)
        {
            switch (key)
            {
                case "ID":
                    return "en-US";

                case "Cancel":
                    return "Cancel";

                case "OK":
                    return "OK";

                case "Now":
                    return "Now";

                case "ToDay":
                    return "Today";

                case "NoData":
                    return "No data";

                case "ItemsPerPage":
                    return "Per/Page";

                default:
                    return null;
            }
        }
    }
}
