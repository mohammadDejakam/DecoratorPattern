using DecoratorPattern;

IWriter writer = CreateWriter();
writer.Write();
Console.ReadLine();

static IWriter CreateWriter()
{
    IWriter writer = new Writer();

    Console.WriteLine("Insert Dash?");

    if (Console.ReadLine() == "y")
        writer = new DashSeperatorDecorator(writer);

    Console.WriteLine("Insert star?");

    if (Console.ReadLine() == "y")
        writer = new StarSeperatorDecorator(writer);

    return writer;
}