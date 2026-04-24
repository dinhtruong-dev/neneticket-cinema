import '../styles/footer.css';

function Footer() {
  return (
    <footer className="footer">
      <div className="footer-content">
        <div className="footer-section about">
          <h2 className="footer-logo">NENE<span>TICKET</span></h2>
          <p>
            Hệ thống đặt vé xem phim trực tuyến hàng đầu Việt Nam. 
            Trải nghiệm điện ảnh đỉnh cao với chất lượng IMAX.
          </p>
        </div>

        <div className="footer-section links">
          <h3>Quy định & Điều khoản</h3>
          <ul>
            <li><a href="#">Điều khoản chung</a></li>
            <li><a href="#">Chính sách thanh toán</a></li>
            <li><a href="#">Chính sách bảo mật</a></li>
            <li><a href="#">Câu hỏi thường gặp</a></li>
          </ul>
        </div>

        <div className="footer-section contact">
          <h3>Liên hệ</h3>
          <p>📍 Số 3 Cầu Giấy, Láng Thượng, Đống Đa, Hà Nội</p>
          <p>📞 Hotline: 1900 1234</p>
          <p>✉️ Email: support@penguticket.vn</p>
        </div>
      </div>
      
      <div className="footer-bottom">
        &copy; 2026 NENE Ticket | Developed by Đinh Văn Trường
      </div>
    </footer>
  );
}

export default Footer;