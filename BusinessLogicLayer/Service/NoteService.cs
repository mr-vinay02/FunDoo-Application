using AutoMapper;
using BusinessLogicLayer.Interface;
using Data_Access_Layer.Interface;
using Microsoft.Extensions.Caching.Distributed;
using ModelLayer.DTOs.NotesDto;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class NoteService : INotesService
    {
        private readonly INoteRepository _noteRepository;
        private readonly IMapper _mapper;
        private readonly IDistributedCache cache;

        public NoteService(INoteRepository noteRepository, IMapper mapper , IDistributedCache cache)
        {
            _noteRepository = noteRepository;
            _mapper = mapper;
            this.cache = cache;
        }

        public async Task<IEnumerable<NoteResponse>> GetAllNotes()
        {
            var cacheKey = "All_Notes";

            var cached = await cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
            {
                return JsonSerializer.Deserialize<IEnumerable<NoteResponse>>(cached);
            }

            var notes = _noteRepository.GetAll();
            var response = _mapper.Map<IEnumerable<NoteResponse>>(notes);

            var serialized = JsonSerializer.Serialize(response);
            await cache.SetStringAsync(cacheKey, serialized);

            return response;
        }

        public async Task<IEnumerable<NoteResponse>> GetUserNotes(int userId)
        {
            var cacheKey = $"User_{userId}_Notes";

            var cached = await cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cached))
            {
                return JsonSerializer.Deserialize<IEnumerable<NoteResponse>>(cached);
            }

            var notes = _noteRepository.GetByUserId(userId);

            var seralized = JsonSerializer.Serialize(notes);
            await cache.SetStringAsync(seralized, cacheKey);

            return _mapper.Map<IEnumerable<NoteResponse>>(notes);
        }

        public NoteResponse GetNoteById(int noteId, int userId)
        {
            var note = _noteRepository.GetById(noteId, userId);
            return _mapper.Map<NoteResponse>(note);
        }

        public async Task<NoteResponse> CreateNote(CreateNoteRequest request, int userId)
        {
            var note = _mapper.Map<Note>(request);
            note.UserId = userId;

            var allNotesKey = "All_Notes";
            var userNoteskey = $"User_{userId}_Notes";

            await cache.RemoveAsync(allNotesKey);
            await cache.RemoveAsync(userNoteskey);

            var createdNote = _noteRepository.Add(note);

            var notes = _noteRepository.GetAll();
            var seralized = JsonSerializer.Serialize(notes);
            await cache.SetStringAsync(seralized , allNotesKey);

            return _mapper.Map<NoteResponse>(createdNote);
        }

        public NoteResponse UpdateNote(int noteId, UpdateNoteRequest request, int userId)
        {
            var existingNote = _noteRepository.GetById(noteId, userId);
            if (existingNote == null) return null;

            _mapper.Map(request, existingNote);
            existingNote.UserId = userId;
            var updatedNote = _noteRepository.Update(existingNote);
            return _mapper.Map<NoteResponse>(updatedNote);
        }

        public bool DeleteNote(int noteId, int userId)
        {
            return _noteRepository.Delete(noteId, userId);
        }

        public bool ArchiveNote(int noteId, int userId)
        {
            return _noteRepository.Archive(noteId, userId);
        }

        public bool UnarchiveNote(int noteId, int userId)
        {
            return _noteRepository.Unarchive(noteId, userId);
        }

        public bool TogglePinNote(int noteId, int userId)
        {
            return _noteRepository.TogglePin(noteId, userId);
        }

        
    }
}
