import { useState } from "react";
import { Link, useNavigate, useLocation } from "react-router-dom";
import { useAuth } from "../auth/useAuth.js";

export default function LoginPage() {
  const { login, loading } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  // Inlogformulier verwerken.
  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setBusy(true);

    try {
      await login({ email, password });
      navigate("/");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="section">
      <div className="container auth-container">
        <h1>Inloggen</h1>

        {location.state?.message && (
          <p role="status">{location.state.message}</p>
        )}

        {error && <p role="alert">{error}</p>}

        <form className="form" onSubmit={handleSubmit}>
          <div className="form__field">
            <label className="form__label" htmlFor="email">E-mailadres</label>
            <input
              className="form__input"
              id="email"
              type="email"
              autoComplete="email"
              value={email}
              onChange={event => setEmail(event.target.value)}
              required
            />
          </div>

          <div className="form__field">
            <label className="form__label" htmlFor="password">Wachtwoord</label>
            <input
              className="form__input"
              id="password"
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={event => setPassword(event.target.value)}
              required
            />
          </div>

          <button className="form__button" type="submit" disabled={busy || loading}>
            {busy ? "Bezig met inloggen..." : "Inloggen"}
          </button>

          <Link to="/register">Account aanmaken</Link>
        </form>
      </div>
    </section>
  );
}
