import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { getAllCinemas } from '../services/cinemaBranchesService';
import { getAllShowtimes } from '../services/showtimeService';
import { getAllRooms } from '../services/roomsService';
import '../styles/bookingModal.css';

function BookingModal({ isOpen, onClose, movie }) {
  const [branches, setBranches] = useState([]);
  const [showtimes, setShowtimes] = useState([]);
  const [rooms, setRooms] = useState([]);
  const [selectedCity, setSelectedCity] = useState('');
  const [selectedDate, setSelectedDate] = useState(new Date());

  const dateRef = useRef(null);
  const navigate = useNavigate();

  useEffect(() => {
    if (!isOpen || !dateRef.current) return;

    const el = dateRef.current;

    let isDown = false;
    let startX = 0;
    let scrollLeft = 0;

    const start = (e) => {
      isDown = true;
      startX = e.pageX - el.offsetLeft;
      scrollLeft = el.scrollLeft;
    };

    const move = (e) => {
      if (!isDown) return;
      e.preventDefault();
      const x = e.pageX - el.offsetLeft;
      const walk = (x - startX) * 1.5;
      el.scrollLeft = scrollLeft - walk;
    };

    const end = () => {
      isDown = false;
    };

    el.addEventListener('mousedown', start);
    el.addEventListener('mousemove', move);
    el.addEventListener('mouseup', end);
    el.addEventListener('mouseleave', end);

    return () => {
      el.removeEventListener('mousedown', start);
      el.removeEventListener('mousemove', move);
      el.removeEventListener('mouseup', end);
      el.removeEventListener('mouseleave', end);
    };
  }, [isOpen]);

  useEffect(() => {
    if (!isOpen) return;

    setSelectedDate(new Date());

    Promise.all([
      getAllCinemas(),
      getAllShowtimes(),
      getAllRooms()
    ])
      .then(([branchRes, showtimeRes, roomRes]) => {
        setBranches(branchRes.data || branchRes);
        setShowtimes(showtimeRes.data || showtimeRes);
        setRooms(roomRes.data || roomRes);
      })
      .catch(console.error);
  }, [isOpen]);

  if (!isOpen) return null;

  const normalize = (str) =>
    str?.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();

  const formatTimeRange = (start, end) => {
    const s = new Date(start).toLocaleTimeString('vi-VN', {
      hour: '2-digit',
      minute: '2-digit'
    });
    const e = new Date(end).toLocaleTimeString('vi-VN', {
      hour: '2-digit',
      minute: '2-digit'
    });
    return `${s} - ${e}`;
  };

  const dates = Array.from({ length: 14 }, (_, i) => {
    const d = new Date();
    d.setDate(d.getDate() + i);
    return d;
  });

  const getDayName = (date) => {
    const days = ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7'];
    return days[date.getDay()];
  };

  const cities = [...new Set(branches.map(b => b.city))];

  const roomToBranchMap = rooms.reduce((map, room) => {
    if (room.cinemaBranchId) {
      map[room.id] = room.cinemaBranchId;
    }
    return map;
  }, {});

  const handleSelectShowtime = (showtime) => {
    onClose();
    navigate(`/booking/${showtime.id}`, {
      state: { movie, showtime }
    });
  };

  const grouped = branches
    .filter(b => normalize(b.city) === normalize(selectedCity))
    .reduce((acc, branch) => {
      if (!acc[branch.cinemaName]) acc[branch.cinemaName] = [];
      acc[branch.cinemaName].push(branch);
      return acc;
    }, {});

 const getBranchShowtimes = (branch) => {
  const now = new Date();

  return showtimes
    .filter(s => {
      const branchId = roomToBranchMap[s.roomId];
      const start = new Date(s.startTime);

      return (
        s.movieId === movie?.id &&
        branchId === branch.id &&
        start.toDateString() === selectedDate.toDateString() &&
        start > now 
      );
    })
    .sort((a, b) => {
      return new Date(a.startTime) - new Date(b.startTime); 
    });
};

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={e => e.stopPropagation()}>

        <button className="close-btn" onClick={onClose}>×</button>

        <h2 className="movie-title-booking">
          Đặt vé: <span>{movie?.title}</span>
        </h2>

        <div className="date-picker" ref={dateRef}>
          {dates.map((d, i) => {
            const isSelected = d.toDateString() === selectedDate.toDateString();

            return (
              <div
                key={i}
                className={`date-item ${isSelected ? 'active' : ''}`}
                onClick={() => setSelectedDate(d)}
              >
                <span className="date-weekday">{getDayName(d)}</span>
                <span className="date-day">{d.getDate()}</span>
                <span className="date-month">/{d.getMonth() + 1}</span>
              </div>
            );
          })}
        </div>

        <div className="city-picker">
          {cities.map(city => (
            <button
              key={city}
              className={normalize(city) === normalize(selectedCity) ? 'active' : ''}
              onClick={() => setSelectedCity(city)}
            >
              {city}
            </button>
          ))}
        </div>

        <div className="cinema-list">
          {Object.keys(grouped).length === 0 ? (
            <div className="empty-state">
              <p>Không có rạp chiếu</p>
            </div>
          ) : (
            Object.keys(grouped).map(cinemaName => (
              <div key={cinemaName} className="cinema-group">

                <h3 className="cinema-chain"> {cinemaName}</h3>

                {grouped[cinemaName].map(branch => {
                  const branchShowtimes = getBranchShowtimes(branch);

                  return (
                    <div key={branch.id} className="cinema-branch">
                      <h4 className="branch-name">{branch.name}</h4>
                      <p className="branch-address">{branch.address}</p>

                      <div className="times">
                        {branchShowtimes.length > 0 ? (
                          branchShowtimes.map(s => (
                            <button
                              key={s.id}
                              className="time-btn"
                              onClick={() => handleSelectShowtime(s)}
                            >
                              {formatTimeRange(s.startTime, s.endTime)}
                            </button>
                          ))
                        ) : (
                          <span className="no-showtime">Không có suất chiếu</span>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}

export default BookingModal;