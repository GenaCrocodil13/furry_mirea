"""Run with Python + Pillow after export_user_fox.py.

glTF stores roughness in G and metallic in B; Unity Standard uses metallic
in R and smoothness (1 - roughness) in alpha. Keep all source PNGs untouched.
"""
from pathlib import Path
from PIL import Image, ImageOps

textures = Path(__file__).resolve().parents[2] / 'Assets/Characters/Textures/UserFox'
source = Image.open(textures / 'lisa_metal_rough.png').convert('RGB')
_, roughness, metallic = source.split()
zero = Image.new('L', source.size, 0)
Image.merge('RGBA', (metallic, zero, zero, ImageOps.invert(roughness))).save(
    textures / 'lisa_metal_smooth.png')
