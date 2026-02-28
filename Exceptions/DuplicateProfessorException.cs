namespace StudentApi.Exceptions
{
    public class DuplicateProfessorException : InvalidOperationException
    {
        public DuplicateProfessorException()
            : base("No está permitido inscribir materias dictadas por el mismo profesor.") { }
    }
}
