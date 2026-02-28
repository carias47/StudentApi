namespace StudentApi.Exceptions
{
    public class InvalidSubjectCountException : ArgumentException
    {
        public InvalidSubjectCountException(int required)
            : base($"Debe seleccionar exactamente {required} materias no repetidas.") { }
    }
}
