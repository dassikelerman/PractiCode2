using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicod2
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector()
        {
            Classes = new List<string>();
        }

        // פונקציה סטטית שמקבלת מחרוזת של שאילתה ומחזירה אובייקט Selector
        public static Selector FromString(string query, HtmlHelper helper)
        {
            // מפרקים את השאילתה לפי רווחים → כל רמה
            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();       // אובייקט שורש זמני
            Selector current = root;

            foreach (var level in levels)
            {
                // יוצרים סלקטור חדש לכל רמה
                Selector sel = new Selector();
                sel.Parent = current;
                current.Child = sel;

                // מפרקים לפי # ו-.
                string remaining = level;
                int hashIndex = remaining.IndexOf('#');
                int dotIndex = remaining.IndexOf('.');

                // Id
                if (hashIndex >= 0)
                {
                    int end = dotIndex >= 0 ? dotIndex : remaining.Length;
                    sel.Id = remaining.Substring(hashIndex + 1, end - hashIndex - 1);
                    remaining = remaining.Remove(hashIndex, end - hashIndex);
                }

                // Classes
                while ((dotIndex = remaining.IndexOf('.')) >= 0)
                {
                    int nextDot = remaining.IndexOf('.', dotIndex + 1);
                    int end = nextDot >= 0 ? nextDot : remaining.Length;
                    string className = remaining.Substring(dotIndex + 1, end - dotIndex - 1);
                    sel.Classes.Add(className);
                    remaining = remaining.Remove(dotIndex, end - dotIndex);
                }

                // TagName
                if (!string.IsNullOrEmpty(remaining) && Array.Exists(helper.HtmlTags, tag => tag == remaining))
                {
                    sel.TagName = remaining;
                }

                current = sel; // מתקדמים לרמה הבאה
            }

            return root.Child; // מחזירים את השורש האמיתי
        }
    }

}

