namespace Pre.EE_movies.Core.Movies;

public class EventDelegates
{
    public delegate void GiveAwardEventHandler(object? sender, Movie movie);
    public delegate void NewMovieEventHandler(object? sender, NewMovieEventArgs e);
    public delegate void PlayMovieEventHandler(object? sender, PlayMovieEventArgs e);
}