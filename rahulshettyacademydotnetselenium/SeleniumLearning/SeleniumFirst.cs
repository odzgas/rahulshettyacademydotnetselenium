using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Chrome;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class SeleniumFirst
    {

        IWebDriver driver;

        [SetUp]
        public void OpenBrowser()
        {
            // Metody typu geturl, click beda prezentowane przez ten interfejs IWebDriver
            //chromedriver odpala przegladarke Chrome, geckodriver przegladarke Firefox
            // Selenium bezposrednio nie komunikuje sie z przegladarka, uzywa proxy (np chromedriver.exe parsuje do chromebrowser, chromebrowser sam w sobie nie moze wykonywac komend)
            //przy wersji np. 105, .exe musi byc w wersji 105 itd. - aby tego nie pilnować tak bardzo warto użyć WebDriverManager

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            //new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
            //driver = new FirefoxDriver();
            //new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
            //driver = new EdgeDriver();
            driver.Manage().Window.Maximize(); // PRzegladarka jest zmaksymalizowana
        }

        [Test]
        public void test1()
        {
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise";
            TestContext.Progress.WriteLine(driver.Title);
            TestContext.Progress.WriteLine(driver.Url);
            //driver.PageSource < ta metoda potrafi otwierac zrodlo strony. Nie uzywamy tego wg prowadzacego, ale warto o tym wiedziec
            System.Threading.Thread.Sleep(5000);
            driver.Close();//ta komenda potrafi potrafi zamknac jedynie 1 okno
            //driver.Quit(); //ta komenda potrafi potrafi zamknac 2 okna
            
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