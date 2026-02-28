namespace StudentApi.Exceptions
{
    public class StudentAlreadyExistsException : InvalidOperationException
    {
        public StudentAlreadyExistsException(string name, string surname)
            : base($"El estudiante '{name} {surname}' ya se encuentra registrado en el sistema.") { }
    }
}
