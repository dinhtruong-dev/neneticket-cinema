import { useState, useEffect, useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { getAllShowtimes } from '../services/showtimeService';
import { getAllRooms } from '../services/roomsService';
import { getShowtimeSeats } from '../services/showtimeService';
import Header from '../components/Header';
import '../styles/bookingSeat.css';

function BookingSeatPage() {
  const location = useLocation();
  const navigate = useNavigate();
  const { showtimeId } = useParams(); 
  
  const { movie } = location.state || {};

  const [showtimeData, setShowtimeData] = useState(null);
  const [roomData, setRoomData] = useState(null);
  const [seats, setSeats] = useState([]); 
  const [selectedSeats, setSelectedSeats] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isProcessing, setIsProcessing] = useState(false);

  const cinemaDisplayName = roomData?.branchName || roomData?.cinemaName || 'Hệ thống rạp chiếu';

  const loadSeatDataFromDB = useCallback(async (currentShowtime) => {
    
    try {
      const dbSeats = await getShowtimeSeats(currentShowtime.id);
      console.log("RAW SEATS RESPONSE:", dbSeats);
      
      const mappedSeats = dbSeats.map(seat => {
        let seatPrice = seat.price || 0;
        let seatType = seat.type?.toLowerCase() || 'standard';
        
        if (seatType === 'normal') {
          seatType = 'standard';
        }

        return {
          id: seat.id,
          name: seat.name || seat.seatName,
          type: seatType, 
          status: (seat.isBooked || seat.status === 'booked' || seat.status === 'Booked') 
            ? 'booked' 
            : 'available',
          price: seatPrice, 
        };
      });

      setSeats(mappedSeats);
    } catch (error) {
      console.error("Không thể tải sơ đồ ghế:", error);
      alert("Lỗi tải sơ đồ ghế, vui lòng thử lại sau!");
    }
  }, []);

  useEffect(() => {
    const fetchBookingData = async () => {
      try {
        setIsLoading(true);
        
        const showtimesRes = await getAllShowtimes();
        const showtimes = showtimesRes?.data || showtimesRes || []; 
        const currentShowtime = Array.isArray(showtimes) 
          ? showtimes.find(s => s.id === parseInt(showtimeId)) 
          : location.state?.showtime;
        
        if (!currentShowtime) {
          alert("Không tìm thấy suất chiếu!");
          navigate(-1);
          return;
        }
        setShowtimeData(currentShowtime);

        const roomsRes = await getAllRooms();
        const rooms = roomsRes?.data || roomsRes || [];
        const currentRoom = rooms.find(r => r.id === currentShowtime.roomId);
        setRoomData(currentRoom);

        await loadSeatDataFromDB(currentShowtime);

      } catch (error) {
        console.error(error);
        alert("Lỗi tải dữ liệu!");
      } finally {
        setIsLoading(false);
      }
    };

    if (showtimeId) {
      fetchBookingData();
    }
  }, [showtimeId, navigate, location.state, loadSeatDataFromDB]);

  const handleSeatClick = (seat) => {
    if (seat.status === 'booked') return;
    if (isProcessing) return;

    const isSelected = selectedSeats.find(s => s.id === seat.id);

    if (isSelected) {
      setSelectedSeats(selectedSeats.filter(s => s.id !== seat.id));
    } else {
      // Sweetbox chỉ cho chọn 1 ghế
      if (seat.type === 'sweetbox' && selectedSeats.some(s => s.type === 'sweetbox')) {
        alert('Chỉ có thể chọn 1 ghế Sweetbox!');
        return;
      }
      setSelectedSeats([...selectedSeats, seat]);
    }
  };

  const totalPrice = selectedSeats.reduce((t, s) => t + s.price, 0);
  const formatVND = (a) => new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(a || 0);

  const handleNext = () => {
    if (selectedSeats.length === 0) {
      alert('Vui lòng chọn ghế!');
      return;
    }

    navigate('/checkout', {
      state: {
        selectedSeats,
        totalPrice,
        showtimeData,
        roomData,
        movie,
        cinemaDisplayName
      }
    });
  };

  if (isLoading) return (
    <div className="loading-container">
      <div className="loading-spinner"></div>
      <h2>Đang tải sơ đồ ghế...</h2>
    </div>
  );

  return (
    <>
      <Header />
      <div className="seat-main-content">
        <div className="seat-content">
          <div className="screen-indicator">
            <span>MÀN HÌNH</span>
            <div className="screen-line"></div>
          </div>

          <div className="seat-grid-container">
            <div className="seat-grid">
              {seats.map(seat => {
                const isSelected = selectedSeats.some(s => s.id === seat.id);
                const isSweetbox = seat.type === 'sweetbox';
                
                return (
                  <button
                    key={seat.id}
                    className={`seat-item ${seat.type} ${seat.status} ${isSelected ? 'selected' : ''}`}
                    onClick={() => handleSeatClick(seat)}
                    disabled={isProcessing || seat.status === 'booked'}
                    title={`${seat.name} - ${formatVND(seat.price)}`}
                    style={isSweetbox ? { gridColumn: 'span 2' } : {}}
                  >
                    <span className="seat-name">{seat.name}</span>
                  </button>
                );
              })}
            </div>
          </div>

          <div className="seat-legend">
            <div className="legend-item">
              <span className="box standard"></span> 
              <span>Ghế Thường</span>
            </div>
            <div className="legend-item">
              <span className="box vip"></span> 
              <span>Ghế VIP</span>
            </div>
            <div className="legend-item">
              <span className="box sweetbox"></span> 
              <span>Sweetbox (Ghế đôi)</span>
            </div>
            <div className="legend-item">
              <span className="box selected"></span> 
              <span>Đang chọn</span>
            </div>
            <div className="legend-item">
              <span className="box booked"></span> 
              <span>Đã đặt</span>
            </div>
          </div>
        </div>
      </div>

      <div className="bottom-bar">
        <button 
          className="btn-nav prev" 
          onClick={() => navigate(-1)} 
          disabled={isProcessing}
        >
          Quay lại
        </button>
        
        <div className="booking-summary">
          <div className="summary-details">
            <div className="col">
              <p><strong>Ghế:</strong> {selectedSeats.map(s => s.name).join(', ') || 'Chưa chọn'}</p>
              <p><strong>Số lượng:</strong> {selectedSeats.length}</p>
            </div>
            <div className="col">
              <p><strong>Loại ghế:</strong></p>
              <p>
                {selectedSeats.map(s => {
                  if (s.type === 'vip') return `${s.name}(VIP)`;
                  if (s.type === 'sweetbox') return `${s.name}(Sweetbox)`;
                  return `${s.name}(Thường)`;
                }).join(', ') || '---'}
              </p>
            </div>
            <div className="col total-col">
              <p><strong>Tổng tiền:</strong></p>
              <p className="total-price">{formatVND(totalPrice)}</p>
            </div>
          </div>
        </div>
        
        <button 
          className={`btn-nav next ${selectedSeats.length === 0 || isProcessing ? 'disabled' : ''}`}
          onClick={handleNext}
          disabled={selectedSeats.length === 0 || isProcessing}
        >
          Tiếp theo
        </button>
      </div>
    </>
  );
}

export default BookingSeatPage;