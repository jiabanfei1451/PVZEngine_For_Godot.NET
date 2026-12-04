using System;
using System.Collections.Generic;
using Godot;
using PVZEngine.Enum;
namespace PVZEngine.Save;
public partial class ObjectID()
{
    /// <summary>
    /// 对象名称
    /// </summary>
    [Export] public String Object_Name_ID {get;set;} = "";
    /// <summary>
    /// 中文名称
    /// </summary>
    [Export] public String CH_Name {get;set;} = "";
    /// <summary>
    /// 物体ID
    /// </summary>
    [Export] public int Object_ID {get;set;} = -1;
    [Export] public uint Weight {get;set;} = 0;
    [Export] public String PackedScenePath = "res://";
    [Export] public IndexMode Index_Mode {get;set;}  = IndexMode.index;
    /// <summary>
    /// 是否相当于某元素
    /// </summary>
    /// <param name="iDs"></param>
    /// <param name="iD"></param>
    /// <returns></returns>
    public static bool Object_Comparison (Save.ObjectID iD,Save.ObjectID iD2)
    {
        if (iD.Object_ID == iD2.Object_ID)
        {
            return true;
        }
        if (iD.Object_Name_ID == iD2.Object_Name_ID)
        {
            return true;
        }
        if (iD.CH_Name == iD2.CH_Name)
        {
            return true;
        }
        return false;
    }
    /// <summary>
    /// 是否拥有某元素
    /// </summary>
    /// <param name="iDs">ID数组</param>
    /// <param name="iD">ID</param>
    /// <returns></returns>
    public static bool has_Object(List<Save.ObjectID> iDs,Save.ObjectID iD)
    {
        foreach(Save.ObjectID i in iDs)
        {
            if (Object_Comparison(i,iD)){
                return true;
            }
        }
        return false;
    }
}