namespace PvfCodeApi
{
    public class Appsetting
    {
        private static Appsetting _Instance;

        public static Appsetting Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new Appsetting();
                }

                return _Instance;
            }
        }

        public string GetAvatar(string baseUrl, string id)
        {
            if (string.IsNullOrEmpty(id) || id == "0")
            {
                id = "-1";
            }
            return $"{baseUrl}/api/User/Avatar?id={id}";
        }
    }
}