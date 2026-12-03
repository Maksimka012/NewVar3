namespace Common
{
    public class News
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public string ImgSrc { get; set; }
        public News(string name, string desc, DateTime date, string src, string imgsrc) 
        {
            Name = name;
            Desc = desc;
            Date = date;
            Src = src;
            ImgSrc = imgsrc;
        }
    }
}
