using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace bootdey_api.Notes.Dtos
{
    public class NoteResponse
    {


        public int Id { get; set; }


        public string Title { get; set; }

        public string Desc { get; set; }

        public DateTime Date { get; set; }







    }
}
