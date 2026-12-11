extends Node3D

const TerrainScript = preload("res://addons/lite_terrain/chunk_terrain.gd")
const BiomesScript = preload("res://addons/lite_terrain/terrain_biomes.gd")
const PalmScene: PackedScene = preload("res://Assets/Kenney/tree_palm.glb")
const OakScene: PackedScene = preload("res://Assets/Kenney/tree_oak.glb")
const LargeRockScene: PackedScene = preload("res://Assets/Kenney/rock_large.glb")
const MediumRockScene: PackedScene = preload("res://Assets/Kenney/rock_medium.glb")

var terrain
var player: CharacterBody3D
var camera: Camera3D
var hud_layer: CanvasLayer
var hud_root: Control
var menu_panel: PanelContainer
var menu_title: Label
var menu_copy: Label
var menu_action: Button
var stat_bars: Dictionary = {}
var stat_values: Dictionary = {}
var inventory_labels: Array[Label] = []
var use_button: Button
var sprint_button: Button
var joystick_base: Control
var joystick_knob: Control
var hint_label: Label
var xp_bar: ProgressBar
var coin_label: Label

var game_ready := false
var game_active := false
var move_touch_id := -1
var look_touch_id := -1
var joy_origin := Vector2.ZERO
var joy_vector := Vector2.ZERO
var yaw := 0.0
var pitch := 0.0
var sprinting := false
var jump_requested := false
var world_clock := 0.0
var hud_clock := 0.0
var hunger := 100.0
var thirst := 100.0
var health := 100.0
var wood := 0
var stone := 0
var berries := 0
var coconuts := 0
var fiber := 0
var level := 1
var xp := 0
var coins := 0
var pickups: Array[Dictionary] = []
var animals: Array[Dictionary] = []
var pond_position := Vector3.ZERO
var message_clock := 0.0
var message_text := ""

func _ready() -> void:
	_build_environment()
	_build_player()
	_build_hud()
	_build_terrain()

func _build_environment() -> void:
	var world := WorldEnvironment.new()
	var environment := Environment.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.045, 0.28, 0.66)
	sky_material.sky_horizon_color = Color(0.30, 0.69, 0.86)
	sky_material.ground_bottom_color = Color(0.12, 0.19, 0.16)
	sky_material.ground_horizon_color = Color(0.34, 0.56, 0.54)
	sky_material.sun_angle_max = 28.0
	sky_material.use_debanding = true
	var sky := Sky.new()
	sky.sky_material = sky_material
	environment.background_mode = Environment.BG_SKY
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.62, 0.72, 0.74)
	environment.ambient_light_energy = 0.68
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.fog_enabled = true
	environment.fog_light_color = Color(0.49, 0.76, 0.79)
	environment.fog_density = 0.0009
	world.environment = environment
	add_child(world)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48.0, -28.0, 0.0)
	sun.light_color = Color(1.0, 0.91, 0.75)
	sun.light_energy = 1.25
	sun.shadow_enabled = true
	sun.directional_shadow_max_distance = 65.0
	add_child(sun)

	var water := MeshInstance3D.new()
	var water_mesh := PlaneMesh.new()
	water_mesh.size = Vector2(700.0, 700.0)
	water.mesh = water_mesh
	water.position.y = -7.65
	var water_material := StandardMaterial3D.new()
	water_material.albedo_color = Color(0.025, 0.40, 0.52)
	water_material.metallic = 0.22
	water_material.roughness = 0.19
	water_material.cull_mode = BaseMaterial3D.CULL_DISABLED
	water.material_override = water_material
	add_child(water)

func _build_player() -> void:
	player = CharacterBody3D.new()
	player.name = "FirstPersonPlayer"
	player.position = Vector3(0.0, 14.0, 0.0)
	player.floor_snap_length = 0.3
	player.safe_margin = 0.04
	add_child(player)

	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.32
	capsule.height = 1.72
	var collision := CollisionShape3D.new()
	collision.shape = capsule
	collision.position.y = 0.88
	player.add_child(collision)

	var pivot := Node3D.new()
	pivot.name = "CameraPivot"
	pivot.position = Vector3(0.0, 1.52, 0.0)
	player.add_child(pivot)

	camera = Camera3D.new()
	camera.current = true
	camera.keep_aspect = Camera3D.KEEP_WIDTH
	camera.fov = 102.0
	camera.near = 0.055
	camera.far = 520.0
	pivot.add_child(camera)

	var skin := _material(Color(0.65, 0.43, 0.30), 0.82)
	var sleeve := _material(Color(0.23, 0.29, 0.22), 0.94)
	_add_hand(Vector3(-0.53, -0.46, -0.94), -0.24, skin, sleeve)
	_add_hand(Vector3(0.53, -0.46, -0.94), 0.24, skin, sleeve)

func _add_hand(pos: Vector3, tilt: float, skin: Material, sleeve: Material) -> void:
	var arm := MeshInstance3D.new()
	var arm_mesh := CapsuleMesh.new()
	arm_mesh.radius = 0.085
	arm_mesh.height = 0.40
	arm.mesh = arm_mesh
	arm.material_override = sleeve
	arm.position = pos + Vector3(0.0, -0.13, 0.08)
	arm.rotation.z = tilt
	camera.add_child(arm)

	var wrist := MeshInstance3D.new()
	var wrist_mesh := SphereMesh.new()
	wrist_mesh.radius = 0.105
	wrist.mesh = wrist_mesh
	wrist.material_override = skin
	wrist.scale = Vector3(1.0, 0.88, 0.8)
	wrist.position = pos + Vector3(0.0, -0.29, -0.05)
	camera.add_child(wrist)

	var knuckles := MeshInstance3D.new()
	var knuckle_mesh := SphereMesh.new()
	knuckle_mesh.radius = 0.085
	knuckles.mesh = knuckle_mesh
	knuckles.material_override = skin
	knuckles.scale = Vector3(1.25, 0.8, 0.9)
	knuckles.position = pos + Vector3(0.0, -0.31, -0.15)
	camera.add_child(knuckles)

