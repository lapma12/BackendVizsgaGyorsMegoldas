using Org.BouncyCastle.Asn1.Mozilla;

namespace HalakAPI.Models.Dtos
{
    public class ResponseDto
    {
        public string? Message { get; set; }
        public object? Result { get; set; }
    }
}
