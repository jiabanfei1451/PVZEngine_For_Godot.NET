using System;
using System.Collections.Generic;
using Godot;
using PVZEngine.Object.Module;
using PVZEngine.Static;

namespace PVZEngine.Save;
[GlobalClass]
public partial class SaveMonster : SaveResource
{
    [Export] public Godot.Collections.Array<PackedScene> Scenes {get;set;} = new();

    [Export] public String NodePath = "Monster";
    public override void Save()
    {
        base.Save();
        var get = NodeData.Get_Node<Node2D>(NodePath);
        if (get is null){return;}
        var GetAllMonster = get.GetTree().GetNodesInGroup("Monster");
        foreach(var Node in GetAllMonster)
        {
            if (Node.GetNode("..") is Node2D){
                DEBUG.Info.Print(Node.GetPath(),"Save GlobalPosition:",((Node2D)Node).GlobalPosition,"Position:",((Node2D)Node).Position);
                PackedScene Scene = new();
                // 当前改动行由GLM 5.3 Flash 改动原因: 打包前临时清空指向场景树外部/临时对象的运行时引用
                // 否则Pack会把它们写成NodePath,读档重新生成时解析不到导致调试器报"Node not found"
                LevelObject Temp_Level = Node as LevelObject;
                Godot.Collections.Array<LevelObject> Temp_Detection = null;
                Node2D Temp_Shadow = null;
                Tween Temp_Damage_Tween = null;
                if (Temp_Level != null)
                {
                    Temp_Detection = Temp_Level.Current_detection_object;
                    Temp_Shadow = Temp_Level.Shadow;
                    Temp_Level.Current_detection_object = new Godot.Collections.Array<LevelObject>();
                    Temp_Level.Shadow = null;
                    if (Temp_Level is MVZ2.Object.Monster.Zombies Temp_Zombies)
                    {
                        Temp_Damage_Tween = Temp_Zombies.Damage_Tween;
                        Temp_Zombies.Damage_Tween = null;
                    }
                }
                // 当前改动行由GLM 5.3 Flash 改动原因: 打包前临时断开子树持久连接,避免实例化子场景(如僵尸Area来自物体检测.tscn)的连接被重复记录,读档时报"already connected"
                List<(Node Source, StringName Signal, Callable Callable)> Temp_Connections = Disable_Persistent_Connections(Node);
                Scene.Pack(Node);
                // 当前改动行由GLM 5.3 Flash 改动原因: 配合上面的断开操作,Pack完成后立即还原连接,不影响当前游戏运行
                Restore_Connections(Temp_Connections);
                if (Temp_Level != null)
                {
                    Temp_Level.Current_detection_object = Temp_Detection;
                    Temp_Level.Shadow = Temp_Shadow;
                    if (Temp_Level is MVZ2.Object.Monster.Zombies Temp_Zombies)
                    {
                        Temp_Zombies.Damage_Tween = Temp_Damage_Tween;
                    }
                }
                Scenes.Add(Scene);
            }
        }
    }
    public override void Load()
    {
        base.Load();
        Node2D GetMonsterNode = NodeData.Get_Node<Node2D>(NodePath);
        if (GetMonsterNode is null){return;}
        if (Summand.Data is null){return;}
        var ClearNode = GetMonsterNode.GetChildren();
        foreach(var Clear in ClearNode)
        {
            Clear.QueueFree();
        }
        Summand.Data.Present_Object.Clear();
        foreach(PackedScene scene in Scenes)
        {
            var Instantiate = scene.InstantiateOrNull<PVZEngine.Object.Module.LevelObject>();
            if (!(Instantiate is null)){
                Summand.Data.Present_Object.Add(Instantiate);
                Instantiate.Physics_Enable = false;
                GetMonsterNode.AddChild(Instantiate);
                Instantiate.Reset_Position();
                Instantiate.Physics_Enable = true;
            }
        }
    }
}