import { useEffect, useState } from 'react';
import { getMovies } from '../services/movieService';
import Header from '../components/Header.jsx';
import MovieCard from '../components/MovieCard.jsx'; 
import Footer from '../components/Footer.jsx';
import Swal from 'sweetalert2';
import '../styles/movies.css'; 

function Movies() {
  const [allMovies, setAllMovies] = useState([]);
  const [displayedMovies, setDisplayedMovies] = useState([]);
  const [genres, setGenres] = useState([]); 
  const [keyword, setKeyword] = useState('');
  const [selectedGenreName, setSelectedGenreName] = useState(null);
  const [isLoading, setIsLoading] = useState(false);

  const [currentPage, setCurrentPage] = useState(1);
  const moviesPerPage = 15;

  useEffect(() => {
    fetchAllMovies();
  }, []);

  const fetchAllMovies = async () => {
    setIsLoading(true);
    try {
      const res = await getMovies();
      const movieData = res.data || res;
      
      setAllMovies(movieData);
      setDisplayedMovies(movieData);
      
      const uniqueGenres = [];
      movieData.forEach(movie => {
        if (movie.genres && Array.isArray(movie.genres)) {
          movie.genres.forEach(genre => {
            if (!uniqueGenres.includes(genre)) {
              uniqueGenres.push(genre);
            }
          });
        }
      });
      
      setGenres(uniqueGenres);
    } catch (err) {
      console.error("Lỗi tải dữ liệu:", err);
      Swal.fire('Lỗi!', 'Không thể tải dữ liệu phim', 'error');
    } finally {
      setIsLoading(false);
    }
  };

  const handleGenreClick = (genreName) => {
    setSelectedGenreName(genreName);
    setCurrentPage(1);
    setKeyword(''); 
    
    if (!genreName) {
      setDisplayedMovies(allMovies);
    } else {
      const filtered = allMovies.filter(m => 
        m.genres && Array.isArray(m.genres) && m.genres.includes(genreName)
      );
      setDisplayedMovies(filtered);
    }
  };

  const handleSearch = () => {
    if (!keyword.trim()) {
      setDisplayedMovies(allMovies);
      setSelectedGenreName(null);
      setCurrentPage(1);
    } else {
      setIsLoading(true);
      getMovies(keyword).then(res => {
        const data = res.data || res;
        setDisplayedMovies(data);
        setSelectedGenreName(null);
        setCurrentPage(1);
      }).catch(err => {
        console.error("Lỗi tìm kiếm:", err);
        Swal.fire('Lỗi!', 'Không thể tìm kiếm phim', 'error');
      }).finally(() => setIsLoading(false));
    }
  };

  const handleResetFilters = () => {
    setKeyword('');
    setSelectedGenreName(null);
    setCurrentPage(1);
    setDisplayedMovies(allMovies);
  };

  // Logic phân trang
  const indexOfLastMovie = currentPage * moviesPerPage;
  const indexOfFirstMovie = indexOfLastMovie - moviesPerPage;
  const currentMovies = displayedMovies.slice(indexOfFirstMovie, indexOfLastMovie);
  const totalPages = Math.ceil(displayedMovies.length / moviesPerPage);

  const paginate = (pageNumber) => setCurrentPage(pageNumber);

  // Hàm hiển thị số trang
  const renderPageNumbers = () => {
    const pageNumbers = [];
    const maxVisible = 5;
    let startPage = Math.max(1, currentPage - Math.floor(maxVisible / 2));
    let endPage = Math.min(totalPages, startPage + maxVisible - 1);
    
    if (endPage - startPage + 1 < maxVisible) {
      startPage = Math.max(1, endPage - maxVisible + 1);
    }

    for (let i = startPage; i <= endPage; i++) {
      pageNumbers.push(i);
    }
    return pageNumbers;
  };

  const getGenreCount = (genreName) => {
    return allMovies.filter(m => 
      m.genres && Array.isArray(m.genres) && m.genres.includes(genreName)
    ).length;
  };

  return (
    <div className="movies-page-container">
      <Header />
      <div className="movies-page-header">
        <div className="movies-header-content">
          <h1 className="movies-page-title">DANH MỤC PHIM</h1>
          <p className="movies-page-subtitle">Khám phá kho phim đa dạng</p>
        </div>
      </div>
      <div className="movies-search-wrapper">
        <div className="movies-search-box">
          <input 
            className="movies-search-input" 
            placeholder="Tìm kiếm phim..." 
            value={keyword}
            onChange={(e) => setKeyword(e.target.value)}
            onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
          />
          <button className="movies-search-btn" onClick={handleSearch}>
            TÌM KIẾM
          </button>
          {(keyword || selectedGenreName) && (
            <button className="movies-reset-btn" onClick={handleResetFilters}>
              Xóa lọc
            </button>
          )}
        </div>
      </div>

      <div className="movies-layout-wrapper">
        <aside className="movies-genre-sidebar">
          <div className="movies-sidebar-header">
            <h3 className="movies-sidebar-title">THỂ LOẠI</h3>
          </div>
          <ul className="movies-genre-list">
            <li 
              className={`movies-genre-item ${selectedGenreName === null ? 'movies-active' : ''}`} 
              onClick={() => handleGenreClick(null)}
            >
              <span className="movies-genre-name">Tất cả phim</span>
            </li>
            {genres.map((genre, index) => (
              <li 
                key={index} 
                className={`movies-genre-item ${selectedGenreName === genre ? 'movies-active' : ''}`} 
                onClick={() => handleGenreClick(genre)}
              >
                <span className="movies-genre-name">{genre}</span>
              </li>
            ))}
          </ul>
        </aside>

        <main className="movies-main-content">
          {isLoading ? (
            <div className="movies-loading">
              <div className="movies-spinner"></div>
              <p>Đang tải phim...</p>
            </div>
          ) : (
            <>
              {currentMovies.length === 0 ? (
                <div className="movies-no-results">
                  <h3>Không tìm thấy phim</h3>
                  <p>Hãy thử tìm kiếm với từ khóa khác hoặc chọn thể loại khác nhé!</p>
                  <button className="movies-back-btn" onClick={handleResetFilters}>Xem tất cả phim</button>
                </div>
              ) : (
                <>
                  <div className="list-movies-grid">
                    {currentMovies.map(movie => (
                      <MovieCard key={movie.id} movie={movie} />
                    ))}
                  </div>
                  
                  {totalPages > 1 && (
                    <div className="movies-pagination">
                      <button 
                        className="movies-page-btn" 
                        onClick={() => paginate(currentPage - 1)}
                        disabled={currentPage === 1}
                      >
                        ‹ Trước
                      </button>
                      
                      <div className="movies-page-numbers">
                        {renderPageNumbers().map(number => (
                          <button
                            key={number}
                            onClick={() => paginate(number)}
                            className={`movies-page-number ${currentPage === number ? 'movies-active' : ''}`}
                          >
                            {number}
                          </button>
                        ))}
                      </div>
                      
                      <button 
                        className="movies-page-btn" 
                        onClick={() => paginate(currentPage + 1)}
                        disabled={currentPage === totalPages}
                      >
                        Sau ›
                      </button>
                    </div>
                  )}
                </>
              )}
            </>
          )}
        </main>
      </div>
      <Footer />
    </div>
  );
}

export default Movies;