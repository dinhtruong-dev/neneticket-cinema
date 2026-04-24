import axiosClient from "../api/axios";

export const login = (data) => {
  return axiosClient.post("/Auth/login", data); 
};

export const register = (data) => {
  return axiosClient.post("/Auth/register", data);
};