func _build_terrain() -> void:
	var biomes = BiomesScript.new()
	biomes.biome_bias = 0.22
	biomes.biome_contrast = 2.0
	biomes.color_grass = Color(0.22, 0.31, 0.17)
	biomes.color_sand = Color(0.66, 0.57, 0.38)
	biomes.grass_density = 1.0
	biomes.grass_height = 0.20
	biomes.grass_shade = 0.74
	biomes.desert_on = false
	biomes.canyon_on = false
	biomes.mountains_on = false
	biomes.salt_on = false

	terrain = TerrainScript.new()
	terrain.name = "IslandTerrain"
	terrain.forced_seed = 7242026
	terrain.follow_world_settings = false
	terrain.view_distance = 340.0
	terrain.ready_ring = 2
	terrain.ready_view = 118.0
	terrain.haze_enabled = true
	terrain.desert_enabled = false
	terrain.canyons_enabled = false
	terrain.mountains_enabled = false
	terrain.salt_flats_enabled = false
	terrain.grass_lift_enabled = true
	terrain.snow_lift_enabled = false
	terrain.biomes = biomes
	terrain.terrain_ready.connect(_on_terrain_ready)
	add_child(terrain)

func _on_terrain_ready() -> void:
	var h: float = terrain.terrain_height_at(Vector3.ZERO)
	player.global_position = Vector3(0.0, h + 0.10, 0.0)
	_spawn_island()
	game_ready = true
	hud_root.visible = true
	menu_panel.visible = true
	_update_hud()
	_show_message("ISLAND SECURED — FIND FOOD AND WATER")

func _spawn_island() -> void:
	var rng := RandomNumberGenerator.new()
	rng.seed = 7242026
	_spawn_beach()
	_spawn_pond(Vector2(17.0, -8.0))
	for i in range(21):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(20.0, 67.0)
		var x := cos(angle) * radius
		var z := sin(angle) * radius
		if Vector2(x, z).length() < 17.0:
			continue
		_spawn_palm(x, z, rng.randf_range(0.92, 1.26), rng.randf_range(-0.10, 0.10))
	_spawn_ridge(rng)
	for i in range(16):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(24.0, 60.0)
		_spawn_oak(cos(angle) * radius, sin(angle) * radius, rng.randf_range(0.82, 1.12))
	for i in range(22):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(22.0, 63.0)
		var x := cos(angle) * radius
		var z := sin(angle) * radius
		_spawn_rock(x, z, rng.randf_range(4.2, 7.5), rng)
	for i in range(24):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(24.0, 75.0)
		_spawn_shrub(cos(angle) * radius, sin(angle) * radius, rng)
	_spawn_grass_field(rng)
	for i in range(30):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(9.0, 73.0)
		var x := cos(angle) * radius
		var z := sin(angle) * radius
		var kind: String = ["wood", "stone", "berry", "coconut", "fiber"][rng.randi_range(0, 4)]
		_spawn_pickup(kind, x, z, rng)
	_spawn_rabbit(Vector3(-5.0, 0.0, -9.0))


func _spawn_beach() -> void:
	var surface := SurfaceTool.new()
	surface.begin(Mesh.PRIMITIVE_TRIANGLES)
	var inner_radius := 70.0
	var outer_radius := 84.0
	var segments := 112
	var sand := Color(0.78, 0.69, 0.48)
	for i in range(segments):
		var a0 := TAU * float(i) / float(segments)
		var a1 := TAU * float(i + 1) / float(segments)
		var p00 := Vector3(cos(a0) * inner_radius, 0.0, sin(a0) * inner_radius)
		var p10 := Vector3(cos(a0) * outer_radius, 0.0, sin(a0) * outer_radius)
		var p11 := Vector3(cos(a1) * outer_radius, 0.0, sin(a1) * outer_radius)
		var p01 := Vector3(cos(a1) * inner_radius, 0.0, sin(a1) * inner_radius)
		p00.y = terrain.terrain_height_at(p00) + 0.035
		p10.y = terrain.terrain_height_at(p10) + 0.035
		p11.y = terrain.terrain_height_at(p11) + 0.035
		p01.y = terrain.terrain_height_at(p01) + 0.035
		for point in [p00, p11, p10, p00, p01, p11]:
			surface.set_color(sand)
			surface.add_vertex(point)
	surface.generate_normals()
	var beach_mesh := MeshInstance3D.new()
	beach_mesh.mesh = surface.commit()
	var material := StandardMaterial3D.new()
	material.albedo_color = Color.WHITE
	material.vertex_color_use_as_albedo = true
	material.roughness = 0.98
	material.cull_mode = BaseMaterial3D.CULL_DISABLED
	beach_mesh.material_override = material
	add_child(beach_mesh)

