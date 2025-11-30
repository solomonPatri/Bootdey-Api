using AutoMapper;
using bootdey_api.Notes.Dtos;
using FluentMigrator.Builder.Create.Index;
using bootdey_api.Notes.Model;

namespace bootdey_api.Notes.Mappers
{
    public class NotesMappingProfile:Profile
    {

        public NotesMappingProfile()
        {

            CreateMap<NoteRequest,Note>();
            CreateMap<Note, NoteResponse>();
            CreateMap<List<Note>, GetAllNotesDtos>();




        }











    }
}
