using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class DictionaryData
{
    public string Name { get; set; }
    public Dictionary<string, List<string>> Words { get; set; } = new();
}

class Program
{
    static List<DictionaryData> dictionaries = new();
    static string folder = "Dictionaries";

    static void Main()
    {
        Directory.CreateDirectory(folder);
        LoadDictionaries();

        while (true)
        {
            Console.Clear();

            Console.WriteLine("===== СЛОВНИКИ =====");
            Console.WriteLine("1. Створити словник");
            Console.WriteLine("2. Обрати словник");
            Console.WriteLine("3. Список словників");
            Console.WriteLine("0. Вихід");

            Console.Write("Вибір: ");
            string choice = Console.ReadLine();

            if (choice == "1")
                CreateDictionary();
            else if (choice == "2")
                SelectDictionary();
            else if (choice == "3")
                ShowDictionaries();
            else if (choice == "0")
                break;
        }
    }

    static void CreateDictionary()
    {
        Console.Clear();

        Console.Write("Введіть тип словника: ");
        string name = Console.ReadLine();

        if (dictionaries.Any(x => x.Name == name))
        {
            Console.WriteLine("Такий словник вже існує.");
            Console.ReadKey();
            return;
        }

        DictionaryData dictionary = new DictionaryData
        {
            Name = name
        };

        dictionaries.Add(dictionary);
        SaveDictionary(dictionary);

        Console.WriteLine("Словник створено.");
        Console.ReadKey();
    }

    static void ShowDictionaries()
    {
        Console.Clear();

        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Словників немає.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < dictionaries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {dictionaries[i].Name}");
        }

