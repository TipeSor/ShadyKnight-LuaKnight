using MoonSharp.Interpreter;
using UnityEngine;

namespace LuaKnight;

public static class LuaVector3
{
    public static Table _meta;
    public static Table _namespace;

    public static void Initialize(Script script)
    {
        _meta = new Table(script);
        Table methods = new Table(script);
        methods["clone"] = DynValue.NewCallback(CloneCallback);
        methods["distance"] = DynValue.NewCallback(Distance);
        methods["dot"] = DynValue.NewCallback(Dot);
        methods["cross"] = DynValue.NewCallback(Cross);
        methods["magnitude"] = DynValue.NewCallback(Magnitude);
        methods["sqrMagnitude"] = DynValue.NewCallback(SqrMagnitude);
        methods["normalized"] = DynValue.NewCallback(Normalized);
        methods["lerp"] = DynValue.NewCallback(Lerp);

        _meta["__index"] = methods;
        _meta["__add"] = DynValue.NewCallback(Add);
        _meta["__sub"] = DynValue.NewCallback(Subtract);
        _meta["__mul"] = DynValue.NewCallback(Multiply);
        _meta["__div"] = DynValue.NewCallback(Divide);
        _meta["__unm"] = DynValue.NewCallback(Negate);
        _meta["__eq"] = DynValue.NewCallback(Equal);
        _meta["__tostring"] = DynValue.NewCallback(ToStringValue);

        _namespace = new Table(script);
        _namespace["clone"] = DynValue.NewCallback(CloneCallback);
        _namespace["distance"] = DynValue.NewCallback(Distance);
        _namespace["dot"] = DynValue.NewCallback(Dot);
        _namespace["cross"] = DynValue.NewCallback(Cross);
        _namespace["magnitude"] = DynValue.NewCallback(Magnitude);
        _namespace["sqrMagnitude"] = DynValue.NewCallback(SqrMagnitude);
        _namespace["normalized"] = DynValue.NewCallback(Normalized);
        _namespace["lerp"] = DynValue.NewCallback(Lerp);
        _namespace["zero"] = DynValue.NewTable(FromUnity(Vector3.zero));
        _namespace["one"] = DynValue.NewTable(FromUnity(Vector3.one));
        _namespace["up"] = DynValue.NewTable(FromUnity(Vector3.up));
        _namespace["down"] = DynValue.NewTable(FromUnity(Vector3.down));
        _namespace["left"] = DynValue.NewTable(FromUnity(Vector3.left));
        _namespace["right"] = DynValue.NewTable(FromUnity(Vector3.right));
        _namespace["forward"] = DynValue.NewTable(FromUnity(Vector3.forward));
        _namespace["back"] = DynValue.NewTable(FromUnity(Vector3.back));

        Table namespaceMeta = new Table(script);
        namespaceMeta["__call"] = DynValue.NewCallback(Create);

        _namespace.MetaTable = namespaceMeta;
    }

    private static DynValue Add(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewTable(FromUnity(a + b));
    }

    private static DynValue Subtract(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewTable(FromUnity(a - b));
    }

    private static DynValue Multiply(ScriptExecutionContext context, CallbackArguments args)
    {
        if (args[0].Type == DataType.Number)
        {
            float scalar = (float)args[0].Number;
            Vector3 vector = args[1].GetUnity(ToUnity);

            return DynValue.NewTable(FromUnity(scalar * vector));
        }

        Vector3 a = args[0].GetUnity(ToUnity);
        float b = (float)args[1].Number;

        return DynValue.NewTable(FromUnity(a * b));
    }

    private static DynValue Divide(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        float b = (float)args[1].Number;

        return DynValue.NewTable(FromUnity(a / b));
    }

    private static DynValue Negate(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 value = args[0].GetUnity(ToUnity);

        return DynValue.NewTable(FromUnity(-value));
    }

    private static DynValue Equal(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewBoolean(a == b);
    }

    private static DynValue ToStringValue(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 value = args[0].GetUnity(ToUnity);

        return DynValue.NewString(value.ToString());
    }

    private static DynValue CloneCallback(ScriptExecutionContext context, CallbackArguments args)
    {
        return DynValue.NewTable(Clone(args[0].Table));
    }

    private static DynValue Distance(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewNumber(Vector3.Distance(a, b));
    }

    private static DynValue Dot(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewNumber(Vector3.Dot(a, b));
    }

    private static DynValue Cross(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);

        return DynValue.NewTable(FromUnity(Vector3.Cross(a, b)));
    }

    private static DynValue Magnitude(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 value = args[0].GetUnity(ToUnity);

        return DynValue.NewNumber(value.magnitude);
    }

    private static DynValue SqrMagnitude(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 value = args[0].GetUnity(ToUnity);

        return DynValue.NewNumber(value.sqrMagnitude);
    }

    private static DynValue Normalized(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 value = args[0].GetUnity(ToUnity);

        return DynValue.NewTable(FromUnity(value.normalized));
    }

    private static DynValue Lerp(ScriptExecutionContext context, CallbackArguments args)
    {
        Vector3 a = args[0].GetUnity(ToUnity);
        Vector3 b = args[1].GetUnity(ToUnity);
        float t = (float)args[2].GetNumber(0);

        return DynValue.NewTable(FromUnity(Vector3.Lerp(a, b, t)));
    }

    private static DynValue Create(ScriptExecutionContext context, CallbackArguments args)
    {
        Table table = CreateTable();

        if (args.Count == 1 && args[0].Type == DataType.Table)
        {
            args[0].Table.CopyTo(table);

            table["x"] = table.GetNumber("x", 0);
            table["y"] = table.GetNumber("y", 0);
            table["z"] = table.GetNumber("z", 0);

            return DynValue.NewTable(table);
        }

        table["x"] = args[0].GetNumber(0);
        table["y"] = args[1].GetNumber(0);
        table["z"] = args[2].GetNumber(0);

        return DynValue.NewTable(table);
    }

    private static Table CreateTable()
    {
        return new(_meta.OwnerScript)
        {
            MetaTable = _meta
        };
    }

    public static Vector3 ToUnity(Table table)
    {
        return new()
        {
            x = (float)table.GetNumber("x", 0),
            y = (float)table.GetNumber("y", 0),
            z = (float)table.GetNumber("z", 0)
        };
    }

    public static Table FromUnity(Vector3 value)
    {
        Table table = CreateTable();

        table["x"] = value.x;
        table["y"] = value.y;
        table["z"] = value.z;

        return table;
    }

    public static Table Clone(Table value)
    {
        Table table = CreateTable();

        value?.CopyTo(table);

        table["x"] = table.GetNumber("x", 0);
        table["y"] = table.GetNumber("y", 0);
        table["z"] = table.GetNumber("z", 0);

        return table;
    }
}
