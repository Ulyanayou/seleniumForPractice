using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace practice_for_selenium;

public class Tests
{
    public WebDriver driver;
    public WebDriverWait wait;
    public string BaseUrl = "https://staff-testing.testkontur.ru/";
    public string Login = "test@test.test";
    public string Password = "testtesttest";

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }

    private void Authorize()
    {
        driver.Navigate().GoToUrl(BaseUrl);

        var usernameInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Username")));
        usernameInput.SendKeys(Login);

        var passwordInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Password")));
        passwordInput.SendKeys(Password);

        var submitButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.Name("button")));
        submitButton.Click();

        wait.Until(ExpectedConditions.UrlContains("news"));
        wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='Title']")));
    }

    [Test]
    public void LoginOpensNewsPage()
    {
        Authorize();
        Assert.That(driver.Title, Does.Contain("Новости"), "После авторизации должна открыться страница новостей.");
    }

    [Test]
    public void MenuNavigationOpensCommunitiesPage()
    {
        Authorize();

        var sideMenuButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='SidebarMenuButton']")));
        sideMenuButton.Click();

        wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='SidePage__root']")));

        var communityLink = driver.FindElements(By.CssSelector("[data-tid='Community']"))
            .First(element => element.Displayed);
        communityLink.Click();

        wait.Until(ExpectedConditions.UrlToBe(BaseUrl + "communities"));
        var pageTitleElement = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='Title']")));

        Assert.That(pageTitleElement.Text, Does.Contain("Сообщества"), "После перехода через меню должен открыться раздел 'Сообщества'.");
    }

    [Test]
    public void SearchByNameWorks()
    {
        Authorize();

        var searchBar = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='SearchBar']")));
        searchBar.Click();

        var searchInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='SearchBar'] input")));
        searchInput.SendKeys("агапова алиса алексеевна");

        Assert.That(searchInput.GetAttribute("value"), Does.Contain("агапова алиса алексеевна"), "В поле поиска должен отобразиться введенный поисковый запрос.");
    }

    [Test]
    public void ProfileSettingsOpen() // Я понимаю, что этот тест тестирует только фронтенд
    {
        Authorize();
        
        var profileMenuButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='ProfileMenu'] button")));
        profileMenuButton.Click();

        var settingsItem = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='Settings']")));
        settingsItem.Click();

        var settingsHeader = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='ModalPageHeader']")));

        Assert.That(settingsHeader.Displayed, Is.True, "После клика по пункту меню должен открыться экран 'Настройки'.");
    }

    [Test]
    public void VersionLinkOpensChangeLog() // Я понимаю, что этот тест тестирует только фронтенд
    {
        Authorize();

        var sideMenuButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='SidebarMenuButton']")));
        sideMenuButton.Click();

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        var versionLink = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='SidePage__root'] [data-tid='Version']")));
        versionLink.Click();

        var changeLogHeader = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("[data-tid='modal-content'] h1")));

        Assert.That(changeLogHeader.Text, Does.Contain("Журнал изменений"), "После клика по версии должен отображаться заголовок 'Журнал изменений'.");
    }
}
