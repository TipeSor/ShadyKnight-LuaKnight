using MoonSharp.Interpreter;
using UnityEngine;
using DamageSource = DamageData.DamageSource;

namespace LuaKnight;

internal sealed class LuaDamageData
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

        Table namespaceMeta = new Table(script);
        namespaceMeta["__call"] = DynValue.NewCallback(Create);

        _namespace.MetaTable = namespaceMeta;
    }

    private static DynValue CloneCallback(ScriptExecutionContext context, CallbackArguments args)
    {
        return DynValue.NewTable(Clone(args[0].Table));
    }

    private static DynValue Create(ScriptExecutionContext context, CallbackArguments args)
    {
        Table table = CreateTable();

        if (args.Count == 1 && args[0].Type == DataType.Table)
        {
            args[0].Table.CopyTo(table);

            table["source"] = table.GetEnum("source", DamageSource.any);
            table["amount"] = table.GetNumber("amount", 0);
            table["dir"] = table.GetTable("dir", (Table)null);
            table["rawDirIsDifferent"] = table.GetBool("rawDirIsDifferent", false);
            table["rawDir"] = table.GetTable("rawDir", (Table)null);
            table["fire"] = table.GetBool("fire", false);
            table["knockdown"] = table.GetBool("knockdown", false);
            table["newType"] = table.GetTable("newType", LuaDamageType.DefaultTable);
            table["stylePoint"] = table.GetTable("stylePoint", (Table)null);

            return DynValue.NewTable(table);
        }

        table["source"] = args[0].GetEnum(DamageSource.any);
        table["amount"] = args[1].GetNumber(0);
        table["dir"] = args[2].Table;
        table["rawDirIsDifferent"] = args[3].GetBool(false);
        table["rawDir"] = args[4].Table;
        table["fire"] = args[5].GetBool(false);
        table["knockdown"] = args[6].GetBool(false);
        table["newType"] = args[7].GetTable(LuaDamageType.DefaultTable);
        table["stylePoint"] = args[8].Table;

        return DynValue.NewTable(table);
    }

    private static Table CreateTable()
    {
        return new(_meta.OwnerScript)
        {
            MetaTable = _meta
        };
    }

    public static DamageData ToUnity(Table table)
    {
        DamageData dd = new()
        {
            damageSource = table.GetEnum("source", DamageSource.any),
            amount = (float)table.GetNumber("amount", 0),
            dir = table.GetUnity("dir", LuaVector3.ToUnity, Vector3.zero),
            rawDirIsDifferent = table.GetBool("rawDirIsDifferent", false),
            rawDir = table.GetUnity("rawDir", LuaVector3.ToUnity, Vector3.zero),
            fire = table.GetBool("fire", false),
            knockdown = table.GetBool("knockdown", false),
            newType = table.GetUnity("newType", LuaDamageType.ToUnity, LuaDamageType.DefaultUnity),
            stylePoint = table.GetUnity("stylePoint", LuaStylePoint.ToUnity)
        };

        return dd;
    }

    public static Table FromUnity(DamageData dd)
    {
        Table table = CreateTable();

        table["source"] = dd.damageSource;
        table["amount"] = dd.amount;
        table["dir"] = LuaVector3.FromUnity(dd.dir);
        table["rawDirIsDifferent"] = dd.rawDirIsDifferent;
        table["rawDir"] = LuaVector3.FromUnity(dd.rawDir);
        table["fire"] = dd.fire;
        table["knockdown"] = dd.knockdown;
        table["newType"] = LuaDamageType.FromUnity(dd.newType);
        table["stylePoint"] = LuaStylePoint.FromUnity(dd.stylePoint);

        return table;
    }

    public static Table Clone(Table value)
    {
        Table table = CreateTable();

        value?.CopyTo(table);

        table["source"] = table.GetEnum("source", DamageSource.any);
        table["amount"] = table.GetNumber("amount", 0);
        table["dir"] = LuaVector3.Clone(table.GetTable("dir"));
        table["rawDirIsDifferent"] = table.GetBool("rawDirIsDifferent", false);
        table["rawDir"] = LuaVector3.Clone(table.GetTable("rawDir"));
        table["fire"] = table.GetBool("fire", false);
        table["knockdown"] = table.GetBool("knockdown", false);
        table["newType"] = LuaDamageType.Clone(table.GetTable("newType"));
        table["stylePoint"] = LuaStylePoint.Clone(table.GetTable("stylePoint"));

        return table;
    }
}
