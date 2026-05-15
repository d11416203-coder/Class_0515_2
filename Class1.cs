using System;
using System.Reflection.Metadata.Ecma335;

public interface IName
{
	public string GetName();
}


public class Person : IName 
{

    public string GetName()
	{
		return "Person";
	}
}
public class Student : IName
{
	public string GetName()
	{
		return "Student";
    }
}