import axiosClient from "../api/axios";

export const getAllCinemas = () => {
  return axiosClient.get("/CinemaBranches");
};