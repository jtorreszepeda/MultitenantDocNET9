namespace OCR.Infrastucture.Services
{
    /// <summary>
    /// Servicio para manejar el contexto de tenant durante una solicitud HTTP
    /// </summary>
    public interface ITenantContextService
    {
        /// <summary>
        /// Obtiene el TenantId actual de la solicitud
        /// </summary>
        int? CurrentTenantId { get; }

        /// <summary>
        /// Establece el TenantId para la solicitud actual
        /// </summary>
        /// <param name="tenantId">ID del tenant</param>
        void SetCurrentTenant(int tenantId);

        /// <summary>
        /// Limpia el TenantId actual
        /// </summary>
        void ClearCurrentTenant();
    }

    /// <summary>
    /// Implementación del servicio de contexto de tenant
    /// </summary>
    public class TenantContextService : ITenantContextService
    {
        private int? _currentTenantId;

        public int? CurrentTenantId => _currentTenantId;

        public void SetCurrentTenant(int tenantId)
        {
            _currentTenantId = tenantId;
        }

        public void ClearCurrentTenant()
        {
            _currentTenantId = null;
        }
    }
}