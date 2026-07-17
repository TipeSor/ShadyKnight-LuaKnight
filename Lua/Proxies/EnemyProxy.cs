using System.Reflection;
using MoonSharp.Interpreter;

namespace LuaKnight;

#pragma warning disable IDE1006

internal class EnemyProxy(BaseEnemy enemy)
{
    protected readonly BaseEnemy _baseEnemy = enemy;

    private static readonly PropertyInfo healthField = typeof(BaseEnemy).GetProperty(nameof(BaseEnemy.health));
    private static readonly PropertyInfo maxHealthField = typeof(BaseEnemy).GetProperty(nameof(BaseEnemy.maxHealth));

    public Table getPos() => LuaVector3.FromUnity(_baseEnemy.t.position);
    
    public void setPos(Table vec) => _baseEnemy.t.transform.position = LuaVector3.ToUnity(vec);
    public void setPos(float x, float y, float z) => _baseEnemy.t.position = new(x, y, z);
    
    public Table getVel() => LuaVector3.FromUnity(_baseEnemy.rb.velocity);
    
    public void setVel(Table vec) => _baseEnemy.rb.velocity = LuaVector3.ToUnity(vec);
    public void setVel(float x, float y, float z) => _baseEnemy.rb.velocity = new(x, y, z);
    
    public float getHealth() => _baseEnemy.health;
    public float getMaxHealth() => _baseEnemy.maxHealth;

    public void setHealth(float amount) => healthField.SetValue(_baseEnemy, amount);
    public void setMaxHealth(float amount) => maxHealthField.SetValue(_baseEnemy, amount);

    public void die(Table damageData) => _baseEnemy.Die(LuaDamageData.ToUnity(damageData));

    public static DynValue CreateDynValue(BaseEnemy enemy)
        => DynValue.FromObject(LuaRuntime.Script, CreateProxy(enemy));

    public static EnemyProxy CreateProxy(BaseEnemy enemy)
    {
        return enemy switch {
            Deadman deadman => new DeadmanProxy(deadman),
            Archer archer => new ArcherProxy(archer),
            Heavy heavy => new HeavyProxy(heavy),
            Spearman spearman => new SpearmanProxy(spearman),
            Armless armless => new ArmlessProxy(armless),
            _ => new EnemyProxy(enemy)
        };
    }

    public override string ToString() => "BaseEnemy";
}

internal sealed class HeadlessProxy(Headless headless) : EnemyProxy(headless)
{
    private readonly Headless _headless = headless;
    public override string ToString() => "Headless";
}

internal sealed class SpiderProxy(Spider spider) : EnemyProxy(spider)
{
    private readonly Spider _spider = spider;
    public override string ToString() => "Spider";
}

internal sealed class DeadmanProxy(Deadman deadman) : EnemyProxy(deadman)
{
    private readonly Deadman _deadman = deadman;
    public override string ToString() => "Deadman";
}

internal sealed class ArcherProxy(Archer archer) : EnemyProxy(archer)
{
    private readonly Archer _archer = archer;
    public override string ToString() => "Archer";
}

internal sealed class HeavyProxy(Heavy heavy) : EnemyProxy(heavy)
{
    private readonly Heavy _heavy = heavy;
    public override string ToString() => "Heavy";
}

internal sealed class SpearmanProxy(Spearman spearman) : EnemyProxy(spearman)
{
    private readonly Spearman _spearman = spearman;
    public override string ToString() => "Spearman";
}

internal sealed class ArmlessProxy(Armless armless) : EnemyProxy(armless)
{
    private readonly Armless _armless = armless;
    public override string ToString() => "Armless";
}
