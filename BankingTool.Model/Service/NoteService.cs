using FinPilot.Library.Dto.RequestDto.Note;

namespace FinPilot.Library.Service
{
    public interface INoteService
    {
        Task<HttpResponseMessage> GetAllNotes(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveNote(SaveNoteRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DeleteNote(DeleteNoteRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class NoteService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), INoteService
    {
        public async Task<HttpResponseMessage> GetAllNotes(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetAllNotesPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveNote(SaveNoteRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.SaveNotePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DeleteNote(DeleteNoteRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.DeleteNotePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
