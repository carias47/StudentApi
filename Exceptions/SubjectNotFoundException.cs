namespace StudentApi.Exceptions
{
    public class SubjectNotFoundException : KeyNotFoundException
    {
        public SubjectNotFoundException()
            : base("Una o más materias seleccionadas no existen.") { }
    }
}
