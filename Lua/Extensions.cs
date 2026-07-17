using System;
using MoonSharp.Interpreter;

namespace LuaKnight;

public static partial class Extensions
{
    public static string GetString(this DynValue value, string defaultValue)
        => value.IsNil() ? defaultValue : value.String;

    public static double GetNumber(this DynValue value, double defaultValue)
        => value.IsNil() ? defaultValue : value.Number;

    public static bool GetBool(this DynValue value, bool defaultValue)
        => value.IsNil() ? defaultValue : value.Boolean;

    public static Table GetTable(this DynValue value, Table defaultValue)
        => value.IsNil() ? defaultValue : value.Table;
    
    public static Table GetTable(this DynValue value, Func<Table> defaultValueFactory)
        => value.IsNil() ? defaultValueFactory() : value.Table;

    public static T GetEnum<T>(this DynValue value, T defaultValue)
        where T : Enum
        => value.IsNil() ? defaultValue : value.ToObject<T>();

    public static T GetObject<T>(this DynValue value, T defaultValue)
        => value.IsNil() ? defaultValue : value.ToObject<T>();

    public static T GetUnity<T>(this DynValue value, Func<Table, T> factory)
        => value.GetUnity(factory, default(T));

    public static T GetUnity<T>(this DynValue value, Func<Table, T> factory, T defaultValue)
        => value.IsNil() ? defaultValue : factory(value.Table);
    
    public static T GetUnity<T>(this DynValue value, Func<Table, T> factory, Func<T> defaultValueFactory)
        => value.IsNil() ? defaultValueFactory() : factory(value.Table);


    public static string GetString(this Table table, string key, string defaultValue)
        => table.Get(key).GetString(defaultValue);

    public static double GetNumber(this Table table, string key, double defaultValue)
        => table.Get(key).GetNumber(defaultValue);

    public static bool GetBool(this Table table, string key, bool defaultValue)
        => table.Get(key).GetBool(defaultValue);
    
    public static Table GetTable(this Table table, string key)
        => table.Get(key).GetTable(default(Table));

    public static Table GetTable(this Table table, string key, Table defaultValue)
        => table.Get(key).GetTable(defaultValue);

    public static Table GetTable(this Table table, string key, Func<Table> defaultValueFactory)
        => table.Get(key).GetTable(defaultValueFactory);

    public static T GetEnum<T>(this Table table, string key, T defaultValue)
        where T : Enum
        => table.Get(key).GetEnum(defaultValue);

    public static T GetObject<T>(this Table table, string key, T defaultValue)
        => table.Get(key).GetObject(defaultValue);

    public static T GetUnity<T>(this Table table, string key, Func<Table, T> factory)
        => table.Get(key).GetUnity(factory);

    public static T GetUnity<T>(this Table table, string key, Func<Table, T> factory, T defaultValue)
        => table.Get(key).GetUnity(factory, defaultValue);

    public static T GetUnity<T>(this Table table, string key, Func<Table, T> factory, Func<T> defaultValueFactory)
        => table.Get(key).GetUnity(factory, defaultValueFactory);

    public static void CopyTo(this Table source, Table dest)
    {
        foreach (TablePair pair in source.Pairs)
            dest[pair.Key] = pair.Value;
    }
}
