namespace OCR.Shared.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public UsuarioModel Usuario { get; set; } = new();
        public TenantModel Tenant { get; set; } = new();
        public Dictionary<int, string> Roles { get; set; } = new();
        public List<string> Permisos { get; set; } = new();
        public DateTime ExpiresAt { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
} 