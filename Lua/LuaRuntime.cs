using System;
using System.IO;
using MoonSharp.Interpreter;
using UnityEngine;

namespace LuaKnight;

public static class LuaRuntime
{
    public static Script Script { get; private set; }

    private static FileInfo CurrentScript;

    public static bool IsLoaded => Script != null;
    public static string LastError { get; private set; }

    static LuaRuntime()
    {
        UserData.RegisterType<PlayerProxy>();
        UserData.RegisterType<WorldProxy>();
        UserData.RegisterType<EnemyProxy>();
    }

    public static bool Reload()
    {
        if (CurrentScript == null)
            return false;

        return Load(CurrentScript);
    }

    public static bool Load(FileInfo fi)
    {
        CurrentScript = fi;
        string code = File.ReadAllText(fi.FullName);
        return Load(code);
    }

    public static bool Load(string code)
    {
        Plugin.Logger.LogInfo("Loading script...");

        var newScript = new Script();

        LuaVector3.Initialize(newScript);
        LuaVector3.Initialize(newScript);
        LuaDamageData.Initialize(newScript);
        LuaDamageType.Initialize(newScript);
        LuaStylePoint.Initialize(newScript);

        new LuaGlobals().Register(newScript);

        try
        {
            newScript.DoString(code);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            return false;
        }

        Script = newScript;
        Plugin.Logger.LogInfo("Script loaded successfully");

        CellEvent("start", Time.deltaTime);
        return true;
    }

    public static void Stop()
    {
        Script = null;
    }

    public static void CellEvent(string name, params object[] args)
    {
        if (Script == null)
            return;

        DynValue eventValue = Script.Globals.Get("event");

        if (eventValue.Type != DataType.Table)
            return;

        DynValue function = eventValue.Table.Get(name);

        // Missing handlers are allowed.
        if (function.Type == DataType.Nil)
            return;

        if (function.Type != DataType.Function &&
            function.Type != DataType.ClrFunction)
        {
            throw new InvalidOperationException(
                $"'event.{name}' exists but is not a function.");
        }

        try
        {
            Script.Call(function, args);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"Error in event.{name}: {e}");
        }
    }
}
