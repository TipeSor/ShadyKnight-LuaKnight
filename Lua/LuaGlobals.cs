using System;
using MoonSharp.Interpreter;

namespace LuaKnight;

public sealed class LuaGlobals()
{
    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrEmpty(value) || char.IsLower(value[0]))
            return value;

        return char.ToLowerInvariant(value[0]) + value.Substring(1);
    }

    public DynValue Log(ScriptExecutionContext context, CallbackArguments args)
    {
        if (args.Count == 0)
            return DynValue.Nil;

        DynValue value = args[0];

        float timer = 1f;

        if (args.Count > 1 && args[1].Type == DataType.Number)
            timer = (float)args[1].Number;

        Game.message.Show(value.ToPrintString(), timer);

        return DynValue.Nil;
    }

    public Table EnumTable<T>(Script script)
    {
        var table = new Table(script);

        foreach (T value in Enum.GetValues(typeof(T)))
        {
            table[ToCamelCase(value.ToString())] = DynValue.FromObject(script, value);
        }

        return table;
    }

    public void Register(Script script)
    {
        Plugin.Logger.LogInfo("Register begin");

        script.Globals["log"] = DynValue.NewCallback(Log);

        script.Globals["vec2"] = LuaVector2._namespace;
        script.Globals["vec3"] = LuaVector3._namespace;

        script.Globals["damageData"] = LuaDamageData._namespace;
        script.Globals["damageType"] = LuaDamageType._namespace;
        script.Globals["stylePoint"] = LuaStylePoint._namespace;

        script.Globals["damageSource"] = EnumTable<DamageData.DamageSource>(script);
        script.Globals["damageFinisher"] = EnumTable<DamageType.Finisher>(script);

        script.Globals["event"] = new Table(script);
        script.Globals["player"] = new PlayerProxy();
        script.Globals["world"] = new WorldProxy();

        Plugin.Logger.LogInfo("Register done");
    }
}
