# CineMini Code Review - Week 2 ASP.NET Core MVC

## Presented by Tamara Palmer

---

## 📋 AGENDA

1. Personal Introduction (1 min)
2. Project Overview (2 mins)
3. Live Demo (3 mins)
4. Code Walkthrough (10 mins)
5. Key Concepts & Learning (3 mins)
6. Q&A (remaining time)

---

## 1. PERSONAL INTRODUCTION

"Hi everyone, I'm Tamara Palmer. I'm excited to present my Week 2 assignment - the CineMini movie listing application. This project demonstrates my understanding of ASP.NET Core MVC fundamentals, including Models, Views, Controllers, and Bootstrap styling."

---

## 2. PROJECT OVERVIEW

### What is CineMini?

- A movie catalog web application built with ASP.NET Core MVC
- Features a responsive movie listing page with Bootstrap cards
- Includes detailed movie view pages
- Demonstrates MVC architecture and data passing techniques

### Tech Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Language**: C#
- **Frontend**: Razor Views, Bootstrap 5.3 (Dark Theme)
- **Icons**: Bootstrap Icons
- **IDE**: Visual Studio Code on macOS

---

## 3. LIVE DEMO

### Starting the Application

```bash
cd /Users/tamarapalmer/cinemini/Cinemini
dotnet run --urls http://localhost:5289

### Demo Flow:
1. **Home Page** - Show the landing page with navbar
2. **Movies Listing** - Navigate to /movies
   - Point out the responsive card grid layout
   - Show the 12 movie cards with grey background
   - Highlight the Featured (red) and Classic (green) badges
   - Note the "Details..." links
3. **Movie Details** - Click on any movie title
   - Show the breadcrumb navigation
   - Display individual movie information
   - Show the placeholder for movie poster
   - Point out the "Back to Movies" button
4. **Responsive Design** - Resize browser to show mobile view
   - Cards stack vertically on small screens
   - Navigation collapses to hamburger menu

---

## 4. CODE WALKTHROUGH

### A. Project Structure
```

Cinemini/
├── Controllers/
│ └── HomeController.cs # Contains Movies() and Details() actions
├── Models/
│ └── Movie.cs # Movie model with properties
├── Views/
│ ├── Home/
│ │ ├── Index.cshtml # Landing page
│ │ └── Details.cshtml # Individual movie details (NEW)
│ ├── Movies/
│ │ └── Movies.cshtml # Movie listing with Bootstrap cards
│ └── Shared/
│ ├── \_Layout.cshtml # Main layout with dark theme
│ ├── \_NavBar.cshtml # Extracted navbar partial
│ └── \_Footer.cshtml # Extracted footer partial
└── wwwroot/
└── css/
└── site.css # Minimal custom styles

````

### B. The Model - Movie.cs
**File**: `Models/Movie.cs`

```csharp
namespace Cinemini.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsClassic { get; set; }
    }
}
````

**Key Points:**

- Simple POCO (Plain Old CLR Object)
- Six properties representing movie data
- Boolean flags for Featured and Classic status
- Id property for unique identification

### C. The Controller - HomeController.cs

**File**: `Controllers/HomeController.cs`

#### Movies Action (List View)

```csharp
[HttpGet("/movies")]
public IActionResult Movies()
{
    // Create in-memory list of 12 movies
    var movies = new List<Movie>
    {
        new Movie { Id = 1, Title = "2001: A Space Odyssey",
                   Genre = "Sci-Fi", ReleaseYear = 1968,
                   IsFeatured = false, IsClassic = true },
        // ... 11 more movies
    };

    // Pass data using three different methods
    ViewData["Title"] = "CineMini Movie Listings";
    ViewData["CurrentDate"] = DateTime.Now.ToShortDateString();
    ViewBag.TotalMovies = movies.Count;

    // Return view with strongly-typed model
    return View("~/Views/Movies/Movies.cshtml", movies);
}
```

#### Details Action (Individual Movie View) - NEW

```csharp
[HttpGet]
public IActionResult Details(int id)
{
    // Same movie list (in real app, would query database)
    var movies = new List<Movie> { /* ... */ };

    // Find movie by ID using LINQ
    var movie = movies.FirstOrDefault(m => m.Id == id);

    // Handle not found case
    if (movie == null)
    {
        _logger.LogWarning($"Movie with ID {id} not found");
        return NotFound($"Movie with ID {id} was not found.");
    }

    ViewData["Title"] = $"{movie.Title} - Details";
    return View(movie);
}
```

**Key Concepts Demonstrated:**

- Route attribute for custom URL
- Three ways to pass data (ViewData, ViewBag, Model)
- LINQ for finding specific movie
- Error handling with NotFound result
- Logging for debugging

### D. The Views

#### Movies.cshtml - Bootstrap Card Layout

**File**: `Views/Movies/Movies.cshtml`

```razor
@model List<Cinemini.Models.Movie>

