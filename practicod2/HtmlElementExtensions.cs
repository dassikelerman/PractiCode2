using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicod2
{
    internal static class HtmlElementExtensions
    {
        public static IEnumerable<HtmlElement> QuerySelector(this HtmlElement root, Selector selector)
        {
            // HashSet לשמירת תוצאות בלי כפילויות
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();
            QuerySelectorRecursive(root, selector, results);
            return results;
        }

        private static void QuerySelectorRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            // מקבלים את כל הצאצאים כולל האלמנט עצמו
            foreach (var desc in element.Descendants())
            {
                // בודקים אם האלמנט מתאים לסלקטור הנוכחי
                if (MatchesSelector(desc, selector))
                {
                    if (selector.Child != null)
                    {
                        // אם יש סלקטור בן, מריצים את הריקורסיה עליו
                        QuerySelectorRecursive(desc, selector.Child, results);
                    }
                    else
                    {
                        // אם אין סלקטור נוסף, מוסיפים ל-HashSet
                        results.Add(desc);
                    }
                }
            }
        }

        private static bool MatchesSelector(HtmlElement element, Selector selector)
        {
            // בודק התאמה של TagName
            if (!string.IsNullOrEmpty(selector.TagName) && element.Name != selector.TagName)
                return false;

            // בודק התאמה של Id
            if (!string.IsNullOrEmpty(selector.Id) && element.Id != selector.Id)
                return false;

            // בודק שהתכונות של ה-Class קיימות ב-Element
            foreach (var cls in selector.Classes)
            {
                if (!element.Classes.Contains(cls))
                    return false;
            }

            return true;
        }
    }

}

