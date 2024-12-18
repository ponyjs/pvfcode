namespace PvfCode.Dot
{
    public class TokenResultDot
    {

        public string Token { get; set; }

        public string GetToken(string pwd)
        {
            if (string.IsNullOrEmpty(Token))
            {
                return string.Empty;
            }
            return Utools.StrHelper.TextDecrypt(Token, pwd);
        }
        public DateTime ExpireTime { get; set; }
    }
}