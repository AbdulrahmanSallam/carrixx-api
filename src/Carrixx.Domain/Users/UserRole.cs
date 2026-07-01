using Ardalis.SmartEnum;

namespace Carrixx.Domain.Users;

public sealed class UserRole : SmartEnum<UserRole>
{
    public static readonly UserRole Admin = new("Admin", 1, "System Administrator");
    public static readonly UserRole SalesManager = new("Sales Manager", 2, "Sales Manager");
    public static readonly UserRole SalesPerson = new("Sales Person", 3, "Sales Representative");
    public static readonly UserRole InventoryManager = new("Inventory Manager", 4, "Manages vehicle inventory");
    public static readonly UserRole Customer = new("Customer", 5, "Regular customer");
    public static readonly UserRole FinanceManager = new("Finance Manager", 6, "Handles financial operations");

    public string Description { get; }

    private UserRole(string name, int value, string description) : base(name, value)
    {
        Description = description;
    }

    public bool CanManageInventory() => this == Admin || this == InventoryManager || this == SalesManager;
    public bool CanManageUsers() => this == Admin;
    public bool CanViewReports() => this == Admin || this == SalesManager || this == FinanceManager;
}