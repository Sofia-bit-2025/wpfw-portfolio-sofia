import { useState, useEffect } from "react";
import { Link, useParams } from "react-router-dom";
import { getProject } from "../api/projects.js";

export default function ProjectPage() {
  const { id } = useParams();
  const [result, setResult] = useState(null);

  // Project ophalen bij het openen of wijzigen van het id.
  useEffect(() => {
    const controller = new AbortController();

    getProject(id, controller.signal)
      .then(project => {
        if (!controller.signal.aborted) {
          setResult({ id, project });
        }
      })
      .catch(error => {
        if (!controller.signal.aborted) {
          setResult({ id, error });
        }
      });

    return () => controller.abort();
  }, [id]);

  if (result?.id !== id) {
    return <p role="status">Project laden...</p>;
  }

  if (result.error) {
    return (
      <section className="section">
        <div className="container">
          <p role="alert">
            {result.error.status === 404
              ? "Project niet gevonden."
              : result.error.message}
          </p>

          <Link to="/projects">Terug naar projecten</Link>
        </div>
      </section>
    );
  }

  const project = result.project;

  return (
    <section className="section">
      <div className="container detail-page">
        <Link to="/projects">← Terug naar projecten</Link>

        <article className="detail-panel">
          <header className="detail-header">
            <h1>{project.titel}</h1>

            <div className="detail-meta">
              <p>{project.categorie}</p>
              <p>{project.datum}</p>
              <p className="status">{project.status}</p>
            </div>
          </header>

          <p className="detail-copy">{project.beschrijving}</p>

          <section>
            <h2>Technologieën</h2>

            <ul className="tag-list">
              {project.technologieen.map((technology, index) => (
                <li className="tag" key={index}>{technology}</li>
              ))}
            </ul>
          </section>

          <section>
            <h2>Technische details</h2>

            <ul className="detail-list">
              {project.technischeDetails.map((detail, index) => (
                <li key={index}>{detail}</li>
              ))}
            </ul>
          </section>

          <div className="detail-actions">
            <a
              className="card__link card__link--primary"
              href={project.gitHubUrl}
            >
              GitHub repository
            </a>
          </div>
        </article>
      </div>
    </section>
  );
}
