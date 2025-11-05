namespace Euroskill2018.Datas;

public class Szakma
{
    public int Id { get; set; }
    public string SzakmaNev { get; set; }
    public ICollection<Versenyzo> Versenyzok { get; set; }
}