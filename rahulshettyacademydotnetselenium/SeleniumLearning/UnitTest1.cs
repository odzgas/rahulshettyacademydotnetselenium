namespace SeleniumLearning;

public class Tests
{
    [SetUp]
    public void Setup()
    {
        TestContext.Progress.WriteLine("Setup method execution"); // w ten sposób jeśli chcemy coś logować z NUnit Test, w przeciwieństwie do normalnej aplikacji Console.WriteLine("");
    }

    [Test]
    public void Test1()
    {
        TestContext.Progress.WriteLine("This is Test1");
    }
    [Test]
    public void Test2()
    {
        TestContext.Progress.WriteLine("This is test 2");
    }



    [TearDown]
    public void CloseBrowser()
    {
        TestContext.Progress.WriteLine("Tear Down method");
    }

}
