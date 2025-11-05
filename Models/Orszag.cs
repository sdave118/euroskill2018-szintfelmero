namespace Euroskill2018.Datas;

public class Orszag
{
    public int Id { get; set; }
    public string OrszagNev { get; set; }
    public ICollection<Versenyzo> Versenyzok { get; set; }
}