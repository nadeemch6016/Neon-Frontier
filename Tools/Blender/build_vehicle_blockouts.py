# NEON FRONTIER — original vehicle blockout generator
# Run with: blender --background --python Tools/Blender/build_vehicle_blockouts.py
# Exports four original low-poly FBX blockouts into Art/Exports.
import bpy, math, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Game", "Assets", "NeonFrontier", "Art", "Exports")
os.makedirs(OUT, exist_ok=True)

def clear_scene():
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    for datablocks in (bpy.data.meshes, bpy.data.curves, bpy.data.materials):
        pass

def mat(name, color, metallic=0.0, rough=0.45):
    m=bpy.data.materials.new(name); m.diffuse_color=(*color,1)
    m.use_nodes=True
    p=m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value=(*color,1)
    p.inputs["Metallic"].default_value=metallic
    p.inputs["Roughness"].default_value=rough
    return m

PAINT=mat("NF | Deep electric teal",(0.015,0.34,0.40),0.62,0.25)
GLASS=mat("NF | Smoked glass",(0.018,0.045,0.06),0.25,0.16)
RUBBER=mat("NF | Tire rubber",(0.012,0.014,0.018),0,0.8)
TRIM=mat("NF | Graphite trim",(0.055,0.07,0.085),0.55,0.35)
LIGHT=mat("NF | LED cyan",(0.05,0.8,1.0),0.25,0.2)
RED=mat("NF | Tail lamp",(0.8,0.025,0.035),0.15,0.25)
METAL=mat("NF | Brushed alloy",(0.32,0.38,0.42),0.8,0.28)

def cube(name, loc, scale, material, bevel=0.06):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o=bpy.context.object; o.name=name; o.dimensions=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(material)
    if bevel:
        mod=o.modifiers.new("Soft manufactured edges","BEVEL"); mod.width=bevel; mod.segments=2
        o.modifiers.new("Weighted corner normals","WEIGHTED_NORMAL")
    return o

def wheel(name,x,y,z,radius,width):
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=radius, depth=width,
        location=(x,y,z), rotation=(math.pi/2,0,0))
    o=bpy.context.object; o.name=name; o.data.materials.append(RUBBER)
    bevel=o.modifiers.new("Tire shoulder","BEVEL"); bevel.width=0.035; bevel.segments=2
    o.modifiers.new("Normals","WEIGHTED_NORMAL")
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=radius*0.52, depth=width*1.04,
        location=(x,y,z), rotation=(math.pi/2,0,0))
    hub=bpy.context.object; hub.name=name+" | alloy hub"; hub.data.materials.append(METAL)
    return o

def make_vehicle(name, length, width, height, wheelbase, radius, style):
    clear_scene()
    # Vehicle forward is +X; origin sits at ground centre.
    cube(name+" | undertray",(0,0,radius*1.12),(length*0.78,width*0.86,0.24),TRIM)
    cube(name+" | main body",(0,0,radius*1.8),(length,width,radius*1.05),PAINT,0.12)
    cabin_len=length*(0.38 if style=="buggy" else 0.43)
    cabin_h=height*0.54
    cabin_x= -length*0.03
    cube(name+" | cabin",(cabin_x,0,radius*2.65),(cabin_len,width*0.78,cabin_h),GLASS,0.10)
    # Roof / roll cage
    if style in ("buggy","jeep"):
        cube(name+" | roof",(cabin_x,0,radius*2.65+cabin_h*0.53),(cabin_len*1.05,width*0.84,0.12),TRIM,0.025)
        for x in (cabin_x-cabin_len*0.46,cabin_x+cabin_len*0.46):
            for y in (-width*0.36,width*0.36):
                cube(name+" | cage pillar",(x,y,radius*2.65),(0.10,0.10,cabin_h*1.08),METAL,0.025)
    else:
        cube(name+" | roof",(cabin_x,0,radius*2.65+cabin_h*0.53),(cabin_len*0.95,width*0.78,0.12),PAINT,0.04)
    # Hood and rear deck
    cube(name+" | hood",(length*0.31,0,radius*2.12),(length*0.32,width*0.94,0.18),PAINT,0.06)
    cube(name+" | rear deck",(-length*0.34,0,radius*2.10),(length*0.20,width*0.90,0.16),PAINT,0.05)
    # wheels
    for x in (-wheelbase/2,wheelbase/2):
        for y in (-width*0.53,width*0.53):
            wheel(name+" | tire",x,y,radius,radius,width*0.18)
    # fascia, lights, bumpers
    cube(name+" | front bumper",(length*0.51,0,radius*1.48),(0.16,width*1.08,0.22),TRIM)
    cube(name+" | rear bumper",(-length*0.51,0,radius*1.48),(0.16,width*1.08,0.22),TRIM)
    for y in (-width*0.34,width*0.34):
        cube(name+" | headlamp",(length*0.515,y,radius*2.0),(0.035,width*0.20,0.12),LIGHT,0.025)
        cube(name+" | tail lamp",(-length*0.515,y,radius*2.0),(0.035,width*0.18,0.12),RED,0.02)
    # export selected vehicle meshes as one FBX
    bpy.ops.object.select_all(action='SELECT')
    bpy.context.view_layer.objects.active=bpy.context.selected_objects[0]
    path=os.path.join(OUT,name.replace(" ","_")+".fbx")
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options='FBX_SCALE_ALL',
        axis_forward='-Z', axis_up='Y', object_types={'MESH'}, bake_space_transform=False)
    print("Exported",path)

make_vehicle("Titan_4x4",4.5,2.0,2.15,2.75,0.48,"jeep")
make_vehicle("Vex_GT",4.35,1.92,1.35,2.62,0.36,"sport")
make_vehicle("Phantom_Buggy",3.55,1.72,1.72,2.28,0.43,"buggy")
make_vehicle("Solaris_X",4.7,2.02,1.22,2.78,0.34,"supercar")
