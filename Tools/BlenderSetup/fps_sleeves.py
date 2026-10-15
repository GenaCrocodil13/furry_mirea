"""Smooth first-person hoodie sleeves, described in Unity camera coordinates."""

import math

import bpy
from mathutils import Vector


def create_sleeve(name, centers_unity, radii):
    """Build an open sleeve from wrist to shoulder; return the Blender mesh object.

    ``centers_unity`` and ``radii`` are matching wrist-to-shoulder sequences.
    Unity points use X right, Y up, Z forward relative to the FPS camera.
    """
    if len(centers_unity) != len(radii) or len(radii) < 2:
        raise ValueError("Provide matching wrist-to-shoulder centers and radii")

    points = [Vector((-x, -z, y)) for x, y, z in centers_unity]
    radii = [float(radius) for radius in radii]
    samples = []

    # The three close loops form a small raised cuff without a hard-edged cylinder.
    start = (points[1] - points[0]).normalized()
    samples.extend(((points[0], radii[0] * 1.04),
                    (points[0] + start * .012, radii[0] * 1.05),
                    (points[0] + start * .024, radii[0] * .99)))

    # Catmull-Rom passes through the elbow and rounds the fabric along the arm.
    for index in range(len(points) - 1):
        p0 = points[max(index - 1, 0)]
        p1, p2 = points[index:index + 2]
        p3 = points[min(index + 2, len(points) - 1)]
        for step in range(1, 7):
            t = step / 6
            center = .5 * ((2 * p1) + (-p0 + p2) * t
                           + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t
                           + (-p0 + 3 * p1 - 3 * p2 + p3) * t * t * t)
            radius = radii[index] * (1 - t) + radii[index + 1] * t
            samples.append((center, radius))

    sides = 24
    vertices = []
    previous_normal = None
    for ring, (center, radius) in enumerate(samples):
        before = samples[max(ring - 1, 0)][0]
        after = samples[min(ring + 1, len(samples) - 1)][0]
        tangent = (after - before).normalized()
        reference = Vector((0, 0, 1))
        if abs(tangent.dot(reference)) > .95:
            reference = Vector((0, 1, 0))
        normal = tangent.cross(reference).normalized()
        if previous_normal is not None and normal.dot(previous_normal) < 0:
            normal.negate()
        binormal = tangent.cross(normal).normalized()
        previous_normal = normal
        for side in range(sides):
            angle = 2 * math.pi * side / sides
            # A shallow, broad wrinkle prevents the sleeve from looking machined.
            fabric = 1 + .025 * math.sin(2 * angle + ring * .4)
            vertices.append(center + radius * fabric *
                            (normal * math.cos(angle) + binormal * math.sin(angle)))

    faces = []
    for ring in range(len(samples) - 1):
        for side in range(sides):
            next_side = (side + 1) % sides
            faces.append((ring * sides + side, ring * sides + next_side,
                          (ring + 1) * sides + next_side, (ring + 1) * sides + side))

    mesh = bpy.data.meshes.new(name + "Mesh")
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    for face in mesh.polygons:
        face.use_smooth = True
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj
