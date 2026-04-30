class_name UnitCard extends TextureButton
const DynamicLabel = preload("res://interface/core/DynamicLabel.gd")

@onready var label: DynamicLabel = %DynamicLabel:
	get:
		return label

func initialise(info: Dictionary):
	self.label.update_info(info)
