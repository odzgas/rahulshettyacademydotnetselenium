using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using WebDriverManager.DriverConfigs.Impl;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;

namespace SeleniumLearning
{
    public class AlertsActionsAutoSuggestive // spora część tego cwiczenia nie działa, bo ta strona AutomationPractise już sie zmieniła w practice-project i jest to płatny moduł
    {
        IWebDriver driver;
        [SetUp]

        public void StartBrowser()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Manage().Window.Maximize();
            driver.Url = "https://rahulshettyacademy.com";
            // driver.Url = "https://rahulshettyacademy.com/AutomationPractise/";

        }

        // [Test]
        // public void test_Alert()
        // {
        //     String name = "Rahul";
        //     driver.FindElement(By.CssSelector("#name")).SendKeys("Rahul");
        //     driver.FindElement(By.CssSelector("input[onclick*='displayConfirm']")).Click();
        //     String alertText = driver.SwitchTo().Alert().Text; // rozwiazanie, jesli pojawia sie popup pytajacy o to czy chce cos kliknac i zatwierdzic, ale nie jest to element HTML strony,tylko osobny od danej strony komunikat
        //     driver.SwitchTo().Alert().Accept(); // - zatwierdzam popup
        //                                         //driver.SwitchTo().Alert().Dismiss(); - jak chce anulowac popup
        //                                         //driver.SwitchTo().Alert().SendKeys("hello");  - jakbym chcial dac hello

        //     StringAssert.Contains(name, alertText);


        // }

        // [Test]

        // //Ten test działa tak, że z listy wielu państw brane są tylko państwa zawierające w sobie substring ind - jeśli będa znalezione, to po odczekaniu 3 sekund, wybierane jest driver.FindElements,
        // //które zbiera te wszystkie 3 kraje i po nich iteruje bez przerwy, aż do znalezienia stringa India, jak znajdzie stringa, to go kliknie

        // public void test_AutoSuggestiveDropDowns()
        // {
        //     driver.FindElement(By.Id("autocomplete")).SendKeys("ind"); //z listy wyboru bierze cos a'la %ind%

        //     Thread.Sleep(3000);

        //     IList<IWebElement> options = driver.FindElements(By.CssSelector(".ui-menu-item div")); //FindElements liczba mnoga, bo chcemy iterować po wszystkich państwach zawierających string ind
        //     foreach (IWebElement option in options)
        //     {
        //         if (option.Text.Equals("India"))
        //         {
        //             option.Click();
        //         }
        //     }

        //     TestContext.Progress.WriteLine(driver.FindElement(By.Id("autocomplete")).GetAttribute("value")); // tylko w taki sposób zadziała, bo jak jest ...FindElement(By.Id("autocomplete")).Text); to sie wywala, bo to "dynamic passed values" - czyli można tylko poprzez GetAttribute pobrać tekst, który został dodany dynamicznie


        // }

        [Test]

        public void test_Actions()
        {
            driver.Url = "https://rahulshettyacademy.com";

            Actions a = new Actions(driver);

            a.MoveToElement(driver.FindElement(By.CssSelector("a.dropdown-toggle"))).Perform(); // Actions,a  konkretniej metoda MoveToElement działa tylko przy dodaniu metody perform()

            driver.FindElement(By.XPath("//ul[@class='dropdown-menu']/li[1]/a")).Click(); // click on More -> About Us
            // albo: a.MoveToElement(driver.FindElement(By.XPath("//ul[@class='dropdown-menu']/li[1]/a"))).Click().Perform()
        }

        // [Test]

        // public void frames() // lekcja 33 - nie działa mnie ta strona :)
        // {
        //     driver.Url = "https://rahulshettyacademy.com/AutomationPractise/";

        //     //scroll page
        //     IWebElement frameScroll = driver.FindElement(By.Id("courses-iframe"));
        //     IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
        //     js.ExecuteScript("arguments[0].scrollIntoView(true)", frameScroll); //ten javascript scroluje strone w dół

        //     // id, name, index
        //     driver.SwitchTo().Frame("courses-iframe");
        //     driver.FindElement(By.LinkText("All Access Plan")).Click();  //ta metoda przekazuje do Frame'a
        //     TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector("h1")).Text); // to pokaze, że tytuł strony to tytuł Frame'owej strony
        //     driver.SwitchTo().DefaultContent(); // powrót do właściwej strony, nie tej Frame'owej
        //     TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector("h1")).Text); // to pokaze, że tytuł strony to powrót do głównej strony

        // }

        [Test]

        public void test_Actions2()
        {
            driver.Url = "https://demoqa.com/droppable/";

            Actions a = new Actions(driver);

            a.DragAndDrop(driver.FindElement(By.Id("draggable")), driver.FindElement(By.Id("droppable"))).Perform(); // strona musi umożliwiac przenoszenie jakiegoś elementu z jednej do drugiej pozycji na stronie. Inaczej oczywiśćie to nie zadziałą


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