func _spawn_pond(point: Vector2) -> void:
	var ground: float = terrain.terrain_height_at(Vector3(point.x, 0.0, point.y))
	pond_position = Vector3(point.x, ground + 0.06, point.y)
	var pond := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = 4.5
	mesh.bottom_radius = 4.5
	mesh.height = 0.12
	mesh.radial_segments = 36
	pond.mesh = mesh
	pond.position = pond_position
	pond.scale = Vector3(1.0, 0.25, 0.72)
	pond.material_override = _material(Color(0.08, 0.58, 0.68), 0.17, 0.15)
	add_child(pond)

func _spawn_palm(x: float, z: float, size: float, bend: float) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var tree := PalmScene.instantiate() as Node3D
	if tree == null:
		return
	tree.position = Vector3(x, y, z)
	tree.scale = Vector3.ONE * size * 4.8
	tree.rotation.y = randf_range(0.0, TAU)
	tree.rotation.z = bend
	add_child(tree)

func _spawn_oak(x: float, z: float, size: float) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var tree := OakScene.instantiate() as Node3D
	if tree == null:
		return
	tree.position = Vector3(x, y, z)
	tree.scale = Vector3.ONE * size * 4.3
	tree.rotation.y = randf_range(0.0, TAU)
	add_child(tree)

func _spawn_ridge(rng: RandomNumberGenerator) -> void:
	for side in [-1.0, 1.0]:
		for i in range(9):
			var z := -8.0 - float(i) * 5.0
			var x := side * (11.5 + sin(float(i) * 0.72) * 1.8)
			_spawn_rock(x, z, rng.randf_range(11.0, 15.0), rng)
			if i % 2 == 0:
				_spawn_rock(x + side * 4.0, z - 1.8, rng.randf_range(7.5, 10.0), rng)
		for i in range(3):
			var z := -15.0 - float(i) * 13.0
			var x := side * rng.randf_range(22.0, 28.0)
			_spawn_rock(x, z, rng.randf_range(9.0, 12.0), rng)

func _spawn_rock(x: float, z: float, size: float, rng: RandomNumberGenerator) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var rock := StaticBody3D.new()
	rock.position = Vector3(x, y + size * 0.14, z)
	rock.scale = Vector3(size * 1.12, size * 0.88, size)
	rock.rotation.y = rng.randf_range(0.0, TAU)
	add_child(rock)

	var model_scene: PackedScene = LargeRockScene if size >= 9.0 else MediumRockScene
	var model := model_scene.instantiate() as Node3D
	if model != null:
		model.rotation = Vector3(
			rng.randf_range(-0.16, 0.16),
			rng.randf_range(0.0, TAU),
			rng.randf_range(-0.12, 0.12)
		)
		rock.add_child(model)

	var shape := SphereShape3D.new()
	shape.radius = 0.43
	var collision := CollisionShape3D.new()
	collision.shape = shape
	rock.add_child(collision)

func _make_grass_clump_mesh() -> ArrayMesh:
	var surface := SurfaceTool.new()
	surface.begin(Mesh.PRIMITIVE_TRIANGLES)
	for i in range(7):
		var angle := TAU * float(i) / 7.0
		var direction := Vector3(cos(angle), 0.0, sin(angle))
		var side := Vector3(-direction.z, 0.0, direction.x) * 0.045
		var base := direction * 0.025
		var tip := base + direction * 0.13 + Vector3(0.0, 0.28 + 0.08 * float(i % 3), 0.0)
		var shade := 0.82 + float(i % 3) * 0.07
		surface.set_color(Color(0.16 * shade, 0.27 * shade, 0.12 * shade, 1.0))
		surface.add_vertex(base - side)
		surface.set_color(Color(0.25 * shade, 0.39 * shade, 0.16 * shade, 1.0))
		surface.add_vertex(tip)
		surface.set_color(Color(0.18 * shade, 0.31 * shade, 0.12 * shade, 1.0))
		surface.add_vertex(base + side)
	surface.generate_normals()
	return surface.commit()

func _spawn_grass_field(rng: RandomNumberGenerator) -> void:
	var mesh := _make_grass_clump_mesh()
	var material := StandardMaterial3D.new()
	material.albedo_color = Color.WHITE
	material.vertex_color_use_as_albedo = true
	material.roughness = 0.96
	material.cull_mode = BaseMaterial3D.CULL_DISABLED
	mesh.surface_set_material(0, material)

	var clusters: Array[Vector2] = []
	for i in range(24):
		var angle := rng.randf_range(0.0, TAU)
		var radius := rng.randf_range(10.0, 58.0)
		clusters.append(Vector2(cos(angle) * radius, sin(angle) * radius))

	var multimesh := MultiMesh.new()
	multimesh.transform_format = MultiMesh.TRANSFORM_3D
	multimesh.mesh = mesh
	multimesh.instance_count = 780
	for i in range(multimesh.instance_count):
		var center := clusters[rng.randi_range(0, clusters.size() - 1)]
		var x := center.x + rng.randf_range(-5.0, 5.0)
		var z := center.y + rng.randf_range(-5.0, 5.0)
		if Vector2(x, z).length() > 62.0:
			x *= 0.82
			z *= 0.82
		var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z)) + 0.015
		var scale := rng.randf_range(0.65, 1.35)
		var rotation := rng.randf_range(0.0, TAU)
		var basis := Basis(Vector3.UP, rotation).scaled(Vector3(scale, scale, scale))
		multimesh.set_instance_transform(i, Transform3D(basis, Vector3(x, y, z)))

	var grass := MultiMeshInstance3D.new()
	grass.name = "IslandGrass"
	grass.multimesh = multimesh
	grass.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(grass)

