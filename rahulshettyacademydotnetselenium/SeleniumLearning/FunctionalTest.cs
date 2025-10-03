using System;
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


namespace SeleniumLearning
{
    public class FunctionalTest
    {
        IWebDriver driver;
        [SetUp]

        public void OpenBrowser()
        {


            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            driver.Manage().Window.Maximize(); // Przegladarka jest zmaksymalizowana
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise";
        }
        [Test]
        public void dropdown()
        {
            IWebElement dropdown = driver.FindElement(By.CssSelector("select.form-control"));
            SelectElement s = new SelectElement(dropdown);
            s.SelectByText("Teacher");
            //mozna takze s.SelectByValue("consult"); - value consult odpowiada za Consultant
            //mozna takze s.SelectByIndex("1"); jest to index tych pól do wyboru

            IList<IWebElement> rdos = driver.FindElements(By.CssSelector("input[type='radio']")); // radiobutton Admin / User
            foreach (IWebElement radioButton in rdos)
            {
                if (radioButton.GetAttribute("value").Equals("user"))
                {
                    radioButton.Click();
                }
            }

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(8)); //Explicit Wait
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.Id("okayBtn")));

            driver.FindElement(By.Id("okayBtn")).Click();
            Boolean result = driver.FindElement(By.Id("usertype")).Selected;

            Assert.That(result, Is.False);
            
            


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