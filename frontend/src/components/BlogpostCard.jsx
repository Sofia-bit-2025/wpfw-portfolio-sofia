import { Link } from "react-router-dom";

export default function BlogpostCard({
  blogpost, canEdit, onEdit, onDelete, busy
}) {
  return (
    <li className="card">
      <h2>{blogpost.titel}</h2>

      <p>Publicatiedatum: {blogpost.publicatiedatum}</p>

      <Link to={`/blogposts/${blogpost.id}`}>
        Lees blogpost
      </Link>

      {canEdit && (
        <>
          <button type="button"
            onClick={() => onEdit(blogpost)}
            disabled={busy}>
            Wijzigen
          </button>

          <button type="button"
            onClick={() => onDelete(blogpost)}
            disabled={busy}>
            Verwijderen
          </button>
        </>
      )}
    </li>
  );
}
