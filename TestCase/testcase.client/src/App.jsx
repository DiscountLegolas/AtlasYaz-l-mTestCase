import { useEffect, useState } from 'react';
import { BrowserRouter as Router, Routes, Route, useNavigate } from 'react-router-dom';
import SeatMap from './Components/SeatMap';
import './App.css';

function JourneySearch() {
    const [cities, setCities] = useState([]);
    const [fromCity, setFromCity] = useState('');
    const [toCity, setToCity] = useState('');
    const [journeys, setJourneys] = useState([]);
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    useEffect(() => {
        setCities(['İstanbul', 'Ankara', 'İzmir']);
    }, []);

    const handleSearch = async () => {
        if (!fromCity || !toCity) return;
        setLoading(true);
        const response = await fetch(`https://localhost:44371/api/journeys?from=${fromCity}&to=${toCity}`);
        console.log(response)
        if (response.ok) {
            const data = await response.json();
            console.log(data)
            setJourneys(data);
        }
        setLoading(false);
    };

    const handleJourneyClick = (id) => {
        navigate(`/seatmap/${id}`);
    };

    return (
        <div>
            <h1>City to City Journey Search</h1>
            <div style={{ marginBottom: '1rem' }}>
                <label>
                    From:&nbsp;
                    <select value={fromCity} onChange={e => setFromCity(e.target.value)}>
                        <option value="">Select city</option>
                        {cities.map(city => (
                            <option key={city} value={city}>{city}</option>
                        ))}
                    </select>
                </label>
                &nbsp;&nbsp;
                <label>
                    To:&nbsp;
                    <select value={toCity} onChange={e => setToCity(e.target.value)}>
                        <option value="">Select city</option>
                        {cities.map(city => (
                            <option key={city} value={city}>{city}</option>
                        ))}
                    </select>
                </label>
                &nbsp;&nbsp;
                <button onClick={handleSearch} disabled={loading || !fromCity || !toCity}>
                    {loading ? 'Searching...' : 'Search'}
                </button>
            </div>
            {journeys.length > 0 ? (
                <table className="table table-striped">
                    <thead>
                        <tr>
                            <th>From</th>
                            <th>To</th>
                            <th>Date</th>
                            <th>Departure</th>
                            <th>Provider</th>
                            <th>Price</th>
                        </tr>
                    </thead>
                    <tbody>
                        {journeys.map(journey => (
                            <tr key={journey.id} style={{ cursor: 'pointer' }} onClick={() => handleJourneyClick(journey.id)}>
                                <td>{journey.from}</td>
                                <td>{journey.to}</td>
                                <td>{new Date(journey.date).toLocaleDateString()}</td>
                                <td>{journey.departure}</td>
                                <td>{journey.provider}</td>
                                <td>{journey.basePrice.toFixed(2)} ₺</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            ) : loading ? null : <p>No journeys found.</p>}
        </div>
    );
}

function App() {
    return (
        <Router>
            <Routes>
                <Route path="/" element={<JourneySearch />} />
                <Route path="/seatmap/:journeyId" element={<SeatMap />} />
            </Routes>
        </Router>
    );
}

export default App;