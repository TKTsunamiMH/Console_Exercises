namespace Console_Exercises;

public abstract class Person_Inherit
{
    protected int Age;
    protected string Name;
    protected bool ableToJump;
    protected bool ableToClimb;
    protected bool ableToWalk;

    public void Jump()
    {
        Console.WriteLine(ableToJump ? $"{Name} is jumping." : $"{Name} cannot jump.");
    }

    public void Climb()
    {
        Console.WriteLine(ableToClimb ? $"{Name} is climbing." : $"{Name} cannot climb.");
    }

    public void Walk()
    {
        Console.WriteLine(ableToWalk ? $"{Name} is walking." : $"{Name} cannot walk.");
    }
}