"""Builds Assets/_Project/Scenes/GameScene_AstroStation.unity from GameScene_Quang.unity.

Only the Wall tilemap changes: the layout below replaces the empty arena. Edit QUADRANT_RECTS and run
this script again to adjust the map. Run it from the repository root while Unity is closed or unfocused:

    python3 -I docs/maps/generate_astro_station.py
"""
import re
import sys
import uuid

SOURCE = "Assets/_Project/Scenes/GameScene_Quang.unity"
TARGET = "Assets/_Project/Scenes/GameScene_AstroStation.unity"

# The arena is x -43..42, y -23..22 (86 x 46 tiles). It is mirrored in both axes around its centre,
# so the layout below only describes the x >= 0, y >= 0 quarter. (x, y) mirrors to (-1 - x, -1 - y).
MIN_X, MAX_X, MIN_Y, MAX_Y = -43, 42, -23, 22

# (x_from, x_to, y_from, y_to), both ends included.
QUADRANT_RECTS = [
    (0, 5, 0, 1),      # centre block
    (0, 8, 8, 9),      # chamber bar above / below the centre
    (14, 15, 9, 22),   # long wall that splits the side rooms from the centre
    (26, 33, 11, 12),  # cover wall in the side room
]
# The side rooms and the lanes around the centre are left open on purpose: an ArcDash circle ends as soon as
# it touches a wall, so the more open floor there is, the more room players have to dash.

SPAWNS = [(-40, 20), (0, 20), (40, 20), (-40, -20), (0, -20), (40, -20)]


def build_tiles():
    tiles = set()
    for x in range(MIN_X, MAX_X + 1):
        tiles.add((x, MIN_Y))
        tiles.add((x, MAX_Y))
    for y in range(MIN_Y, MAX_Y + 1):
        tiles.add((MIN_X, y))
        tiles.add((MAX_X, y))

    for x0, x1, y0, y1 in QUADRANT_RECTS:
        for x in range(x0, x1 + 1):
            for y in range(y0, y1 + 1):
                for tx, ty in ((x, y), (-1 - x, y), (x, -1 - y), (-1 - x, -1 - y)):
                    tiles.add((tx, ty))
    return tiles


def tile_yaml(x, y):
    return (
        f"  - first: {{x: {x}, y: {y}, z: 0}}\n"
        "    second:\n"
        "      serializedVersion: 2\n"
        "      m_TileIndex: 0\n"
        "      m_TileSpriteIndex: 0\n"
        "      m_TileMatrixIndex: 0\n"
        "      m_TileColorIndex: 0\n"
        "      m_TileObjectToInstantiateIndex: 65535\n"
        "      dummyAlignment: 0\n"
        "      m_AllTileFlags: 1073741825\n"
    )


def main():
    tiles = build_tiles()
    blocked = [s for s in SPAWNS if s in tiles]
    if blocked:
        sys.exit(f"Spawn points inside walls: {blocked}")

    source = open(SOURCE, encoding="utf-8").read()
    start = source.index("\nTilemap:")
    tiles_start = source.index("  m_Tiles:\n", start) + len("  m_Tiles:\n")
    tiles_end = source.index("  m_AnimatedTiles:", tiles_start)

    body = "".join(tile_yaml(x, y) for y, x in sorted((y, x) for x, y in tiles))
    scene = source[:tiles_start] + body + source[tiles_end:]

    old_count = len(re.findall(r"first: \{x: -?\d+, y: -?\d+, z: 0\}", source[tiles_start:tiles_end]))
    scene = scene.replace(f"m_RefCount: {old_count}", f"m_RefCount: {len(tiles)}")
    open(TARGET, "w", encoding="utf-8").write(scene)

    # Keep the GUID if the scene was already imported, so Build Settings and Unity still point at it.
    try:
        guid = re.search(r"guid: (\w+)", open(TARGET + ".meta", encoding="utf-8").read()).group(1)
    except (FileNotFoundError, AttributeError):
        guid = uuid.uuid4().hex
    open(TARGET + ".meta", "w", encoding="utf-8").write(
        "fileFormatVersion: 2\n"
        f"guid: {guid}\n"
        "DefaultImporter:\n"
        "  externalObjects: {}\n"
        "  userData: \n"
        "  assetBundleName: \n"
        "  assetBundleVariant: \n"
    )

    for y in range(MAX_Y, MIN_Y - 1, -1):
        print("".join("#" if (x, y) in tiles else ("S" if (x, y) in SPAWNS else ".") for x in range(MIN_X, MAX_X + 1)))
    print(f"{len(tiles)} tiles (was {old_count})")


if __name__ == "__main__":
    main()
