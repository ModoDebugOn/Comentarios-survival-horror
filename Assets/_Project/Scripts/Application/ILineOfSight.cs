namespace Comments.Application
{
    /// <summary>The only question the logic asks the world. Infrastructure answers it with physics.</summary>
    public interface ILineOfSight
    {
        bool HasLineOfSight(Point from, Point to);
    }
}
