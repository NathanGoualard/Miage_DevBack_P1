using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.NoteExceptions;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

public class CreateNoteUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Note> ExecuteAsync(long idEtudiant, long idUe, float valeur)
    {
        var note = new Note{EtudiantId = idEtudiant, UeId = idUe, Valeur = valeur};
        return await ExecuteAsync(note);
    }
    public async Task<Note> ExecuteAsync(Note note)
    {
        await CheckBusinessRules(note);
        Note n = await repositoryFactory.NoteRepository().CreateAsync(note);
        repositoryFactory.NoteRepository().SaveChangesAsync().Wait();
        return n;
    }
    private async Task CheckBusinessRules(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(repositoryFactory);

        if (note.Valeur < 0 || note.Valeur > 20) throw new InvalidValeurNoteException(note.Valeur +" incorrect - Une note doit être comprise entre 0 et 20");

        List<Note> existe = await repositoryFactory.NoteRepository().FindByConditionAsync(n=>n.EtudiantId.Equals(note.EtudiantId) && n.UeId.Equals(note.UeId));
        if (existe is {Count:>0}) throw new DuplicateNoteException(note.EtudiantId+ " a déjà une note dans l'Ue "+note.UeId);

        List<Parcours> parcours = await repositoryFactory.ParcoursRepository().FindByConditionAsync(p=>p.Inscrits.Any(e=>e.Id.Equals(note.EtudiantId)) && p.UesEnseignees.Any(u=>u.Id.Equals(note.UeId)));
        if (parcours is {Count:0}) throw new UeNotInParcoursException(note.UeId+ " n'est pas enseignée dans le parcours de l'étudiant "+note.EtudiantId);
    }
}
