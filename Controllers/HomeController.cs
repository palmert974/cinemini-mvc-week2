using System; // For DateTime
using System.Collections.Generic; // For List<T>
using System.Diagnostics; // For error handling
using Cinemini.Models; // Access to our Movie model class
using Microsoft.AspNetCore.Mvc; // MVC framework components

namespace Cinemini.Controllers
{
    /* ========== WEEK 2 ASP.NET CORE MVC ASSIGNMENT ==========
       CORE REQUIREMENTS IMPLEMENTED:
       ✓ Movie model with 6 properties
       ✓ Movies action with 12 hard-coded movies
       ✓ ViewData for title and date
       ✓ ViewBag for movie count
       ✓ Strongly-typed view with List<Movie>
       
       JAM-MASTER CHALLENGES COMPLETED:
       ✓ Bootstrap card layout with badges
       ✓ Custom CSS in site.css
       ✓ Details action with ID parameter
       ✓ Details view for single movie
       ✓ Movie titles as clickable links
       ✓ Partial views for navbar and footer
    ========================================================== */

    // HomeController inherits from Controller base class for MVC functionality
    public class HomeController : Controller
    {
        // Dependency injection: logger for debugging and tracking
        private readonly ILogger<HomeController> _logger;

        // Constructor receives logger through dependency injection
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ========== MOVIES ACTION - CORE REQUIREMENT ==========
        // Creates list of 12 movies and demonstrates 3 ways to pass data to view
        [HttpGet("/movies")]
        public IActionResult Movies()
        {
            // REQUIREMENT: Create hard-coded list of 12 Movie objects
            var movies = new List<Movie>
            {
                new Movie
                {
                    Id = 1,
                    Title = "2001: A Space Odyssey",
                    Genre = "Sci-Fi",
                    ReleaseYear = 1968,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 2,
                    Title = "Blade Runner 2049",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2017,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 3,
                    Title = "The Princess Bride",
                    Genre = "Fantasy",
                    ReleaseYear = 1987,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 4,
                    Title = "The Matrix",
                    Genre = "Thriller",
                    ReleaseYear = 1999,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 5,
                    Title = "Interstellar",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2014,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 6,
                    Title = "Gladiator",
                    Genre = "Action",
                    ReleaseYear = 2000,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 7,
                    Title = "The Godfather Part II",
                    Genre = "Drama",
                    ReleaseYear = 1974,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 8,
                    Title = "Pan's Labyrinth",
                    Genre = "Fantasy",
                    ReleaseYear = 2006,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 9,
                    Title = "Psycho",
                    Genre = "Horror",
                    ReleaseYear = 1960,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 10,
                    Title = "District 9",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2009,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 11,
                    Title = "A Knight's Tale",
                    Genre = "Fantasy",
                    ReleaseYear = 2001,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 12,
                    Title = "Mad Max: Fury Road",
                    Genre = "Action",
                    ReleaseYear = 2015,
                    IsFeatured = true,
                    IsClassic = false,
                },
            };

            // REQUIREMENT: Demonstrate 3 ways to pass data to view
            
            // METHOD 1 - ViewData (Dictionary-based)
            ViewData["Title"] = "CineMini Movie Listings";              // Page title
            ViewData["CurrentDate"] = DateTime.Now.ToShortDateString();  // Current date

            // METHOD 2 - ViewBag (Dynamic property)
            ViewBag.TotalMovies = movies.Count;                          // Movie count

            // METHOD 3 - Strongly-typed Model
            // Pass the entire List<Movie> to the view
            // View receives this as @model List<Cinemini.Models.Movie>
            return View("~/Views/Movies/Movies.cshtml", movies);
        }

        // ========== DETAILS ACTION - JAM-MASTER CHALLENGE ==========
        // Creates Details(int id) action that:
        // 1. Receives movie ID from URL
        // 2. Finds matching movie from list
        // 3. Passes single Movie object to Details view
        [HttpGet]
        public IActionResult Details(int id)
        {
            // Same movie list as Movies action - in real app would be from database
            var movies = new List<Movie>
            {
                new Movie
                {
                    Id = 1,
                    Title = "2001: A Space Odyssey",
                    Genre = "Sci-Fi",
                    ReleaseYear = 1968,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 2,
                    Title = "Blade Runner 2049",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2017,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 3,
                    Title = "The Princess Bride",
                    Genre = "Fantasy",
                    ReleaseYear = 1987,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 4,
                    Title = "The Matrix",
                    Genre = "Thriller",
                    ReleaseYear = 1999,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 5,
                    Title = "Interstellar",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2014,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 6,
                    Title = "Gladiator",
                    Genre = "Action",
                    ReleaseYear = 2000,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 7,
                    Title = "The Godfather Part II",
                    Genre = "Drama",
                    ReleaseYear = 1974,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 8,
                    Title = "Pan's Labyrinth",
                    Genre = "Fantasy",
                    ReleaseYear = 2006,
                    IsFeatured = true,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 9,
                    Title = "Psycho",
                    Genre = "Horror",
                    ReleaseYear = 1960,
                    IsFeatured = false,
                    IsClassic = true,
                },
                new Movie
                {
                    Id = 10,
                    Title = "District 9",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2009,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 11,
                    Title = "A Knight's Tale",
                    Genre = "Fantasy",
                    ReleaseYear = 2001,
                    IsFeatured = false,
                    IsClassic = false,
                },
                new Movie
                {
                    Id = 12,
                    Title = "Mad Max: Fury Road",
                    Genre = "Action",
                    ReleaseYear = 2015,
                    IsFeatured = true,
                    IsClassic = false,
                },
            };

            // Find the movie with matching ID using LINQ FirstOrDefault
            // Returns null if no movie found with that ID
            var movie = movies.FirstOrDefault(m => m.Id == id);

            // Handle case where movie not found
            if (movie == null)
            {
                // Log warning for debugging
                _logger.LogWarning($"Movie with ID {id} not found");

                // Return 404 Not Found page
                return NotFound($"Movie with ID {id} was not found.");
            }

            // Pass page title through ViewData
            ViewData["Title"] = $"{movie.Title} - Details";

            // Return the Details view with the single movie as model
            // View will receive this as @model Cinemini.Models.Movie
            return View(movie);
        }

        // ========== END DETAILS ACTION ==========

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                }
            );
        }
    }
}
