using System.Text.RegularExpressions;
using HtmlAgilityPack;

Dictionary<string, string> cat = new()
{
    ["oshidashi"] = "pushing", ["okuridashi"] = "pushing",
    ["oshitaoshi"] = "pushing", ["okuritaoshi"] = "pushing",
    ["tsukidashi"] = "pushing", ["tsukitaoshi"] = "pushing",

    ["kimedashi"] = "grappling", ["kimetaoshi"] = "grappling",
    ["yorikiri"] = "grappling", ["yoritaoshi"] = "grappling",
    ["abisetaoshi"] = "grappling", ["tsuridashi"] = "grappling",
    ["utchari"] = "grappling", ["tsuriotoshi"] = "grappling",
    ["okuritsuridashi"] = "grappling", ["okuritsuriotoshi"] = "grappling",

    ["shitatenage"] = "throwing", ["shitatedashinage"] = "throwing",
    ["shitatehineri"] = "throwing", ["uwatenage"] = "throwing",
    ["uwatedashinage"] = "throwing", ["uwatehineri"] = "throwing",
    ["kotenage"] = "throwing", ["kotehineri"] = "throwing",
    ["sukuinage"] = "throwing", ["kubinage"] = "throwing",
    ["makiotoshi"] = "throwing", ["okurinage"] = "throwing",
    ["kainahineri"] = "throwing", ["amiuchi"] = "throwing",
    ["kubihineri"] = "throwing", ["tokkurinage"] = "throwing",
    ["ipponzeoi"] = "throwing", ["tsutaezori"] = "throwing",
    ["nichonage"] = "throwing", ["koshinage"] = "throwing",
    ["yaguranage"] = "throwing",

    ["tottari"] = "unbalancing", ["hikkake"] = "unbalancing",
    ["sakatottari"] = "unbalancing", ["hatakikomi"] = "unbalancing",
    ["tsukiotoshi"] = "unbalancing", ["hikiotoshi"] = "unbalancing",
    ["katasukashi"] = "unbalancing", ["sokubiotoshi"] = "unbalancing",
    ["okurihikiotoshi"] = "unbalancing", ["harimanage"] = "unbalancing",

    ["sotogake"] = "exotic", ["kirikaeshi"] = "exotic",
    ["watashikomi"] = "exotic", ["kakenage"] = "exotic",
    ["uchigake"] = "exotic", ["ashitori"] = "exotic",
    ["susoharai"] = "exotic", ["uchimuso"] = "exotic",
    ["komatasukui"] = "exotic", ["kekaeshi"] = "exotic",
    ["ketaguri"] = "exotic", ["kawazugake"] = "exotic",
    ["chongake"] = "exotic", ["nimaigeri"] = "exotic",
    ["susotori"] = "exotic", ["kozumatori"] = "exotic",
    ["sotokomata"] = "exotic",
    ["ushiromotare"] = "exotic", ["waridashi"] = "exotic",
    ["osakate"] = "exotic", ["zubuneri"] = "exotic",
    ["tasukizori"] = "exotic", ["mitokorozeme"] = "exotic",
    ["gasshohineri"] = "exotic", ["sabaori"] = "exotic",
    ["tsumatori"] = "exotic", ["yobimodoshi"] = "exotic",
    ["okurigake"] = "exotic", ["izori"] = "exotic",
};

HashSet<string> excluded = new()
{
    "hansoku", "isamiashi", "tsukihiza", "tsukite",
    "koshikudake", "fumidashi", "fusen",
};

Dictionary<string, double> globalPct = new()
{
    ["pushing"] = 31.95, ["grappling"] = 31.11,
    ["throwing"] = 13.99, ["unbalancing"] = 14.94,
    ["exotic"] = 1.40,
};

string[] catNames = ["pushing", "grappling", "throwing", "unbalancing", "exotic"];
string[] catLabels = ["Pushing", "Grappling", "Throwing", "Unbalancing", "Exotic"];

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: dotnet run -- <rikishi_id> [rikishi_id ...]");
    Console.Error.WriteLine("Example: dotnet run -- 12231");
    Console.Error.WriteLine("Example: dotnet run -- 12231 12270 12664");
    return;
}

var ids = args.Select(a => { int.TryParse(a, out int id); return id; }).Where(id => id > 0).ToArray();
if (ids.Length == 0) { Console.Error.WriteLine("No valid IDs."); return; }

using HttpClient http = new();
http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
http.DefaultRequestHeaders.Add("Accept", "text/html,application/json,*/*");
http.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");

foreach (int id in ids)
{
    string html = await http.GetStringAsync($"https://sumodb.sumogames.de/Rikishi_kim.aspx?r={id}");
    HtmlDocument doc = new();
    doc.LoadHtml(html);
    HtmlNode? table = doc.DocumentNode.SelectSingleNode("(//table[@class='ro_left'])[1]");
    var rows = table?.SelectNodes(".//tr");
    if (rows == null) { Console.Error.WriteLine($"No data for ID {id}"); continue; }

    int total = 0;
    var counts = new Dictionary<string, int>();
    foreach (string c in catNames) counts[c] = 0;

    foreach (HtmlNode row in rows)
    {
        var name = row.SelectSingleNode(".//td[@class='rb_kim']")?.InnerText.Trim().ToLowerInvariant();
        var cntText = row.SelectSingleNode(".//td[@class='right']")?.InnerText.Trim();
        if (name == null || cntText == null) continue;
        if (!int.TryParse(Regex.Replace(cntText, @"[^0-9]", ""), out int cnt) || cnt <= 0) continue;
        if (excluded.Contains(name)) continue;
        if (cat.TryGetValue(name, out var c)) counts[c] += cnt;
        total += cnt;
    }

    if (total == 0) { Console.Error.WriteLine($"No valid wins found for ID {id}"); continue; }

    var scores = new Dictionary<string, double>();
    foreach (string c in catNames)
    {
        double pct = (double)counts[c] / total * 100;
        double score = Math.Round(pct / globalPct[c] * 4, 1);
        if (score < 0) score = 0;
        if (score > 10) score = 10;
        scores[c] = score;
    }

    string label = catNames.OrderByDescending(c => scores[c]).First();
    string labelName = catLabels[Array.IndexOf(catNames, label)];

    Console.WriteLine($$"""
fightingStyle:{{id}} {
  "label": "{{labelName}}",
  "pushing": {{scores["pushing"]}},
  "unbalancing": {{scores["unbalancing"]}},
  "grappling": {{scores["grappling"]}},
  "throwing": {{scores["throwing"]}},
  "exotic": {{scores["exotic"]}}
}
""");

    if (ids.Length > 1) await Task.Delay(600);
}
