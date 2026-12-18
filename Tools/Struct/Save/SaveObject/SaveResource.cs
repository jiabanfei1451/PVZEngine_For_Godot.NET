using System.Collections.Generic;
using Godot;

namespace PVZEngine.Save;
/// <summary>
/// 存档基类
/// </summary>
public partial class SaveResource : Resource
{
    public virtual void Save()
    {

    }
    public virtual void Load()
    {

    }
    // 当前改动行由GLM 5.3 Flash 改动原因: 新增方法。打包活体节点前，临时断开子树内所有编辑器持久连接。
    // 节点若是实例化子场景(如僵尸的Area来自物体检测.tscn)，其自带的持久连接会被Pack重复记录，
    // 读档实例化时报"Signal is already connected"错。Pack完成后必须调用Restore_Connections还原
    public static List<(Node Source, StringName Signal, Callable Callable)> Disable_Persistent_Connections(Node Root)
    {
        List<(Node Source, StringName Signal, Callable Callable)> List = new();
        if (Root == null){return List;}
        Collect_Persistent(Root, List);
        foreach ((Node Source, StringName Signal, Callable Callable) in List)
        {
            Source.Disconnect(Signal, Callable);
        }
        return List;
    }
    // 当前改动行由GLM 5.3 Flash 改动原因: 新增方法。还原Disable_Persistent_Connections断开的连接
    public static void Restore_Connections(List<(Node Source, StringName Signal, Callable Callable)> List)
    {
        if (List == null){return;}
        foreach ((Node Source, StringName Signal, Callable Callable) in List)
        {
            if (GodotObject.IsInstanceValid(Source))
            {
                Source.Connect(Signal, Callable);
            }
        }
    }
    static void Collect_Persistent(Node Node, List<(Node Source, StringName Signal, Callable Callable)> List)
    {
        foreach (Godot.Collections.Dictionary Connection in Node.GetIncomingConnections())
        {
            long Flags = Connection["flags"].AsInt64();
            if ((Flags & (long)Node.ConnectFlags.Persist) != 0)
            {
                List.Add((Node, Connection["signal"].AsStringName(), Connection["callable"].As<Callable>()));
            }
        }
        foreach (Node Child in Node.GetChildren())
        {
            Collect_Persistent(Child, List);
        }
    }
}
