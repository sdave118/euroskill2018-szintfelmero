namespace Euroskill2018.Datas;

public class Versenyzo
{
    public int Id { get; set; }
    public string Nev { get; set; }
    public int SzakmaId { get; set; }
    public Szakma Szakma { get; set; }
    public int OrszagId { get; set; }
    public Orszag Orszag { get; set; }
    public int Pont { get; set; }
}