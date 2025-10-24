//McCormick
//13.9.25
//Not Copywrited

//open the website with selinium

using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System.Collections.Generic;
using OpenQA.Selenium.DevTools.V139.Audits;

//constants
List<string> objects = new List<string> {"Cursor", "Grandma", "Farm", "Factory", "Mine", "Shipment", "Alchemy lab", "Portal", "Time machine", "Antimatter condenser"};
List<string> upgrades = new List<string>
{ "Reinforced index finger", "Carpal tunnel prevention cream", "Ambidextrous", "Thousand fingers", "Million fingers", "Billion fingers", "Trillion fingers", "Forwards from grandma", "Steel-plated rolling pins", "Lubricated dentures", "Cheap hoes", "Fertilizer", "Cookie trees", "Sturdier conveyor belts", "Child labor", "Sweatshop", "Sugar gas", "Megadrill", "Ultradrill", "Vanilla nebulae", "Wormholes", "Frequent flyer", "Antimony", "Essence of dough", "True chocolate", "Ancient tablet", "Insane oatling workers", "Soul bond", "Flux capacitors", "Time paradox resolver", "Quantum conundrum", "Kitten helpers", "Kitten workers", "Oatmeal raisin cookies", "Peanut butter cookies", "Plain cookies", "Coconut cookies", "White chocolate cookies", "Macadamia nut cookies", "Double-chip cookies", "Sugar cookies", "White chocolate macadamia nut cookies", "All-chocolate cookies", "Quadrillion fingers", "Prune juice", "Genetically-modified cookies", "Radium reactors", "Ultimadrill", "Warp drive", "Ambrosia", "Sanity dance", "Causality enforcer", "Lucky day", "Serendipity", "Kitten engineers", "Dark chocolate-coated cookies", "White chocolate-coated cookies", "Farmer grandmas", "Worker grandmas", "Miner grandmas", "Cosmic grandmas", "Transmuted grandmas", "Altered grandmas", "Bingo center/Research facility", "Specialized chocolate chips", "Designer cocoa beans", "Ritual rolling pins", "Underworld ovens", "One mind", "Exotic nuts", "Communal brainsweep", "Arcane sugar", "Elder Pact", "Elder Pledge", "Plastic mouse", "Iron mouse", "Titanium mouse", "Adamantium mouse", "Eclipse cookies", "Zebra cookies", "Quintillion fingers", "Elder Covenant", "Revoke Elder Covenant", "Get lucky", "Sacrificial rolling pins", "Snickerdoodles", "Stroopwafels", "Macaroons", "Empire biscuits" };
var driver = new ChromeDriver();


driver.Navigate().GoToUrl("http://localhost:8000/");
var JavaScriptExecutor = (IJavaScriptExecutor)driver;
Thread.Sleep(3000);

//starting cookies
for (int i = 0; i < 15; i++)
{
    click();
}


// Store the log messages in a variable.
var cookes = JavaScriptExecutor.ExecuteScript("return Game.cookies");
Console.WriteLine(cookes);

//begin main loop
while (true)
{
    //check for upgrades highest > lowest
    var obj = bestAvailableObjects(objects);
    if (obj != null)
    {
        JavaScriptExecutor.ExecuteScript($"Game.Objects['{obj}'].buy()");
    }

    var upg = bestAvailableUpgrade(upgrades);
    Console.WriteLine(upg);
    if (upg != null)
    {
        JavaScriptExecutor.ExecuteScript($"Game.Upgrades['{upg}'].buy()");
    }
    Thread.Sleep(2);
    click();
}


void click()
{
    JavaScriptExecutor.ExecuteScript("Game.ClickCookie()");
}

string bestAvailableObjects(List<string> objectList)
{
    for (int i = objectList.Count - 1; i >= 0; i--)
    {
        //check object price and fetch our own money
        double price = Convert.ToDouble(
            JavaScriptExecutor.ExecuteScript($"return Game.Objects['{objectList[i]}'].price;"));
        double money = Convert.ToDouble(JavaScriptExecutor.ExecuteScript("return Game.cookies;"));
        if (price <= money)
        {
            return objectList[i];
        }
    }

    return null;
}

string bestAvailableUpgrade(List<string> upgradeList)
{
    for (int i = upgradeList.Count - 1; i >= 0; i--)
    {
        double price = Convert.ToDouble(
            JavaScriptExecutor.ExecuteScript($"return Game.Upgrades['{upgradeList[i]}'].basePrice;")
        );
        double money = Convert.ToDouble(
            JavaScriptExecutor.ExecuteScript("return Game.cookies;")
        );
        if (price <= money)
        {
            Console.WriteLine(upgradeList[i]);
            return upgradeList[i];  
        }
    }
    return null;
}