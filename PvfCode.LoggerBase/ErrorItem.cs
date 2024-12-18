namespace PvfCode.LoggerBase
{
    public class ErrorItem
    {
        public ErrorItem(string input, int line, string filePath)
        {
            this.Input = input;
            this.Line = line;
            this.FilePath = filePath;
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string Description { get; set; }

        public string Input { get; set; }
        public int Line { get; set; }
        public string FilePath { get; set; }

        public override string ToString()
        {
            return $"{Description}\r\n{Input}\r\n{Line}\r\n{FilePath}";
        }
    }
}