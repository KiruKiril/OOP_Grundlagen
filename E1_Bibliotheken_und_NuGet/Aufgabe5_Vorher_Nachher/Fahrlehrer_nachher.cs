using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{9695E12D-1376-44C3-95C7-F409CD461998};

namespace Fahrschule_Bibliothek;

public class Fahrlehrer
{
	private readonly List<string> A;

	private string A;

	private int A;

	public string Name
	{
		get
		{
			return this.A;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(2C475922-92EF-4640-9BCE-795F2EBD51B8.A(), 2C475922-92EF-4640-9BCE-795F2EBD51B8.a());
			}
			this.A = value;
		}
	}

	public int Stundenansatz
	{
		get
		{
			return A;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException(2C475922-92EF-4640-9BCE-795F2EBD51B8.a(), 2C475922-92EF-4640-9BCE-795F2EBD51B8.B());
			}
			A = value;
		}
	}

	public Fahrlehrer(string name, int stundenansatz, List<string> kategorien)
	{
		Name = name;
		Stundenansatz = stundenansatz;
		this.A = new List<string>(kategorien);
	}

	public List<string> Kategorien()
	{
		return new List<string>(this.A);
	}

	public bool KannKategorie(string kategorie)
	{
		return this.A.Contains(kategorie);
	}

	public int BerechneHonorar(int dauerMinuten)
	{
		return A * dauerMinuten / 60;
	}
}
