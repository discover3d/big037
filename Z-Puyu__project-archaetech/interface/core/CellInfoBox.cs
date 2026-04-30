using Godot;
using Godot.Collections;
using ProjectArchaetech.common;
using ProjectArchaetech.common.util;
using ProjectArchaetech.util.events;
using System;

namespace ProjectArchaetech.ui {
	[GlobalClass]
	public partial class CellInfoBox : PanelContainer {
		const string ILLUSTRATION = "./MarginContainer/VBoxContainer/";
		const string TRAITS = "./MarginContainer/VBoxContainer/MarginContainer/TerrainTraits";
		const string TERRAIN_PICTURE = $"{ILLUSTRATION}/TerrainPictureFrame/Mask/TerrainPicture";
		const string TERRAIN_NAME = $"{TRAITS}/TerrainNameLabel";
		const string POLLUTION_VALUE = $"{TRAITS}/PollutionLabel/Value";
		const string TRAITS_LIST = $"{TRAITS}/TraitsLabel";
		const string CONTROL_STATUS = $"{TRAITS}/ControlStatusLabel";
		const string CONTROL_STATUS_LABEL = $"{CONTROL_STATUS}/Label";

		private TextureRect terrainPicture;
		private Label terrainName;
		private Label pollutionValue;
		private HFlowContainer traitsList;
		private Label controlStatusLabel;
		private HFlowContainer controllerList;

		public override void _Ready() {
			this.terrainPicture = this.GetNode<TextureRect>(TERRAIN_PICTURE);
			this.terrainName = this.GetNode<Label>(TERRAIN_NAME);
			this.pollutionValue = this.GetNode<Label>(POLLUTION_VALUE);
			this.traitsList = this.GetNode<HFlowContainer>(TRAITS_LIST);
			this.controlStatusLabel = this.GetNode<Label>(CONTROL_STATUS_LABEL);
			this.controllerList = this.GetNode<HFlowContainer>(CONTROL_STATUS);

			Global.EventBus.Subscribe<CellSelectedEvent>(this.OnCellSelected);
			Global.EventBus.Subscribe<MysteryRevealedEvent>((sender, e) => this.LoadCellTraits(((MysteryRevealedEvent) e).Location));
		}

		private void LoadCellTraits(Cell cell) {
			Array<Node> children = this.traitsList.GetChildren();
			children.RemoveAt(0);
			foreach (Node child in children) {
				this.traitsList.RemoveChild(child);
				child.QueueFree();
			}
			foreach (Identifier<Modifier> trait in cell.CellTraits) {
				Label label = new Label {
					Text = trait.Ref.GetName()
				};
				this.traitsList.AddChild(label);
			}
			this.traitsList.Visible = cell.CellTraits.Count > 0;
		}

		private void LoadControllers(Cell cell) {
			Array<Node> children = this.controllerList.GetChildren();
			children.RemoveAt(0);
			foreach (Node child in children) {
				this.traitsList.RemoveChild(child);
				child.QueueFree();
			}
			foreach (Node2D controller in cell.Controllers) {
				Label label = new Label {
					Text = controller.ToString()
				};
				this.controllerList.AddChild(label);
			}
			if (cell.Controllers.Count > 0) {
				this.controlStatusLabel.Text = "Administered by: ";
			} else {
				this.controlStatusLabel.Text = "Uninhabited";
			}
		}

		private void OnCellSelected(object sender, EventArgs @event) {
			CellSelectedEvent e = (CellSelectedEvent) @event;
			TerrainData terrainData = (TerrainData) e.Data.GetCustomData("Terrain");
			Cell cell = e.Cell;
			this.terrainPicture.Texture = terrainData.Texture;
			this.terrainName.Text = terrainData.Name;
			this.pollutionValue.Text = $": {cell.Pollution}%";

			this.LoadCellTraits(cell);
			this.LoadControllers(cell);
		}
	}
}
