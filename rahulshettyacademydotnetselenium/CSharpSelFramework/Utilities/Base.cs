using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.BiDi.Session;
using System.Configuration;

namespace CSharpSelFramework.Utilities
{
    public class Base
    {

        public IWebDriver driver;
        [SetUp]

        public void OpenBrowser()
        {
            //Configuration
            String browserName = ConfigurationManager.AppSettings["browser"];
            InitBrowser(browserName); // na tym etapie wybieramy na ktorej przegladarce lecimy z testami - jest to podawane bezpośrednio w pliku App.Config
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            driver.Manage().Window.Maximize(); // Przegladarka jest zmaksymalizowana
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise";
        }

        public IWebDriver getDriver()
        {
            return driver;
        }

        public void InitBrowser(string browserName) // takie ustawienie poniżej nazywa sie Factory Design Pattern
        {
            switch (browserName)
            {
                case "Firefox":
                    new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
                    var firefoxOptions = new FirefoxOptions();
                    firefoxOptions.SetPreference("signon.rememberSignons", false); // ?? dziwna opcje zaproponowal Copilot w biurze
                    firefoxOptions.SetPreference("signon.autofillForms", false); // ?? dziwna opcje zaproponowal Copilot w biurze

                    driver = new FirefoxDriver(firefoxOptions);
                    break;
                case "Chrome":
                    new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
                    var chromeOptions = new ChromeOptions();
                    chromeOptions.AddUserProfilePreference("profile.password_manager_leak_detection", false); // pojawial sie popup pytajacy o zmiane hasla, bo hasło jest ogolnodostepne, anulujemy ten komunikat
                    chromeOptions.AddUserProfilePreference("credentials_enable_service", false); // Chrome pyta o mozliwosc zapisywania hasla, anulujemy mu ten popup
                    driver = new ChromeDriver(chromeOptions);
                    break;
                case "Edge":
                    new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
                    var edgeOptions = new EdgeOptions();
                    edgeOptions.AddUserProfilePreference("profile.password_manager_leak_detection", false); // pojawial sie popup pytajacy o zmiane hasla, bo hasło jest ogolnodostepne, anulujemy ten komunikat
                    edgeOptions.AddUserProfilePreference("credentials_enable_service", false); // Chrome pyta o mozliwosc zapisywania hasla, anulujemy mu ten popup
                    driver = new EdgeDriver(edgeOptions);
                    break;


            }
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