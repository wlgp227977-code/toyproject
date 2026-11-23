using System.Collections.Generic;
using UnityEngine;

public class StringTable
{
    private Dictionary<Languages, Dictionary<string, string>> tables
        = new Dictionary<Languages, Dictionary<string, string>>();

    public void Load(Languages language, TextAsset csv)
    {
        if(csv == null)
        {
            Debug.LogWarning($"{language} CSV 파일이 없습니다.");
            return;
        }

        Dictionary<string, string> strings =
            new Dictionary<string, string>();

        string[] lines = csv.text.Split('\n');

        for(int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim().TrimStart('\uFEFF');

            if(string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            int commaIndex = line.IndexOf(',');

            if(commaIndex < 0)
            {
                continue;
            }

            string id = line.Substring(0, commaIndex).Trim();
            string value = line.Substring(commaIndex + 1).Trim();

            if(string.IsNullOrEmpty(id))
            {
                continue;
            }

            strings[id] = value;
        }

        tables[language] = strings;
    }

    public string Get(string id)
    {
        if(tables.TryGetValue(Variables.Language, out var strings))
        {
            if(strings.TryGetValue(id, out string value))
            {
                return value;
            }
        }

        if(tables.TryGetValue(Languages.Korean, out var korean))
        {
            if(korean.TryGetValue(id, out string value))
            {
                return value;
            }
        }

        Debug.LogWarning($"String Table에 없는 ID: {id}");
        return id;
    }
}
