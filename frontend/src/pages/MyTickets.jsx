import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Header from '../components/Header.jsx';
import Footer from '../components/Footer.jsx';
import TicketModal from '../components/TicketModal';
import { formatDate, formatTime, formatDateTime, formatPrice, getBookingStatusText } from '../utils/ticketUtils';
import { generateTicketPDF } from '../utils/ticketPDF';
import { getMyBookings, getBookingDetail, cancelBooking } from '../services/ticketService';
import Swal from 'sweetalert2';
import '../styles/myTickets.css';

function MyTickets() {
  const [bookings, setBookings] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [selectedBooking, setSelectedBooking] = useState(null);
  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem('token');
    if (!token) {
      Swal.fire({
        title: 'Chưa đăng nhập',
        text: 'Vui lòng đăng nhập để xem vé của bạn',
        icon: 'warning',
        confirmButtonColor: '#ff8a5c',
        confirmButtonText: 'Đăng nhập ngay'
      }).then(() => navigate('/login'));
      return;
    }

    fetchBookings();
  }, []);

  const fetchBookings = async () => {
    setIsLoading(true);
    try {
      const res = await getMyBookings();
      const data = res.data || res;
      setBookings(data.data || data);
    } catch (error) {
      console.error('Lỗi lấy vé:', error);
      Swal.fire('Lỗi!', 'Không thể tải danh sách vé', 'error');
      setBookings([]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleViewDetail = async (booking) => {
    try {
      const res = await getBookingDetail(booking.id);
      const data = res.data || res;
      setSelectedBooking({
        ...(data.data || data),
        bookingCode: booking.bookingCode 
      });
    } catch (error) {
      console.error('Lỗi chi tiết:', error);
      setSelectedBooking(booking);
    }
  };

  const handleCloseModal = () => {
    setSelectedBooking(null);
  };

  const handleCancelBooking = async (bookingId) => {
    const result = await Swal.fire({
      title: 'Xác nhận hủy vé?',
      text: 'Bạn có chắc chắn muốn hủy vé này không?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ff6b3d',
      cancelButtonColor: '#718096',
      confirmButtonText: 'Hủy vé',
      cancelButtonText: 'Quay lại'
    });

    if (result.isConfirmed) {
      try {
        await cancelBooking(bookingId);
        Swal.fire('Đã hủy!', 'Vé đã được hủy thành công', 'success');
        fetchBookings();
      } catch (error) {
        console.error('Lỗi hủy vé:', error);
        Swal.fire('Lỗi!', 'Không thể hủy vé', 'error');
      }
    }
  };

  const formatDate = (dateString) => {
    if (!dateString) return 'N/A';
    return new Date(dateString).toLocaleDateString('vi-VN');
  };

  const formatTime = (dateString) => {
    if (!dateString) return 'N/A';
    return new Date(dateString).toLocaleTimeString('vi-VN', {
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatDateTime = (dateString) => {
    if (!dateString) return 'N/A';
    return new Date(dateString).toLocaleString('vi-VN');
  };

  const formatPrice = (price) => {
    if (!price) return '0đ';
    return price.toLocaleString('vi-VN') + 'đ';
  };

  const getBookingStatusText = (booking) => {
    if (booking.status?.toLowerCase() === 'paid') {
      return { text: 'Đã thanh toán', class: 'status-completed' };
    }
    if (booking.status?.toLowerCase() === 'cancelled') {
      return { text: 'Đã hủy', class: 'status-cancelled' };
    }

    const showDate = new Date(booking.startTime);
    const now = new Date();

    if (showDate < now) {
      return { text: 'Đã chiếu', class: 'status-expired' };
    }

    return { text: 'Sắp chiếu', class: 'status-upcoming' };
  };

  const handleDownloadTicket = async (booking) => {
  await generateTicketPDF(booking);
  };

  return (
    <div className="mytickets-container">
      <Header />

      <div className="mytickets-header">
        <h1 className="mytickets-title">🎟️ VÉ CỦA TÔI</h1>
        <p className="mytickets-subtitle">Quản lý và theo dõi vé đã đặt</p>
      </div>

      <div className="mytickets-content">
        {isLoading ? (
          <div className="mytickets-loading">
            <div className="mytickets-spinner"></div>
            <p>Đang tải danh sách vé...</p>
          </div>
        ) : bookings.length === 0 ? (
          <div className="mytickets-empty">
            <div className="empty-icon">🎬</div>
            <h3>Chưa có vé nào</h3>
            <p>Bạn chưa đặt vé xem phim nào. Hãy đặt vé ngay để trải nghiệm!</p>
            <button onClick={() => navigate('/movies')}>
              Đặt vé ngay
            </button>
          </div>
        ) : (
          <div className="mytickets-list">
            {bookings.map((booking) => {
              const status = getBookingStatusText(booking);
              const isUpcoming = booking.status?.toLowerCase() !== 'paid' && 
                                 booking.status?.toLowerCase() !== 'cancelled';

              return (
                <div key={booking.id} className="ticket-card">
                  <div className="ticket-card-left">
                    {booking.posterUrl ? (
                      <img 
                        src={booking.posterUrl} 
                        alt={booking.movieTitle}
                        className="ticket-poster"
                        onError={(e) => {
                          e.target.onerror = null;
                          e.target.style.display = 'none';
                          e.target.parentElement.innerHTML = '<div class="ticket-poster-placeholder">🎬</div>';
                        }}
                      />
                    ) : (
                      <div className="ticket-poster-placeholder">
                        🎬
                      </div>
                    )}
                  </div>

                  <div className="ticket-card-middle">
                    <h3 className="ticket-movie-title">{booking.movieTitle}</h3>
                    
                    <div className="ticket-info-grid">
                      <div className="ticket-info-item">
                        <span className="info-icon">🏠</span>
                        <div>
                          <div className="info-label">Rạp chiếu</div>
                          <div className="info-value">{booking.cinemaName || 'Pengu IMAX'}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">📍</span>
                        <div>
                          <div className="info-label">Địa chỉ</div>
                          <div className="info-value">{booking.cinemaAddress || '191 Bà Triệu, Hà Nội'}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">🎪</span>
                        <div>
                          <div className="info-label">Phòng chiếu</div>
                          <div className="info-value">{booking.roomName || 'P01'}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">📅</span>
                        <div>
                          <div className="info-label">Ngày chiếu</div>
                          <div className="info-value">{formatDate(booking.startTime)}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">⏰</span>
                        <div>
                          <div className="info-label">Giờ chiếu</div>
                          <div className="info-value">{formatTime(booking.startTime)}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">💺</span>
                        <div>
                          <div className="info-label">Ghế ngồi</div>
                          <div className="info-value ticket-seats">
                            {booking.tickets?.map(t => t.seatName).join(', ') || 'N/A'}
                          </div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">🎫</span>
                        <div>
                          <div className="info-label">Số lượng</div>
                          <div className="info-value">{booking.tickets?.length || 0} vé</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">💰</span>
                        <div>
                          <div className="info-label">Tổng tiền</div>
                          <div className="info-value ticket-price">{formatPrice(booking.totalAmount)}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">💳</span>
                        <div>
                          <div className="info-label">Thanh toán</div>
                          <div className="info-value">{booking.paymentMethod || 'PayOS'}</div>
                        </div>
                      </div>
                      
                      <div className="ticket-info-item">
                        <span className="info-icon">📝</span>
                        <div>
                          <div className="info-label">Mã vé</div>
                          <div className="info-value ticket-code">
                            {booking.bookingCode || `#${booking.id}`}
                          </div>
                        </div>
                      </div>
                    </div>

                    <div className={`ticket-status ${status.class}`}>
                      {status.text}
                    </div>
                  </div>

                  <div className="ticket-card-right">
                    <button className="ticket-btn-detail" onClick={() => handleViewDetail(booking)}>
                      📋 Chi tiết
                    </button>

                    {isUpcoming && (
                      <button className="ticket-btn-cancel" onClick={() => handleCancelBooking(booking.id)}>
                        🗑️ Hủy vé
                      </button>
                    )}

                    <button className="ticket-btn-download" onClick={() => handleDownloadTicket(booking)}>
                      📥 Tải vé
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      {selectedBooking && (
        <TicketModal 
          booking={selectedBooking}
          onClose={handleCloseModal}
          onDownload={handleDownloadTicket}
        />
      )}
      <Footer />
    </div>
  );
}

export default MyTickets;