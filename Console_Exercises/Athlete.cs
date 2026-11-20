namespace Console_Exercises;

public class Athlete : IPerson
{
    public string Sport { get; set; }
    
    private int Age;
    private string Name;

    private bool ableToJump;
    private bool ableToClimb;
    private bool ableToWalk;

    public void InitializeAthlete(
        string name,
        int age,
        bool canJump,
        bool canClimb,
        bool canWalk)
    {
        Name = name;
        Age = age;
        ableToJump = canJump;
        ableToClimb = canClimb;
        ableToWalk = canWalk;
    }

    public void Jump()
    {
        Console.WriteLine(
            ableToJump
                ? $"{Name} is jumping."
                : $"{Name} cannot jump."
        );
    }

    public void Climb()
    {
        Console.WriteLine(
            ableToClimb
                ? $"{Name} is climbing."
                : $"{Name} cannot climb."
        );
    }

    public void Walk()
    {
        Console.WriteLine(
            ableToWalk
                ? $"{Name} is walking."
                : $"{Name} cannot walk."
        );
    }
}