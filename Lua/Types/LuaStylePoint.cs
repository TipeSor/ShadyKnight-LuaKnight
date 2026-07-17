using MoonSharp.Interpreter;
using UnityEngine;
using Type = StylePoint.Type;
using SPSource = StylePoint.SPSource;

namespace LuaKnight;

internal static class LuaStylePoint
{
    public static Table _meta;
    public static Table _namespace;

    public static void Initialize(Script script)
    {
        _meta = new Table(script);
        Table methods = new Table(script);
        methods["clone"] = DynValue.NewCallback(CloneCallback);
        _meta["__index"] = methods;

        _namespace = new Table(script);
        _namespace["clone"] = DynValue.NewCallback(CloneCallback);

        foreach (StylePoint sp in Game.style.stylePoints)
        {
            _namespace[sp.GetPublicName()] = FromUnity(sp);
        }

        Table namespaceMeta = new Table(script);
        namespaceMeta["__call"] = DynValue.NewCallback(Create);

        _namespace.MetaTable = namespaceMeta;
    }

    private static Table CreateTable()
    {
        return new(_meta.OwnerScript)
        {
            MetaTable = _meta
        };
    }

    private static DynValue Create(ScriptExecutionContext context, CallbackArguments args)
    {
        Table table = CreateTable();

        if (args.Count == 1 && args[0].Type == DataType.Table)
        {
            args[0].Table.CopyTo(table);

            table["name"] = table.GetString("name", "");
            table["description"] = table.GetString("description", "");
            table["points"] = table.GetNumber("points", 0);
            table["type"] = table.GetEnum("type", Type.Action);
            table["source"] = table.GetEnum("source", SPSource.None);

            return DynValue.NewTable(table);
        }

        table["name"] = args[0].GetString("");
        table["description"] = args[1].GetString("");
        table["points"] = args[2].GetNumber(0);
        table["type"] = args[3].GetEnum(Type.Action);
        table["source"] = args[4].GetEnum(SPSource.None);

        return DynValue.NewTable(table);
    }

    private static DynValue CloneCallback(ScriptExecutionContext context, CallbackArguments args)
    {
        return DynValue.NewTable(Clone(args[0].Table));
    }

    public static StylePoint ToUnity(Table table)
    {
        DynValue name = table.Get("name");
        DynValue description = table.Get("description");
        DynValue points = table.Get("points");
        DynValue type = table.Get("type");
        DynValue source = table.Get("source");

        StylePoint sp = ScriptableObject.CreateInstance<StylePoint>();

        sp.publicName = name.GetString(table.GetString("publicName", ""));
        sp.discription = description.GetString("");
        sp.points = (int)points.GetNumber(0);
        sp.type = type.GetEnum(Type.Action);
        sp.source = source.GetEnum(SPSource.None);

        return sp;
    }

    public static Table FromUnity(StylePoint sp)
    {
        Table table = CreateTable();

        table["name"] = sp.publicName;
        table["description"] = sp.discription;
        table["points"] = sp.points;
        table["type"] = sp.type;
        table["source"] = sp.source;

        return table;
    }

    public static Table Clone(Table value)
    {
        Table table = CreateTable();

        value?.CopyTo(table);

        table["name"] = table.GetString("name", "");
        table["description"] = table.GetString("description", "");
        table["points"] = table.GetNumber("points", 0);
        table["type"] = table.GetEnum("type", Type.Action);
        table["source"] = table.GetEnum("source", SPSource.None);

        return table;
    }
}
