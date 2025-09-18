using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Posts_Roles.Data;
using MVC_Posts_Roles.Models;

namespace MVC_Posts_Roles.Controllers
{
    [Authorize]
    public class FriendshipController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FriendshipController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var friendships = await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Addressee)
                .Where(f => f.RequesterId == userId || f.AddresseeId == userId)
                .ToListAsync();

            return View(friendships);
        }

        [HttpPost]
        public async Task<IActionResult> SendRequest(string userId)
        {
            var currentUserId = _userManager.GetUserId(User);

            if (currentUserId == userId) return BadRequest("Нельзя добавить себя в друзья.");

            var exists = await _context.Friendships.AnyAsync(f =>
                (f.RequesterId == currentUserId && f.AddresseeId == userId) ||
                (f.RequesterId == userId && f.AddresseeId == currentUserId));

            if (exists) return BadRequest("Заявка уже существует или вы уже друзья.");

            var friendship = new Friendship
            {
                RequesterId = currentUserId,
                AddresseeId = userId,
                Status = FriendshipStatus.Pending
            };

            _context.Friendships.Add(friendship);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id)
        {
            var userId = _userManager.GetUserId(User);
            var friendship = await _context.Friendships.FindAsync(id);

            if (friendship == null || friendship.AddresseeId != userId)
                return Forbid();

            friendship.Status = FriendshipStatus.Accepted;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Отклонить заявку
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var userId = _userManager.GetUserId(User);
            var friendship = await _context.Friendships.FindAsync(id);

            if (friendship == null || friendship.AddresseeId != userId)
                return Forbid();

            friendship.Status = FriendshipStatus.Rejected;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }

}
