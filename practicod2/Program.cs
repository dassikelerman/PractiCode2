

using practicod2;
using System.Text.RegularExpressions;
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}

string html = await Load("https://forum.netfree.link:20907");
string cleanHtml = new Regex(@"\s+").Replace(html, " ");
List<string> htmlLines = new Regex("<(.*?)>").Split(cleanHtml).Where(s => s.Length > 0).ToList();

var root = HtmlElement.BuildTree(htmlLines);

var selector = new Selector
{
    TagName = "li",
    Classes = new List<string> { "nav-item" }
};

// נפעיל את השאילתה על העץ שנבנה
var matchingElements = root.QuerySelector(selector);
 
Console.WriteLine($"found {matchingElements.Count()} solutions:");
foreach (var el in matchingElements)
{
    Console.WriteLine($"<{el.Name} id='{el.Id}' class='{string.Join(" ", el.Classes)}'> {el.InnerHtml}");
}
