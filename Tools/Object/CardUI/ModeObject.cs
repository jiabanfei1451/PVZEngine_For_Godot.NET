using Godot;

namespace PVZEngine.UI{
// 当前文件由GLM 5.3 Flash 改动原因: 从Card.cs拆出。Godot Mono要求脚本类必须是与文件同名的顶层类,
// 否则运行时是无路径脚本,SaveCardData打包卡片时会被内嵌进存档,读档时报"Cannot instantiate C# script"
/// <summary>
/// 模式实例
/// </summary>
public partial class ModeObject : Resource{
	/// <summary>
	/// 处于分身模式下的卡槽数据实例
	/// </summary>
	[Export] public Is_Selected_Card is_Selected_Card_Mode = null;
	/// <summary>
	/// 选卡模式下的卡槽数据实例
	/// </summary>
	[Export] public Selected_Card Selected_Card_Mode = null;
	/// <summary>
	/// 游戏中的卡槽数据
	/// </summary>
	[Export] public Gameing gameing_Mode = null;
}
}
