public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
    
    public static Position operator+(Position a, Position b) => new Position(a.X + b.X, a.Y + b.Y);
}
