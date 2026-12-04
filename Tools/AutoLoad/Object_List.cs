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
    /// 权重
    /// </summary>
    public Godot.Collections.Array<uint> Object_Weight = new();
    /// <summary>
    /// 价格
    /// </summary>
    public Godot.Collections.Array<uint> Object_Price = new();
    /// <summary>   
    /// 实例场景
    /// </summary>
    public Godot.Collections.Array<PackedScene> Object_PackedScene = new(){};
    public override void _Ready() {
        base._Ready();
        Get_GlobalNode.object_List = this;
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("uid://bx78lmkp8si7e"),
            name = "MVZ2:Zombies",
            CH_Name = "僵尸",
            Weight = 400,
            Price = 1
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/Equipment/Transmitter.tscn"),
            name = "MVZ2:Transmitter",
            CH_Name = "发射器",
            Price = 3,
            Weight = 600
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/Equipment/Furnace.tscn"),
            name = "MVZ2:Furnace",
            CH_Name = "熔炉",
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/Equipment/Obsidian.tscn"),
            name = "MVZ2:Obsidian",
            CH_Name = "黑曜石",
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/Equipment/Landmine.tscn"),
            name = "MVZ2:Landmine",
            CH_Name = "地雷",
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/bullet/Arrow/Arrow.tscn"),
            name = "MVZ2:Shoot",
            CH_Name = "箭矢",
        });
        add_Object_Packed(new()
        {
            ObjectScene = ResourceScene.LoadScene("res://Object/Interactive Objects/Red_Stone.tscn"),
            name = "MVZ2:Red_Stone",
            CH_Name = "红石",
        });
    }
    public void add_Object_Packed(PVZEngine.Object.ObjectList.ObjectListID objectListID)
    {
        Object_CH_Name.Add(objectListID.CH_Name);
        Object_Name_ID.Add(objectListID.name);
        Object_PackedScene.Add(objectListID.ObjectScene);
        Object_Weight.Add(objectListID.Weight);
        Object_Price.Add(objectListID.Price);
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
    /// <summary>
    /// 获取索引
    /// </summary>
    /// <param name="SaveID">不存在任何索引返回-1</param>
    /// <returns></returns>
    public static int Get_Index(ObjectID SaveID)
    {
        var d = Get_GlobalNode.object_List;
        if (!(SaveID is null))
        {
            if(d.Object_CH_Name.IndexOf(SaveID.CH_Name) != -1)
            {
                return d.Object_CH_Name.IndexOf(SaveID.CH_Name);
            }
            if(d.Object_Name_ID.IndexOf(SaveID.CH_Name) != -1)
            {
               return d.Object_Name_ID.IndexOf(SaveID.CH_Name); 
            }
            if (SaveID.Object_ID > -1 &&SaveID.Object_ID < d.Object_PackedScene.Count)
            {
                return SaveID.Object_ID;
            }
        }
        return -1;
    }
    /// <summary>
    /// 获取索引
    /// </summary>
    /// <param name="SaveID">不存在任何索引返回-1</param>
    /// <returns></returns>
    public static int Get_Index(Save.ObjectID SaveID)
    {
        var d = Get_GlobalNode.object_List;
        if (!(SaveID is null))
        {
            if(d.Object_CH_Name.IndexOf(SaveID.CH_Name) != -1)
            {
                return d.Object_CH_Name.IndexOf(SaveID.CH_Name);
            }
            if(d.Object_Name_ID.IndexOf(SaveID.CH_Name) != -1)
            {
               return d.Object_Name_ID.IndexOf(SaveID.CH_Name); 
            }
            if (SaveID.Object_ID > -1 &&SaveID.Object_ID < d.Object_PackedScene.Count)
            {
                return SaveID.Object_ID;
            }
        }
        return -1;
    }
    /// <summary>
    /// 获取ID
    /// </summary>
    /// <param name="Index"></param>
    /// <returns></returns>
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