func _spawn_rock(x: float, z: float, size: float, rng: RandomNumberGenerator) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var rock := StaticBody3D.new()
	rock.position = Vector3(x, y + 0.52 * size, z)
	rock.scale = Vector3(size * rng.randf_range(1.0, 1.7), size * rng.randf_range(0.68, 1.1), size * rng.randf_range(0.9, 1.5))
	add_child(rock)

	var mesh := MeshInstance3D.new()
	var sphere := SphereMesh.new()
	sphere.radius = 1.0
	sphere.height = 2.0
	sphere.radial_segments = 9
	sphere.rings = 5
	mesh.mesh = sphere
	mesh.material_override = _material(Color(0.34 + rng.randf() * 0.12, 0.38 + rng.randf() * 0.12, 0.37 + rng.randf() * 0.10), 0.94)
	mesh.rotation = Vector3(rng.randf_range(-0.2, 0.2), rng.randf_range(0, TAU), rng.randf_range(-0.15, 0.15))
	rock.add_child(mesh)

	var shape := SphereShape3D.new()
	shape.radius = 0.95
	var collision := CollisionShape3D.new()
	collision.shape = shape
	rock.add_child(collision)

func _spawn_shrub(x: float, z: float, rng: RandomNumberGenerator) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var shrub := Node3D.new()
	shrub.position = Vector3(x, y, z)
	add_child(shrub)
	for i in range(5):
		var leaf := MeshInstance3D.new()
		var ball := SphereMesh.new()
		ball.radius = 0.45
		ball.height = 0.8
		ball.radial_segments = 7
		ball.rings = 4
		leaf.mesh = ball
		leaf.position = Vector3(rng.randf_range(-0.35, 0.35), rng.randf_range(0.15, 0.65), rng.randf_range(-0.35, 0.35))
		leaf.scale = Vector3(1.1, 0.65, 0.9)
		leaf.material_override = _material(Color(0.20, 0.36 + rng.randf() * 0.08, 0.14), 0.95)
		shrub.add_child(leaf)

func _spawn_pickup(kind: String, x: float, z: float, rng: RandomNumberGenerator) -> void:
	var y: float = terrain.terrain_height_at(Vector3(x, 0.0, z))
	var root := Node3D.new()
	root.position = Vector3(x, y + 0.52, z)
	add_child(root)
	var mesh := MeshInstance3D.new()
	var material_color := Color(0.55, 0.34, 0.18)
	var sphere := SphereMesh.new()
	sphere.radius = 0.34
	sphere.height = 0.58
	if kind == "wood":
		var stick := CapsuleMesh.new()
		stick.radius = 0.12
		stick.height = 0.95
		mesh.mesh = stick
		mesh.rotation.z = rng.randf_range(-1.0, 1.0)
		material_color = Color(0.44, 0.27, 0.13)
	elif kind == "stone":
		sphere.radius = 0.30
		sphere.height = 0.42
		mesh.mesh = sphere
		material_color = Color(0.43, 0.47, 0.46)
	elif kind == "berry":
		sphere.radius = 0.28
		mesh.mesh = sphere
		material_color = Color(0.83, 0.28, 0.16)
	elif kind == "coconut":
		sphere.radius = 0.34
		mesh.mesh = sphere
		material_color = Color(0.39, 0.25, 0.13)
	else:
		sphere.radius = 0.24
		sphere.height = 0.55
		mesh.mesh = sphere
		material_color = Color(0.55, 0.68, 0.32)
	mesh.material_override = _material(material_color, 0.86)
	root.add_child(mesh)
	var ring := MeshInstance3D.new()
	var torus := TorusMesh.new()
	torus.inner_radius = 0.39
	torus.outer_radius = 0.43
	ring.mesh = torus
	ring.material_override = _material(Color(0.91, 0.75, 0.39), 0.54, 0.0, true)
	ring.rotation.x = PI / 2.0
	ring.position.y = -0.35
	root.add_child(ring)
	pickups.append({"node": root, "kind": kind, "base_y": root.position.y, "phase": rng.randf_range(0, TAU), "active": true})

func _spawn_rabbit(point: Vector3) -> void:
	point.y = terrain.terrain_height_at(Vector3(point.x, 0.0, point.z))
	var rabbit := Node3D.new()
	rabbit.position = point
	add_child(rabbit)
	var body := MeshInstance3D.new()
	var body_mesh := CapsuleMesh.new()
	body_mesh.radius = 0.27
	body_mesh.height = 0.58
	body.mesh = body_mesh
	body.rotation.z = PI / 2.0
	body.scale = Vector3(1.15, 0.85, 0.85)
	body.material_override = _material(Color(0.31, 0.34, 0.32), 0.9)
	body.position.y = 0.3
	rabbit.add_child(body)
	var head := MeshInstance3D.new()
	var head_mesh := SphereMesh.new()
	head_mesh.radius = 0.22
	head.mesh = head_mesh
	head.material_override = body.material_override
	head.position = Vector3(0.0, 0.50, -0.30)
	rabbit.add_child(head)
	for side in [-1.0, 1.0]:
		var ear := MeshInstance3D.new()
		var ear_mesh := CapsuleMesh.new()
		ear_mesh.radius = 0.065
		ear_mesh.height = 0.42
		ear.mesh = ear_mesh
		ear.material_override = body.material_override
		ear.position = Vector3(side * 0.10, 0.78, -0.32)
		ear.rotation.z = side * -0.12
		rabbit.add_child(ear)
	animals.append({"node": rabbit, "home": point, "phase": 0.0})

