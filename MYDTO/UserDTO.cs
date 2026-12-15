using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MYDTO
{
   

        public record UserRequestDTO([Required] string FirstName, [Required] string LastName, [EmailAddress] string Email, [Required] string Password);
        public record UserResponseDTO(int Id, string FirstName, string LastName, string Email);
        public record LoginUserRequestDTO([EmailAddress] string Email, [Required] string Password);
    
}
