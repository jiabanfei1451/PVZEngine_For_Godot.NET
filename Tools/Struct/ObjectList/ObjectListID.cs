using System;
using Godot;
namespace PVZEngine.Object.ObjectList;
/// <summary>
/// 物体列表ID
/// </summary>
public struct ObjectListID()
{
    /// <summary>
    /// 场景
    /// </summary>
    public PackedScene ObjectScene = null;
    /// <summary>
    /// 名称
    /// </summary>
    public String name;
    /// <summary>
    /// 中文名称
    /// </summary>
    public String CH_Name = "null";
    /// <summary>
    /// 权重
    /// </summary>
    public uint Weight = 1;
    /// <summary>
    /// 价格
    /// </summary>
    public uint Price = 0;
}