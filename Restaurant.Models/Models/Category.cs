using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Restaurant.Models.Models
{
   // [Table("Category")]
    public class Category
    {
        [Key]
       // [Column("CategoryId")]
        public int Id { get; set; }
        [Required(ErrorMessage="le nom de la categorie c'est oubligatoire ")]
        [MaxLength(100,ErrorMessage ="La taile de character pour le nome no doit pas depassé 100 character")]
        [Display(Name ="Nom de la Categorie")]
        public string? Name { get; set; }
        [Display(Name ="Ordre d'affichage")]
        [Range(1, 100, ErrorMessage ="L'ordre d'affichage doit etre superieur a 0 et doit pas depassé 100")]
        [Required(ErrorMessage ="L'ordre d'affichage est oubligatoire")]
        public int? DisplayOrder { get; set; }
    }
}
