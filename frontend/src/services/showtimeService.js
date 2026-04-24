import axiosClient from "../api/axios";

export const getAllShowtimes = async () => {
    const response = await axiosClient.get("/Showtimes");
    return response.data;
};

export const getShowtimeSeats = async (showtimeId) => {
  try {
    const response = await axiosClient.get(`/Showtimes/${showtimeId}/seats`);
    return response.data;
  } catch (error) {
    console.error("Lỗi lấy ghế từ DB:", error);
    throw error;
  }
};