using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        string sequencesPath = "sequences.txt";
        string commandsPath = "commands.txt";
        string outputPath = "genedata.txt";

        Dictionary<string, (string organism, string sequence)> proteins = LoadSequences(sequencesPath);
        string[] commands = File.ReadAllLines(commandsPath);

        using StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8);
        writer.WriteLine("MAQSIDE");
        writer.WriteLine("Генетический поиск");

        int opNumber = 1;

        foreach (string command in commands)
        {
            string[] parts = command.Split('\t');
            string opCode = parts[0].ToLower();
            string opId = opNumber.ToString("D3");
            writer.WriteLine("---");
            writer.WriteLine(opId);

            switch (opCode)
            {
                case "search":
                    string query = Decode(parts[1]);
                    bool found = false;
                    foreach (var kv in proteins)
                    {
                        string decodedSeq = Decode(kv.Value.sequence);
                        if (decodedSeq.Contains(query))
                        {
                            writer.WriteLine($"{kv.Value.organism}\t{kv.Key}");
                            found = true;
                        }
                    }
                    if (!found)
                        writer.WriteLine("NOT FOUND");
                    break;

                case "diff":
                    string name1 = parts[1];
                    string name2 = parts[2];
                    writer.WriteLine("amino-acids difference:");
                    bool missing1 = !proteins.ContainsKey(name1);
                    bool missing2 = !proteins.ContainsKey(name2);

                    if (missing1 || missing2)
                    {
                        writer.Write("MISSING:");
                        if (missing1) writer.Write($" {name1}");
                        if (missing2) writer.Write($" {name2}");
                        writer.WriteLine();
                    }
                    else
                    {
                        string seq1 = Decode(proteins[name1].sequence);
                        string seq2 = Decode(proteins[name2].sequence);
                        int diff = Diff(seq1, seq2);
                        writer.WriteLine(diff);
                    }
                    break;

                case "mode":
                    string target = parts[1];
                    writer.WriteLine("amino-acid occurs:");
                    if (!proteins.ContainsKey(target))
                    {
                        writer.WriteLine($"MISSING: {target}");
                    }
                    else
                    {
                        string decoded = Decode(proteins[target].sequence);
                        string mode = Mode(decoded);
                        writer.WriteLine(mode);
                    }
                    break;
            }

            opNumber++;
        }
    }

    static Dictionary<string, (string organism, string sequence)> LoadSequences(string path)
    {
        var dict = new Dictionary<string, (string, string)>();
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('\t');
            if (parts.Length == 3)
                dict[parts[0]] = (parts[1], parts[2]);
        }
        return dict;
    }

    static string Decode(string protein)
    {
        StringBuilder pr = new StringBuilder();
        int i = 0;
        while (i < protein.Length)
        {
            if (char.IsDigit(protein[i]))
            {
                int start = i;
                while (i < protein.Length && char.IsDigit(protein[i])) i++;
                int count = int.Parse(protein.Substring(start, i - start));
                if (i < protein.Length)
                {
                    char symbol = protein[i];
                    pr.Append(new string(symbol, count));
                    i++;
                }
            }
            else
            {
                pr.Append(protein[i]);
                i++;
            }
        }
        return pr.ToString();
    }

    static int Diff(string a, string b)
    {
        int minLen = Math.Min(a.Length, b.Length);
        int diff = 0;
        for (int i = 0; i < minLen; i++)
            if (a[i] != b[i]) diff++;
        diff += Math.Abs(a.Length - b.Length);
        return diff;
    }

    static string Mode(string protein)
    {
        Dictionary<char, int> counts = new();
        foreach (char ch in protein)
        {
            if (counts.ContainsKey(ch)) counts[ch]++;
            else counts[ch] = 1;
        }

        int max = 0;
        char result = ' ';
        foreach (var kv in counts)
        {
            if (kv.Value > max || (kv.Value == max && kv.Key < result))
            {
                max = kv.Value;
                result = kv.Key;
            }
        }
        return $"{result} {max}";
    }
}
