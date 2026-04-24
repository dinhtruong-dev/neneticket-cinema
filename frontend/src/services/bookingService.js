import axios from 'axios';

const API_URL = import.meta.env.VITE_API_BASE_URL;

export const createBooking = async (payload) => {
    const token = localStorage.getItem('token'); 

    const response = await axios.post(`${API_URL}/Bookings`, payload, {
        headers: {
            'Authorization': `Bearer ${token}`, 
            'Content-Type': 'application/json'
        }
    });

    return response.data;
};