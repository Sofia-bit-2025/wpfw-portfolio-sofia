import { useState } from "react";
import { Link, Routes, Route } from "react-router-dom";
import { useAuth } from "./auth/useAuth.js";
import WhoAmIPage from "./pages/WhoAmIPage.jsx";
import ProjectsPage from "./pages/ProjectsPage.jsx";
import ProjectPage from "./pages/ProjectPage.jsx";
import BlogpostsPage from "./pages/BlogpostsPage.jsx";
import BlogpostPage from "./pages/BlogpostPage.jsx";
import LoginPage from "./pages/LoginPage.jsx";
import RegisterPage from "./pages/RegisterPage.jsx";

export default function App() {
  const { user, loading, logout, error: authError } = useAuth();
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  // Gebruiker afmelden.
  async function handleLogout() {
    setError("");
    setBusy(true);

    try {
      await logout();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <>
      <a className="skip-link" href="#main-content">
        Ga naar hoofdinhoud
      </a>

      <header className="site-header">
        <div className="container site-header__inner">
          <Link className="site-logo" to="/">
            Sofia<span className="site-logo__dot">.</span>
          </Link>

          <nav aria-label="Hoofdnavigatie">
            <ul className="nav-list">
              <li>
                <Link to="/">Home</Link>
              </li>
              <li>
                <Link to="/projects">Projecten</Link>
              </li>
              <li>
                <Link to="/blogposts">Blog</Link>
              </li>

              {!loading && !user && (
                <>
                  <li>
                    <Link to="/login">Inloggen</Link>
                  </li>
                  <li>
                    <Link to="/register">Registreren</Link>
                  </li>
                </>
              )}

              {!loading && user && (
                <>
                  <li>
                    {user.email} ({user.roles.join(", ")})
                  </li>
                  <li>
                    <button
                      className="card__link card__link--neutral"
                      type="button"
                      onClick={handleLogout}
                      disabled={busy}
                    >
                      Uitloggen
                    </button>
                  </li>
                </>
              )}
            </ul>
          </nav>
        </div>
      </header>

      <main id="main-content">
        {authError && <p role="alert">{authError}</p>}
        {error && <p role="alert">{error}</p>}

        <Routes>
          <Route path="/" element={<WhoAmIPage />} />
          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/:id" element={<ProjectPage />} />
          <Route path="/blogposts" element={<BlogpostsPage />} />
          <Route path="/blogposts/:id" element={<BlogpostPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="*" element={<h1>Pagina niet gevonden</h1>} />
        </Routes>
      </main>

      <footer className="site-footer">
        <div className="container site-footer__inner">
          <p className="site-footer__text">
            Sofia — Software Engineering | Portfolio op Azure
          </p>
        </div>
      </footer>
    </>
  );
}
