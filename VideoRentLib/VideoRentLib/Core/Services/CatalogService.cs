using System;
using System.Collections.Generic;
using VideoRentLib.Core.Data;
using VideoRentLib.Core.Data.Repositories;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Services
{
    public class CatalogService
    {
        private readonly CatalogRepository _catalog;

        public CatalogService(DatabaseConnection database)
        {
            _catalog = new CatalogRepository(database);
        }

        public List<CatalogMovie> GetCatalog()
        {
            return _catalog.GetAll();
        }

        public CatalogMovie GetMovieDetails(int movieId)
        {
            if (movieId <= 0)
                throw new ArgumentOutOfRangeException("movieId");

            return _catalog.GetById(movieId);
        }

        public List<CatalogMovie> SearchMovies(string title)
        {
            if (String.IsNullOrEmpty(title))
                return _catalog.GetAll();

            title = title.Trim();

            if (title.Length == 0)
                return _catalog.GetAll();

            return _catalog.Search(title);
        }

        public List<CatalogMovie> GetMoviesByGenre(int genreId)
        {
            if (genreId <= 0)
                throw new ArgumentOutOfRangeException("genreId");

            return _catalog.GetByGenre(genreId);
        }

        public int GetAvailableCopies(int movieId)
        {
            if (movieId <= 0)
                throw new ArgumentOutOfRangeException("movieId");

            return _catalog.GetAvailableCopies(movieId);
        }

        public bool IsAvailable(int movieId)
        {
            return GetAvailableCopies(movieId) > 0;
        }
    }
}
