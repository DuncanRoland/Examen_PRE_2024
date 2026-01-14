using System.Text.Json;
using Pre.EE_movies.Core.Services;
using Pre.EE_movies.DLL.Interfaces;
using Pre.EE_movies.Interfaces;

namespace Pre.EE_movies.Core.Movies;

public class Cinema : ICinema
{
    public string CinemaName { get; set; }
    private MovieService MovieService { get; }
    private Random _random;

    // Event for giving awards
    public event EventDelegates.GiveAwardEventHandler GiveAwardEvent;
    public event EventDelegates.NewMovieEventHandler NewMovieEvent;
    public event EventDelegates.PlayMovieEventHandler PlayMovieEvent;
    
    // IO streams
    public List<IMovie> Movies { get; private set; } = new List<IMovie>();



    public Cinema(string cinemaName, MovieService movieService)
    {
        CinemaName = cinemaName;
        MovieService = movieService ?? throw new ArgumentNullException(nameof(movieService));
        _random = new Random();
    }

    // Explicit setter as required by UML
    public void SetCinemaName(string name)
    {
        CinemaName = name;
    }

    public void AddMovie(IMovie movie)
    {
        MovieService.AddMovie((Movie)movie);
        OnNewMovieEvent((Movie)movie);
    }
    
    protected virtual void OnNewMovieEvent(Movie movie)
    {
        NewMovieEvent?.Invoke(this, new NewMovieEventArgs(movie, this));
    }

    public async Task<List<IMovie>> LoadMoviesAsync(string path, string format)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("File not found.", path);

        List<IMovie> movies = new List<IMovie>();

        if (format.ToLower() == "json")
        {
            string json = await File.ReadAllTextAsync(path);
            List<Movie>? loaded = JsonSerializer.Deserialize<List<Movie>>(json);
            if (loaded != null)
                movies.AddRange(loaded);
        }
        else if (format.ToLower() == "csv")
        {
            string[] lines = await File.ReadAllLinesAsync(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 5)
                {
                    Movie movie = new Movie(
                        parts[0],
                        parts[1],
                        DateTime.Parse(parts[2]),
                        int.Parse(parts[3]),
                        new Director(parts[4], DateTime.Now)
                    );
                    movies.Add(movie);
                }
            }
        }
        else
        {
            throw new NotSupportedException("Format not supported: " + format);
        }

        Movies = movies;
        return movies;
    }


    public void PlayMovie(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty.", nameof(title));

        // Find the movie by title using MovieService
        Movie movie = MovieService.GetMovieByTitle(title);
        if (movie == null)
            throw new InvalidOperationException("Movie not found.");

        if (movie.ReleaseDate > DateTime.Now)
            throw new InvalidOperationException("Movie has not been released yet.");

        int visitors = _random.Next(1, 101);
        movie.VisitorCount += visitors;

        string actors = string.Join(", ", movie.Actors.Select(actor => actor.Name));
        Console.WriteLine(
            movie.Title + " - " + movie.DirectorMovie.Name + ": Actors: " + actors + " - Number of visitors: " + movie.VisitorCount);
        
        // Trigger GiveAwardEvent if visitors > 250
        if (movie.VisitorCount > 250)
        {
            OnGiveAwardEvent(movie);
        }
        
        // Trigger PlayMovieEvent
        DateTime startTime = DateTime.Now;
        PlayMovieEvent?.Invoke(this, new PlayMovieEventArgs(movie.Title, startTime));

    }

    protected virtual void OnGiveAwardEvent(Movie movie)
    {
        // Give each actor an award first
        foreach (Actor actor in movie.Actors)
        {
            actor.AddAward(1);
        }

        // Then raise the event so the handler sees the updated count
        GiveAwardEvent?.Invoke(this, movie);
    }
    
    // Example handlers (can be registered in Program.cs)
    public void ShowAds(object? sender, PlayMovieEventArgs e)
    {
        Console.WriteLine($"Show ad for movie: {e.MovieName}. Starttime: {e.StartTime}");
    }

    public void SellFood(object? sender, PlayMovieEventArgs e)
    {
        Console.WriteLine($"Sell food for movie: {e.MovieName}. Starttime: {e.StartTime}");
    }
}