using System;
using System.Collections.Generic;
using System.Linq;
using AgroTool.Models;
using AgroTool.Database;

namespace AgroTool.Database
{
    public class NotificationService
    {
        private readonly ProductService _productService;
        private readonly RequestService _requestService;

        public NotificationService()
        {
            _productService = new ProductService();
            _requestService = new RequestService();
        }

        // Для продукции
        public List<string> GetProductNotifications()
        {
            var notifications = new List<string>();
            var products = _productService.GetAllProducts();

            // Просроченные
            var expiredProducts = products.Where(p => p.Status == "Expired").ToList();
            foreach (var product in expiredProducts)
            {
                notifications.Add($"❌ ПРОСРОЧЕНО: {product.Name} - {product.Quantity} {product.Unit}");
            }

            // Истекающие (3 дня)
            var expiringProducts = products.Where(p => p.Status == "Expiring").ToList();
            foreach (var product in expiringProducts)
            {
                int daysLeft = (product.ExpiryDate - DateTime.Now).Days;
                notifications.Add($"⚠️ ИСТЕКАЕТ через {daysLeft} дн: {product.Name}");
            }

            return notifications;
        }

        public int GetExpiringCount()
        {
            var products = _productService.GetAllProducts();
            return products.Count(p => p.Status == "Expiring" || p.Status == "Expired");
        }

        // Для обращений (только для админа)
        public List<string> GetRequestNotifications()
        {
            var notifications = new List<string>();
            var unreadRequests = _requestService.GetUnreadRequests();

            foreach (var request in unreadRequests)
            {
                notifications.Add($"📨 Новое обращение от {request.FullName}");
            }

            return notifications;
        }

        public int GetUnreadRequestsCount()
        {
            return _requestService.GetUnreadRequests().Count;
        }

        // Общее количество уведомлений
        public int GetTotalNotificationsCount()
        {
            return GetExpiringCount() + GetUnreadRequestsCount();
        }
    }
}