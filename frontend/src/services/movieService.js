import axiosClient from "../api/axios";

export const getMovies = (keyword = '') => {
  return axiosClient.get("/Movies", {
    params: {
      search: keyword
    }
  });
};

export const getHotMovies = () => {
  return axiosClient.get("/Movies/hot");
};

export const getMovieById = (id) => {
  return axiosClient.get(`/Movies/${id}`);
};

export const getGenres = () => {
  return axiosClient.get("/Genres"); 
};