import { useState } from "react";

export default function ProjectForm({ project, onSave, onCancel, busy }) {
  const [form, setForm] = useState({
    titel: project?.titel ?? "",
    beschrijving: project?.beschrijving ?? "",
    categorie: project?.categorie ?? "",
    gitHubUrl: project?.gitHubUrl ?? "",
    datum: project?.datum ?? "",
    status: project?.status ?? "In ontwikkeling",
    technologieen: project?.technologieen.join("\n") ?? "",
    technischeDetails: project?.technischeDetails.join("\n") ?? ""
  });

  const [error, setError] = useState("");

  // Formulierinvoer bijwerken.
  function handleChange(event) {
    const { name, value } = event.target;

    setForm(current => ({
      ...current,
      [name]: value
    }));
  }

  // Formulier valideren en gegevens doorgeven.
  function handleSubmit(event) {
    event.preventDefault();
    setError("");

    if (form.titel.trim().length < 2) {
      return setError("Titel moet minimaal 2 tekens bevatten.");
    }

    if (form.beschrijving.trim().length < 5) {
      return setError("Beschrijving moet minimaal 5 tekens bevatten.");
    }

    if (form.categorie.trim().length < 2 ||
        form.status.trim().length < 2) {
      return setError("Categorie en status moeten minimaal 2 tekens bevatten.");
    }

    if (!/^https?:\/\//i.test(form.gitHubUrl.trim())) {
      return setError("Vul een geldige HTTP- of HTTPS-link in.");
    }

    onSave({
      titel: form.titel.trim(),
      beschrijving: form.beschrijving.trim(),
      categorie: form.categorie.trim(),
      gitHubUrl: form.gitHubUrl.trim(),
      datum: form.datum,
      status: form.status.trim(),
      technologieen: form.technologieen
        .split("\n").map(value => value.trim()).filter(Boolean),
      technischeDetails: form.technischeDetails
        .split("\n").map(value => value.trim()).filter(Boolean)
    });
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>{project ? "Project wijzigen" : "Nieuw project"}</h2>

      {error && <p role="alert">{error}</p>}

      <label htmlFor="titel">Titel</label>
      <input id="titel" name="titel"
        value={form.titel} onChange={handleChange}
        minLength={2} maxLength={150} required />

      <label htmlFor="beschrijving">Beschrijving</label>
      <textarea id="beschrijving" name="beschrijving"
        value={form.beschrijving} onChange={handleChange}
        minLength={5} maxLength={4000} required />

      <label htmlFor="categorie">Categorie</label>
      <input id="categorie" name="categorie"
        value={form.categorie} onChange={handleChange}
        minLength={2} maxLength={100} required />

      <label htmlFor="gitHubUrl">GitHub URL</label>
      <input id="gitHubUrl" name="gitHubUrl" type="url"
        value={form.gitHubUrl} onChange={handleChange}
        maxLength={2048} required />

      <label htmlFor="datum">Datum</label>
      <input id="datum" name="datum" type="date"
        value={form.datum} onChange={handleChange} required />

      <label htmlFor="status">Status</label>
      <input id="status" name="status"
        value={form.status} onChange={handleChange}
        minLength={2} maxLength={60} required />

      <label htmlFor="technologieen">
        Technologieën (één per regel)
      </label>
      <textarea id="technologieen" name="technologieen"
        value={form.technologieen} onChange={handleChange} />

      <label htmlFor="technischeDetails">
        Technische details (één per regel)
      </label>
      <textarea id="technischeDetails" name="technischeDetails"
        value={form.technischeDetails} onChange={handleChange} />

      <button type="submit" disabled={busy}>
        {busy ? "Bezig met opslaan..." : "Opslaan"}
      </button>

      <button type="button" onClick={onCancel} disabled={busy}>
        Annuleren
      </button>
    </form>
  );
}
