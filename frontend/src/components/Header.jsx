import { useNavigate } from 'react-router-dom';
import Swal from 'sweetalert2';
import '../styles/header.css'; 

function Header() {
  const navigate = useNavigate();
  
  const token = localStorage.getItem("token");

const handleLogout = () => {
  Swal.fire({
    title: 'Bạn có chắc?',
    text: "Bạn muốn đăng xuất?",
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'Đăng xuất',
    cancelButtonText: 'Hủy'
  }).then((result) => {
    if (result.isConfirmed) {
      localStorage.removeItem("token");
      navigate('/home');
    }
  });
};

  return (
    <nav className="navbar">
      <div className="logo" onClick={() => navigate('/home')}>
        NENE<span>TICKET</span>
      </div>
      
      <div className="nav-links">
        <span className="nav-item" onClick={() => navigate('/home')}>Trang Chủ</span>
        <span className="nav-item" onClick={() => navigate('/movies')}>Phim</span>
        <span className="nav-item" onClick={() => navigate('/my-tickets')}>Vé của tôi</span>
        
        {token ? (
          <button className="btn-logout" onClick={handleLogout}>
            ĐĂNG XUẤT
          </button>
        ) : (
          <button className="btn-login" onClick={() => navigate('/login')}>
            ĐĂNG NHẬP
          </button>
        )}
      </div>
    </nav>
  );
}

export default Header;