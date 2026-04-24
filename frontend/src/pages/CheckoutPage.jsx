import { useState, useEffect } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import Header from '../components/Header';
import Footer from '../components/Footer';
import '../styles/checkout.css';
import { createBooking } from '../services/bookingService';
import Swal from 'sweetalert2'; // Dùng cái này cho nó chuyên nghiệp bác ạ

function CheckoutPage() {
  const location = useLocation();
  const navigate = useNavigate();

  // Lấy dữ liệu từ trang chọn ghế (BookingSeatPage)
  const {
    selectedSeats = [],
    totalPrice = 0,
    showtimeData,
    roomData,
    movie,
    cinemaDisplayName
  } = location.state || {};

  const [paymentMethod, setPaymentMethod] = useState('PayOS'); // Để mặc định là PayOS luôn cho máu
  const [isAgreed, setIsAgreed] = useState(false);
  const [timeLeft, setTimeLeft] = useState(300); // 5 phút giữ ghế
  const [isProcessing, setIsProcessing] = useState(false);

  // Bộ đếm ngược thời gian giữ ghế
  useEffect(() => {
    if (timeLeft <= 0) {
      Swal.fire('Hết giờ!', 'Thời gian giữ ghế đã hết, vui lòng chọn lại.', 'warning');
      navigate(-1);
      return;
    }

    const timer = setInterval(() => {
      setTimeLeft(prev => prev - 1);
    }, 1000);

    return () => clearInterval(timer);
  }, [timeLeft, navigate]);

  const minutes = Math.floor(timeLeft / 60);
  const seconds = timeLeft % 60;

  // Nếu lỡ tay F5 mà mất dữ liệu thì đá về trang chủ
  if (!selectedSeats.length) {
    return (
      <>
        <Header />
        <div style={{ textAlign: 'center', padding: '100px', color: '#fff', background: '#1a1a2e' }}>
          <h2>Không tìm thấy dữ liệu đặt vé!</h2>
          <button className="btn-nav" onClick={() => navigate('/')}>Quay lại trang chủ</button>
        </div>
        <Footer />
      </>
    );
  }

  const formatVND = (amount) =>
    new Intl.NumberFormat('vi-VN', {
      style: 'currency',
      currency: 'VND'
    }).format(amount);

  // XỬ LÝ THANH TOÁN
  const handlePayment = async () => {
    if (!paymentMethod) {
      Swal.fire('Thông báo', 'Vui lòng chọn phương thức thanh toán!', 'info');
      return;
    }

    if (!isAgreed) {
      Swal.fire('Thông báo', 'Bạn cần đồng ý với điều khoản của rạp!', 'info');
      return;
    }

    // Chuẩn hoá danh sách ID ghế gửi lên Backend
    const seatIds = selectedSeats
      .map(s => Number(s.id))
      .filter(id => !isNaN(id));

    const payload = {
      showtimeId: Number(showtimeData?.id),
      seatIds: seatIds,
      paymentMethod: paymentMethod // Sẽ là "PayOS"
    };

    try {
      setIsProcessing(true);
      
      // Gọi API createBooking đã cấu hình [Authorize]
      const response = await createBooking(payload);

      // Nếu Backend trả về link PayOS (như mình đã code ở PayOSService)
      if (response?.paymentUrl) {
        window.location.href = response.paymentUrl;
        return;
      }

      // Trường hợp khác (ví dụ thanh toán tại quầy)
      await Swal.fire('Thành công!', 'Đặt vé thành công, vui lòng kiểm tra email.', 'success');
      navigate('/home');

    } catch (error) {
      console.error("❌ LỖI THANH TOÁN:", error.response?.data);
      const errMsg = error.response?.data?.message || "Có lỗi xảy ra, vui lòng thử lại!";
      Swal.fire('Thất bại', errMsg, 'error');
    } finally {
      setIsProcessing(false);
    }
  };

  return (
    <>
      <Header />
      <div className="checkout-container">
        <div className="checkout-header-title">XÁC NHẬN THANH TOÁN</div>

        <div className="checkout-content">
          {/* PHẦN BÊN TRÁI: THÔNG TIN VÉ */}
          <div className="checkout-left">
            <div className="section-header">THÔNG TIN VÉ</div>
            <div className="order-summary-box">
              <img
                src={movie?.posterUrl || movie?.poster}
                alt="poster"
                className="checkout-poster"
              />
              <div className="order-details">
                <h3>{movie?.title}</h3>
                <p><strong>Rạp:</strong> {cinemaDisplayName}</p>
                <p><strong>Phòng:</strong> {roomData?.name}</p>
                <p>
                  <strong>Suất chiếu:</strong>{" "}
                  {showtimeData?.startTime && new Date(showtimeData.startTime).toLocaleString('vi-VN')}
                </p>
                <p>
                  <strong>Ghế chọn:</strong>{" "}
                  <span style={{color: '#00f2ea'}}>
                    {selectedSeats.map(s => s.name).join(', ')}
                  </span>
                </p>
                <p><strong>Số lượng:</strong> {selectedSeats.length} vé</p>
              </div>
            </div>
          </div>

          {/* PHẦN BÊN PHẢI: TỔNG TIỀN & THANH TOÁN */}
          <div className="checkout-right">
            <div className="timer-box">
              <p>Thời gian giữ ghế</p>
              <strong>{minutes}:{String(seconds).padStart(2, '0')}</strong>
            </div>

            <div className="price-summary-box">
              <p>Tổng tiền thanh toán</p>
              <strong className="total-amount">{formatVND(totalPrice)}</strong>
            </div>

            <div className="payment-methods-box">
              <div className="section-header">PHƯƠNG THỨC THANH TOÁN</div>
              <label className="method-item">
                <input
                  type="radio"
                  name="payment"
                  value="PayOS"
                  checked={paymentMethod === 'PayOS'}
                  onChange={(e) => setPaymentMethod(e.target.value)}
                />
                <div className="method-info">
                  <span className="method-name">Thanh toán qua PayOS</span>
                </div>
              </label>
            </div>

            <div className="terms-checkbox">
              <label>
                <input
                  type="checkbox"
                  checked={isAgreed}
                  onChange={(e) => setIsAgreed(e.target.checked)}
                />
                Tôi đồng ý với điều khoản sử dụng và hoàn vé của NENETICKIT
              </label>
            </div>

            <div className="checkout-actions">
              <button className="btn-back" onClick={() => navigate(-1)}>⬅ Quay lại</button>
              <button
                className="btn-pay"
                onClick={handlePayment}
                disabled={!isAgreed || isProcessing}
              >
                {isProcessing ? "ĐANG XỬ LÝ..." : "THANH TOÁN NGAY"}
              </button>
            </div>
          </div>
        </div>
      </div>
      <Footer />
    </>
  );
}

export default CheckoutPage;