func _material(color: Color, roughness: float = 0.85, metallic: float = 0.0, emission: bool = false) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.roughness = roughness
	m.metallic = metallic
	if emission:
		m.emission_enabled = true
		m.emission = color * 0.18
	return m

func _build_hud() -> void:
	hud_layer = CanvasLayer.new()
	add_child(hud_layer)
	hud_root = Control.new()
	hud_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hud_layer.add_child(hud_root)

	var stats := PanelContainer.new()
	stats.name = "VitalsPanel"
	stats.add_theme_stylebox_override("panel", _panel_style(Color(0.035, 0.09, 0.10, 0.78), Color(0.40, 0.62, 0.56, 0.75), 6))
	stats.position = Vector2(14, 13)
	stats.size = Vector2(218, 111)
	hud_root.add_child(stats)
	var rows := VBoxContainer.new()
	rows.add_theme_constant_override("separation", 4)
	stats.add_child(rows)
	_make_stat_row(rows, "HEALTH", Color(0.83, 0.28, 0.20))
	_make_stat_row(rows, "HUNGER", Color(0.88, 0.56, 0.20))
	_make_stat_row(rows, "WATER", Color(0.21, 0.66, 0.83))

	var coin := PanelContainer.new()
	coin.add_theme_stylebox_override("panel", _panel_style(Color(0.035, 0.09, 0.10, 0.78), Color(0.70, 0.61, 0.34, 0.72), 8))
	coin.position = Vector2(0, 14)
	coin.size = Vector2(128, 36)
	hud_root.add_child(coin)
	coin_label = Label.new()
	coin_label.text = "COINS   0"
	coin_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	coin_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	coin_label.add_theme_color_override("font_color", Color(0.96, 0.82, 0.50))
	coin_label.add_theme_font_size_override("font_size", 13)
	coin.add_child(coin_label)

	var settings := _make_button("Ⅱ", Vector2(42, 42), 16)
	settings.pressed.connect(_toggle_pause)
	hud_root.add_child(settings)
	settings.name = "PauseButton"

	var side := VBoxContainer.new()
	side.name = "SideActions"
	side.add_theme_constant_override("separation", 9)
	hud_root.add_child(side)
	for label in ["BAG", "MAP", "CRAFT"]:
		var b := _make_button(label, Vector2(58, 39), 10)
		b.pressed.connect(func(): _show_message(label + " — FIELD NOTES"))
		side.add_child(b)

	joystick_base = Panel.new()
	joystick_base.name = "JoystickBase"
	joystick_base.add_theme_stylebox_override("panel", _panel_style(Color(0.06, 0.12, 0.12, 0.34), Color(0.83, 0.91, 0.81, 0.52), 58))
	hud_root.add_child(joystick_base)
	joystick_knob = Panel.new()
	joystick_knob.add_theme_stylebox_override("panel", _panel_style(Color(0.66, 0.77, 0.69, 0.75), Color(0.95, 0.97, 0.87, 0.55), 40))
	joystick_base.add_child(joystick_knob)

	sprint_button = _make_button("RUN", Vector2(68, 52), 11)
	sprint_button.toggle_mode = true
	sprint_button.toggled.connect(func(on: bool): sprinting = on)
	hud_root.add_child(sprint_button)

	var jump_button := _make_button("JUMP", Vector2(68, 52), 11)
	jump_button.pressed.connect(func(): jump_requested = true)
	hud_root.add_child(jump_button)

	use_button = _make_button("GATHER", Vector2(94, 56), 11)
	use_button.pressed.connect(_use_nearby)
	hud_root.add_child(use_button)

	var eat_button := _make_button("EAT", Vector2(58, 42), 10)
	eat_button.pressed.connect(_eat_berry)
	hud_root.add_child(eat_button)

	var inv_panel := PanelContainer.new()
	inv_panel.name = "InventoryBar"
	inv_panel.add_theme_stylebox_override("panel", _panel_style(Color(0.025, 0.055, 0.06, 0.83), Color(0.63, 0.76, 0.64, 0.65), 4))
	hud_root.add_child(inv_panel)
	var inv := HBoxContainer.new()
	inv.add_theme_constant_override("separation", 4)
	inv_panel.add_child(inv)
	for i in range(7):
		var slot := PanelContainer.new()
		slot.custom_minimum_size = Vector2(45, 42)
		slot.add_theme_stylebox_override("panel", _panel_style(Color(0.08, 0.13, 0.13, 0.94), Color(0.48, 0.57, 0.48, 0.78), 2))
		inv.add_child(slot)
		var label := Label.new()
		label.text = ["W 0", "S 0", "B 0", "C 0", "F 0", "", ""][i]
		label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		label.add_theme_color_override("font_color", Color(0.88, 0.91, 0.82))
		label.add_theme_font_size_override("font_size", 11)
		slot.add_child(label)
		inventory_labels.append(label)

	var level_label := Label.new()
	level_label.name = "LevelLabel"
	level_label.text = "LEVEL 1     0 / 100 XP"
	level_label.add_theme_color_override("font_color", Color(0.92, 0.94, 0.86))
	level_label.add_theme_font_size_override("font_size", 11)
	hud_root.add_child(level_label)
	var xp := ProgressBar.new()
	xp.name = "XPBar"
	xp.max_value = 100.0
	xp.value = 0.0
	xp.show_percentage = false
	xp.add_theme_stylebox_override("background", _panel_style(Color(0.06, 0.09, 0.09, 0.86), Color(0.39, 0.48, 0.40, 0.5), 2))
	xp.add_theme_stylebox_override("fill", _panel_style(Color(0.78, 0.67, 0.34), Color(0.78, 0.67, 0.34), 2))
	hud_root.add_child(xp)
	xp_bar = xp
	hint_label = Label.new()
	hint_label.name = "ContextHint"
	hint_label.text = ""
	hint_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	hint_label.add_theme_color_override("font_color", Color(0.97, 0.91, 0.70))
	hint_label.add_theme_font_size_override("font_size", 12)
	hud_root.add_child(hint_label)

	menu_panel = PanelContainer.new()
	menu_panel.name = "StartPanel"
	menu_panel.add_theme_stylebox_override("panel", _panel_style(Color(0.025, 0.075, 0.08, 0.94), Color(0.72, 0.74, 0.55, 0.88), 12))
	hud_root.add_child(menu_panel)
	var menu_box := VBoxContainer.new()
	menu_box.add_theme_constant_override("separation", 11)
	menu_panel.add_child(menu_box)
	var brand := Label.new()
	brand.text = "SURVIVAL PROTOCOL  /  01"
	brand.add_theme_color_override("font_color", Color(0.88, 0.75, 0.43))
	brand.add_theme_font_size_override("font_size", 10)
	menu_box.add_child(brand)
	menu_title = Label.new()
	menu_title.text = "ISLAND\\nSURVIVAL"
	menu_title.add_theme_font_size_override("font_size", 35)
	menu_title.add_theme_color_override("font_color", Color(0.95, 0.96, 0.88))
	menu_box.add_child(menu_title)
	menu_copy = Label.new()
	menu_copy.text = "A quiet island. An empty pack. Find fresh water, gather supplies and make it through the day."
	menu_copy.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	menu_copy.add_theme_color_override("font_color", Color(0.72, 0.80, 0.75))
	menu_copy.add_theme_font_size_override("font_size", 12)
	menu_box.add_child(menu_copy)
	var divider := HSeparator.new()
	menu_box.add_child(divider)
	menu_action = _make_button("ENTER ISLAND", Vector2(300, 48), 13)
	menu_action.pressed.connect(_begin_or_resume)
	menu_box.add_child(menu_action)
	var controls := Label.new()
	controls.text = "MOVE: LEFT STICK     LOOK: DRAG RIGHT SIDE\\nRUN / JUMP / GATHER: RIGHT BUTTONS"
	controls.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	controls.add_theme_font_size_override("font_size", 9)
	controls.add_theme_color_override("font_color", Color(0.59, 0.69, 0.63))
	menu_box.add_child(controls)
	menu_panel.visible = false
	hud_root.visible = false
	_layout_hud()
	get_viewport().size_changed.connect(_layout_hud)

