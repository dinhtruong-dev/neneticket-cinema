import { useEffect, useState } from 'react';
import { getMovies, getHotMovies } from '../services/movieService';
import Header from '../components/Header.jsx';
import MovieGrid from '../components/MovieGrid.jsx';
import Footer from '../components/Footer.jsx'; 
import Swal from 'sweetalert2';
import '../styles/home.css'; 

function Home() {
  const [movies, setMovies] = useState([]);
  const [hotMovies, setHotMovies] = useState([]);
  const [keyword, setKeyword] = useState('');

  useEffect(() => {
    fetchHotMovies();  // Lấy phim hot khi load trang
    fetchMovies();     // Lấy tất cả phim (cho tìm kiếm)
  }, []);

  const fetchHotMovies = () => {
    getHotMovies()
      .then(res => {
        const data = res.data || res;
        setHotMovies(data);
      })
      .catch(err => {
        console.error("Lỗi lấy phim hot:", err);
      });
  };

  const fetchMovies = (search = '') => {
    getMovies(search)
      .then(res => {
        const data = res.data || res;

        if (data.length === 0) {
          Swal.fire({
            icon: 'warning',
            title: 'Không tìm thấy!',
            text: 'Không có phim nào phù hợp với từ khóa của bạn.',
            confirmButtonText: 'OK',
            confirmButtonColor: '#00f2ea',
            background: '#1e1e2f',
            color: '#fff'
          });
          return; 
        }

        setMovies(data);
      })
      .catch(err => {
        console.error("Lỗi lấy dữ liệu phim:", err);

        Swal.fire({
          icon: 'error',
          title: 'Lỗi!',
          text: 'Không thể tải dữ liệu phim.',
          confirmButtonColor: '#ff4d4f'
        });
      });
  };

  const handleSearch = () => {
    fetchMovies(keyword);
  };

  return (
    <div className="home-container">
      <Header />

      <div className="hero-section">
        <h1 className="hero-title">
          RẠP CHIẾU PHIM <br/> 
          <span style={{color: '#00f2ea'}}>PENGU IMAX</span>
        </h1>
        <p className="hero-subtitle">
          Trải nghiệm điện ảnh đỉnh cao với công nghệ âm thanh vòm và màn hình IMAX cực đại tại hệ thống rạp Pengu.
        </p>
      </div>

      <MovieGrid movies={hotMovies} title="PHIM HOT" />

      <Footer />
    </div>
  );
}

export default Home;