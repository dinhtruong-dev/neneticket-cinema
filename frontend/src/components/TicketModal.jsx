import { useEffect, useState } from 'react';
import { formatDateTime, formatPrice, getBookingStatusText } from '../utils/ticketUtils';
import { getQRCode } from '../services/ticketService';

function TicketModal({ booking, onClose, onDownload }) {
  const [qrImageUrl, setQrImageUrl] = useState(null);
  const [qrLoading, setQrLoading] = useState(false);

  useEffect(() => {
    if (booking?.bookingCode) {
      loadQRCode();
    }
  }, [booking?.bookingCode]);

  const loadQRCode = async () => {
    setQrLoading(true);
    try {
      const response = await getQRCode(booking.bookingCode);
      const imageUrl = URL.createObjectURL(response.data);
      setQrImageUrl(imageUrl);
    } catch (error) {
      console.error('Lỗi tải QR:', error);
    } finally {
      setQrLoading(false);
    }
  };

  if (!booking) return null;

  const status = getBookingStatusText(booking);

  return (
    <div className="ticket-modal-overlay" onClick={onClose}>
      <div className="ticket-modal-content" onClick={(e) => e.stopPropagation()}>
        <button className="ticket-modal-close" onClick={onClose}>✕</button>
        
        <div className="ticket-modal-header">
          <h2>🎟️ CHI TIẾT VÉ</h2>
        </div>

        <div className="ticket-modal-body">
          {/* THÔNG TIN VÉ */}
          <div className="ticket-modal-section">
            <h3 className="section-title">📋 THÔNG TIN VÉ</h3>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col">
                <label>Mã vé</label>
                <p className="highlight">{booking.bookingCode || `#${booking.id}`}</p>
              </div>
              <div className="ticket-modal-col">
                <label>Ngày đặt</label>
                <p>{formatDateTime(booking.createdAt)}</p>
              </div>
            </div>
          </div>

          {/* THÔNG TIN PHIM */}
          <div className="ticket-modal-section">
            <h3 className="section-title">🎬 THÔNG TIN PHIM</h3>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col full-width">
                <label>Tên phim</label>
                <p className="movie-name">{booking.movieTitle}</p>
              </div>
            </div>
            {booking.posterUrl && (
              <div className="ticket-modal-poster">
                <img src={booking.posterUrl} alt={booking.movieTitle} />
              </div>
            )}
          </div>

          {/* THÔNG TIN RẠP */}
          <div className="ticket-modal-section">
            <h3 className="section-title">🏠 THÔNG TIN RẠP</h3>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col">
                <label>Rạp chiếu</label>
                <p>{booking.cinemaName || 'Pengu IMAX'}</p>
              </div>
              <div className="ticket-modal-col">
                <label>Địa chỉ</label>
                <p>{booking.cinemaAddress || '191 Bà Triệu, Hà Nội'}</p>
              </div>
            </div>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col">
                <label>Phòng chiếu</label>
                <p>{booking.roomName || 'P01'}</p>
              </div>
              <div className="ticket-modal-col">
                <label>Thời gian</label>
                <p>{formatDateTime(booking.startTime)}</p>
              </div>
            </div>
          </div>

          {/* THÔNG TIN GHẾ */}
          <div className="ticket-modal-section">
            <h3 className="section-title">💺 THÔNG TIN GHẾ</h3>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col">
                <label>Ghế ngồi</label>
                <div className="seats-container">
                  {booking.tickets?.map((ticket, idx) => (
                    <span key={idx} className="seat-badge">
                      {ticket.seatName} ({ticket.seatType})
                    </span>
                  ))}
                </div>
              </div>
              <div className="ticket-modal-col">
                <label>Số lượng</label>
                <p>{booking.tickets?.length || 0} vé</p>
              </div>
            </div>
          </div>

          {/* THANH TOÁN */}
          <div className="ticket-modal-section">
            <h3 className="section-title">💰 THANH TOÁN</h3>
            <div className="ticket-modal-row">
              <div className="ticket-modal-col">
                <label>Tổng tiền</label>
                <p className="total-price">{formatPrice(booking.totalAmount)}</p>
              </div>
              <div className="ticket-modal-col">
                <label>Phương thức</label>
                <p>{booking.paymentMethod || 'PayOS'}</p>
              </div>
            </div>
          </div>

          {/* QR CODE */}
          <div className="ticket-modal-qr">
            <h3 className="section-title" style={{ marginTop: 0 }}>📱 QR CODE</h3>
            <div className="qr-container">
              {qrLoading && (
                <div className="qr-loading">Đang tạo mã QR...</div>
              )}
              {!qrLoading && qrImageUrl && (
                <img 
                  src={qrImageUrl}
                  alt="Mã QR vé xem phim"
                  className="qr-image"
                />
              )}
              {!qrLoading && !qrImageUrl && (
                <div className="qr-placeholder">
                  <span>🎟️</span>
                  <small>Không thể tải mã QR</small>
                </div>
              )}
              <p className="qr-note" style={{ marginTop: 12 }}>
                Mã vé: {booking.bookingCode || `#${booking.id}`}
              </p>
              <p className="qr-note">Quét mã tại rạp để xác thực vé</p>
            </div>
          </div>
        </div>

        <div className="ticket-modal-footer">
          <button className="modal-btn-download" onClick={() => onDownload(booking)}>
            📥 Tải vé PDF
          </button>
          <button className="modal-btn-close" onClick={onClose}>
            Đóng
          </button>
        </div>
      </div>
    </div>
  );
}

export default TicketModal;