using Godot;
using System;

public partial class EditorTabs : Control {
    public void _on_edit_button_pressed() {
        GetNode<TabContainer>("/root/Editor/CanvasLayer/ObjectPicker/Build").Visible = false;

        GetNode<Control>("/root/Editor/CanvasLayer/ObjectPicker/Edit").Visible = true;
    }

    public void _on_build_button_pressed() {
        GetNode<TabContainer>("/root/Editor/CanvasLayer/ObjectPicker/Build").Visible = true;

        GetNode<Control>("/root/Editor/CanvasLayer/ObjectPicker/Edit").Visible = false;
    }
}
