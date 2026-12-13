namespace Es.Udc.DotNet.PracticaMAD.Web.HTTP.Util
{
    /// <summary>
    /// Constantes compartidas por la capa de presentacion Web.
    /// </summary>
    public static class WebConstants
    {
        /* Paginacion por defecto en listados Web */
        public const int DefaultPageSize = 10;

        /* Umbrales de frecuencia para la nube de etiquetas */
        public const int TagCloudSize2Threshold = 5;
        public const int TagCloudSize3Threshold = 10;
        public const int TagCloudSize4Threshold = 20;

        /* Seguridad OAuth 2.0 */
        public const int OAuthHttpTimeoutSeconds = 15;
        public const int OAuthStateExpirationMinutes = 10;
    }
}

