using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace practicod2
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _instance= new HtmlHelper();

        public static HtmlHelper Instance=> _instance;

        public string[] HtmlTags { get; private set; }
        public string[] HtmlVoidTags { get; private set; }

        private HtmlHelper()
        {
                string allTagsJson = File.ReadAllText("JsonFiles/HtmlTags.json");
                string selfClosingJson = File.ReadAllText("JsonFiles/HtmlVoidTags.json");

                HtmlTags = JsonSerializer.Deserialize<string[]>(allTagsJson);
                HtmlVoidTags = JsonSerializer.Deserialize<string[]>(selfClosingJson);
        }


    }
}