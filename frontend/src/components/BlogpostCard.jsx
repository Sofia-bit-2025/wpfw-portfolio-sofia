import { Link } from "react-router-dom";

export default function BlogpostCard({
  blogpost, canEdit, onEdit, onDelete, busy
}) {
  return (
    <li className="card">
      <h2>{blogpost.titel}</h2>

      <p>Publicatiedatum: {blogpost.publicatiedatum}</p>

      <div className="card__actions">
        <Link
          className="card__link"
          to={`/blogposts/${blogpost.id}`}
        >
          Lees blogpost
        </Link>

        {canEdit && (
          <div className="card__management">
            <button
              className="card__link card__link--neutral"
              type="button"
              onClick={() => onEdit(blogpost)}
              disabled={busy}
            >
              Wijzigen
            </button>

            <button
              className="card__link card__link--danger"
              type="button"
              onClick={() => onDelete(blogpost)}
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
