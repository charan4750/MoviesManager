using Microsoft.AspNetCore.Mvc;
using MoviesManager.Models;
using System.Collections.Generic;
using System.Linq;

namespace MoviesManager.Controllers
{
    public class MoviesController : Controller
    {
        static List<Movie> movies = new()
        {
            new Movie{Id=1,Title="Inception",Director="Christopher Nolan",Genre="Sci-Fi",Year=2010,Rating=8.8},
            new Movie{Id=2,Title="Titanic",Director="James Cameron",Genre="Romance",Year=1997,Rating=7.9},
            new Movie{Id=3,Title="Avatar",Director="James Cameron",Genre="Fantasy",Year=2009,Rating=7.8},
            new Movie{Id=4,Title="Interstellar",Director="Christopher Nolan",Genre="Sci-Fi",Year=2014,Rating=8.6},
            new Movie{Id=5,Title="Gladiator",Director="Ridley Scott",Genre="Action",Year=2000,Rating=8.5}
        };

        public IActionResult Index() => View(movies);

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            movie.Id = movies.Max(m => m.Id) + 1;
            movies.Add(movie);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            return View(movies.First(m => m.Id == id));
        }

        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            var m = movies.First(x => x.Id == movie.Id);
            m.Title = movie.Title;
            m.Director = movie.Director;
            m.Genre = movie.Genre;
            m.Year = movie.Year;
            m.Rating = movie.Rating;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            movies.Remove(movies.First(m => m.Id == id));
            return RedirectToAction("Index");
        }
    }
}
