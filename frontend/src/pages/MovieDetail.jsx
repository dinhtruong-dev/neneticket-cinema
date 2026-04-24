import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getMovieById } from "../services/movieService";
import Footer from "../components/Footer";
import Header from "../components/Header.jsx";
import BookingModal from "../pages/BookingModal"; // chỉnh lại nếu path khác

import "../styles/movieDetail.css";
import "../styles/global.css";

function MovieDetail() {
  const { id } = useParams();

  const [movie, setMovie] = useState(null);
  const [showTrailer, setShowTrailer] = useState(false);
  const [isBookingOpen, setIsBookingOpen] = useState(false); // ✅ FIX Ở ĐÂY

  useEffect(() => {
    const fetchMovie = async () => {
      try {
        const res = await getMovieById(id);
        setMovie(res.data);
      } catch (err) {
        console.error(err);
      }
    };

    fetchMovie();
  }, [id]);

  const handleWatchTrailer = () => {
    if (movie?.trailerUrl) {
      setShowTrailer(true);
    } else {
      alert("Trailer đang được cập nhật!");
    }
  };

  if (!movie) return <p style={{ color: "white" }}>Loading...</p>;

  return (
    <>
      <Header className="header-margin" />

      <div className="detail-movie-container">
        <h2 className="detail-section-title">Nội Dung Phim</h2>

        <div className="detail-movie-wrapper">
          
          {/* LEFT - POSTER */}
          <div className="detail-movie-poster">
            <div
              className="detail-poster-container"
              onClick={handleWatchTrailer}
            >
              {/* Đã sửa lỗi load ảnh: Thêm link dự phòng và sự kiện onError */}
              <img 
                src={movie.posterUrl || "https://placehold.co/350x500/1a1a1a/FFF?text=No+Poster"} 
                alt={movie.title} 
                onError={(e) => {
                  e.target.onerror = null; 
                  e.target.src = "https://placehold.co/350x500/1a1a1a/FFF?text=No+Poster";
                }}
              />

              <div className="poster-overlay">
                <button
                  className="btn-trailer"
                  onClick={(e) => {
                    e.stopPropagation();
                    if (movie.trailerUrl)
                      window.open(movie.trailerUrl, "_blank");
                    else alert("Chưa có trailer");
                  }}
                >
                  ▶ Xem Trailer
                </button>
              </div>
            </div>

           
            <button
              className="btn-booking"
              onClick={() => setIsBookingOpen(true)}
            >
              MUA VÉ
            </button>
          </div>

     
          <div className="detail-movie-info">
            <div className="detail-movie-details-wrapper">
              <h1>{movie.title.toUpperCase()}</h1>

            
              <p>
              <span>Thể loại:</span> {
                movie.genres && movie.genres.length > 0 
                ? movie.genres.join(", ") 
                : "Đang cập nhật"
              }
              </p>

              <p>
                <span>Diễn viên:</span> {Array.isArray(movie.actors) ? movie.actors.join(", ") : (movie.actors || "Đang cập nhật")}
              </p>

              <p>
                <span>Thời lượng:</span> {movie.durationInMinutes} phút
              </p>

              <p>
                <span>Ngôn ngữ:</span> {movie.language}
              </p>

              <p>
                <span>Khởi chiếu:</span>{" "}
                {new Date(movie.releaseDate).toLocaleDateString()}
              </p>
            </div>

            <div className="detail-desc-box">{movie.description}</div>
          </div>
        </div>
      </div>

      {/* 🎬 TRAILER MODAL */}
      {showTrailer && movie?.trailerUrl && (
        <div
          className="detail-trailer-modal"
          onClick={() => setShowTrailer(false)}
        >
          <div
            className="detail-trailer-modal-content"
            onClick={(e) => e.stopPropagation()}
          >
            <button
              className="detail-close-modal"
              onClick={() => setShowTrailer(false)}
            >
              ✕
            </button>

            <iframe
              width="100%"
              height="400"
              src={movie.trailerUrl}
              title="Movie Trailer"
              frameBorder="0"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowFullScreen
            ></iframe>
          </div>
        </div>
      )}

      <BookingModal
        isOpen={isBookingOpen}
        onClose={() => setIsBookingOpen(false)}
        movie={movie}
      />

      <Footer />
    </>
  );
}

export default MovieDetail;