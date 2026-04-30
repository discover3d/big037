class_name InfoPanel extends VBoxContainer
const Cell = preload("res://common/map/Cell.cs")
const Unit = preload("res://common/units/Unit.cs")
const UnitCard = preload("res://interface/core/UnitCard.gd")
const UnitCardScene: PackedScene = preload("res://interface/units/UnitCard.tscn")

@onready var cell_info: Panel = %CellInfo:
	get: 
		return cell_info
@onready var cell_info_frame: NinePatchRect = %CellInfoFrame:
	get:
		return cell_info_frame
@onready var unit_list: VBoxContainer = %UnitList:
	get:
		return unit_list
		
func _ready():
	self.cell_info_frame.hide()
	Global.CellSelected.connect(self._display)

func _display(cell: Cell, data: TileData, selected_units: Array[Unit]):
	if not cell.IsNull():
		self.cell_info.show_info(cell, data)
		self.cell_info_frame.show()
	else:
		for unit in selected_units:
			var card: UnitCard = UnitCardScene.instantiate()
			card.initialise({
				"name": unit.Data.Name,
				"id": unit.Id
			})
			self.unit_list.add_child(card)
		if Global.PickUp.Count == 1 and Global.PeekPickUp() is Unit:
			self.unit_list.show()
		else:
			self.unit_list.hide()
			
