import bpy
import math
import os

# Clean existing scene
bpy.ops.wm.read_factory_settings(use_empty=True)

scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE'
scene.render.resolution_x = 1280
scene.render.resolution_y = 720
scene.render.film_transparent = False

# World background dark
world = bpy.data.worlds.new("HorrorWorld")
scene.world = world
world.use_nodes = True
bg = world.node_tree.nodes.get("Background")
if bg:
    bg.inputs['Color'].default_value = (0.005, 0.008, 0.015, 1.0)
    bg.inputs['Strength'].default_value = 0.2

# 1. Create Room (Floor, BackWall, LeftWall)
# Floor
bpy.ops.mesh.primitive_plane_add(size=12, location=(0, 0, 0))
floor = bpy.context.active_object
floor.name = "Floor"
mat_floor = bpy.data.materials.new("Mat_Floor")
mat_floor.use_nodes = True
bsdf_floor = mat_floor.node_tree.nodes.get("Principled BSDF")
bsdf_floor.inputs['Base Color'].default_value = (0.04, 0.04, 0.045, 1.0)
bsdf_floor.inputs['Roughness'].default_value = 0.4
floor.data.materials.append(mat_floor)

# Back Wall
bpy.ops.mesh.primitive_plane_add(size=12, location=(0, 4, 3), rotation=(math.radians(90), 0, 0))
back_wall = bpy.context.active_object
back_wall.name = "BackWall"
back_wall.scale = (1, 0.5, 1)
mat_wall = bpy.data.materials.new("Mat_Wall")
mat_wall.use_nodes = True
bsdf_wall = mat_wall.node_tree.nodes.get("Principled BSDF")
bsdf_wall.inputs['Base Color'].default_value = (0.03, 0.035, 0.04, 1.0)
bsdf_wall.inputs['Roughness'].default_value = 0.8
back_wall.data.materials.append(mat_wall)

# Left Wall
bpy.ops.mesh.primitive_plane_add(size=12, location=(-5, 0, 3), rotation=(0, math.radians(90), 0))
left_wall = bpy.context.active_object
left_wall.name = "LeftWall"
left_wall.scale = (1, 0.5, 1)
left_wall.data.materials.append(mat_wall)

# Helper to import FBX or OBJ
def import_asset(filepath):
    ext = os.path.splitext(filepath)[1].lower()
    before = set(bpy.context.scene.objects)
    if ext == '.fbx':
        bpy.ops.import_scene.fbx(filepath=filepath)
    elif ext == '.obj':
        bpy.ops.wm.obj_import(filepath=filepath)
    after = set(bpy.context.scene.objects)
    new_objs = list(after - before)
    return new_objs

root_dir = r"E:\Unity\GUT FEELING\Assets\_Project\Models"

# 2. Import TV
tv_path = os.path.join(root_dir, "TV.fbx")
if os.path.exists(tv_path):
    tv_objs = import_asset(tv_path)
    for obj in tv_objs:
        obj.location = (-1.5, 3.8, 1.8)
        obj.rotation_euler = (0, 0, 0)
        obj.scale = (0.015, 0.015, 0.015)
        # Apply emission to screen
        for slot in obj.material_slots:
            if "screen" in slot.name.lower() or slot.name == "Material.001" or slot.material is not None:
                m = slot.material
                if m and m.use_nodes:
                    b = m.node_tree.nodes.get("Principled BSDF")
                    if b:
                        b.inputs['Emission Color'].default_value = (0.05, 0.35, 1.5, 1.0)
                        b.inputs['Emission Strength'].default_value = 4.0

# 3. Create explicit TV Screen mesh if needed
bpy.ops.mesh.primitive_plane_add(size=1.6, location=(-1.5, 3.75, 1.8), rotation=(math.radians(90), 0, 0))
tv_screen = bpy.context.active_object
tv_screen.scale = (1.2, 0.7, 1.0)
mat_screen = bpy.data.materials.new("Mat_Screen_Blue")
mat_screen.use_nodes = True
b_screen = mat_screen.node_tree.nodes.get("Principled BSDF")
b_screen.inputs['Base Color'].default_value = (0.0, 0.1, 0.8, 1.0)
b_screen.inputs['Emission Color'].default_value = (0.08, 0.4, 1.8, 1.0)
b_screen.inputs['Emission Strength'].default_value = 5.0
tv_screen.data.materials.append(mat_screen)

