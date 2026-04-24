import axiosClient from "../api/axios";

export const getMyBookings = () => {
  return axiosClient.get('/Bookings/my');
};

export const getBookingDetail = (bookingId) => {
  return axiosClient.get(`/Bookings/${bookingId}`);
};

export const cancelBooking = (bookingId) => {
  return axiosClient.delete(`/Bookings/${bookingId}`);
};

export const getQRCode = (bookingCode) => {
  return axiosClient.get(`/Bookings/${bookingCode}/qrcode`, {
    responseType: 'blob'  
  });
};