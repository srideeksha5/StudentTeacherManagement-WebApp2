using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace StudentTeacherManagement.E2E.Tests;

/// <summary>
/// Browser tests against a running local API and React site.
/// Set E2E_BASE_URL (default http://localhost:5173) before running.
/// </summary>
public class StudentTeacherManagementE2ETests : IDisposable
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;
    private readonly string baseUrl = Environment.GetEnvironmentVariable("E2E_BASE_URL") ?? "http://localhost:5173";

    public StudentTeacherManagementE2ETests()
    {
        var options = new ChromeOptions();
        //options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1440,1000");
        driver = new ChromeDriver(options);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
    }

    [Fact]
    public void RegistrationAndLogin_StudentCanCreateAccountAndSignIn()
    {
        var email = NewEmail();
        Register("E2E Student", email, "Student");
        Assert.Contains("Hello, E2E", wait.Until(d => d.FindElement(By.TagName("h1")).Text));
        Logout();
        Login(email);
        Assert.Contains("Hello, E2E", wait.Until(d => d.FindElement(By.TagName("h1")).Text));
    }

    [Fact]
    public void Teacher_CanCreateUpdateAndDeleteRecord()
    {
        var email = NewEmail();
        Register("E2E Teacher", email, "Teacher");
        Logout();
        Login(email);
        Assert.NotNull(((IJavaScriptExecutor)driver).ExecuteScript("return localStorage.getItem('token')"));
        var created = "Selenium created " + Guid.NewGuid().ToString("N");
        var updated = "Selenium updated " + Guid.NewGuid().ToString("N");
        driver.FindElement(By.LinkText("Records")).Click();
        driver.FindElement(By.LinkText("+ Add record")).Click();
        driver.FindElement(By.XPath("//label[contains(.,'Title')]/input")).SendKeys(created);
        driver.FindElement(By.XPath("//label[contains(.,'Description')]/textarea")).SendKeys("Created by WebDriver");
        driver.ButtonText("Create record").Click();
        wait.Until(d => d.PageSource.Contains(created));
        var record = wait.Until(d =>
    d.FindElement(By.XPath($"//article[contains(@class,'record')][.//h3[contains(text(),'{created}')]]"))
);
        record.ButtonText("Edit").Click();

        var titleLocator = By.XPath(
            "//label[contains(.,'Title')]/input");

        // Wait until the existing record has loaded.
        var title = wait.Until(d =>
        {
            var input = d.FindElement(titleLocator);

            return input.GetAttribute("value") == created
                ? input
                : null;
        });

        // Replace the existing title.
        title.Click();
        title.SendKeys(Keys.Control + "a");
        title.SendKeys(Keys.Backspace);
        title.SendKeys(updated);

        // Verify the updated input before submitting.
        Assert.Equal(updated, title.GetAttribute("value"));

        driver.ButtonText("Save changes").Click();

        // Wait for navigation back to the records page.
        wait.Until(d => d.Url.TrimEnd('/') ==
            $"{baseUrl.TrimEnd('/')}/records");

        // Verify that the updated record is displayed.
        wait.Until(d => d.PageSource.Contains(updated));
        var updatedRecord = wait.Until(d =>
    d.FindElement(By.XPath($"//article[contains(@class,'record')][.//h3[contains(text(),'{updated}')]]"))
);
        updatedRecord.ButtonText("Delete").Click();
        driver.SwitchTo().Alert().Accept();
        wait.Until(d => !d.PageSource.Contains(updated));
    }

    [Fact]
    public void Student_HasReadOnlyRecordsAccess()
    {
        Register("E2E Readonly", NewEmail(), "Student");
        driver.FindElement(By.LinkText("Records")).Click();
        Assert.Empty(driver.FindElements(By.LinkText("+ Add record")));
        Assert.Empty(driver.FindElements(By.XPath("//button[normalize-space()='Edit']")));
        Assert.Empty(driver.FindElements(By.XPath("//button[normalize-space()='Delete']")));
        Assert.Contains("Read-only view", driver.PageSource);
    }

    [Fact]
    public void Logout_ReturnsUserToLoginPage()
    {
        Register("E2E Logout", NewEmail(), "Student");
        Logout();
        Assert.Contains("Welcome back", wait.Until(d => d.FindElement(By.TagName("h1")).Text));
        Assert.Contains("/login", driver.Url);
        Assert.Null(((IJavaScriptExecutor)driver).ExecuteScript("return localStorage.getItem('token')"));
        driver.Navigate().GoToUrl($"{baseUrl}/records");
        wait.Until(d => d.Url.Contains("/login"));
    }

    private void Register(string name, string email, string role)
    {
        driver.Navigate().GoToUrl($"{baseUrl}/register");
        wait.Until(d => d.FindElement(By.XPath("//label[contains(.,'Full name')]/input")));
        driver.FindElement(By.XPath("//label[contains(.,'Full name')]/input")).SendKeys(name);
        driver.FindElement(By.XPath("//label[contains(.,'Date of birth')]/input")).SendKeys("01012000");
        new SelectElement(driver.FindElement(By.TagName("select"))).SelectByText(role);
        driver.FindElement(By.XPath("//label[contains(.,'Email')]/input")).SendKeys(email);
        driver.FindElement(By.XPath("//label[contains(.,'Password')]/input")).SendKeys("SeleniumPass123!");
        driver.ButtonText("Create account").Click();
        wait.Until(d => d.Url.TrimEnd('/') == baseUrl.TrimEnd('/') || d.PageSource.Contains("Hello,"));
    }

    private void Login(string email)
    {
        driver.Navigate().GoToUrl($"{baseUrl}/login");
        driver.FindElement(By.XPath("//label[contains(.,'Email')]/input")).SendKeys(email);
        driver.FindElement(By.XPath("//label[contains(.,'Password')]/input")).SendKeys("SeleniumPass123!");
        driver.ButtonText("Sign in").Click();
        wait.Until(d => d.PageSource.Contains("Hello,"));
    }

    private void Logout()
    {
        wait.Until(d => d.FindElement(By.XPath("//button[normalize-space()='Logout']"))).Click();
        wait.Until(d => d.Url.Contains("/login"));
    }

    private static string NewEmail() => $"selenium.{Guid.NewGuid():N}@example.com";
    public void Dispose() => driver.Quit();
}

internal static class SeleniumLocatorExtensions
{
    public static IWebElement ButtonText(this ISearchContext context, string text) =>
        context.FindElement(By.XPath($".//button[normalize-space()='{text}']"));
}
