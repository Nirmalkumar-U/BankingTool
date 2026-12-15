using FinPilot.Library.Dto.RequestDto.Note;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface INoteDomain
    {
        Task<HttpResponseMessage> GetAllNotes(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveNote(SaveNoteRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DeleteNote(DeleteNoteRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class NoteDomain(INoteService noteService) : INoteDomain
    {
        private readonly INoteService _noteService = noteService;

        public async Task<HttpResponseMessage> GetAllNotes(CancellationToken cancellationToken = default)
        {
            return await _noteService.GetAllNotes(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveNote(SaveNoteRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _noteService.SaveNote(requestObject, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DeleteNote(DeleteNoteRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _noteService.DeleteNote(requestObject, cancellationToken).ConfigureAwait(false);
        }
    }
}
