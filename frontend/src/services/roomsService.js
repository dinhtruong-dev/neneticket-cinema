import axiosClient from "../api/axios";

export const getAllRooms = async () => {
  try {
    const response = await axiosClient.get("/rooms"); 
    return response.data;
  } catch (error) {
    console.error("Lỗi lấy danh sách phòng:", error);
    return [];
  }
};