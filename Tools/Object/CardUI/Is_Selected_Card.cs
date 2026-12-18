using Godot;

namespace PVZEngine.UI{
// 当前文件由GLM 5.3 Flash 改动原因: 从Card.cs拆出(原为嵌套类),独立成文件以获得文件路径脚本,避免存档时被内嵌
[GlobalClass]
/// <summary>
///处于分身模式下的卡槽数据
/// </summary>
public partial class Is_Selected_Card : Resource
{
	/// <summary>
	/// 源父物体
	/// </summary>
	public Card Parent_Object = null;
}
}
