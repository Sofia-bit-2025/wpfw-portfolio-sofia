import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { register } from "../api/auth.js";

export default function RegisterPage() {
  const navigate = useNavigate();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  // Registratieformulier verwerken.
  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setBusy(true);

    try {
      await register({ email, password });

      navigate("/login", {
        state: { message: "Registratie geslaagd. Je kunt nu inloggen." }
      });
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="section">
      <div className="container auth-container">
        <h1>Registreren</h1>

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
              autoComplete="new-password"
              value={password}
              onChange={event => setPassword(event.target.value)}
              required
            />
          </div>

          <button className="form__button" type="submit" disabled={busy}>
            {busy ? "Bezig met registreren..." : "Registreren"}
          </button>

          <Link to="/login">Terug naar inloggen</Link>
        </form>
      </div>
    </section>
  );
}
