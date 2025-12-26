using AutoMapper;
using ModelLayer.DTOs.NotesDto;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Mapping
{
    public class NoteMapping : Profile
    {
        public NoteMapping() 
        {
            CreateMap<Note, NoteResponse>();
            CreateMap<CreateNoteRequest, Note>();
            CreateMap<UpdateNoteRequest, Note>();
        }
    }
}
