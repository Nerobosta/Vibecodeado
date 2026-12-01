namespace test_01K.viewModels
{
    using System.ComponentModel.DataAnnotations;

    public class CreateUserTicketViewModel
    {
        [Required(ErrorMessage = "El título es obligatorio.")]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Description { get; set; } = string.Empty;
    }
}