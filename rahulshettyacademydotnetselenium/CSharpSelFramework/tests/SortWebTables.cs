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
using CSharpSelFramework.Utilities;


namespace CSharpSelFramework.tests
{
    public class SortWebTables : Base
    {

        [Test]
        public void SortTable()
        {
            driver.Url = "https://rahulshettyacademy.com/seleniumPractise/#/offers";
            ArrayList a = new ArrayList();
            SelectElement dropdown = new SelectElement(driver.FindElement(By.Id("page-menu")));
            dropdown.SelectByValue("20");

            // step 1 - Get all veggie names in arraylist
            IList<IWebElement> veggies = driver.FindElements(By.XPath("//tr/td[1]"));

            foreach (IWebElement veggie in veggies)
            {
                a.Add(veggie.Text);
            }
            // step 2 - sort this arraylist
            foreach (String element in a) // przed sortowaniem tabeli
            {
                TestContext.Progress.WriteLine(element);
            }

            a.Sort(); // sortowanie
            foreach (String element in a) // po sortowaniu tabeli
            {
                TestContext.Progress.WriteLine(element);
            }
            // step 3 - go and click the column
            driver.FindElement(By.CssSelector("th[aria-label *= 'fruit name']")).Click(); // CSSSelector
                                                                                          //th[contains(@aria-label, 'fruit name')] - XPath
                                                                                          // step 4 - get all veggie names into arraylist B
            ArrayList b = new ArrayList();

            IList<IWebElement> sortedVeggies = driver.FindElements(By.XPath("//tr/td[1]"));

            foreach (IWebElement veggie in sortedVeggies)
            {
                b.Add(veggie.Text);
            }
            // arraylist A to B = are equal
            Assert.That(a, Is.EqualTo(b)); 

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
        