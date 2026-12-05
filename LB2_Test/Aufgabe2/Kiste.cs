namespace Aufgabe2;

public class Kiste
{
    private List<WZ> l = new List<WZ>();

    public void add(WZ w)
    {
        l.Add(w);
    }

    public void zeig()
    {
        foreach (var x in l)
        {
            Console.WriteLine(x.a + " " + x.b + " " + x.p);
        }
    }
}
