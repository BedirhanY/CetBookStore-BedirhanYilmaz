using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace CetBookStore.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(512)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [StringLength(256)]
        public string Author { get; set; } = string.Empty;

        public string? Publisher { get; set; }

        public int? PageCount { get; set; }

        public decimal Price { get; set; }

        public decimal PreviousPrice { get; set; }

        public bool IsInSale { get; set; }

        public DateTime PublicationDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public virtual Category? Category { get; set; }

        public virtual List<Comment>? Comments { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}