import { useState } from "react";

export default function BlogpostForm({ blogpost, onSave, onCancel, busy }) {
  const [titel, setTitel] = useState(blogpost?.titel ?? "");
  const [inhoud, setInhoud] = useState(blogpost?.inhoud ?? "");
  const [publicatiedatum, setPublicatiedatum] = useState(
    blogpost?.publicatiedatum ?? ""
  );
  const [error, setError] = useState("");

  // Formulier valideren en gegevens doorgeven.
  function handleSubmit(event) {
    event.preventDefault();
    setError("");

    if (titel.trim().length < 2) {
      return setError("Titel moet minimaal 2 tekens bevatten.");
    }

    if (inhoud.trim().length < 10) {
      return setError("Inhoud moet minimaal 10 tekens bevatten.");
    }

    onSave({
      titel: titel.trim(),
      inhoud: inhoud.trim(),
      publicatiedatum
    });
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>{blogpost ? "Blogpost wijzigen" : "Nieuwe blogpost"}</h2>

      {error && <p role="alert">{error}</p>}

      <label htmlFor="titel">Titel</label>
      <input
        id="titel"
        value={titel}
        onChange={event => setTitel(event.target.value)}
        minLength={2}
        maxLength={150}
        required
      />

      <label htmlFor="inhoud">Inhoud</label>
      <textarea
        id="inhoud"
        value={inhoud}
        onChange={event => setInhoud(event.target.value)}
        minLength={10}
        maxLength={20000}
        rows={6}
        required
      />

      <label htmlFor="publicatiedatum">Publicatiedatum</label>
      <input
        id="publicatiedatum"
        type="date"
        value={publicatiedatum}
        onChange={event => setPublicatiedatum(event.target.value)}
        required
      />

      <button type="submit" disabled={busy}>
        {busy ? "Bezig met opslaan..." : "Opslaan"}
      </button>

      <button type="button" onClick={onCancel} disabled={busy}>
        Annuleren
      </button>
    </form>
  );
}
