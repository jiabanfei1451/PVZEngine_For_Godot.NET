using Godot;
using PVZEngine.Type;
using System;
using PVZEngine.Static;
using PVZEngine.Enum;
namespace PVZEngine.Module;
public partial class Object_List : Node
{
    /// <summary>
    /// 实例ID
    /// </summary>
    public Godot.Collections.Array<String> Object_Name_ID = new(){};
    /// <summary>
    /// 中文名称
    /// </summary>
    public Godot.Collections.Array<String> Object_CH_Name = new(){};
    /// <summary>
    /// 实例场景
    /// </summary>
    public Godot.Collections.Array<uint> Object_Weight = new();
    public Godot.Collections.Array<PackedScene> Object_PackedScene = new(){};
    public override void _Ready() {
        base._Ready();
        Get_GlobalNode.object_List = this;
        add_Object_Packed(ResourceScene.LoadScene("uid://bx78lmkp8si7e"),"MVZ2:Zombies","僵尸",2000);
        add_Object_Packed(ResourceScene.LoadScene("res://Object/Equipment/Transmitter.tscn"),"MVZ2:Transmitter","发射器",1);
        add_Object_Packed(ResourceScene.LoadScene("res://Object/Equipment/Furnace.tscn"),"MVZ2:Furnace","熔炉",2);
        add_Object_Packed(ResourceScene.LoadScene("res://Object/Equipment/Obsidian.tscn"),"MVZ2:Obsidian","黑曜石");
        add_Object_Packed(ResourceScene.LoadScene("res://Object/Equipment/Landmine.tscn"),"MVZ2:Landmine","地雷");
        add_Object_Packed(ResourceScene.LoadScene("res://Object/bullet/Arrow/Arrow.tscn"),"MVZ2:Shoot","箭矢");
        add_Object_Packed(ResourceScene.LoadScene("res://Object/Interactive Objects/Red_Stone.tscn"),"MVZ2:Red_Stone","红石");
    }
    public void add_Object_Packed(PackedScene ObjectScene,String name,String CH_Name = "null",uint Weight = 0)
    {
        Object_CH_Name.Add(CH_Name);
        Object_Name_ID.Add(name);
        Object_PackedScene.Add(ObjectScene);
        Object_Weight.Add(Weight);
    }
    /// <summary>
    /// 获取场景
    /// </summary>
    /// <param name="ID_Object">实例ID</param>
    /// <returns></returns>
    public static PackedScene Get_Packed(Save.ObjectID ID_Object)
    {
        var d = Get_GlobalNode.object_List;
        Godot.Collections.Array<String> Object_Name_ID = d.Object_Name_ID;
        Godot.Collections.Array<PackedScene> Object_PackedScene = d.Object_PackedScene;
        Godot.Collections.Array<String> Object_CH_Name = d.Object_CH_Name;
        int Index = -1;
        if (ID_Object.Index_Mode == IndexMode.Name)
        {
            Index = Object_Name_ID.IndexOf(ID_Object.Object_Name_ID);
        }else if(ID_Object.Index_Mode == IndexMode.CH_Name)
        {
            
        }
        else
        {
            Index = ID_Object.Object_ID;
        }
        return Object_PackedScene[Index];
    }
    
    public static Save.ObjectID Get_ID(PackedScene Index = null)
    {
        int SceneIndex = Get_GlobalNode.object_List.Object_PackedScene.IndexOf(Index);
        if (SceneIndex >= 0){
            Save.ObjectID iD = new();
            iD.CH_Name = Get_GlobalNode.object_List.Object_CH_Name[SceneIndex];
            iD.Object_Name_ID = Get_GlobalNode.object_List.Object_Name_ID[SceneIndex];
            iD.Object_ID = SceneIndex;
            iD.Index_Mode = IndexMode.Name;
            return iD;
        }
        return null;
    }
    /// <summary>
    /// 获取ID
    /// </summary>
    /// <param name="Index"></param>
    /// <param name="indexMode"></param>
    /// <returns></returns>
    public static Save.ObjectID Get_ID(String Index = "0",IndexMode indexMode = IndexMode.index)
    {
        var d = Get_GlobalNode.object_List;
        Godot.Collections.Array<String> Object_Name_ID = d.Object_Name_ID;
        Godot.Collections.Array<PackedScene> Object_PackedScene = d.Object_PackedScene;
        Godot.Collections.Array<String> Object_CH_Name = d.Object_CH_Name;
        Save.ObjectID iD = new();
        // 转化格式(假)
        if (indexMode == IndexMode.Name)
        {
            if (Index.IndexOf("Str:") == -1)
            {
                string Temp = Index;
                Index = "Str:" + Temp;
            }
        }
        if (indexMode == IndexMode.CH_Name)
        {
            if (Index.IndexOf("CH:") == -1)
            {
                string Temp = Index;
                Index = "CH:" + Temp;
            }
        }

        if (Index.Length > 4 && Index[0..4] == "Str:")
        {
            iD.Object_ID = Object_Name_ID.IndexOf(Index[5..]);
            iD.Object_Name_ID = Object_Name_ID[iD.Object_ID];
            iD.CH_Name = Object_CH_Name[iD.Object_ID];
        }
        else if (Index.Length > 4 && Index[0..3] == "CH:")
        {
            iD.Object_ID = Object_CH_Name.IndexOf(Index[4..]);
            iD.Object_Name_ID = Object_Name_ID[iD.Object_ID];
            iD.CH_Name = Object_CH_Name[iD.Object_ID];
        }
        else
        {
            iD.Object_ID = int.Parse(Index);
            iD.Object_Name_ID = Object_Name_ID[iD.Object_ID];
            iD.CH_Name = Object_CH_Name[iD.Object_ID];
        }
        iD.Index_Mode = indexMode;
        if (iD.Object_ID >= 0){
            return iD;
        }
        return null;
    }
}