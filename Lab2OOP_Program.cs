using System;

namespace lab2
{
    public abstract class GameObject
    {
        private int _id;
        private string _name;
        private int _x;
        private int _y;

        public GameObject(int id, string name, int x, int y)
        {
            _id = id;
            _name = name;
            _x = x;
            _y = y;
        }

        public int GetId() => _id;
        public string GetName() => _name;
        public int GetX() => _x;
        public int GetY() => _y;

        protected void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }
    }

    public interface IAttacker
    {
        void Attack(Unit unit);
    }

    public interface IMoveable
    {
        void Move(int x, int y);
    }

    public class Unit : GameObject
    {
        private float _hp;

        public Unit(int id, string name, int x, int y, float hp)
            : base(id, name, x, y)
        {
            _hp = hp;
        }

        public bool IsAlive()
        {
            return _hp > 0;
        }

        public float GetHp()
        {
            return _hp;
        }

        public void ReceiveDamage(float damage)
        {
            if (damage < 0) return;
            _hp -= damage;
            if (_hp < 0) _hp = 0;
        }
    }

    public class Building : GameObject
    {
        private bool _isBuilt;

        public Building(int id, string name, int x, int y, bool isBuilt)
            : base(id, name, x, y)
        {
            _isBuilt = isBuilt;
        }

        public bool IsBuilt()
        {
            return _isBuilt;
        }
    }

    public class Archer : Unit, IAttacker, IMoveable
    {
        private float _damage = 10f;

        public Archer(int id, string name, int x, int y, float hp)
            : base(id, name, x, y, hp)
        {
        }

        public void Attack(Unit unit)
        {
            if (!IsAlive()) return;
            unit.ReceiveDamage(_damage);
        }

        public void Move(int x, int y)
        {
            SetPosition(x, y);
        }
    }

    public class Fort : Building, IAttacker
    {
        private float _damage = 50f;

        public Fort(int id, string name, int x, int y, bool isBuilt)
            : base(id, name, x, y, isBuilt)
        {
        }

        public void Attack(Unit unit)
        {
            if (!IsBuilt()) return;
            unit.ReceiveDamage(_damage);
        }
    }

    public class MobileHouse : Building, IMoveable
    {
        public MobileHouse(int id, string name, int x, int y, bool isBuilt)
            : base(id, name, x, y, isBuilt)
        {
        }

        public void Move(int x, int y)
        {
            if (!IsBuilt()) return;
            SetPosition(x, y);
        }
    }

    public class Program
    {
        public static void Main()
        {
            Archer player1 = new Archer(1, "Лучник", 0, 0, 100f);
            Archer enemy = new Archer(2, "Противник", 5, 5, 80f);

            Fort fort = new Fort(3, "Крепость", 10, 10, true);
            MobileHouse house = new MobileHouse(4, "Дом", 2, 2, true);

            player1.Move(3, 4);
            player1.Attack(enemy);
            fort.Attack(enemy);
            house.Move(6, 7);

            Console.WriteLine("Здоровье противника: " + enemy.GetHp());
            Console.WriteLine("Координаты дома: " +
                house.GetX() + ", " + house.GetY());
        }
    }
}
