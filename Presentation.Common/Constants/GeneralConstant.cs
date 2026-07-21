namespace Presentation.Common.Constants
{
    public enum Gender : byte
    {
        Other = 0,
        Male = 1,
        Female = 2
    }

    public enum GeneralStatus
    {
        Deleted = -1,
        InActive = 0,
        Active = 1
    }

    public enum TokenType : byte
    {
        RefreshToken = 0,
        EmailVerification = 1,
        PasswordReset = 2
    }
    public enum SystemRole
    {
        Admin,
        Maintainer,
        Instructor,
        User
    }

    public enum MediaType
    {
        Video = 0, // video
        Document = 1, // document
        Article = 2, // ddinhj ddangj markdown
        Other = 3 //khac
    }
}
