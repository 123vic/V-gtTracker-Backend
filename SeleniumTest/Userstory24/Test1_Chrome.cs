using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace SeleniumTest.Userstory24;

[TestClass]
public class US24_Test1_Chrome
{
    [TestMethod]
    public void ListResults_FromTyping_InSearchBar()
    {
        // Arrange
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://www.example.com"); // Replace with the actual URL
        // Act
        IWebElement searchBar = driver.FindElement(By.Id("search-bar")); // Replace with the actual ID of the search bar
        searchBar.SendKeys("I");
        System.Threading.Thread.Sleep(2000); // Wait for the results to load
        // Assert
        IList<IWebElement> results = driver.FindElements(By.ClassName("result-item")); // Replace with the actual class name of the result items
        Assert.IsTrue(results.Count > 0, "No results found for the search term 'I'.");
        // Clean up
        driver.Quit();
    }
}
