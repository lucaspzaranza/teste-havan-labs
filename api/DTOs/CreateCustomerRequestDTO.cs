using System.ComponentModel.DataAnnotations;

namespace Api.DTOs;

// Eu coloquei algumas expressões regulares para validar o formato de telefone, CEP e UF,
// e permitirem algumas variações de formatação, como hífens e parênteses. 
// Por exemplo, o telefone pode ser informado como "(11) 91234-5678" ou "11912345678", e ambos serão aceitos. 
// Mesma coisa com o CEP.
// Lucas Z.

public class CreateCustomerRequestDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$",
        ErrorMessage = "Telefone inválido. Informe o DDD e o número (10 ou 11 dígitos).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [RegularExpression(@"^\d{5}-?\d{3}$",
        ErrorMessage = "CEP inválido. Informe 8 dígitos.")]
    public string ZipCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "O logradouro é obrigatório.")]
    [StringLength(150, ErrorMessage = "O logradouro deve ter no máximo 150 caracteres.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100, ErrorMessage = "O bairro deve ter no máximo 100 caracteres.")]
    public string Neighborhood { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A cidade deve ter no máximo 100 caracteres.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "A UF é obrigatória.")]
    [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "UF inválida. Informe 2 letras.")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório. Use \"S/N\" se não houver.")]
    [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
    public string Number { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "O complemento deve ter no máximo 100 caracteres.")]
    public string? Complement { get; set; }
}