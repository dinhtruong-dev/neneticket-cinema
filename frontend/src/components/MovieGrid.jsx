import MovieCard from './MovieCard';
import '../styles/movieGrid.css';

function MovieGrid({ movies, title = "PHIM ĐANG CHIẾU" }) {
  if (!movies || movies.length === 0) return null;

  return (
    <div id="movie-grid-section" className="movie-grid-container">
      <h2 className="grid-title">{title}</h2>

      <div className="movie-grid">
        {movies.map((movie) => (
          <MovieCard key={movie.id} movie={movie} />
        ))}
      </div>
    </div>
  );
}

export default MovieGrid;