namespace Console_Exercises;

public class ExceptionsExercise
{
    public List<int> ParseNumbers(string input)
    {
        List<int> numbers = new List<int>();
        string[] parts = input.Split(",");

        foreach (string part in parts)
        {
            try
            {
                int number = int.Parse(part);
                numbers.Add(number);
            }
            catch (FormatException)
            {
                Console.WriteLine("Entry discarded");
            }
        }

        numbers.Sort((a, b) => b.CompareTo(a));
        return numbers;
    }
    
    public WordsFile ReadWordsFile(string filePath)
    {
        WordsFile result = new WordsFile();

        try
        {
            string commaSeparatedText = "";
            using (StreamReader getText = new StreamReader(filePath))
            {
                commaSeparatedText = getText.ReadToEnd();
            }

            result.Words = commaSeparatedText.Split(",");
            result.Success = true;
            result.Message = "Success";
        }
        catch (FileNotFoundException)
        {
            result.Success = false;
            result.Message = "File not found";
        }

        return result;
    }
}