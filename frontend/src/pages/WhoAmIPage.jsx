import { Link } from "react-router-dom";
import portrait from "../assets/profile-placeholder.svg";

export default function WhoAmIPage() {
  return (
    <>
      <section className="hero" aria-labelledby="hero-title">
        <div className="container hero__inner">
          <div className="hero__content">
            <p className="eyebrow">Software Engineering</p>
            <h1 id="hero-title">Sofia</h1>

            <p className="hero__lead">
              Software Engineering student aan De Haagse Hogeschool met een
              sterke interesse in hoe applicaties achter de schermen werken.
              Mijn focus ligt op backend, databases, API&apos;s en webapplicaties.
            </p>

            <p className="hero__actions">
              <Link
                className="hero__action hero__action--primary"
                to="/projects"
              >
                Bekijk mijn projecten
              </Link>
            </p>
          </div>

          <div className="hero__media">
            <img
              className="hero__portrait"
              src={portrait}
              alt=""
              width="320"
              height="320"
            />
          </div>
        </div>
      </section>

      <section className="section section--muted">
        <div className="container">
          <h2>Technische focus</h2>

          <p className="section__intro">
            Ik werk aan applicaties waarin frontend, API, businesslogica en
            database als één geheel samenwerken. Ik wil niet alleen weten dat
            iets werkt, maar ook begrijpen hoe de onderdelen samenwerken en
            waarom een oplossing werkt.
          </p>

          <ul className="tag-list">
            <li className="tag">C#</li>
            <li className="tag">.NET</li>
            <li className="tag">ASP.NET Core</li>
            <li className="tag">JavaScript</li>
            <li className="tag">SQL</li>
            <li className="tag">REST API</li>
            <li className="tag">Git</li>
          </ul>
        </div>
      </section>
    </>
  );
}
