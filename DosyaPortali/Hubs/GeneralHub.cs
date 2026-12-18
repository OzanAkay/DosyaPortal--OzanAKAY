using DosyaPortali.Models;
using DosyaPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace DosyaPortali.Hubs
{
    // Yalnız yöneticiler bağlanır: dashboard sayıları sadece onlara gider
    [Authorize(Roles = "Admin")]
    public class GeneralHub : Hub
    {
        public GeneralHub()
        {
        }

        // Dashboard sayılarını hesaplayıp bağlı bütün yöneticilere gönderir (tek yardımcı metot)
        public static async Task SendStats(IHubContext<GeneralHub> generalHub, UserManager<AppUser> userManager, FolderRepository folderRepository, FileItemRepository fileItemRepository, string message)
        {
            var userCount = userManager.Users.Count();
            var folders = await folderRepository.GetAllAsync();
            var fileItems = await fileItemRepository.GetAllAsync();

            // Toplam kullanılan alan (çöp kutusu dahil, dashboard ile aynı)
            long totalSize = 0;
            foreach (var fileItem in fileItems)
            {
                totalSize += fileItem.Size;
            }
            var totalSizeText = totalSize >= 1048576 ? (totalSize / 1048576.0).ToString("0.0") + " MB" : (totalSize / 1024.0).ToString("0.0") + " KB";

            await generalHub.Clients.All.SendAsync("onStatsChange", userCount, folders.Count, fileItems.Count, totalSizeText, message);
        }
    }
}
