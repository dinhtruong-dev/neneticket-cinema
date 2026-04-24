// utils/ticketPDF.js
import { formatDate, formatTime, formatDateTime, formatPrice } from './ticketUtils';
import QRCode from 'qrcode';

export const generateTicketPDF = async (booking) => {
  // Tạo QR Code dạng data URL
  let qrDataUrl = '';
  if (booking.bookingCode) {
    try {
      qrDataUrl = await QRCode.toDataURL(booking.bookingCode, {
        width: 150,
        margin: 2,
        color: {
          dark: '#ff6b3d',
          light: '#ffffff'
        }
      });
    } catch (error) {
      console.error('Lỗi tạo QR:', error);
    }
  }

  const ticketHtml = `
    <!DOCTYPE html>
    <html>
    <head>
      <meta charset="UTF-8">
      <title>Vé xem phim - ${booking.movieTitle}</title>
      <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body {
          font-family: 'Segoe UI', Arial, sans-serif;
          padding: 40px;
          background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
          min-height: 100vh;
          display: flex;
          justify-content: center;
          align-items: center;
        }
        .ticket {
          max-width: 700px;
          margin: 0 auto;
          background: white;
          border-radius: 20px;
          overflow: hidden;
          box-shadow: 0 20px 40px rgba(0,0,0,0.2);
        }
        .ticket-header {
          background: linear-gradient(135deg, #ff8a5c, #ff6b3d);
          color: white;
          padding: 30px;
          text-align: center;
        }
        .ticket-header h1 {
          margin: 0;
          font-size: 28px;
          letter-spacing: 2px;
        }
        .ticket-header p {
          margin: 8px 0 0;
          opacity: 0.9;
          font-size: 14px;
        }
        .ticket-body {
          padding: 30px;
        }
        .ticket-row {
          display: flex;
          padding: 12px 0;
          border-bottom: 1px dashed #e0e0e0;
        }
        .ticket-label {
          font-weight: 700;
          width: 130px;
          color: #666;
          font-size: 14px;
        }
        .ticket-value {
          flex: 1;
          color: #333;
          font-size: 14px;
          font-weight: 500;
        }
        .ticket-highlight {
          color: #ff6b3d;
          font-weight: 700;
        }
        .ticket-footer {
          background: #f8f9fa;
          padding: 20px;
          text-align: center;
          font-size: 12px;
          color: #999;
        }
        .qr-code {
          text-align: center;
          margin-top: 20px;
          padding: 20px;
          background: #f0f2f5;
          border-radius: 12px;
        }
        .qr-code img {
          width: 120px;
          height: 120px;
          margin-bottom: 10px;
        }
        .qr-code span {
          font-size: 48px;
        }
      </style>
    </head>
    <body>
      <div class="ticket">
        <div class="ticket-header">
          <h1>🎬 PENGU IMAX</h1>
          <p>VÉ XEM PHIM ĐIỆN ẢNH</p>
        </div>
        <div class="ticket-body">
          <div class="ticket-row">
            <div class="ticket-label">Mã vé:</div>
            <div class="ticket-value ticket-highlight">${booking.bookingCode || `#${booking.id}`}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Tên phim:</div>
            <div class="ticket-value">${booking.movieTitle}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Rạp chiếu:</div>
            <div class="ticket-value">${booking.cinemaName || 'Pengu IMAX'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Địa chỉ:</div>
            <div class="ticket-value">${booking.cinemaAddress || '191 Bà Triệu, Hà Nội'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Phòng chiếu:</div>
            <div class="ticket-value">${booking.roomName || 'P01'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Ngày chiếu:</div>
            <div class="ticket-value">${formatDate(booking.startTime)}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Giờ chiếu:</div>
            <div class="ticket-value">${formatTime(booking.startTime)}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Ghế ngồi:</div>
            <div class="ticket-value ticket-highlight">${booking.tickets?.map(t => t.seatName).join(', ') || 'N/A'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Loại ghế:</div>
            <div class="ticket-value">${booking.tickets?.[0]?.seatType || 'Normal'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Số lượng:</div>
            <div class="ticket-value">${booking.tickets?.length || 0} vé</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Đơn giá:</div>
            <div class="ticket-value">${formatPrice(booking.tickets?.[0]?.price || booking.totalAmount / (booking.tickets?.length || 1))} / vé</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Tổng tiền:</div>
            <div class="ticket-value ticket-highlight" style="font-size: 18px;">${formatPrice(booking.totalAmount)}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Thanh toán:</div>
            <div class="ticket-value">${booking.paymentMethod || 'PayOS'}</div>
          </div>
          <div class="ticket-row">
            <div class="ticket-label">Ngày đặt:</div>
            <div class="ticket-value">${formatDateTime(booking.createdAt)}</div>
          </div>
          <div class="qr-code">
            ${qrDataUrl ? `<img src="${qrDataUrl}" alt="QR Code" />` : '<span>🎟️</span>'}
            <p style="margin-top: 10px; font-size: 12px;">Quét mã QR tại rạp</p>
            <p style="font-family: monospace; font-size: 11px; margin-top: 8px;">Mã vé: ${booking.bookingCode || booking.id}</p>
          </div>
        </div>
        <div class="ticket-footer">
          Cảm ơn bạn đã sử dụng dịch vụ của Pengu IMAX!<br/>
          Vui lòng xuất trình vé này tại quầy trước 15 phút khi phim bắt đầu.
        </div>
      </div>
    </body>
    </html>
  `;

  const win = window.open();
  win.document.write(ticketHtml);
  win.document.close();
  win.print();
};