func _make_stat_row(parent: VBoxContainer, title: String, color: Color) -> void:
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 6)
	parent.add_child(row)
	var label := Label.new()
	label.text = title
	label.custom_minimum_size = Vector2(54, 18)
	label.add_theme_font_size_override("font_size", 9)
	label.add_theme_color_override("font_color", Color(0.86, 0.91, 0.85))
	row.add_child(label)
	var bar := ProgressBar.new()
	bar.max_value = 100.0
	bar.value = 100.0
	bar.show_percentage = false
	bar.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bar.custom_minimum_size = Vector2(125, 16)
	bar.add_theme_stylebox_override("background", _panel_style(Color(0.10, 0.16, 0.15, 0.95), Color(0.30, 0.40, 0.35, 0.65), 2))
	bar.add_theme_stylebox_override("fill", _panel_style(color, color, 2))
	row.add_child(bar)
	var value := Label.new()
	value.text = "100"
	value.custom_minimum_size = Vector2(25, 18)
	value.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	value.add_theme_font_size_override("font_size", 9)
	value.add_theme_color_override("font_color", Color(0.97, 0.97, 0.88))
	row.add_child(value)
	stat_bars[title] = bar
	stat_values[title] = value

func _make_button(text_value: String, minimum: Vector2, font_size: int) -> Button:
	var b := Button.new()
	b.text = text_value
	b.custom_minimum_size = minimum
	b.add_theme_font_size_override("font_size", font_size)
	b.add_theme_color_override("font_color", Color(0.94, 0.96, 0.87))
	b.add_theme_stylebox_override("normal", _panel_style(Color(0.04, 0.12, 0.13, 0.84), Color(0.66, 0.78, 0.68, 0.74), 9))
	b.add_theme_stylebox_override("hover", _panel_style(Color(0.10, 0.24, 0.22, 0.94), Color(0.90, 0.79, 0.49, 0.96), 9))
	b.add_theme_stylebox_override("pressed", _panel_style(Color(0.53, 0.43, 0.22, 0.96), Color(0.96, 0.82, 0.48), 9))
	return b

func _panel_style(bg: Color, border: Color, radius: int) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = bg
	style.border_color = border
	style.set_border_width_all(1)
	style.set_corner_radius_all(radius)
	style.content_margin_left = 8.0
	style.content_margin_right = 8.0
	style.content_margin_top = 5.0
	style.content_margin_bottom = 5.0
	return style

