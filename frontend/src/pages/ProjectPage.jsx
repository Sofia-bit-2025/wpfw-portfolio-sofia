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
      <div className="container">
        <h1>{project.titel}</h1>

        <p>{project.beschrijving}</p>
        <p>Categorie: {project.categorie}</p>
        <p>Datum: {project.datum}</p>
        <p>Status: {project.status}</p>

        <h2>Technologieën</h2>
        <p>{project.technologieen.join(", ")}</p>

        <h2>Technische details</h2>
        <p>{project.technischeDetails.join(", ")}</p>

        <p>
          <a href={project.gitHubUrl}>GitHub repository</a>
        </p>

        <Link to="/projects">Terug naar projecten</Link>
      </div>
    </section>
  );
}
