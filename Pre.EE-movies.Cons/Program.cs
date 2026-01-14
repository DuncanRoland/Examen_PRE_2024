using Pre.EE_movies.Core.Extensions;
using Pre.EE_movies.Core.Movies;
using Pre.EE_movies.Core.Services;
using Pre.EE_movies.DLL.Interfaces;
using Animation = Pre.EE_movies.Core.Movies.Animation;
using AnimationType = Pre.EE_movies.Core.Enums.AnimationType;

namespace Pre.EE_movies.Cons;

class Program
{
    static void Main(string[] args)
    {
        Program program = new Program();
        program.Run();
    }

    private void Run()
    {
        PrintSectionHeader("MANUAL TEST DATA");

        // Create a director
        Director director = new Director("Henk Deboer", new DateTime(2000, 1, 1));
        Director directorHorror = new Director("Stanley Kubrick", new DateTime(1980, 5, 16));

        // Test CreateNewMovie method
        IMovie newMovie = director.CreateNewMovie(
            "Random Movie",
            "Adventure",
            10
        );


        // Existing code...
        Movie surfsUp = new Animation("SurfsUp", "Family, Animation", new DateTime(2006, 1, 1), 6, director, "Pixar",
            AnimationType.ThreeD);
        Movie inception = new Movie("Inception", "Sci-Fi", new DateTime(2010, 7, 16), 13, director);

        Movie fridayThe13Th = new Horror("fridayThe13th", "Horror", new DateTime(2010, 7, 16), 13, directorHorror, 7);

        inception.AddActor(new Actor("Guust Vermandere", new DateTime(1990, 3, 15)));
        // Display the created movie details
        DisplayMovieDetails((Movie)newMovie);
        DisplayMovieDetails(surfsUp);
        DisplayMovieDetails(inception);
        DisplayMovieDetails(fridayThe13Th);

        // Director watches movies
        director.WatchMovie(surfsUp);
        director.WatchMovie(inception);

        // Create an actor and have them watch movies
        Actor actor = new Actor("John Doe", new DateTime(1990, 3, 15));
        actor.WatchMovie(fridayThe13Th);
        inception.AddActor(actor);

        // Add awards and watch another movie
        actor.AddAward(10);
        actor.WatchMovie(surfsUp);

        // Movie tests
        Console.WriteLine($"Release year Inception : {inception.GetReleaseYear()}");

        // Release a movie
        Movie tokyoDrift = new Movie("Tokyo Drift", "Action", DateTime.Now.AddDays(10), 10, director);
        Console.WriteLine($"Before release: {tokyoDrift.ReleaseDate}");
        tokyoDrift.ReleaseMovie();
        Console.WriteLine($"After release: {tokyoDrift.ReleaseDate}");

        // Visitor count tests
        tokyoDrift.SetVisitorCount(100);
        Console.WriteLine($"Visitor count: {tokyoDrift.VisitorCount}");
        tokyoDrift.SetVisitorCount(1000);
        Console.WriteLine($"Visitor count: {tokyoDrift.VisitorCount}");

        // Movie sort test
        List<Movie> movies = new List<Movie> { inception, surfsUp, fridayThe13Th, tokyoDrift };
        movies.Sort();
        Console.WriteLine("Movies sorted by release date:");
        foreach (Movie movie in movies)
        {
            Console.WriteLine($"{movie.Title} - {movie.ReleaseDate.ToShortDateString()}");
        }

        // Horror test
        Horror horrorMovie = new Horror("Scary Movie", "Horror", new DateTime(2020, 10, 31), 18, director, 8); // VALID
        //Horror horrorMovieInvalid = new Horror("Bad Example", "Horror", DateTime.Now, 18, director, 15); // THROWS EXCEPTION           
        Console.WriteLine($"Horror Movie: {horrorMovie.Title}, Scare Factor: {horrorMovie.ScareFactor}");
        // Console.WriteLine($"Horror Movie: {horrorMovieInvalid.Title}, Scare Factor: {horrorMovieInvalid.ScareFactor}");


        // Create unreleased movie
        Movie tripleX = new Movie("tripleX", "Action", DateTime.Now.AddDays(10), 10, director);

        // Movieservice tests
        List<Movie> movieList = new List<Movie>();
        MovieService movieService = new MovieService("Service", "Service", DateTime.Now, 0, director, movieList);

        // Add a released movie
        try
        {
            movieService.AddMovie(inception);
            Console.WriteLine("Inception added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to add Inception: {ex.Message}");
        }

        // Try to add the same movie again (should fail)
        try
        {
            movieService.AddMovie(inception);
            Console.WriteLine("Inception added again (unexpected).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Duplicate add failed as expected: {ex.Message}");
        }

        // Try to add an unreleased movie (should fail)
        try
        {
            movieService.AddMovie(tripleX);
            Console.WriteLine("Tokyo Drift added (unexpected).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unreleased add failed as expected: {ex.Message}");
        }

        // Now release the movie and continue with other tests
        Console.WriteLine($"Before release: {tripleX.ReleaseDate}");
        tripleX.ReleaseMovie();
        Console.WriteLine($"After release: {tripleX.ReleaseDate}");

        // Cinema tests

        // Create a MovieService instance
        List<Movie> cinemaMovies = new List<Movie> { inception, surfsUp, fridayThe13Th, tokyoDrift };
        MovieService cinemaMovieService =
            new MovieService("CinemaService", "Service", DateTime.Now, 1, director, cinemaMovies);

        // Test Cinema constructor and SetCinemaName
        Cinema cinema = new Cinema("Kinepolis", cinemaMovieService);
        Console.WriteLine($"Initial Cinema Name: {cinema.CinemaName}");

        cinema.SetCinemaName("Cinefilm");
        Console.WriteLine($"Updated Cinema Name: {cinema.CinemaName}");

        // Test AddMovie with a new movie
        Movie newCinemaMovie = new Movie("Django", "Drama", DateTime.Now, 12, director);
        try
        {
            cinema.AddMovie(newCinemaMovie);
            Console.WriteLine($"{newCinemaMovie.Title} added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to add New Cinema Movie: {ex.Message}");
        }

        // Test PlayMovie with an existing movie
        try
        {
            cinema.PlayMovie("Inception");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to play Inception: {ex.Message}");
        }

        // 1. Create a list of Animation objects
        List<Animation> animations = new List<Animation>
        {
            new Animation("A", "Animation", DateTime.Now, 0, director, "Pixar", AnimationType.TwoD),
            new Animation("B", "Animation", DateTime.Now, 0, director, "Pixar", AnimationType.ThreeD),
            new Animation("C", "Animation", DateTime.Now, 0, director, "DreamWorks", AnimationType.TwoD),
            new Animation("D", "Animation", DateTime.Now, 0, director, "", AnimationType.TwoD),
            new Animation("E", "Animation", DateTime.Now, 0, director, null, AnimationType.TwoD)
        };

        // 2. Test GetAllAnimationStudios
        List<string> studios = animations.GetAllAnimationStudios();
        Console.WriteLine("Distinct Animation Studios:");
        foreach (string studio in studios)
        {
            Console.WriteLine(studio);
        }

        // 3. Test GetAllAnimationMoviesByAnimationType
        List<Animation> twoDAnimations = animations.GetAllAnimationMoviesByAnimationType(AnimationType.TwoD);
        Console.WriteLine("2D Animations:");
        foreach (Animation animation in twoDAnimations)
        {
            Console.WriteLine($"{animation.Title} - {animation.AnimationStudio}");
        }

        // 3d
        List<Animation> threeDAnimations = animations.GetAllAnimationMoviesByAnimationType(AnimationType.ThreeD);
        Console.WriteLine("3D Animations:");
        foreach (Animation animation in threeDAnimations)
        {
            Console.WriteLine($"{animation.Title} - {animation.AnimationStudio}");
        }

        // Events
        cinema.GiveAwardEvent += (_, movie) =>
        {
            Console.WriteLine($"Award event triggered for movie: {movie.Title}");
            foreach (Actor a in movie.Actors)
            {
                Console.WriteLine($"Actor {a.Name} received 1 award and now has {a.AwardsCount} awards.");
            }
        };

        // Set visitor count close to 250 BEFORE playing the movie
        Movie tinkerbell = new Movie("Tinkerbell", "Drama", DateTime.Now, 12, director);
        Actor emma = new Actor("Emma Watson", new DateTime(1990, 4, 15));
        tinkerbell.AddActor(emma);

        // Add tinkerbell to the cinema before playing it
        try
        {
            cinema.AddMovie(tinkerbell);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to add tinkerbell: {ex.Message}");
        }

        // Now you can safely play the movie
        tinkerbell.SetVisitorCount(300);
        try
        {
            cinema.PlayMovie("tinkerbell");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to play tinkerbell: {ex.Message}");
        }

        // Subscribe to the NewMovieEvent
        cinema.NewMovieEvent += (sender, e) => e.Movie.OnNewMovieAdded(sender, e);

        // Add a new movie that is not already in the cinema's list
        Movie interstellar = new Movie("Interstellar", "Sci-Fi", DateTime.Now, 12, director);

        try
        {
            cinema.AddMovie(interstellar);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to add Interstellar: {ex.Message}");
        }

        // PlayMovieEvent subscription
        cinema.PlayMovieEvent += cinema.ShowAds;
        cinema.PlayMovieEvent += cinema.SellFood;

        // Play a movie to see the events in action
        try
        {
            cinema.PlayMovie("Interstellar");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to play Interstellar: {ex.Message}");
        }

        // more test data
        // Add a horror movie with scare factor > 5
        Horror horrorMovie2 = new Horror("The Shining", "Horror", new DateTime(2023, 10, 31), 16, directorHorror, 9);
        movieService.AddMovie(horrorMovie2);

        // Add the test actor to another movie
        fridayThe13Th.AddActor(actor);

        // Add a movie with a different director
        Movie otherDirectorMovie =
            new Movie("Not Another Teen Movie", "Comedy", new DateTime(2015, 5, 20), 12, directorHorror);
        movieService.AddMovie(otherDirectorMovie);

        // Add an unreleased movie
        Movie unreleased = new Movie("Future Hit", "Action", DateTime.Now.AddDays(30), 12, director);
        unreleased.ReleaseMovie(); // Set release date to future
        movieService.AddMovie(unreleased);

        // test linq queries in movieservice
        // Test GetMovieByTitle
        try
        {
            Movie movieByTitle = movieService.GetMovieByTitle("Inception");
            Console.WriteLine("GetMovieByTitle: " + movieByTitle.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("GetMovieByTitle failed: " + ex.Message);
        }

        // Test GetMovieWithMostVisitors
        Movie mostVisitors = movieService.GetMovieWithMostVisitors();
        Console.WriteLine("GetMovieWithMostVisitors: " + mostVisitors.Title + " (" + mostVisitors.VisitorCount +
                          " visitors)");

        // Test GetMoviesByActor
        IEnumerable<Movie> moviesByActor = movieService.GetMoviesByActor(actor);
        Console.WriteLine("GetMoviesByActor:");
        foreach (Movie m in moviesByActor)
            Console.WriteLine("- " + m.Title);

        // Test GetMoviesByDirector
        IEnumerable<Movie> moviesByDirector = movieService.GetMoviesByDirector(director);
        Console.WriteLine("GetMoviesByDirector:");
        foreach (Movie m in moviesByDirector)
            Console.WriteLine("- " + m.Title);

        // Test GetAllDirectors
        IEnumerable<Director> allDirectors = movieService.GetAllDirectors();
        Console.WriteLine("GetAllDirectors:");
        foreach (Director d in allDirectors)
            Console.WriteLine("- " + d.Name);

        // Test GetMoviesBetweenReleaseYear
        IEnumerable<Movie> moviesBetweenYears = movieService.GetMoviesBetweenReleaseYear(2000, 2020);
        Console.WriteLine("GetMoviesBetweenReleaseYear (2000-2020):");
        foreach (Movie m in moviesBetweenYears)
            Console.WriteLine("- " + m.Title + " (" + m.ReleaseDate.Year + ")");

        // Test GetHorrorMoviesWhereScareFactorIsGreaterThan
        IEnumerable<Horror> horrorMovies = movieService.GetHorrorMoviesWhereScareFactorIsGreaterThan(5);
        Console.WriteLine("GetHorrorMoviesWhereScareFactorIsGreaterThan(5):");
        foreach (Horror h in horrorMovies)
            Console.WriteLine("- " + h.Title + " (ScareFactor: " + h.ScareFactor + ")");

        // Test GetUnreleasedMovies
        IEnumerable<Movie> unreleasedMovies = movieService.GetUnreleasedMovies();
        Console.WriteLine("GetUnreleasedMovies:");
        foreach (Movie m in unreleasedMovies)
            Console.WriteLine("- " + m.Title + " (Release: " + m.ReleaseDate + ")");

        PrintSectionFooter();

        /*// Run JSON-loading/streaming last and clearly mark its output
        PrintSectionHeader("JSON LOADED DATA (streamed last)", ConsoleColor.Yellow);
        CinemaAsyncTestProgram.Main().GetAwaiter().GetResult();
        PrintSectionFooter();*/
        // Run JSON-loading/streaming last and clearly mark its output
        PrintSectionHeader("JSON LOADED DATA (streamed last)", ConsoleColor.Yellow);
        RunJsonLoadedTests(cinema, "movies.json", director, actor);
        PrintSectionFooter();
    }

    /*private void DisplayMovieDetails(Movie movie)
    {
        Console.WriteLine(
            $"Movie: {movie.Title}, Genre: {movie.Genre}, Release Date: {movie.ReleaseDate.ToShortDateString()}, Min Age: {movie.MinAge}, Director: {movie.DirectorMovie.Name}, Actors: {string.Join(", ", movie.Actors.ConvertAll(a => a.Name))}");
    }*/

    private void DisplayMovieDetails(IMovie movie)
    {
        if (movie == null)
        {
            Console.WriteLine("Movie: <null>");
            return;
        }

        if (movie is Movie m)
        {
            var actorNames = m.Actors != null ? string.Join(", ", m.Actors.ConvertAll(a => a.Name)) : "None";
            var directorName = m.DirectorMovie != null ? m.DirectorMovie.Name : "Unknown";

            Console.WriteLine(
                $"Movie: {m.Title}, Genre: {m.Genre}, Release Date: {m.ReleaseDate.ToShortDateString()}, Min Age: {m.MinAge}, Director: {directorName}, Actors: {actorNames}");
        }
        else
        {
            // Fallback if a loaded IMovie is not a Movie-derived type
            Console.WriteLine(
                $"Movie (runtime: {movie.GetType().Name}): Title: {movie?.GetType().GetProperty("Title")?.GetValue(movie) ?? "N/A"}");
        }
    }

    private void RunJsonLoadedTests(Cinema cinema, string path, Director director, Actor actor)
    {
        List<IMovie> loaded;
        try
        {
            loaded = cinema.LoadMoviesAsync(path, "json").GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load JSON: {ex.Message}");
            return;
        }

        Console.WriteLine($"Loaded {loaded.Count} movies from {path}.");
        foreach (var movie in loaded)
            DisplayMovieDetails(movie);

        // Ensure we have concrete Movie instances for MovieService / LINQ queries
        var concreteMovies = loaded.OfType<Movie>().ToList();
        if (concreteMovies.Count == 0)
        {
            Console.WriteLine("No concrete Movie objects found in JSON.");
            return;
        }

        // Create a MovieService over the loaded movies and run the same LINQ tests
        var jsonMovieService = new MovieService("JsonService", "Json", DateTime.Now, 0, director, concreteMovies);

        // Test GetMovieByTitle
        try
        {
            var m = jsonMovieService.GetMovieByTitle("Inception");
            Console.WriteLine("JSON GetMovieByTitle: " + m.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetMovieByTitle failed: " + ex.Message);
        }

        // Test GetMovieWithMostVisitors
        try
        {
            var mostVisitors = jsonMovieService.GetMovieWithMostVisitors();
            Console.WriteLine("JSON GetMovieWithMostVisitors: " + mostVisitors.Title + " (" +
                              mostVisitors.VisitorCount + " visitors)");
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetMovieWithMostVisitors failed: " + ex.Message);
        }

        // Test GetMoviesByActor
        try
        {
            var moviesByActor = jsonMovieService.GetMoviesByActor(actor);
            Console.WriteLine("JSON GetMoviesByActor:");
            foreach (var mm in moviesByActor)
                Console.WriteLine("- " + mm.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetMoviesByActor failed: " + ex.Message);
        }

        // Test GetMoviesByDirector
        try
        {
            var moviesByDirector = jsonMovieService.GetMoviesByDirector(director);
            Console.WriteLine("JSON GetMoviesByDirector:");
            foreach (var mm in moviesByDirector)
                Console.WriteLine("- " + mm.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetMoviesByDirector failed: " + ex.Message);
        }

        // Test GetAllDirectors
        try
        {
            var dirs = jsonMovieService.GetAllDirectors();
            Console.WriteLine("JSON GetAllDirectors:");
            foreach (var d in dirs)
                Console.WriteLine("- " + d.Name);
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetAllDirectors failed: " + ex.Message);
        }

        // Test GetMoviesBetweenReleaseYear
        try
        {
            var between = jsonMovieService.GetMoviesBetweenReleaseYear(2000, 2025);
            Console.WriteLine("JSON GetMoviesBetweenReleaseYear (2000-2025):");
            foreach (var mm in between)
                Console.WriteLine("- " + mm.Title + " (" + mm.ReleaseDate.Year + ")");
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetMoviesBetweenReleaseYear failed: " + ex.Message);
        }

        // Test GetHorrorMoviesWhereScareFactorIsGreaterThan
        try
        {
            var horrors = jsonMovieService.GetHorrorMoviesWhereScareFactorIsGreaterThan(5);
            Console.WriteLine("JSON GetHorrorMoviesWhereScareFactorIsGreaterThan(5):");
            foreach (var h in horrors)
                Console.WriteLine("- " + h.Title + " (ScareFactor: " + h.ScareFactor + ")");
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetHorrorMoviesWhereScareFactorIsGreaterThan failed: " + ex.Message);
        }

        // Test GetUnreleasedMovies
        try
        {
            var unreleased = jsonMovieService.GetUnreleasedMovies();
            Console.WriteLine("JSON GetUnreleasedMovies:");
            foreach (var mm in unreleased)
                Console.WriteLine("- " + mm.Title + " (Release: " + mm.ReleaseDate + ")");
        }
        catch (Exception ex)
        {
            Console.WriteLine("JSON GetUnreleasedMovies failed: " + ex.Message);
        }

        // Keep existing extension-based checks (animations / horrors) if desired
        var animations = loaded.GetAnimationMovies();
        Console.WriteLine($"JSON Animations found: {animations.Count}");
        var horrorsFromExt = loaded.GetHorrorMovies();
        Console.WriteLine($"JSON Horrors found: {horrorsFromExt.Count}");
    }

    /*private void DisplayJsonLoadedData(Cinema cinema, string path)
    {
        List<IMovie> loaded;
        try
        {
            loaded = cinema.LoadMoviesAsync(path, "json").GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load JSON: {ex.Message}");
            return;
        }

        Console.WriteLine($"Loaded {loaded.Count} movies from {path}.");
        foreach (var movie in loaded)
        {
            DisplayMovieDetails(movie);
        }

        // Animations (using your extension methods)
        var animations = loaded.GetAnimationMovies();
        PrintSectionHeader("ANIMATIONS (from JSON)", ConsoleColor.Green);
        if (animations.Count == 0)
        {
            Console.WriteLine("No animation movies found.");
        }
        else
        {
            foreach (var a in animations)
                DisplayMovieDetails(a);
        }

        PrintSectionFooter();

        // Horrors (using your extension methods)
        var horrors = loaded.GetHorrorMovies();
        PrintSectionHeader("HORRORS (from JSON)", ConsoleColor.Red);
        if (horrors.Count == 0)
        {
            Console.WriteLine("No horror movies found.");
        }
        else
        {
            foreach (var h in horrors)
                DisplayMovieDetails(h);
        }

        PrintSectionFooter();
    }*/

    private void PrintSectionHeader(string title, ConsoleColor color = ConsoleColor.Cyan)
    {
        Console.WriteLine();
        Console.ForegroundColor = color;
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 60));
        Console.ResetColor();
    }

    private void PrintSectionFooter()
    {
        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine();
    }
}