<div class="container">
    <div class="mb-4">
        <h1>CineMini Movie Listings - @ViewBag.TotalMovies Movies</h1>
        <p class="text-muted fst-italic">Last updated: @ViewData["CurrentDate"]</p>
    </div>

    <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
        @foreach (var movie in Model)
        {
            <div class="col">
                <div class="card h-100 text-white" style="background-color: #495057;">
                    <div class="card-body">
                        <h5 class="card-title">@movie.Title</h5>

                        <p class="card-text small">
                            <strong>Genre:</strong> @movie.Genre<br>
                            <strong>Release Year:</strong> @movie.ReleaseYear
                        </p>

                        <div class="d-flex justify-content-between align-items-center mt-3">
                            <a asp-controller="Home" asp-action="Details"
                               asp-route-id="@movie.Id" class="text-white-50">
                                Details...
                            </a>
                            <div>
                                @if (movie.IsClassic)
                                {
                                    <span class="badge bg-success rounded-pill">Classic</span>
                                }
                                @if (movie.IsFeatured)
                                {
                                    <span class="badge bg-danger rounded-pill">Featured</span>
                                }
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        }
    </div>
</div>
```

**Bootstrap Classes Used:**

- `row`, `col` - Grid system
- `card`, `card-body`, `card-title` - Card components
- `badge`, `bg-success`, `bg-danger` - Status badges
- `d-flex`, `justify-content-between` - Flexbox utilities
- `text-white`, `text-muted` - Text colors
- Responsive columns: 1 on mobile, 2 on tablet, 3 on desktop

#### Details.cshtml - Individual Movie View (NEW)

**File**: `Views/Home/Details.cshtml`

```razor
@model Cinemini.Models.Movie

<div class="container mt-4">
    <!-- Breadcrumb Navigation -->
    <nav aria-label="breadcrumb">
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a asp-controller="Home" asp-action="Index">Home</a></li>
            <li class="breadcrumb-item"><a asp-controller="Home" asp-action="Movies">Movies</a></li>
            <li class="breadcrumb-item active">@Model.Title</li>
        </ol>
    </nav>

    <!-- Movie Details Content -->
    <div class="row">
        <!-- Movie Poster Placeholder -->
        <div class="col-md-4 mb-4">
            <!-- Poster placeholder with film icon -->
        </div>

        <!-- Movie Information -->
        <div class="col-md-8">
            <h1 class="display-4 mb-3">@Model.Title</h1>
            <h5 class="text-muted mb-4">(@Model.ReleaseYear)</h5>

            <!-- Status Badges -->
            @if (Model.IsFeatured) { /* Featured badge */ }
            @if (Model.IsClassic) { /* Classic badge */ }

            <!-- Back to Movies Button -->
            <a asp-controller="Home" asp-action="Movies" class="btn btn-secondary">
                Back to Movies
            </a>
        </div>
    </div>
