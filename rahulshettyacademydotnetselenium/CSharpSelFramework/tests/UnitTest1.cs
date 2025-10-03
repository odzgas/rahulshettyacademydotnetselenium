using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.BiDi.Session;
using CSharpSelFramework.Utilities;
using System.Security.Cryptography.X509Certificates;
using CSharpSelFramework.pageObjects;

namespace CSharpSelFramework.tests

{
    public class E2ETest : Base
    {
        [Test]
        public void EndToEndFlow() // dodamy dwa produkty do koszyka (expectedProducts). Po tym jak przejdziemy do koszyka, powinniśmy mieć również dwa produkty - jeśli byłby jeden, albo trzy produkty, to znaczy, że jest gdzieś problem z testami integracji
        {
            String[] expectedProducts = { "iphone X", "Blackberry" };
            String[] actualProducts = new string[2];
            LoginPage loginPage = new LoginPage(getDriver());
            // loginPage.getUserName().SendKeys("rahulshettyacademy") POM likwiduje te linijke
            ProductsPage productPage = loginPage.validLogin("rahulshettyacademy", "learning"); // metoda validLogin ustawiona jest w pliku LoginPage.cs
            productPage.waitForPageDisplay();
            // to juz jest niepotrzebne przez poprzednia linijke: driver.FindElement(By.Id("username")).SendKeys("rahulshettyacademy");
            //driver.FindElement(By.Name("password")).SendKeys("learning");
            //driver.FindElement(By.XPath("//div[@class='form-group'][5]/label/span/input")).Click();
            //driver.FindElement(By.XPath("//input[@value='Sign In']")).Click(); // klikamy w przycisk Sign In :)
            //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            //wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));

            // IList<IWebElement> products = driver.FindElements(By.TagName("app-card")); ledwo to dodał i od razu usunał ...

            IList<IWebElement> products = productPage.GetCards();
            foreach (IWebElement product in products)
            {
                // if (expectedProducts.Contains(product.FindElement(By.CssSelector(".card-title a")).Text)) < tak wygladalo przed POM
                if (expectedProducts.Contains(product.FindElement(productPage.getCardTitle()).Text))
                {
                    // product.FindElement(By.CssSelector(".card-footer button")).Click(); tak wygladalo przed POM
                    product.FindElement(productPage.addToCartButton()).Click();

                }
                //TestContext.Progress.WriteLine(product.FindElement(By.CssSelector(".card-title a")).Text);
                TestContext.Progress.WriteLine(product.FindElement(productPage.getCardTitle()).Text);
            }
            // driver.FindElement(By.PartialLinkText("Checkout")).Click(); to znika przez POM
            CheckoutPage checkoutPage = productPage.checkout();

            Thread.Sleep(3000); // tymczasowo — tylko do debugowania!

            // IList<IWebElement> checkoutCards = driver.FindElements(By.CssSelector("h4 a")); tak było przed POM
            IList<IWebElement> checkoutCards = checkoutPage.getCards();

            for (int i = 0; i < checkoutCards.Count; i++) // iterujemy od 0 do 1, by sprawdzić dwa produkty w koszyku
            {
                actualProducts[i] = checkoutCards[i].Text; // jeśli oba produkty są takie same jak dodane do koszyka, to test się zgadza
            }
            TestContext.Progress.WriteLine("Products in basket are: " + actualProducts);
            Assert.That(expectedProducts, Is.EqualTo(actualProducts)); // sprawdzamy, że oba produkty są dodane prawidłowo do koszyka

            // driver.FindElement(By.CssSelector(".btn-success")).Click(); to juz usuniete przez POM
            checkoutPage.checkOut();
            driver.FindElement(By.Id("country")).SendKeys("ind");
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.LinkText("India"))); // czekamy, aż będize widoczny napis India
            driver.FindElement(By.LinkText("India")).Click(); // po napisaniu ind, pojawia sie India i klikamy w India
            driver.FindElement(By.CssSelector("label[for = 'checkbox2']")).Click();
            driver.FindElement(By.CssSelector("[value='Purchase']")).Click();
            String confirmText = driver.FindElement(By.CssSelector(".alert-success")).Text; // przypisujemy do zmiennej confirmText to, co pojawia sie w wiadomosci pod cssem .alert-success
            StringAssert.Contains("Success", confirmText); // sprawdzamy czy w 
                                                           //  tekście widać Success i coś dalej, jeśli tak, to test przechodzi prawidłowo
            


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