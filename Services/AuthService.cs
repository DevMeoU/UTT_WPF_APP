using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;

namespace SalesManagerApp.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private User? _currentUser;

        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        public User? CurrentUser => _currentUser;

        public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return (false, "Tài khoản không tồn tại");

            // For seeded users we may store simple SHA256 string, handle both styles
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                // test simple SHA256
                using var sha = System.Security.Cryptography.SHA256.Create();
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                var b64 = System.Convert.ToBase64String(hash);
                if (b64 == user.PasswordHash)
                {
                    _currentUser = user;
                    return (true, "Đăng nhập thành công");
                }
            }

            // fallback: not matched
            return (false, "Sai mật khẩu");
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public bool IsInRole(Role role)
        {
            return _currentUser != null && _currentUser.Role == role;
        }
    }
}
