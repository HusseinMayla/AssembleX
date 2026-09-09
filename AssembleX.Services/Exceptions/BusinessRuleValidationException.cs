namespace AssembleX.Services.Exceptions
{
    public class BusinessRuleValidationException : Exception
    {
        public BusinessRuleValidationException(string message)
            : base(message)
        {
        }
    }

    public class DuplicateBuildException : BusinessRuleValidationException
    {
        public DuplicateBuildException(string buildName)
            : base($"A PC Build with name '{buildName}' already exists for this user.")
        {
        }
    }
}