</div>
```

### E. Layout & Partials

#### \_Layout.cshtml Updates

- Added `data-bs-theme="dark"` for Bootstrap dark mode
- Bootstrap 5.3 CDN for latest features
- Bootstrap Icons for UI enhancements
- Flexbox layout for sticky footer

#### Partial Views Created

1. **\_NavBar.cshtml** - Reusable navigation
2. **\_Footer.cshtml** - Consistent footer across pages

### F. CSS Customizations

**File**: `wwwroot/css/site.css`

```css
/* Minimal styles - letting Bootstrap do the heavy lifting */
body {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

main {
  flex: 1 0 auto;
}

.footer {
  flex-shrink: 0;
  margin-top: auto;
}
```

---

## 5. KEY CONCEPTS DEMONSTRATED

### MVC Pattern

- **Model**: Movie.cs defines data structure
- **View**: Razor views for presentation (Movies.cshtml, Details.cshtml)
- **Controller**: HomeController manages requests and data flow

### Data Passing Techniques

1. **ViewData** - Dictionary-based (page title, date)
2. **ViewBag** - Dynamic property (movie count)
3. **Strongly-typed Model** - Type-safe data passing

### Bootstrap Integration

- Dark theme with `data-bs-theme="dark"`
- Responsive grid system
- Card components for movie display
- Badge components for status indicators
- Utility classes for spacing and alignment

### Routing

- Custom route: `/movies` instead of `/Home/Movies`
- Parameter routing: `/Home/Details/{id}`
- Tag helpers for generating URLs

### Best Practices Implemented

- Separation of concerns with partials
- Error handling in Details action
- Responsive design for all screen sizes
- Clean, semantic HTML structure
- Comments for code documentation

---

## 6. CHALLENGES & SOLUTIONS

### Challenge 1: View Location

- **Issue**: Moved Movies.cshtml to wrong folder
- **Solution**: Understanding MVC conventions for view discovery

### Challenge 2: Dark Theme Styling

- **Issue**: Cards needed proper dark background
- **Solution**: Applied inline styles with #495057 background color

### Challenge 3: Footer Positioning

- **Issue**: Footer overlapping content
- **Solution**: Flexbox layout for sticky footer

---

## 7. FUTURE ENHANCEMENTS

- Add real database with Entity Framework
- Implement search and filter functionality
- Add movie images/posters
- User authentication and favorites
- Rating system
- Admin panel for CRUD operations

---

## 8. QUESTIONS TO PREPARE FOR

### Technical Questions:

- "Why did you choose ViewData vs ViewBag?"
- "How would you add a database to this?"
- "What happens if a movie ID doesn't exist?"
- "How does the routing work?"

### Design Questions:

- "Why use cards instead of a table?"
- "How is the responsive design achieved?"
- "Why extract navbar and footer as partials?"

---

## 9. CLOSING STATEMENT

"This project has strengthened my understanding of ASP.NET Core MVC fundamentals. I've learned how Models, Views, and Controllers work together, how to pass data between them, and how to create responsive, user-friendly interfaces with Bootstrap. I'm excited to continue building on these skills in upcoming weeks."

---

## QUICK REFERENCE COMMANDS

Start the application:

```bash
dotnet run --urls http://localhost:5000
```

Build the project:

```bash
dotnet build
```

Key URLs:

- Home: http://localhost:5000
- Movies: http://localhost:5000/movies
- Details: http://localhost:5000/Home/Details/1

---

## DEMO CHECKLIST

- [ ] Clear browser cache before demo
- [ ] Have VS Code open with key files ready
- [ ] Test all links work
- [ ] Check responsive design
- [ ] Prepare for screen sharing
- [ ] Have backup screenshots ready
- [ ] Test microphone and camera

---

**Remember**: Speak clearly, maintain eye contact with camera, and show enthusiasm for your work!
