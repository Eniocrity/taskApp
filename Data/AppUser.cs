using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace taskApp.Data;

public class AppUser : IdentityUser {
    public List<TaskNode> Tasks {get; set;} = [];
    public List<TaskNode> OwnedTasks {get; set;} = [];

    public bool IsAssignedToTask(int taskId) => Tasks.Any(t => taskId == t.Id);

    private string _userColor = "";
    public string UserColor {get{
        if (!string.IsNullOrEmpty(_userColor)) return _userColor;
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(UserName??"default"));
        byte r = (byte)(hashBytes[0] % 153); // 0-152
        byte g = (byte)(hashBytes[1] % 153); // 0-152
        byte b = (byte)(hashBytes[2] % 153); // 0-152
        Console.WriteLine($"[{UserName}] [#{r:X2}{g:X2}{b:X2}]");
        return _userColor = $"#{r:X2}{g:X2}{b:X2}";
    }}

    private string _userInitials = "";
    public string UserInitals {get{
        if (!string.IsNullOrEmpty(_userInitials)) return _userInitials;
        
        var res = new string(string.IsNullOrWhiteSpace(UserName) ? "U" : UserName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(x=> x.Trim().FirstOrDefault()).ToArray());
        Console.WriteLine($"[{UserName}] [{res}]");
        return _userInitials = res;
    }}
}

