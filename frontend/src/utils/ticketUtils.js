export const formatDate = (dateString) => {
  if (!dateString) return 'N/A';
  return new Date(dateString).toLocaleDateString('vi-VN');
};

export const formatTime = (dateString) => {
  if (!dateString) return 'N/A';
  return new Date(dateString).toLocaleTimeString('vi-VN', {
    hour: '2-digit',
    minute: '2-digit'
  });
};

export const formatDateTime = (dateString) => {
  if (!dateString) return 'N/A';
  return new Date(dateString).toLocaleString('vi-VN');
};

export const formatPrice = (price) => {
  if (!price) return '0đ';
  return price.toLocaleString('vi-VN') + 'đ';
};

export const getBookingStatusText = (booking) => {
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