using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework.Constraints;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;


namespace CSharpSelFramework.pageObjects
{
    public class LoginPage
    {
        //driver.FindElement(By.Id("username"))
        //By.Id("username")
        //driver.FindElement(By.Name("password")).SendKeys("learning");
        //driver.FindElement(By.XPath("//div[@class='form-group'][5]/label/span/input")).Click();
        //driver.FindElement(By.XPath("//input[@value='Sign In']")).Click(); // klikamy w przycisk Sign In :)
        //this.driver = driver;
        private IWebDriver driver;
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this); // InitElements inicjuje driver. Do tego this (Page / class object) - jak ma obiekt z klasy, patrzy na wszystkie pliki z annotacji i leci po wszystkich plikach


        }
        //Pageobject factory
        [FindsBy(How = How.Id,Using = "username")]
        private IWebElement username; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci username

        //Pageobject factory
        [FindsBy(How = How.Id,Using = "password")]
        private IWebElement password; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci password

        //Pageobject factory
        [FindsBy(How = How.XPath,Using = "//div[@class='form-group'][5]/label/span/input")]
        private IWebElement checkBox; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci

        [FindsBy(How = How.CssSelector,Using = "input[value='Sign In']")]
        private IWebElement signInButton; // musi byc private, zeby tutaj nie mozna bylo w zaden sposob w tescie zmienic wartosci  

        public void validLogin(string user, string pass)
        {
            username.SendKeys(user);
            password.SendKeys(pass);
            checkBox.Click();
            signInButton.Click();
            return new ProductsPage(driver);
        }      

        public IWebElement getUserName() // stad pobrany jest username, dzieki ktoremu dziala enkapsulacja

        {
            return username; //koncept o nazwie enkapsulacja - czyli gettery i settery / idea get-set
        }
    }
}