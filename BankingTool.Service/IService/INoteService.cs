using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Dto.RequestDto.Note;
using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Service.IService
{
    public interface INoteService
    {
        Task<ResponseDto<List<NoteDto>>> GetAllNotes();
        Task<ResponseDto<int?>> SaveNote(SaveNoteRequestNote model);
        Task<ResponseDto<bool>> DeleteNote(int noteId);
    }
}