func _layout_hud() -> void:
	if hud_root == null:
		return
	var size: Vector2 = get_viewport().get_visible_rect().size
	var pause_button := hud_root.get_node_or_null("PauseButton") as Button
	var side := hud_root.get_node_or_null("SideActions") as VBoxContainer
	var inv := hud_root.get_node_or_null("InventoryBar") as PanelContainer
	var level_label := hud_root.get_node_or_null("LevelLabel") as Label
	var xp := hud_root.get_node_or_null("XPBar") as ProgressBar
	if pause_button:
		pause_button.position = Vector2(size.x - 60.0, 12.0)
	if side:
		side.position = Vector2(12.0, size.y * 0.43)
	if joystick_base:
		joystick_base.position = Vector2(35.0, size.y - 142.0)
		joystick_base.size = Vector2(108.0, 108.0)
		joystick_knob.position = Vector2(32.0, 32.0)
		joystick_knob.size = Vector2(44.0, 44.0)
	if sprint_button:
		sprint_button.position = Vector2(size.x - 167.0, size.y - 116.0)
	if use_button:
		use_button.position = Vector2(size.x - 104.0, size.y - 193.0)
	for child in hud_root.get_children():
		if child is Button and child.text == "JUMP":
			child.position = Vector2(size.x - 88.0, size.y - 116.0)
		elif child is Button and child.text == "EAT":
			child.position = Vector2(size.x - 245.0, size.y - 108.0)
	if inv:
		inv.position = Vector2((size.x - 7.0 * 49.0) * 0.5, size.y - 58.0)
		inv.size = Vector2(7.0 * 49.0, 48.0)
	if level_label:
		level_label.position = Vector2((size.x - 245.0) * 0.5, size.y - 82.0)
		level_label.size = Vector2(245.0, 17.0)
	if xp:
		xp.position = Vector2((size.x - 245.0) * 0.5, size.y - 65.0)
		xp.size = Vector2(245.0, 5.0)
	if hint_label:
		hint_label.position = Vector2(size.x * 0.34, size.y - 125.0)
		hint_label.size = Vector2(size.x * 0.32, 26.0)
	if menu_panel:
		var w := minf(390.0, size.x - 36.0)
		menu_panel.position = Vector2((size.x - w) * 0.5, (size.y - 350.0) * 0.5)
		menu_panel.size = Vector2(w, 350.0)
	if coin_label and coin_label.get_parent():
		var coin_panel := coin_label.get_parent() as Control
		coin_panel.position = Vector2(size.x - 202.0, 14.0)

func _begin_or_resume() -> void:
	if not game_ready:
		_show_message("GENERATING ISLAND...")
		return
	game_active = true
	menu_panel.visible = false
	hud_root.visible = true
	if OS.has_feature("pc"):
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED
	_show_message("DAY 1 — KEEP AN EYE ON YOUR VITALS")

func _toggle_pause() -> void:
	if not game_ready:
		return
	if game_active:
		game_active = false
		menu_title.text = "TAKE A\\nBREATHER"
		menu_copy.text = "Your progress stays on this island. Resume when you are ready."
		menu_action.text = "RESUME"
		menu_panel.visible = true
		if OS.has_feature("pc"):
			Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
	else:
		menu_panel.visible = false
		game_active = true
		if OS.has_feature("pc"):
			Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _input(event: InputEvent) -> void:
	if not game_active:
		return
	if event is InputEventMouseMotion and OS.has_feature("pc") and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		_apply_look(event.relative * 0.0025)
	elif event is InputEventScreenTouch:
		var screen: Vector2 = get_viewport().get_visible_rect().size
		if event.pressed:
			if event.position.x < screen.x * 0.40 and event.position.y > screen.y * 0.55 and move_touch_id == -1:
				move_touch_id = event.index
				joy_origin = event.position
				_update_joystick(event.position)
			elif event.position.x > screen.x * 0.43 and event.position.y > screen.y * 0.16 and event.position.y < screen.y * 0.68 and look_touch_id == -1:
				look_touch_id = event.index
		else:
			if event.index == move_touch_id:
				move_touch_id = -1
				joy_vector = Vector2.ZERO
				if joystick_knob:
					joystick_knob.position = Vector2(32.0, 32.0)
			if event.index == look_touch_id:
				look_touch_id = -1
	elif event is InputEventScreenDrag:
		if event.index == move_touch_id:
			_update_joystick(event.position)
		elif event.index == look_touch_id:
			_apply_look(event.relative * 0.004)

func _update_joystick(point: Vector2) -> void:
	var delta := point - joy_origin
	var max_radius := 42.0
	if delta.length() > max_radius:
		delta = delta.normalized() * max_radius
	joy_vector = Vector2(delta.x / max_radius, -delta.y / max_radius)
	if joystick_knob:
		joystick_knob.position = Vector2(32.0 + delta.x, 32.0 + delta.y)

func _apply_look(delta: Vector2) -> void:
	yaw -= delta.x
	pitch = clampf(pitch - delta.y, deg_to_rad(-72.0), deg_to_rad(72.0))
	player.rotation.y = yaw
	camera.rotation.x = pitch

