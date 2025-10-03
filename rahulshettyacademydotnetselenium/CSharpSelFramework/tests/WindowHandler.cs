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
using CSharpSelFramework.Utilities;


namespace CSharpSelFramework.tests

{
    public class WindowHandler : Base
    {

        [Test]
        public void WindowHandle()

        {
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise/";
            String email = "mentor@rahulshettyacademy.com"; // szukamy na stronie tego maila i będziemy go odnajdować poprzez znalezienie czerwonego napisu
            String parentWindowId = driver.CurrentWindowHandle; // tak sobie nazwiemy główną stronę Chromium, na któej wywolywane są testy. Tam też wrócimy na koniec testu
            driver.FindElement(By.ClassName("blinkingText")).Click(); // na głównej stronie jest migajacy tekst, który chcemy kliknac, by sprawdzić jak dostac sie z Selenium do nowootwartej zakładki

            Assert.That(2, Is.EqualTo(driver.WindowHandles.Count)); //1

            String childWindowName = driver.WindowHandles[1]; //zakładka child to druga w stosunku do pierwszej, która zawsze jest testowana w Chrome Driver

            driver.SwitchTo().Window(childWindowName);
            TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector(".red")).Text); //czerwony tekst na stronie https://rahulshettyacademy.com/documents-request ma CssSelectora "red"
            String text = driver.FindElement(By.CssSelector(".red")).Text;


            // Mamy czerwony tekst: Please email us at mentor@rahulshettyacademy.com below template to receive response
            String[] splittedText = text.Split("at");
            // po splitowaniu zostaje: mentor @rahulshettyacademy.com below template to receive response 
            String[] trimmedString = splittedText[1].Trim().Split(" ");
            Assert.That(email, Is.EqualTo(trimmedString[0]));

            driver.SwitchTo().Window(parentWindowId); // wracamy do strony, mając możliwość skopiowania maila mentor@rahulshettyacademy.com jako user do logowania na stronie z tym loginem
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