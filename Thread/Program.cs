Thread thread1 = new Thread(() =>
{
    while (true)
    {
        Console.WriteLine($"Time: {DateTime.Now:HH:mm:ss}");
        Thread.Sleep(1000);
    }
});

Thread thread2 = new Thread(() =>
{
    while (true)
    {
        Console.WriteLine("Loading");
        Thread.Sleep(1000);
    }
});

Thread thread3 = new Thread(() =>
{
    while (true)
    {
        Console.Write("Enter anything : ");
        string input = Console.ReadLine();
    }
});


thread1.Start();
thread2.Start();
thread3.Start();


