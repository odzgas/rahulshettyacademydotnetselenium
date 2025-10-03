using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace CSharpSelFramework.pageObjects
{
    //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); - teraz próbujemy przekonwertować na POM te część UnitTest1.cs
    //wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));

    public class ProductsPage
    {
        IWebDriver driver;
        By cardTitle = By.CssSelector(".card-title a");
        By addToCart = By.CssSelector(".card-footer button");
        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);
        }
        //Pageobject factory

        [FindsBy(How = How.TagName, Using = "app-card")]
        private IList<IWebElement> cards; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci tego co w karcie zamowienia

        [FindsBy(How = How.PartialLinkText, Using = "Checkout")]
        private IList<IWebElement> checkoutButton; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci tego co w karcie zamowienia

        public void waitForPageDisplay()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));
        }

        public IList<IWebElement> GetCards()
        {
            return cards;
        }

        public By getCardTitle()
        {
            return cardTitle;
        }

        public void checkout()
        {
            checkoutButton.Click();
            return new CheckoutPage(driver);
        }


        public By addToCartButton()
        {
            return addToCart;
        }
    }
}  
