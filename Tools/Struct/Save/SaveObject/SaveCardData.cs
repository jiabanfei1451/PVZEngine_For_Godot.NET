using Godot;
using PVZEngine.UI;
namespace PVZEngine.Save;

public struct SaveCardData(){
	/// <summary>
	/// 卡槽在选定数据中的索引
	/// </summary>
    public int Selected_Index {get;set;} = -1;
	/// <summary>
	/// 卡槽索引，用于索引放置该卡槽放置的器械
	/// </summary>
    public int Card_Index {get;set;} = -1;
    /// <summary>
    /// 当前卡槽索引
    /// </summary>
	public int Current_Card_Index {get;set;} = -1;
    /// <summary>
    /// 冷却中
    /// </summary>
    public bool CDing {get;set;} = false;
	/// <summary>
	/// 最大冷却时间
	/// </summary>
    public float MAXCD_Time {get;set;} = 0;
	/// <summary>
	/// 冷却时间
	/// </summary>
    public float CD_Time {get;set;} = 0;
    public void GetCardData(Card card)
    {
        Selected_Index = card.Selected_Index;
        Card_Index = card.Card_Index;
        Current_Card_Index = card.Current_Card_Index;
        CDing = card.CDing;
        MAXCD_Time = card.MAXCD_Time;
        CD_Time = card.CD_Time;
    }
}