func _physics_process(delta: float) -> void:
	if not game_active or not game_ready:
		return
	var input_vector := joy_vector
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
		input_vector.y += 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
		input_vector.y -= 1.0
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
		input_vector.x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
		input_vector.x += 1.0
	if input_vector.length() > 1.0:
		input_vector = input_vector.normalized()
	var basis := player.global_transform.basis
	var direction := (basis.x * input_vector.x + -basis.z * input_vector.y).normalized()
	var speed := 7.2 if sprinting or Input.is_key_pressed(KEY_SHIFT) else 4.4
	player.velocity.x = direction.x * speed
	player.velocity.z = direction.z * speed
	if not player.is_on_floor():
		player.velocity.y -= 22.0 * delta
	elif jump_requested or Input.is_key_pressed(KEY_SPACE):
		player.velocity.y = 7.4
	jump_requested = false
	player.move_and_slide()

	world_clock += delta
	hud_clock += delta
	hunger = maxf(0.0, hunger - delta * 0.055)
	thirst = maxf(0.0, thirst - delta * 0.085)
	if hunger <= 0.0 or thirst <= 0.0:
		health = maxf(0.0, health - delta * 0.8)
	if player.global_position.y < -14.0:
		player.global_position = Vector3(0.0, terrain.terrain_height_at(Vector3.ZERO) + 0.10, 0.0)
		player.velocity = Vector3.ZERO
		health = maxf(1.0, health - 12.0)

	for item in pickups:
		if item["active"]:
			var node := item["node"] as Node3D
			var pos := node.position
			pos.y = float(item["base_y"]) + sin(world_clock * 2.1 + float(item["phase"])) * 0.10
			node.position = pos
	for animal in animals:
		var node := animal["node"] as Node3D
		animal["phase"] = float(animal["phase"]) + delta
		node.rotation.y = sin(float(animal["phase"]) * 0.4) * 0.32
		if int(animal["phase"]) % 9 == 0:
			var home: Vector3 = animal["home"]
			node.position.x = lerpf(node.position.x, home.x + sin(float(animal["phase"])) * 1.3, delta * 0.15)
			node.position.z = lerpf(node.position.z, home.z + cos(float(animal["phase"])) * 1.3, delta * 0.15)
	if hud_clock > 0.12:
		hud_clock = 0.0
		_update_hud()
		_update_nearby_hint()
	if message_clock > 0.0:
		message_clock -= delta
		if message_clock <= 0.0 and hint_label:
			hint_label.text = ""

func _update_hud() -> void:
	_set_stat("HEALTH", health)
	_set_stat("HUNGER", hunger)
	_set_stat("WATER", thirst)
	if inventory_labels.size() >= 5:
		inventory_labels[0].text = "W " + str(wood)
		inventory_labels[1].text = "S " + str(stone)
		inventory_labels[2].text = "B " + str(berries)
		inventory_labels[3].text = "C " + str(coconuts)
		inventory_labels[4].text = "F " + str(fiber)
	if coin_label:
		coin_label.text = "COINS   " + str(coins)
	if xp_bar:
		xp_bar.value = xp % 100
	var level_label := hud_root.get_node_or_null("LevelLabel") as Label
	if level_label:
		level_label.text = "LEVEL " + str(level) + "     " + str(xp % 100) + " / 100 XP"

func _set_stat(key: String, value: float) -> void:
	var rounded := int(round(value))
	if stat_bars.has(key):
		(stat_bars[key] as ProgressBar).value = value
		(stat_values[key] as Label).text = str(rounded)

func _update_nearby_hint() -> void:
	var nearest := _nearest_pickup()
	if nearest >= 0:
		var kind: String = str(pickups[nearest]["kind"]).to_upper()
		use_button.text = "GATHER"
		hint_label.text = " " + kind + "  /  TAP GATHER "
	elif player.global_position.distance_to(pond_position) < 7.2:
		use_button.text = "DRINK"
		hint_label.text = "FRESH WATER"
	else:
		use_button.text = "GATHER"
		hint_label.text = ""

func _nearest_pickup() -> int:
	var best := -1
	var distance := 3.1
	for i in range(pickups.size()):
		if not pickups[i]["active"]:
			continue
		var node := pickups[i]["node"] as Node3D
		var d := player.global_position.distance_to(node.global_position)
		if d < distance:
			best = i
			distance = d
	return best

func _use_nearby() -> void:
	if not game_active:
		return
	var index := _nearest_pickup()
	if index >= 0:
		var item: Dictionary = pickups[index]
		var node := item["node"] as Node3D
		match str(item["kind"]):
			"wood":
				wood += 1
				coins += 1
				_show_message("DRIFTWOOD +1")
			"stone":
				stone += 1
				_show_message("STONE +1")
			"berry":
				berries += 1
				_show_message("WILD BERRY +1")
			"coconut":
				coconuts += 1
				_show_message("COCONUT +1")
			"fiber":
				fiber += 1
				_show_message("PLANT FIBER +1")
		xp += 12
		if xp >= 100:
			xp -= 100
			level += 1
			_show_message("LEVEL UP — LEVEL " + str(level))
		item["active"] = false
		pickups[index] = item
		node.queue_free()
		_update_hud()
	elif player.global_position.distance_to(pond_position) < 7.2:
		thirst = minf(100.0, thirst + 42.0)
		_show_message("FRESH WATER +42")
	else:
		_show_message("NOTHING CLOSE ENOUGH TO GATHER")

func _eat_berry() -> void:
	if not game_active:
		return
	if berries > 0:
		berries -= 1
		hunger = minf(100.0, hunger + 34.0)
		_show_message("BERRIES EATEN — HUNGER RESTORED")
		_update_hud()
	else:
		_show_message("FIND SOME BERRIES FIRST")

func _show_message(text_value: String) -> void:
	message_text = text_value
	message_clock = 2.4
	if hint_label:
		hint_label.text = text_value
