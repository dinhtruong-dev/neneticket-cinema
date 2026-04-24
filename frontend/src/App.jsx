import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import Home from './pages/Home';
import MovieDetail from './pages/MovieDetail'; 
import Movies from './pages/Movies'; 
import MyTickets from './pages/MyTickets';
import BookingSeatPage from './pages/BookingSeat'; 

import CheckoutPage from './pages/CheckoutPage'; 

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/home" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/movie/:id" element={<MovieDetail />} />
        <Route path="/movies" element={<Movies />} />
        <Route path="/my-tickets" element={<MyTickets />} />
        
        <Route path="/booking/:showtimeId" element={<BookingSeatPage />} />

        <Route path="/checkout" element={<CheckoutPage />} />

        <Route path="/" element={<Navigate to="/home" replace />} />
        <Route path="*" element={<Navigate to="/home" replace />} />
      </Routes>
    </Router>
  );
}

export default App;