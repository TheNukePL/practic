namespace BookWarehouse.Models;

public abstract class AppUser
{
    public int Id { get; }
    public string Login { get; }
    public string FullName { get; }

    protected AppUser(int id, string login, string fullName)
    {
        Id = id; Login = login; FullName = fullName;
    }

    // Абстрактные члены: каждая роль обязана определить
    public abstract string RoleName { get; }
    public abstract bool CanEditBooks { get; }
    public abstract bool CanMakeMovements { get; }

    // Виртуальные члены: значение по умолчанию, потомки переопределяют
    public virtual bool CanDeleteBooks  => false;
    public virtual bool CanManageUsers  => false;
    public virtual bool CanViewReports  => true;

    public string Greeting() => $"{FullName} — {RoleName}";
}

public class Administrator : AppUser
{
    public Administrator(int id, string login, string fullName)
        : base(id, login, fullName) { }
    public override string RoleName => "Администратор";
    public override bool CanEditBooks     => true;
    public override bool CanMakeMovements => true;
    public override bool CanDeleteBooks   => true;
    public override bool CanManageUsers   => true;
}

public class Storekeeper : AppUser
{
    public Storekeeper(int id, string login, string fullName)
        : base(id, login, fullName) { }
    public override string RoleName => "Кладовщик";
    public override bool CanEditBooks     => true;
    public override bool CanMakeMovements => true;
}

public class Manager : AppUser
{
    public Manager(int id, string login, string fullName)
        : base(id, login, fullName) { }
    public override string RoleName => "Менеджер";
    public override bool CanEditBooks     => false;
    public override bool CanMakeMovements => false;
}