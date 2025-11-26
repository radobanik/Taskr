using Taskr.Domain.Interfaces;

namespace Taskr.Application.Services;

public class PasswordService : IPasswordService
{
    public string HashPassword(string password)
     {
         if (string.IsNullOrWhiteSpace(password))
             throw new ArgumentException("Password cannot be empty", nameof(password));
 
         return BCrypt.Net.BCrypt.HashPassword(password);
     }
 
     public bool VerifyPassword(string password, string hash)
     {
         if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
             return false;
 
         return BCrypt.Net.BCrypt.Verify(password, hash);
     }
 }