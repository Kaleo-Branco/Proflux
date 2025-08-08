namespace OrgaSys.Server.Model
{
    public class ValidationErrorModel
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public List<JsonValidationError> Errors { get; set; }
    }
}
