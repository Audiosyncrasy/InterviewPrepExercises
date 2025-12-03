using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeAnalysisExercise2.BlogPostManagement.Domain.Models
{
    public class PostTag
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int TagId { get; set; }

        [ForeignKey("PostId")]
        public BlogPost Post { get; set; }
        public Tag Tag { get; set; }
    }
}
