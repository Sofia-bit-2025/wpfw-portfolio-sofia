import { useState, useEffect } from "react";
import { Link, useParams } from "react-router-dom";
import { getBlogpost } from "../api/blogposts.js";

export default function BlogpostPage() {
  const { id } = useParams();
  const [result, setResult] = useState(null);

  // Blogpost ophalen bij het openen of wijzigen van het id.
  useEffect(() => {
    const controller = new AbortController();

    getBlogpost(id, controller.signal)
      .then(blogpost => {
        if (!controller.signal.aborted) {
          setResult({ id, blogpost });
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
    return <p role="status">Blogpost laden...</p>;
  }

  if (result.error) {
    return (
      <section className="section">
        <div className="container">
          <p role="alert">
            {result.error.status === 404
              ? "Blogpost niet gevonden."
              : result.error.message}
          </p>

          <Link to="/blogposts">Terug naar blogposts</Link>
        </div>
      </section>
    );
  }

  const blogpost = result.blogpost;

  return (
    <section className="section">
      <div className="container detail-page">
        <Link to="/blogposts">← Terug naar blogposts</Link>

        <article className="detail-panel">
          <header className="detail-header">
            <h1>{blogpost.titel}</h1>

            <p className="detail-meta">
              Publicatiedatum: {blogpost.publicatiedatum}
            </p>
          </header>

          <p className="detail-copy">{blogpost.inhoud}</p>
        </article>
      </div>
    </section>
  );
}