        Console.ReadKey();
    }

    static void SelectDictionary()
    {
        Console.Clear();

        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Словників немає.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < dictionaries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {dictionaries[i].Name}");
        }

        Console.WriteLine("0. Назад");

        Console.Write("Вибір: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
            return;

        if (choice == 0)
            return;

        if (choice < 1 || choice > dictionaries.Count)
            return;

        DictionaryMenu(dictionaries[choice - 1]);
    }

    static void DictionaryMenu(DictionaryData dictionary)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine($"===== {dictionary.Name} =====");
            Console.WriteLine("1. Додати слово");
            Console.WriteLine("2. Додати переклад");
            Console.WriteLine("3. Замінити слово");
            Console.WriteLine("4. Замінити переклад");
            Console.WriteLine("5. Видалити слово");
            Console.WriteLine("6. Видалити переклад");
            Console.WriteLine("7. Знайти переклад");
            Console.WriteLine("8. Показати всі слова");
            Console.WriteLine("9. Експортувати слово");
            Console.WriteLine("0. Назад");

            Console.Write("Вибір: ");
            string choice = Console.ReadLine();

            if (choice == "1")
                AddWord(dictionary);
            else if (choice == "2")
                AddTranslation(dictionary);
            else if (choice == "3")
                ReplaceWord(dictionary);
            else if (choice == "4")
                ReplaceTranslation(dictionary);
            else if (choice == "5")
                DeleteWord(dictionary);
            else if (choice == "6")
                DeleteTranslation(dictionary);
            else if (choice == "7")
                FindTranslation(dictionary);
            else if (choice == "8")
                ShowWords(dictionary);
            else if (choice == "9")
                ExportWord(dictionary);
            else if (choice == "0")
                return;
        }
    }

    static void AddWord(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Таке слово вже існує.");
            Console.ReadKey();
            return;
        }

        Console.Write("Переклад: ");
        string translation = Console.ReadLine();

        dictionary.Words[word] = new List<string>
        {
            translation
        };

        SaveDictionary(dictionary);

        Console.WriteLine("Слово додано.");
        Console.ReadKey();
    }

    static void AddTranslation(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Слово не знайдено.");
            Console.ReadKey();
            return;
        }

        Console.Write("Новий переклад: ");
        string translation = Console.ReadLine();

        if (!dictionary.Words[word].Contains(translation))
            dictionary.Words[word].Add(translation);

        SaveDictionary(dictionary);

        Console.WriteLine("Переклад додано.");
        Console.ReadKey();
    }

    static void ReplaceWord(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Старе слово: ");
        string oldWord = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(oldWord))
        {
            Console.WriteLine("Слово не знайдено.");
            Console.ReadKey();
            return;
        }

        Console.Write("Нове слово: ");
        string newWord = Console.ReadLine();

        if (dictionary.Words.ContainsKey(newWord))
        {
            Console.WriteLine("Таке слово вже існує.");
            Console.ReadKey();
            return;
        }

        List<string> translations = dictionary.Words[oldWord];

        dictionary.Words.Remove(oldWord);
        dictionary.Words[newWord] = translations;

        SaveDictionary(dictionary);

        Console.WriteLine("Слово замінено.");
        Console.ReadKey();
    }

    static void ReplaceTranslation(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Слово не знайдено.");
            Console.ReadKey();
            return;
        }

        List<string> translations = dictionary.Words[word];

        for (int i = 0; i < translations.Count; i++)
            Console.WriteLine($"{i + 1}. {translations[i]}");

        Console.Write("Номер перекладу: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= translations.Count)
            return;

        Console.Write("Новий переклад: ");
        string newTranslation = Console.ReadLine();

        translations[index] = newTranslation;

        SaveDictionary(dictionary);

        Console.WriteLine("Переклад замінено.");
        Console.ReadKey();
    }

    static void DeleteWord(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (dictionary.Words.Remove(word))
        {
            SaveDictionary(dictionary);
            Console.WriteLine("Слово та всі його переклади видалено.");
        }
        else
        {
            Console.WriteLine("Слово не знайдено.");
        }

        Console.ReadKey();
    }

    static void DeleteTranslation(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Слово не знайдено.");
            Console.ReadKey();
            return;
        }

        List<string> translations = dictionary.Words[word];

        if (translations.Count == 1)
        {
            Console.WriteLine("Не можна видалити останній переклад.");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < translations.Count; i++)
            Console.WriteLine($"{i + 1}. {translations[i]}");

        Console.Write("Номер перекладу: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= translations.Count)
            return;

        translations.RemoveAt(index);

        SaveDictionary(dictionary);

        Console.WriteLine("Переклад видалено.");
        Console.ReadKey();
    }

    static void FindTranslation(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Введіть слово: ");
        string word = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Переклад не знайдено.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Переклади:");

        foreach (string translation in dictionary.Words[word])
            Console.WriteLine("- " + translation);

        Console.ReadKey();
    }

    static void ShowWords(DictionaryData dictionary)
    {
        Console.Clear();

        foreach (var item in dictionary.Words)
        {
            Console.WriteLine(item.Key + ": " +
                              string.Join(", ", item.Value));
        }

        Console.ReadKey();
    }

    static void ExportWord(DictionaryData dictionary)
    {
        Console.Clear();

        Console.Write("Слово: ");
        string word = Console.ReadLine();

        if (!dictionary.Words.ContainsKey(word))
        {
            Console.WriteLine("Слово не знайдено.");
            Console.ReadKey();
            return;
        }

        string fileName = word + "_result.txt";

        File.WriteAllText(
            fileName,
            word + " - " +
            string.Join(", ", dictionary.Words[word]));

        Console.WriteLine($"Результат збережено у {fileName}");
        Console.ReadKey();
    }

    static void SaveDictionary(DictionaryData dictionary)
    {
        string fileName = Path.Combine(
            folder,
            dictionary.Name.Replace(" ", "_") + ".json");

        string json = JsonSerializer.Serialize(
            dictionary,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(fileName, json);
    }

    static void LoadDictionaries()
    {
        foreach (string file in Directory.GetFiles(folder, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(file);

                DictionaryData dictionary =
                    JsonSerializer.Deserialize<DictionaryData>(json);

                if (dictionary != null)
                    dictionaries.Add(dictionary);
            }
            catch
            {
            }
        }
    }
}