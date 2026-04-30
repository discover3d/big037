class_name MainCamera extends Camera2D

var _mouse_panning_anchor_pos: Vector2 = Vector2()
var _can_move: bool = false
var _origin: Vector2 = self.position
var _prev_pos: Vector2 = self.position

#var _zoom_factor: float = 1 # original zoom : current zoom
@export var zoom_speed: float = 5
@export var zoom_speed_multiplier: float = 0.01
@export var zoom_factor: float = 1
@export var max_zoom: float = 0.2
@export var min_zoom: float = 3
@export var zoom_margin: float = 7.5
var _zoom_anchor_pos: Vector2 = Vector2()

enum ZoomDirection {
	IN = 1,
	OUT = -1
}

func _process(delta: float):
	if (self._zoom_anchor_pos - get_global_mouse_position()).abs() <= Vector2(self.zoom_margin, self.zoom_margin):
		self.zoom = self.zoom.lerp(self.zoom * self.zoom_factor, self.zoom_speed * delta)
		self.zoom = self.zoom.clamp(Vector2(self.max_zoom, self.max_zoom), Vector2(self.min_zoom, self.min_zoom))
	else: 
		self.zoom_factor = 1
	
func _unhandled_input(event: InputEvent):
	if event is InputEventMouseButton:
		if event.is_action_pressed("wheel_up"):
			self._zoom(ZoomDirection.IN)
		elif event.is_action_pressed("wheel_down"):
			self._zoom(ZoomDirection.OUT)
		elif event.button_index == MOUSE_BUTTON_MIDDLE:
			self.position = self._origin;
		elif event.button_index == MOUSE_BUTTON_RIGHT:
			if event.is_pressed():
				# If the right button is pressed, start panning.
				self._mouse_panning_anchor_pos = event.position
				self._can_move = true
			else:
				# If the right button is released, disable panning.
				self._can_move = false	
	if event is InputEventMouseMotion and self._can_move:
		self._move_to(event.position)
		
func _zoom(dir: int):
	self.zoom_factor += dir * self.zoom_speed_multiplier * self.zoom_speed
	self._zoom_anchor_pos = get_global_mouse_position()

func _move_to(destination_coords: Vector2):
	self.position += (self._mouse_panning_anchor_pos - destination_coords);
	self._mouse_panning_anchor_pos = destination_coords;
