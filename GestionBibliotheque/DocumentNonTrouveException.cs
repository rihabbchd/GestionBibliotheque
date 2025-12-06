using System;

namespace GestionBibliotheque
{
    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message) : base(message)
        {
        }
    }
}
