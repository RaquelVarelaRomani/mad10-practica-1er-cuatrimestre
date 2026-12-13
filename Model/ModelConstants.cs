namespace Es.Udc.DotNet.PracticaMAD.Model
{
    /// <summary>
    /// Constantes de dominio, validacion y configuracion de negocio compartidas en el Modelo.
    /// </summary>
    public static class ModelConstants
    {
        /* Valoraciones de vendedores */
        public const int MinSellerRatingScore = 1;
        public const int MaxSellerRatingScore = 5;
        public const int MaxSellerRatingCommentLength = 1000;

        /* Comentarios, reportes y etiquetas */
        public const int CommentReportThreshold = 3;
        public const int MaxCommentTextLength = 1000;
        public const int MaxReportReasonLength = 255;
        public const int MaxTagNameLength = 50;

        /* Cacheado de busquedas */
        public const int DefaultSearchCacheMaxEntries = 5;

        /* Usuarios y autenticacion externa (OAuth 2.0) */
        public const int MaxLoginNameLength = 30;
        public const int MaxFirstNameLength = 30;
        public const int MaxLastNameLength = 40;
        public const int MaxEmailLength = 60;
        public const int MaxGoogleSubjectLength = 255;
        public const string GoogleLoginPrefix = "google_";
        public const string DefaultLanguage = "es";
        public const string DefaultCountry = "ES";

        /* Catalogo de productos y categorias */
        public const int MaxProductNameLength = 150;
        public const int MaxProductDescriptionLength = 1000;
        public const int MaxCategoryNameLength = 50;
    }
}