# 4. TV Glow Light (Diegetic Spot/Point Light)
bpy.ops.object.light_add(type='SPOT', location=(-1.5, 3.6, 1.8))
tv_light = bpy.context.active_object
tv_light.name = "TV_GlowLight"
tv_light.data.energy = 120.0
tv_light.data.color = (0.15, 0.5, 1.0)
tv_light.data.spot_size = math.radians(130)
tv_light.rotation_euler = (math.radians(-75), 0, 0)

# 5. Import Desk
desk_path = os.path.join(root_dir, "Desk", "source", "Desk.fbx")
if os.path.exists(desk_path):
    desk_objs = import_asset(desk_path)
    for obj in desk_objs:
        obj.location = (-0.8, 1.6, 0.0)
        obj.rotation_euler = (0, 0, math.radians(180))
        obj.scale = (0.012, 0.012, 0.012)

# 6. Import Sofa
sofa_path = os.path.join(root_dir, "elm-low-poly-sofa", "source", "Elm_obj.obj.obj")
if os.path.exists(sofa_path):
    sofa_objs = import_asset(sofa_path)
    for obj in sofa_objs:
        obj.location = (1.2, 0.6, 0.0)
        obj.rotation_euler = (0, 0, math.radians(-35))
        obj.scale = (0.012, 0.012, 0.012)

# 7. Import Wardrobe
wardrobe_path = os.path.join(root_dir, "wardrobe-wooden", "source", "Wardrobe.fbx")
if os.path.exists(wardrobe_path):
    wardrobe_objs = import_asset(wardrobe_path)
    for obj in wardrobe_objs:
        obj.location = (-4.2, 2.2, 0.0)
        obj.rotation_euler = (0, 0, math.radians(90))
        obj.scale = (0.014, 0.014, 0.014)

# 8. Import Flashlight on Desk
fl_path = os.path.join(root_dir, "models", "flashlight.fbx")
if os.path.exists(fl_path):
    fl_objs = import_asset(fl_path)
    for obj in fl_objs:
        obj.location = (-0.6, 1.6, 0.78)
        obj.rotation_euler = (math.radians(90), 0, math.radians(45))
        obj.scale = (0.01, 0.01, 0.01)

# Subtle fill light for mood
bpy.ops.object.light_add(type='POINT', location=(1.5, -1.0, 2.5))
fill_light = bpy.context.active_object
fill_light.data.energy = 8.0
fill_light.data.color = (0.1, 0.15, 0.3)

# Output directory in conversation artifacts
out_dir = r"C:\Users\Admin\.gemini\antigravity\brain\ea56d71d-dbcc-4a3f-bded-94f394f071a1"

# ----------------- CAMERA 1: Main Menu Wide Shot -----------------
cam1_data = bpy.data.cameras.new("Cam_MainMenu")
cam1 = bpy.data.objects.new("Cam_MainMenu", cam1_data)
bpy.context.collection.objects.link(cam1)
cam1.location = (0.4, -2.6, 1.35)
cam1.rotation_euler = (math.radians(82), 0, math.radians(12))
cam1_data.lens = 28 # wide-angle horror feel

scene.camera = cam1
scene.render.filepath = os.path.join(out_dir, "demo_camera_1_mainmenu.png")
bpy.ops.render.render(write_still=True)
print("Rendered Camera 1 ->", scene.render.filepath)

# ----------------- CAMERA 2: Options Desk Close-Up -----------------
cam2_data = bpy.data.cameras.new("Cam_Options")
cam2 = bpy.data.objects.new("Cam_Options", cam2_data)
bpy.context.collection.objects.link(cam2)
cam2.location = (-0.1, 0.2, 1.05)
cam2.rotation_euler = (math.radians(76), 0, math.radians(-18))
cam2_data.lens = 45 # medium lens focused on desk & flashlight

scene.camera = cam2
scene.render.filepath = os.path.join(out_dir, "demo_camera_2_options.png")
bpy.ops.render.render(write_still=True)
print("Rendered Camera 2 ->", scene.render.filepath)

# ----------------- CAMERA 3: Episodes Wardrobe Low-Angle -----------------
cam3_data = bpy.data.cameras.new("Cam_Episodes")
cam3 = bpy.data.objects.new("Cam_Episodes", cam3_data)
bpy.context.collection.objects.link(cam3)
cam3.location = (-2.0, 0.2, 0.65)
cam3.rotation_euler = (math.radians(78), 0, math.radians(-62))
cam3_data.lens = 24 # wide low-angle menacing look at the wardrobe

scene.camera = cam3
scene.render.filepath = os.path.join(out_dir, "demo_camera_3_episodes.png")
bpy.ops.render.render(write_still=True)
print("Rendered Camera 3 ->", scene.render.filepath)

print("ALL DEMO RENDERS FINISHED!")
