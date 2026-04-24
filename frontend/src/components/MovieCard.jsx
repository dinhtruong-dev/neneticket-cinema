import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Swal from 'sweetalert2';
import BookingModal from '../pages/BookingModal';
import '../styles/movieCard.css';

function MovieCard({ movie }) {
  const navigate = useNavigate();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isTrailerOpen, setIsTrailerOpen] = useState(false);

  const isLoggedIn = () => {
    return !!localStorage.getItem('token');
  };

  const goToDetail = () => {
    navigate(`/movie/${movie.id}`);
  };

  const bookingHandler = async (e) => {
    e.stopPropagation();

    if (!isLoggedIn()) {
      const result = await Swal.fire({
        title: 'Yêu cầu đăng nhập',
        html: `
          <div style="text-align: center;">
            <p style="font-size: 15px; margin-bottom: 8px;">
              Bạn cần đăng nhập để đặt vé xem phim
            </p>
            <p style="font-size: 14px; color: #ff4d4f; font-weight: 600;">
              ${movie?.title || ''}
            </p>
          </div>
        `,
        icon: 'info',
        showCancelButton: true,
        confirmButtonColor: '#ff4d4f',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Đăng nhập ngay',
        cancelButtonText: 'Để sau',
        reverseButtons: true,
        backdrop: 'rgba(0,0,0,0.7)',
        customClass: {
          popup: 'swal-popup-custom',
          title: 'swal-title-custom',
          confirmButton: 'swal-confirm-custom',
          cancelButton: 'swal-cancel-custom'
        },
        showClass: {
          popup: 'animate__animated animate__fadeInDown'
        },
        hideClass: {
          popup: 'animate__animated animate__fadeOutUp'
        }
      });

      if (result.isConfirmed) {
        await Swal.fire({
          title: 'Đang chuyển hướng...',
          timer: 1200,
          showConfirmButton: false,
          didOpen: () => {
            Swal.showLoading();
          }
        });

        navigate('/login', {
          state: {
            from: `/movie/${movie.id}`,
            movie
          }
        });
      }

      return;
    }

    setIsModalOpen(true);
  };

  const handleOpenTrailer = (e) => {
    e.stopPropagation();
    
    if (movie.trailerUrl) {
      setIsTrailerOpen(true);
    } else {
      Swal.fire({
        title: 'Thông báo',
        text: 'Trailer chưa được cập nhật!',
        icon: 'info',
        confirmButtonColor: '#ff4d4f'
      });
    }
  };

  const releaseDate = movie.releaseDate
    ? new Date(movie.releaseDate).toLocaleDateString('vi-VN')
    : 'Sắp chiếu';

  const getEmbedUrl = (url) => {
    if (!url) return '';
    
    if (url.includes('youtube.com/watch?v=')) {
      const videoId = url.split('v=')[1].split('&')[0];
      return `https://www.youtube.com/embed/${videoId}?autoplay=1`;
    }
    if (url.includes('youtu.be/')) {
      const videoId = url.split('youtu.be/')[1].split('?')[0];
      return `https://www.youtube.com/embed/${videoId}?autoplay=1`;
    }
    if (url.includes('/embed/')) {
      return url.includes('?') ? `${url}&autoplay=1` : `${url}?autoplay=1`;
    }
    return url;
  };

  return (
    <>
      <div className="movie-card" onClick={goToDetail}>
        <div className="poster-wrapper">
          <img
            className="movie-poster"
            src={movie.posterUrl || "https://via.placeholder.com/350x500"}
            alt={movie.title}
          />

          <div className="poster-overlay">
            <button
              className="btn-trailer"
              onClick={handleOpenTrailer}
            >
              ▶ Xem Trailer
            </button>
          </div>
        </div>

        <div className="movie-info">
          <h3 className="movie-title">{movie.title}</h3>

          <div className="movie-meta">
            <p>Thể loại: {movie.genres?.join(', ')}</p>
            <p>Thời lượng: {movie.durationInMinutes} phút</p>
            <p className="release-date">Khởi chiếu: {releaseDate}</p>
          </div>

          <button className="btn-booking" onClick={bookingHandler}>
            ĐẶT VÉ NGAY
          </button>
        </div>
      </div>

      {isTrailerOpen && (
        <div className="trailer-modal-overlay" onClick={() => setIsTrailerOpen(false)}>
          <div className="trailer-modal-content" onClick={(e) => e.stopPropagation()}>
            <button 
              className="trailer-modal-close" 
              onClick={() => setIsTrailerOpen(false)}
            >
              ✕
            </button>
            <iframe
              width="100%"
              height="100%"
              src={getEmbedUrl(movie.trailerUrl)}
              title="Movie Trailer"
              frameBorder="0"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowFullScreen
            />
          </div>
        </div>
      )}

      <BookingModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        movie={movie}
      />
    </>
  );
}

export default MovieCard;