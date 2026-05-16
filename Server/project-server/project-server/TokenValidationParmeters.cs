using Microsoft.IdentityModel.Tokens;

internal class TokenValidationParmeters : TokenValidationParameters
{
    public bool ValidateIssuerSigningKey { get; set; }
    public SymmetricSecurityKey IssuerSigningKey { get; set; }
    public bool ValidateIssuer { get; set; }
}