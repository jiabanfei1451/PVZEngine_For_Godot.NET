using Godot;
using PVZEngine.Data;
using PVZEngine.Static;
using PVZEngine.UI;
namespace PVZEngine.Save;
[GlobalClass]
public partial class SaveCardData : Resource{
    [Export] public Godot.Collections.Array<PackedScene> SaveCard = new();
    
    public void Save()
    {
        Card_Data Data = Get_GlobalNode.Get_Card_Data();
        foreach(var AddCard in Data.Selected)
        {
            if (AddCard is PVZEngine.UI.Card)
            {
                PackedScene scene = new();
                scene.Pack(AddCard);
                SaveCard.Add(scene);
            }
        }
        DEBUG.Info.Print($"SaveEnd! SaveCount:{SaveCard.Count}");
    }
    public void Load()
    {
        Card_Data data = Get_GlobalNode.Get_Card_Data();
        DEBUG.Info.Print($"Loading... SaveData:{SaveCard.Count}");
        foreach(var Free_Object in data.Selected)
        {
            if (!(Free_Object is null)){
                Free_Object.QueueFree();
            }
        }
        data.Selected.Clear();
        foreach(PackedScene Insitan in SaveCard)
        {
            DEBUG.Info.Print("Loading...");
            Card NewCard = Insitan.Instantiate<Card>();
            data.Selected.Add(NewCard);
            NewCard.This_Is_Selected_Card();
            NodeData.Get_Node<Control>("Card_Slot").AddChild(NewCard);
        }
    }
}