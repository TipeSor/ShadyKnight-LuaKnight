using MoonSharp.Interpreter;
using UnityEngine;
using Finisher = DamageType.Finisher;

namespace LuaKnight;

internal sealed class LuaDamageType
{
    public static Table _meta;
    public static Table _namespace;
    
    public static Table DefaultTable() => FromUnity(DefaultUnity());
    public static DamageType DefaultUnity() => Game.style.basicBluntHit;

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

            table["pushBody"] = table.GetBool("pushBody", false);
            table["pushForce"] = table.GetNumber("pushForce", 0);
            table["pushDirOffset"] = table.GetTable("pushDirOffset");

            table["rotateBody"] = table.GetBool("rotateBody", false);
            table["rotation"] = table.GetTable("rotation");

            table["unblockable"] = table.GetBool("unblockable", false);
            table["stun"] = table.GetBool("stun", false);
            table["fire"] = table.GetBool("fire", false);
            table["stagger"] = table.GetBool("stagger", table.GetBool("stugger", false));
            table["kick"] = table.GetBool("kick", false);
            table["slideKick"] = table.GetBool("slideKick", false);
            table["slam"] = table.GetBool("slam", false);

            table["overrideKickDir"] = table.GetTable("overrideKickDir");

            table["finisher"] = table.GetEnum("finisher", Finisher.Default);

            table["onlyIfKnocked"] = table.GetBool("onlyIfKnocked", false);

            table["pointA"] = table.GetTable("pointA");
            table["pointB"] = table.GetTable("pointB");
            table["pointC"] = table.GetTable("pointC");
            table["spSlam"] = table.GetTable("spSlam");

            return DynValue.NewTable(table);
        }

        table["pushBody"] = args[0].GetBool(false);
        table["pushForce"] = args[1].GetNumber(0);
        table["pushDirOffset"] = args[2].Table;

        table["rotateBody"] = args[3].GetBool(false);
        table["rotation"] = args[4].Table;

        table["unblockable"] = args[5].GetBool(false);
        table["stun"] = args[6].GetBool(false);
        table["fire"] = args[7].GetBool(false);
        table["stagger"] = args[8].GetBool(false);
        table["kick"] = args[9].GetBool(false);
        table["slideKick"] = args[10].GetBool(false);
        table["slam"] = args[11].GetBool(false);

        table["overrideKickDir"] = args[12].Table;

        table["finisher"] = args[13].GetEnum(Finisher.Default);

        table["onlyIfKnocked"] = args[14].GetBool(false);

        table["pointA"] = args[15].Table;
        table["pointB"] = args[16].Table;
        table["pointC"] = args[17].Table;
        table["spSlam"] = args[18].Table;

        return DynValue.NewTable(table);
    }

    private static Table CreateTable()
    {
        return new(_meta.OwnerScript)
        {
            MetaTable = _meta
        };
    }
    
    public static DamageType ToUnity(Table table)
    {
        DamageType dt = ScriptableObject.CreateInstance<DamageType>();

        dt.pushBody = table.GetBool("pushBody", false);
        dt.pushForce = (float)table.GetNumber("pushForce", 0);
        dt.pushDirOffset = table.GetUnity("pushDirOffset", LuaVector3.ToUnity, Vector3.zero);

        dt.rotateBody = table.GetBool("rotateBody", false);
        dt.rotation = table.GetUnity("rotation", LuaVector3.ToUnity, Vector3.zero);

        dt.unblockable = table.GetBool("unblockable", false);
        dt.stun = table.GetBool("stun", false);
        dt.fire = table.GetBool("fire", false);
        dt.stugger = table.GetBool("stagger", table.GetBool("stugger", false));
        dt.kick = table.GetBool("kick", false);
        dt.slideKick = table.GetBool("slideKick", false);
        dt.slam = table.GetBool("slam", false);

        dt.overrideKickDir = table.GetUnity("overrideKickDir", LuaVector3.ToUnity, Vector3.zero);

        dt.finisher = table.GetEnum("finisher", Finisher.Default);

        dt.onlyIfKnocked = table.GetBool("onlyIfKnocked", false);

        dt.pointA = table.GetUnity("pointA", LuaStylePoint.ToUnity);
        dt.pointB = table.GetUnity("pointB", LuaStylePoint.ToUnity);
        dt.pointC = table.GetUnity("pointC", LuaStylePoint.ToUnity);
        dt.spSlam = table.GetUnity("spSlam", LuaStylePoint.ToUnity);

        return dt;
    }

    public static Table FromUnity(DamageType dt)
    {
        Table table = CreateTable();

        table["pushBody"] = dt.pushBody;
        table["pushForce"] = dt.pushForce;

        table["pushDirOffset"] = LuaVector3.FromUnity(dt.pushDirOffset);

        table["rotateBody"] = dt.rotateBody;

        table["rotation"] = LuaVector3.FromUnity(dt.rotation);

        table["unblockable"] = dt.unblockable;
        table["stun"] = dt.stun;
        table["fire"] = dt.fire;
        table["stagger"] = dt.stugger;
        table["kick"] = dt.kick;
        table["slideKick"] = dt.slideKick;
        table["slam"] = dt.slam;

        table["overrideKickDir"] = LuaVector3.FromUnity(dt.overrideKickDir);

        table["finisher"] = dt.finisher;

        table["onlyIfKnocked"] = dt.onlyIfKnocked;

        table["pointA"] = LuaStylePoint.FromUnity(dt.pointA);
        table["pointB"] = LuaStylePoint.FromUnity(dt.pointB);
        table["pointC"] = LuaStylePoint.FromUnity(dt.pointC);
        table["spSlam"] = LuaStylePoint.FromUnity(dt.spSlam);

        return table;
    }

    public static Table Clone(Table value)
    {
        Table table = CreateTable();

        value?.CopyTo(table);

        table["pushBody"] = table.GetBool("pushBody", false);
        table["pushForce"] = table.GetNumber("pushForce", 0);
        table["pushDirOffset"] = LuaVector3.Clone(table.GetTable("pushDirOffset"));

        table["rotateBody"] = table.GetBool("rotateBody", false);
        table["rotation"] = LuaVector3.Clone(table.GetTable("rotation"));

        table["unblockable"] = table.GetBool("unblockable", false);
        table["stun"] = table.GetBool("stun", false);
        table["fire"] = table.GetBool("fire", false);
        table["stagger"] = table.GetBool("stagger", table.GetBool("stugger", false));
        table["kick"] = table.GetBool("kick", false);
        table["slideKick"] = table.GetBool("slideKick", false);
        table["slam"] = table.GetBool("slam", false);

        table["overrideKickDir"] = LuaVector3.Clone(table.GetTable("overrideKickDir"));

        table["finisher"] = table.GetEnum("finisher", Finisher.Default);

        table["onlyIfKnocked"] = table.GetBool("onlyIfKnocked", false);

        table["pointA"] = LuaStylePoint.Clone(table.GetTable("pointA"));
        table["pointB"] = LuaStylePoint.Clone(table.GetTable("pointB"));
        table["pointC"] = LuaStylePoint.Clone(table.GetTable("pointC"));
        table["spSlam"] = LuaStylePoint.Clone(table.GetTable("spSlam"));

        return table;
    }
}
