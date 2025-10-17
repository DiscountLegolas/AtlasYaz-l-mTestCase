import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';

const MAX_SELECTION = 4;

const SeatMap = () => {
  const { journeyId } = useParams();
  const [seatData, setSeatData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [selectedSeatIds, setSelectedSeatIds] = useState([]);
  const [selectedFloor, setSelectedFloor] = useState(1);
  const [showCheckoutForm, setShowCheckoutForm] = useState(false);
  const [passengerName, setPassengerName] = useState('');
  const [gender, setGender] = useState('Female');

  const navigate = useNavigate();

  useEffect(() => {
    async function fetchSeats() {
      setLoading(true);
      const response = await fetch(`https://localhost:44371/api/journeys/${journeyId}/seats`);
      if (response.ok) {
          const data = await response.json();
          console.log(data)
        setSeatData(data);
      }
      setLoading(false);
    }
    if (journeyId) {
      fetchSeats();
    }
  }, [journeyId]);

  const handleSeatClick = (seatId) => {
    if (selectedSeatIds.includes(seatId)) {
      setSelectedSeatIds(selectedSeatIds.filter(id => id !== seatId));
    } else if (selectedSeatIds.length < MAX_SELECTION) {
      setSelectedSeatIds([...selectedSeatIds, seatId]);
    }
  };
    const handleProceedToCheckout = () => {
        setShowCheckoutForm(true);
    };

    const handleCheckout = async () => {
        const payload = {
            journeyId: Number(journeyId),
            passengerName,
            seatIds: selectedSeatIds,
            userGender: gender
        };

        try {
            const response = await fetch('https://localhost:44371/api/tickets/checkout', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                const result = await response.json();
                // Handle success (e.g., show confirmation, navigate, etc.)
                alert('Booking successful! PNR: ' + (result.pnr || 'Check your tickets.'));
                setShowCheckoutForm(false);
            } else {
                const error = await response.text();
            }
        } catch (err) {
            alert('An error occurred: ');
        }
    };
  if (loading) return <div>Loading seat map...</div>;
  if (!seatData || !seatData.seats) return <div>No seat data found.</div>;

  // Group seats by floor
  const floors = Array.from(new Set(seatData.seats.map(seat => seat.floor)));
  const seatsOnSelectedFloor = seatData.seats.filter(seat => seat.floor === selectedFloor);

  // Group seats by row, then sort by column
  const rows = {};
  seatsOnSelectedFloor.forEach(seat => {
    if (!rows[seat.row]) rows[seat.row] = [];
    rows[seat.row].push(seat);
  });
  Object.values(rows).forEach(row => row.sort((a, b) => a.col - b.col));

  return (
    <div>
      <h2>Seat Map (Deck: {seatData.deckType})</h2>
      <button onClick={() => navigate(-1)}>Back</button>
      {floors.length > 1 && (
        <div style={{ marginBottom: 16 }}>
          {floors.map(floor => (
            <button
              key={floor}
              onClick={() => setSelectedFloor(floor)}
              style={{
                marginRight: 8,
                fontWeight: selectedFloor === floor ? 'bold' : 'normal'
              }}
            >
              Floor {floor}
            </button>
          ))}
        </div>
      )}
    <div className="seat-map">
        <div className="seat-map-rows">
          {Object.keys(rows).sort((a, b) => a - b).map(rowNum => (
            <div key={rowNum} className="seat-map-row" style={{ display: 'flex', marginBottom: 4 }}>
              {rows[rowNum].map((seat, idx) => {
  const isSelected = selectedSeatIds.includes(seat.id);
  let background;
  if (seat.isSold) {
    background = '#ccc';
  } else if (isSelected) {
    background = '#4af';
  } else if (seat.genderLock === 'Female') {
    background = '#f88';
  } else if (seat.genderLock === 'Male') {
    background = '#88f';
  } else {
    background = '#8f8';
  }
  const seatButton = (
    <button
      key={seat.Id}
      className={`seat ${!seat.isSold ? 'available' : 'unavailable'} ${isSelected ? 'selected' : ''}`}
          disabled={seat.isSold}
      onClick={() => handleSeatClick(seat.id)}
      style={{
        width: 40,
        height: 40,
        margin: 4,
        background,
        border: '1px solid #333',
        textAlign: 'center',
        lineHeight: '40px',
        borderRadius: 6,
        cursor: seat.IsSold ? 'not-allowed' : 'pointer'
      }}
      title={`Row: ${seat.col}, Col: ${seat.col}, Type: ${seat.type}, Gender: ${seat.genderLock}`}
    >
      {seat.no}
    </button>
                  );
                  const shouldInsertSpace = seat.type === 'Aisle' && seat.col == 2;
  // If this seat is an aisle, render a white space after it
   if (seat.type === 'Aisle' && shouldInsertSpace) {
    return [
      seatButton,
      <span
        key={`aisle-space-${seat.id}`}
        style={{
          width: 40,
          height: 40,
          margin: 4,
          display: 'inline-block',
        }}
      />
    ];
   }
  return seatButton;
})}
            </div>
          ))}
        </div>
          </div>
    <button disabled={selectedSeatIds.length === 0} onClick={handleProceedToCheckout}>Checkout </button>

    {showCheckoutForm && (
      <div
        style={{
          position: 'fixed',
          top: 0,
          left: 0,
          width: '100vw',
          height: '100vh',
          background: 'rgba(0,0,0,0.4)',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          zIndex: 1000
        }}
        onClick={() => setShowCheckoutForm(false)} // Close modal on overlay click
      >
        <div
          style={{
            background: 'black',
            padding: 32,
            borderRadius: 8,
            minWidth: 320,
            boxShadow: '0 2px 16px rgba(0,0,0,0.2)',
            position: 'relative'
          }}
          onClick={e => e.stopPropagation()} // Prevent closing when clicking inside modal
        >
          <button
            style={{
              position: 'absolute',
              top: 8,
              right: 8,
              background: 'transparent',
              border: 'none',
              fontSize: 20,
              cursor: 'pointer'
            }}
            onClick={() => setShowCheckoutForm(false)}
            aria-label="Close"
          >
            ×
          </button>
          <label>
            Passenger Name:
            <input
              type="text"
              value={passengerName}
              onChange={e => setPassengerName(e.target.value)}
              required
              style={{ display: 'block', marginBottom: 16, width: '100%' }}
            />
          </label>
          <label>
            Gender:
            <select
              value={gender}
              onChange={e => setGender(e.target.value)}
              style={{ display: 'block', marginBottom: 24, width: '100%' }}
            >
              <option value="Female">Female</option>
              <option value="Male">Male</option>
            </select>
          </label>
          <button onClick={handleCheckout} style={{ width: '100%' }}>
            Confirm Booking
          </button>
        </div>
      </div>
    )}
    </div>
  );
};

export default SeatMap;