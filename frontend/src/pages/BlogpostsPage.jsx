import { useState, useEffect } from "react";
import {
  getBlogposts,
  createBlogpost,
  updateBlogpost,
  deleteBlogpost
} from "../api/blogposts.js";
import { useAuth } from "../auth/useAuth.js";
import BlogpostCard from "../components/BlogpostCard.jsx";
import BlogpostForm from "../components/BlogpostForm.jsx";

export default function BlogpostsPage() {
  const { canEdit } = useAuth();

  const [blogposts, setBlogposts] = useState([]);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [editing, setEditing] = useState(undefined);
  const [busy, setBusy] = useState(false);

  // Blogposts ophalen bij het openen van de pagina.
  useEffect(() => {
    const controller = new AbortController();

    getBlogposts(controller.signal)
      .then(data => {
        if (controller.signal.aborted) return;

        setBlogposts(data);
        setStatus(data.length ? "success" : "empty");
      })
      .catch(error => {
        if (controller.signal.aborted) return;

        setError(error.message);
        setStatus("error");
      });

    return () => controller.abort();
  }, []);

  // Actuele blogposts ophalen na een wijziging.
  async function loadBlogposts() {
    const data = await getBlogposts();
    setBlogposts(data);
    setStatus(data.length ? "success" : "empty");
  }

  // Nieuwe of bestaande blogpost opslaan.
  async function saveBlogpost(blogpost) {
    setBusy(true);
    setError("");
    setMessage("");

    try {
      if (editing === null) {
        await createBlogpost(blogpost);
        setMessage("Blogpost toegevoegd.");
      } else {
        await updateBlogpost(editing.id, blogpost);
        setMessage("Blogpost gewijzigd.");
      }

      setEditing(undefined);
      await loadBlogposts();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  // Blogpost verwijderen na bevestiging.
  async function removeBlogpost(blogpost) {
    if (!window.confirm(`Blogpost "${blogpost.titel}" verwijderen?`)) {
      return;
    }

    setBusy(true);
    setError("");
    setMessage("");

    try {
      await deleteBlogpost(blogpost.id);
      setEditing(undefined);
      setMessage("Blogpost verwijderd.");
      await loadBlogposts();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="section">
      <div className="container">
        <h1>Blogposts</h1>

        {canEdit && (
          <button className="card__link card__link--primary page-create" type="button"
            onClick={() => setEditing(null)}
            disabled={busy || status === "loading"}>
            Nieuwe blogpost
          </button>
        )}

        {error && <p role="alert">{error}</p>}
        {message && <p role="status">{message}</p>}

        {canEdit && editing !== undefined && (
          <BlogpostForm
            key={editing?.id ?? "new"}
            blogpost={editing}
            onSave={saveBlogpost}
            onCancel={() => setEditing(undefined)}
            busy={busy}
          />
        )}

        {status === "loading" && (
          <p role="status">Blogposts laden...</p>
        )}

        {status === "empty" && (
          <p role="status">Geen blogposts gevonden.</p>
        )}

        {status === "success" && (
          <ul className="card-grid">
            {blogposts.map(blogpost => (
              <BlogpostCard
                key={blogpost.id}
                blogpost={blogpost}
                canEdit={canEdit}
                onEdit={setEditing}
                onDelete={removeBlogpost}
                busy={busy}
              />
            ))}
          </ul>
        )}
      </div>
    </section>
  );
}
