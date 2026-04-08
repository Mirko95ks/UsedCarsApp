using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace UsedCarsApp.Models
{
    public class Auto
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Unesite Marku automobila.")]
        public string? Marka { get; set; }

        [Required(ErrorMessage = "Unesite Model automobila")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "Unesite Godiste automobila.")]
        public DateTime Godiste { get; set; }

        [Required(ErrorMessage = "Unesite Zapreminu automobila.")]
        public string? Zapremina { get; set; }

        [Required(ErrorMessage = "Unesite Snagu automobila.")]
        public string? Snaga { get; set; }

        [Required(ErrorMessage = "Unesite vrstu goriva automobila.")]
        public string? Gorivo { get; set; }

        [Required(ErrorMessage = "Unesite vrstu karoserije automobila.")]
        public string? Karoserija { get; set; }
        public string Opis { get; set; }

        [Required(ErrorMessage = "Unesite cenu automobila.")]
        public string? Cena { get; set; }

        [Required(ErrorMessage = "Unesite Vase kontakt podatke.")]
        public string? Kontakt {  get; set; }

        public int? IsDeleted { get; set; }

        

    }
}
