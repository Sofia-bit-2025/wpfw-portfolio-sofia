import { Link } from "react-router-dom";

export default function ProjectCard({
  project, canEdit, onEdit, onDelete, busy
}) {
  return (
    <li className="card">
      <h2>{project.titel}</h2>

      <p>{project.beschrijving}</p>
      <p>Categorie: {project.categorie}</p>
      <p>Status: {project.status}</p>

      <Link to={`/projects/${project.id}`}>
        Bekijk project
      </Link>

      {canEdit && (
        <>
          <button type="button"
            onClick={() => onEdit(project)}
            disabled={busy}>
            Wijzigen
          </button>

          <button type="button"
            onClick={() => onDelete(project)}
            disabled={busy}>
            Verwijderen
          </button>
        </>
      )}
    </li>
  );
}
