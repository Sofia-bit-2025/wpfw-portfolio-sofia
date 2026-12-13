import { useState, useEffect } from "react";
import {
  getProjects,
  createProject,
  updateProject,
  deleteProject
} from "../api/projects.js";
import { useAuth } from "../auth/useAuth.js";
import ProjectCard from "../components/ProjectCard.jsx";
import ProjectForm from "../components/ProjectForm.jsx";

export default function ProjectsPage() {
  const { canEdit } = useAuth();

  const [projects, setProjects] = useState([]);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [editing, setEditing] = useState(undefined);
  const [busy, setBusy] = useState(false);

  // Projecten ophalen bij het openen van de pagina.
  useEffect(() => {
    const controller = new AbortController();

    getProjects(controller.signal)
      .then(data => {
        if (controller.signal.aborted) return;

        setProjects(data);
        setStatus(data.length ? "success" : "empty");
      })
      .catch(error => {
        if (controller.signal.aborted) return;

        setError(error.message);
        setStatus("error");
      });

    return () => controller.abort();
  }, []);

  // Actuele projecten ophalen na een wijziging.
  async function loadProjects() {
    const data = await getProjects();
    setProjects(data);
    setStatus(data.length ? "success" : "empty");
  }

  // Nieuw of bestaand project opslaan.
  async function saveProject(project) {
    setBusy(true);
    setError("");
    setMessage("");

    try {
      if (editing === null) {
        await createProject(project);
        setMessage("Project toegevoegd.");
      } else {
        await updateProject(editing.id, project);
        setMessage("Project gewijzigd.");
      }

      setEditing(undefined);
      await loadProjects();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  // Project verwijderen na bevestiging.
  async function removeProject(project) {
    if (!window.confirm(`Project "${project.titel}" verwijderen?`)) {
      return;
    }

    setBusy(true);
    setError("");
    setMessage("");

    try {
      await deleteProject(project.id);
      setEditing(undefined);
      setMessage("Project verwijderd.");
      await loadProjects();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="section">
      <div className="container">
        <h1>Projecten</h1>

        {canEdit && (
          <button className="card__link card__link--primary page-create" type="button"
            onClick={() => setEditing(null)}
            disabled={busy || status === "loading"}>
            Nieuw project
          </button>
        )}

        {error && <p role="alert">{error}</p>}
        {message && <p role="status">{message}</p>}

        {canEdit && editing !== undefined && (
          <ProjectForm
            key={editing?.id ?? "new"}
            project={editing}
            onSave={saveProject}
            onCancel={() => setEditing(undefined)}
            busy={busy}
          />
        )}

        {status === "loading" && (
          <p role="status">Projecten laden...</p>
        )}

        {status === "empty" && (
          <p role="status">Geen projecten gevonden.</p>
        )}

        {status === "success" && (
          <ul className="card-grid">
            {projects.map(project => (
              <ProjectCard
                key={project.id}
                project={project}
                canEdit={canEdit}
                onEdit={setEditing}
                onDelete={removeProject}
                busy={busy}
              />
            ))}
          </ul>
        )}
      </div>
    </section>
  );
}
