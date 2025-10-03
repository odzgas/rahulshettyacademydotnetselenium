using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager.DriverConfigs.Impl;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using NUnit.Framework;
using NUnit.Framework.Legacy;



namespace SeleniumLearning
{
    public class Locators
    {
        // Lokatory to locatory typu Xpath, Css, classname, name i tagname

        IWebDriver driver;
        [SetUp]

        public void OpenBrowser()
        {


            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            //"Implicit wait" 5 sekund można deklarować globalnie
            //3 sekundy
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            
            driver.Manage().Window.Maximize(); // Przegladarka jest zmaksymalizowana
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise";
        }

        [Test]
        
        public void StartBrowser()
        {
            
            TestContext.Progress.WriteLine(driver.Title);
            TestContext.Progress.WriteLine(driver.Url);
            //driver.PageSource < ta metoda potrafi otwierac zrodlo strony. Nie uzywamy tego wg prowadzacego, ale warto o tym wiedziec
            // System.Threading.Thread.Sleep(5000); - nie jest juz potrzebne
            driver.Close();//ta komenda potrafi potrafi zamknac jedynie 1 okno
            //driver.Quit(); //ta komenda potrafi potrafi zamknac 2 okna
            
        }

        [Test]
        public void LocatorsIdentification()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("username")));
            driver.FindElement(By.Id("username")).SendKeys("rahulshettyacademy");
            driver.FindElement(By.Id("username")).Clear();
            driver.FindElement(By.Id("username")).SendKeys("rahulshetty");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            // css selector & xpath
            //tagname[attribute='value'] - atrybuty dla przycisku Sign In to: id, type, name, class
            //#id #terms - class name -> css .classname
            //wybierzemy value - CssSelector dla inputu Sign In
            //driver.FindElement(By.CssSelector("input[value='Sign In']")).Click(); // klikamy w przycisk Sign In :)

            // Ponizej uzyto kilka sposobów klikniecia Checkbox
            // mozna takze uzywac CSS z trawersowaniem z parent to child: .text-info span:nth-child(1) input
            // mozna takze uzywac inaczej XPath z trawersowaniem z parent to child i wtedy by było: //label[@class='text-info']/span/input
            //
            driver.FindElement(By.XPath("//div[@class='form-group'][5]/label/span/input")).Click(); 

            //class name: #signInBtn
            driver.FindElement(By.XPath("//input[@value='Sign In']")).Click(); // klikamy w przycisk Sign In :)

            //Thread.Sleep(3000); - nie jest juz potrzebne, bo uzywamy implicit wait

            //Mozna uzyc explicit wait, jesli wiemy, ze globalne implicit jest ustawione na 5s, ale tylko jeden jedyny test potrzebuje dłuzszy czas na przejscie testu
            //to wtedy nie chcemy uzywac ImplicitWait np. 8s, tylko zostawiamy go na 5s, a ten jeden test dostaje ExplicitWait dodatkowo.
            //Dzieki temu skupiamy sie na tym, zeby pozostale testy na pewno nie mialy time'outow
            WebDriverWait waiting = new WebDriverWait(driver, TimeSpan.FromSeconds(8)); //Explicit Wait
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions // Explicit Wait
            .TextToBePresentInElementValue(driver.FindElement(By.Id("signInBtn")), "Sign In")); //Explicit Wait
            String errorMessage = driver.FindElement(By.ClassName("alert-danger")).Text; // dzieki Explicit Wait, ta linia moze sie zaczytac
            TestContext.Progress.WriteLine(errorMessage); // to wydrukuje erorr message

            IWebElement link = driver.FindElement(By.LinkText("Free Access to InterviewQues/ResumeAssistance/Material"));
            String expectedUrl = "https://rahulshettyacademy.com/documents-request"; // fajnie przetestowac np "https://rahulshettyacademy.com/#/documents-request";
            String hrefAttr = link.GetAttribute("href");

            Assert.That(hrefAttr, Is.EqualTo(expectedUrl));
            //validate url of the link text
        }


        [TearDown]
        public void CloseBrowser()
        {
            // Bezpiecznie zamknij driver
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose(); // lub samo driver.Quit(), bo domyślnie wywołuje Dispose()
                driver = null;
            }
        }
    }
}