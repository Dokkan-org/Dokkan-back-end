using System.Reflection;

namespace Dokkan.Api.Abstractions.Consts;

public static class Permissions
{
    public static string Type { get; } = "permissions";
    public static class Users
    {
        public const string View = "users.view";
        public const string Create = "users.create";
        public const string Update = "users.update";
        public const string Delete = "users.delete";
        public const string ManageRoles = "users.manage-roles";
    }

    public static class Products
    {
        public const string View = "products.view";
        public const string Create = "products.create";
        public const string Update = "products.update";
        public const string Delete = "products.delete";
    }

    public static class Orders
    {
        public const string View = "orders.view";
        public const string Manage = "orders.manage";
        public const string Cancel = "orders.cancel";
    }

    public static class Coupons
    {
        public const string View = "coupons.view";
        public const string Create = "coupons.create";
        public const string Update = "coupons.update";
        public const string Delete = "coupons.delete";
    }

    public static class Reviews
    {
        public const string View = "reviews.view";
        public const string Create = "reviews.create";
        public const string Moderate = "reviews.moderate";
        public const string Delete = "reviews.delete";
    }

    public static class Shipping
    {
        public const string View = "shipping.view";
        public const string Manage = "shipping.manage";
    }

    public static class Cart
    {
        public const string View = "cart.view";
        public const string Manage = "cart.manage";
    }

    public static class Wishlist
    {
        public const string View = "wishlist.view";
        public const string Manage = "wishlist.manage";
    }

    public static IReadOnlyList<string> GetAll() =>
        typeof(Permissions)
            .GetNestedTypes(BindingFlags.Public | BindingFlags.Static)
            .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
            .Select(f => f.GetValue(null)!.ToString())
            .ToList()!;

    public static Dictionary<string, IReadOnlyList<string>> GetPermissionsByRole()
    {
        return new Dictionary<string, IReadOnlyList<string>>
        {
            [Roles.Admin] = GetAll(),
            [Roles.Member] =
            [
                Products.View,
                Orders.View, Orders.Cancel,
                Reviews.View, Reviews.Create,
                Cart.View, Cart.Manage,
                Wishlist.View, Wishlist.Manage
            ]
        };
    }
}
