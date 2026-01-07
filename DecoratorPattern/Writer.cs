namespace DecoratorPattern;

public interface IWriter
{
    public void Write();
}

public class Writer : IWriter
{
    public void Write()
    {
        Console.WriteLine("I'm Writer");
    }
}

public class DashSeperatorDecorator : IWriter
{
    public IWriter _Writer { get; set; }

    public DashSeperatorDecorator(IWriter writer)
    {
        _Writer = writer;
    }

    public void Write()
    {
        Console.WriteLine("---------------------------------");
        _Writer.Write();
        Console.WriteLine("---------------------------------");
    }
}

public class StarSeperatorDecorator : IWriter
{
    public IWriter _writer { get; set; }
    public StarSeperatorDecorator(IWriter writer)
    {
        _writer = writer;
    }
    public void Write()
    {
        Console.WriteLine("***************************");
       _writer.Write();
        Console.WriteLine("***************************");
    }
}