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

      <div className="card__actions">
        <Link
          className="card__link"
          to={`/projects/${project.id}`}
        >
          Bekijk project
        </Link>

        {canEdit && (
          <div className="card__management">
            <button
              className="card__link card__link--neutral"
              type="button"
              onClick={() => onEdit(project)}
              disabled={busy}
            >
              Wijzigen
            </button>

            <button
              className="card__link card__link--danger"
              type="button"
              onClick={() => onDelete(project)}
              disabled={busy}
            >
              Verwijderen
            </button>
          </div>
        )}
      </div>
    </li>
  );
}
