namespace DigisureERP.Application.DTOs.Gate.Master;

#region UserDto
public class Gate_UserDto
{
    public string UserCode { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? UserPassword { get; set; }
    public short? UserLevel { get; set; }
    public short? UserGroup { get; set; }
}
#endregion

#region CreateUserDto
public class Gate_CreateUserDto
{
    public string UserCode { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? UserPassword { get; set; }
    public short? UserLevel { get; set; }
    public short? UserGroup { get; set; }
}
#endregion

#region UpdateUserDto
public class Gate_UpdateUserDto
{
    public string? UserCode { get; set; }
    public string? UserName { get; set; }
    public string? UserPassword { get; set; }
    public short? UserLevel { get; set; }
    public short? UserGroup { get; set; }
}
#endregion