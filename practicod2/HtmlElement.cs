using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace practicod2
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }

        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }

        public HtmlElement()
        {
            Attributes = new List<string>();
            Classes = new List<string>();
            Children = new List<HtmlElement>();
        }
        public static HtmlElement BuildTree(List<string> lines)
        {
            var helper = HtmlHelper.Instance;

            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement currentElement = root;

            foreach (var line in lines)
            {
                string trimmedLine = line.Trim();
                if (string.IsNullOrEmpty(trimmedLine)) continue;

                string firstWord = trimmedLine.Split(' ')[0];

                // סיום ה-HTML
                if (firstWord == "html/") break;

                // תגית סוגרת
                if (firstWord.StartsWith("/"))
                {
                    if (currentElement.Parent != null)
                        currentElement = currentElement.Parent;
                    continue;
                }

                // תגית HTML קיימת
                if (Array.Exists(helper.HtmlTags, tag => tag == firstWord))
                {
                    HtmlElement newElement = new HtmlElement
                    {
                        Name = firstWord,
                        Parent = currentElement
                    };
                    currentElement.Children.Add(newElement);

                    // פרק את השארית ל-Attributes
                    string rest = trimmedLine.Substring(firstWord.Length).Trim();
                    if (!string.IsNullOrEmpty(rest))
                    {
                        var matches = new Regex("([^\\s]*?)=\"(.*?)\"").Matches(rest);
                        foreach (Match match in matches)
                        {
                            string key = match.Groups[1].Value;
                            string value = match.Groups[2].Value;

                            newElement.Attributes.Add($"{key}={value}");

                            if (key == "id") newElement.Id = value;
                            if (key == "class") newElement.Classes.AddRange(value.Split(' '));
                        }
                    }

                    // בדיקה אם התגית סוגרת את עצמה
                    if (!rest.EndsWith("/") && !Array.Exists(helper.HtmlVoidTags, tag => tag == firstWord))
                    {
                        currentElement = newElement; // פנימי, נעבור לרמה הבאה
                    }

                    continue;
                }

                // טקסט פנימי
                currentElement.InnerHtml += trimmedLine;
            }

            return root;
        }

        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this); // נתחיל מהאלמנט הנוכחי

            while (queue.Count > 0)
            {
                HtmlElement current = queue.Dequeue(); // מוציאים את הראשון בתור
                yield return current; // מחזירים אותו החוצה (באמצעות yield)

                // מוסיפים את כל הילדים שלו לתור כדי לעבד אותם באיטרציות הבאות
                if (current.Children != null)
                {
                    foreach (var child in current.Children)
                    {
                        queue.Enqueue(child);
                    }
                }
            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            HtmlElement current = this.Parent; // מתחילים מהאבא של הנוכחי

            while (current != null)
            {
                yield return current; // מחזירים את האב הנוכחי
                current = current.Parent; // ממשיכים לאב הבא
            }
        }
    }

}

