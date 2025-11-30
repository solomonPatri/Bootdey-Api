
using bootdey_api.Notes.Dtos;

namespace bootdey_api.Notes.Repository
{
    public interface INoteRepo
    {

        Task<GetAllNotesDtos> GetAllNotesAsync();

        Task<NoteResponse> createNoteResponseAsync(NoteRequest create);

        Task<NoteResponse> getByIdNoteAsync(int id);

        Task<NoteResponse> findByIdAsync(int id);

        Task<NoteResponse> findByTitleAsync(string title);

        Task<NoteResponse> deleteNoteAsync(int id);






















    }
}
