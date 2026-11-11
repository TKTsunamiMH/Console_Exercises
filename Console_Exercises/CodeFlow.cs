namespace Console_Exercises;

public class CodeFlow
{
    public void ExecuteMusicInstrument()
    {
        Console.WriteLine("Enter a name of a music instrument:");
        string instrumentName = Console.ReadLine();
        string instrumentNameLowercase = instrumentName.ToLower();
        Console.WriteLine("You entered: " + instrumentNameLowercase);
    }

    public void GetUserNameInput()
    {
        Console.WriteLine("Enter your family name:");
        string familyName = Console.ReadLine();
        Console.WriteLine("Enter your first name:");
        string firstName = Console.ReadLine();
        Console.WriteLine($"{firstName.ToUpper()} {familyName.ToUpper()} joined the firm");
    }

    public void GetUserNameInputArray()
    {
        Console.WriteLine("Enter your first name and your family name:");
        string userName = Console.ReadLine();
        string[] userNameArray = userName.Split(" ");
        Console.WriteLine($"{userNameArray[1].ToUpper()}, {userNameArray[0].ToLower()}: present");
    }

    public void CheckForGlutenIntolerance()
    {
        Console.WriteLine("Do you have a gluten intolerance? (yes/no)");
        string response = Console.ReadLine();
        if (response.ToLower() == "yes")
        {
            Console.WriteLine("You will be served gluten free food");
        }
        else if(response.ToLower() == "no")
        {
            Console.WriteLine("The regular menu will apply");
        }
        else
        {
            Console.WriteLine("Unable to decide preference");
        }
    }

    public void CheckTextForSuspiciousLine()
    {
        Console.WriteLine("Enter some text:");
        string userInput = Console.ReadLine();
        if (userInput.ToLower().Contains("drop database"))
        {
            Console.WriteLine("Error 103: unable to process");
        }
    }

    public void SignUp()
    {
        Console.WriteLine("Enter a password:");
        string password = Console.ReadLine();
        if (password.Length < 7)
        {
            Console.WriteLine("Password must be at least seven characters long.");
        }
        Console.WriteLine("Enter an e-mail address:");
        string email = Console.ReadLine();
        if (!email.EndsWith(".se") && !email.EndsWith(".com"))
        {
            Console.WriteLine("Only .se or .com e-mail addresses are accepted.");
        }
        if (password.Length >= 7 && (email.EndsWith(".se") || email.EndsWith(".com")))
        {
            Console.WriteLine("Account has been created.");
        }
    }

    public void SentenceWithAtLeastSevenWords()
    {
        Console.WriteLine("Enter a sentence with at least seven words:");
        string sentence = Console.ReadLine();
        string[] words = sentence.Split(" ");
        if (words.Length < 7)
        {
            Console.WriteLine("Not a correct sentence");
        }
        else
        {
            Console.WriteLine("Sentence accepted");
        }
    }
    
    public void TotalAmount()
    {
        int[] balances = { 5506, 291, 500, 482, 963};
        int total = 0;
        foreach (int balance in balances)
        {
            total += balance;
        }
        Console.WriteLine($"Total amount: {total}");
    }
    
    public void AlternateWordCase()
    {
        Console.WriteLine("Enter some text:");
        string input = Console.ReadLine();
        string[] words = input.Split(" ");
        for (int i = 0; i < words.Length; i++)
        {
            if (i % 2 == 0)
            {
                words[i] = words[i].ToUpper();
            }
            else
            {
                words[i] = words[i].ToLower();
            }
        }
        string result = string.Join(" ", words);
        Console.WriteLine(result);
    }
    
    public void LongWordIndicator()
    {
        Console.WriteLine("Enter some text:");
        string input = Console.ReadLine();
        string[] words = input.Split(" ");
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 6)
            {
                words[i] = words[i] + " (long word)";
            }
        }
        string result = string.Join(" ", words);
        Console.WriteLine(result);
    }
    
    public void RepeatWordsByLength()
    {
        Console.WriteLine("Enter some text:");
        string input = Console.ReadLine();
        string[] words = input.Split(" ");
        foreach (string word in words)
        {
            int repeatCount = word.Length - 1;
            for (int i = 0; i < repeatCount; i++)
            {
                Console.Write(word + " ");
            }
            Console.WriteLine();
        }
    }
}
