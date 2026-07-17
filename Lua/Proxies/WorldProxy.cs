using System.Linq;
using MoonSharp.Interpreter;
using UnityEngine.SceneManagement;

namespace LuaKnight;

#pragma warning disable IDE1006

internal sealed class WorldProxy
{
    public string current() => SceneManager.GetActiveScene().name;

    public void quickRestart() => Game.instance.LoadLevel(SceneManager.GetActiveScene().name, quickLoad: true);
    public void restart() => Game.instance.LoadLevel(SceneManager.GetActiveScene().name, quickLoad: false);

    public Table GetActiveEnemies()
    {
        Table table = new Table(LuaRuntime.Script);
   
        foreach (BaseEnemy enemy in CrowdControl.allEnemies
                                                .Where(enemy => !enemy.dead && (enemy.isActiveAndEnabled || enemy.body.isActiveAndEnabled)))
        {
            table.Append(DynValue.FromObject(LuaRuntime.Script, EnemyProxy.CreateProxy(enemy)));
        }

        return table;
    }

    public Table getEnemies()
    {
        Table table = new Table(LuaRuntime.Script);
  
        foreach (BaseEnemy enemy in CrowdControl.allEnemies)
        {
            table.Append(EnemyProxy.CreateDynValue(enemy));
        }

        return table;
    }
}
