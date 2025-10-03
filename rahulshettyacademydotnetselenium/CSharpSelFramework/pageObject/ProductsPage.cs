using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;

namespace CSharpSelFramework.pageObject
{
    //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); - teraz próbujemy przekonwertować na POM te część UnitTest1.cs
    //wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));
    public class Products
    {
        public Products(IWebDriver driver)
        {
            this.driver = driver;
        }
        //Pageobject factory

        [FindsBy(How = How.TagName, Using = "app-card")]
        private IList<IWebElement> cards; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci tego co w karcie zamowienia

        public void waitForPageDisplay()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); 
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));
        }
    }
}