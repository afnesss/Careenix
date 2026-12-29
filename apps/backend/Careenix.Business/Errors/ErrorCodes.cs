namespace Careenix.Business.Errors;

public static class ErrorCodes
{
    public static class Common
    {
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
        public const string ValidationFailed = "VALIDATION_FAILED";
        public const string Forbidden = "FORBIDDEN";
    }

    public static class Auth
    {
        public const string EmailConfirmationRequired = "EMAIL_CONFIRMATION_REQUIRED";
        public const string TokenGenerationFailed = "TOKEN_GENERATION_FAILED";
        public const string InvalidConfirmationLink = "INVALID_CONFIRMATION_LINK";
        public const string InvalidToken = "INVALID_TOKEN";
        public const string InvalidPasswordResetToken = "INVALID_PASSWORD_RESET_TOKEN";
        public const string EmailAddressTaken = "EMAIL_ADDRESS_TAKEN";
        public const string InvalidPasswordFormat = "INVALID_PASSWORD_FORMAT";
        public const string InvalidEmailAddress = "INVALID_EMAIL_ADDRESS";
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
    }

    public static class Email
    {
        public const string SendFailed = "EMAIL_SEND_FAILED";
    }

    public static class Cv
    {
        public const string NotFound = "CV_NOT_FOUND";
        public const string AlreadyBase = "CV_ALREADY_BASE";
        public const string FileTooLarge = "CV_FILE_TOO_LARGE";
        public const string InvalidFileType = "CV_INVALID_FILE_TYPE";
        public const string TooManyPages = "CV_TOO_MANY_PAGES";
        public const string ScannedPdf = "CV_SCANNED_PDF";
        public const string NotEnoughText = "CV_NOT_ENOUGH_TEXT";
        public const string ParseFailed = "CV_PARSE_FAILED";
    }

    public static class Vacancy
    {
        public const string NotFound = "VACANCY_NOT_FOUND";
        public const string AnalysisNotFound = "VACANCY_ANALYSIS_NOT_FOUND";
        public const string AnalysisStale = "VACANCY_ANALYSIS_STALE";
        public const string BriefGenerationFailed = "VACANCY_BRIEF_GENERATION_FAILED";
        public const string AnalysisFailed = "VACANCY_ANALYSIS_FAILED";
        public const string SuggestionsFailed = "VACANCY_SUGGESTIONS_FAILED";
    }

    public static class Credits
    {
        public const string NotEnough = "CREDITS_NOT_ENOUGH";
    }

}
