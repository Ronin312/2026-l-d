Ice team project

```
# Interactive Environment and Combat Mechanics Setup

This guide explains how to set up and use the **Dynamic Terrain Clearing** (snow and grass destruction) and **Tactical Foliage Hiding Spots** (tall grass concealment and rustle animation).

---

## 1. Layers Setup (Crucial)

To prevent bugs where enemy AI targets grass or where projectiles collide with bushes:

1. Go to **Edit -> Project Settings -> Tags and Layers**.
2. Under **Layers**, add a new user layer named:
   * **`Destructibles`** (or `Props`).
3. Ensure your **Player** and **Enemy** GameObjects are on their own distinct layers (`Player` and `Enemy`).

---

## 2. Grid and Tilemap Architecture

The environment relies on a multi-layered `Grid` under the Hierarchy to allow seamless layering and clearing:
▼ Grid
   ├── Stone   (Order in Layer: -4)
   ├── Dirt 	(Order in Layer: -3)
   ├── Snow    (Order in Layer: -1)
   ├── Grass	(Order in Layer: 1) 
   └── Ice		(Order in Layer: -2)
Reason: When melee attacks clear snow or short grass, the script deletes the tile from `Tilemap_Snow` or `Tilemap_ShortGrass`, revealing the underlying dirt/ice floor without requiring sprite swaps.

## 3. Terrain Clearing System (`TerrainClearing.cs`)

Attached to the **Grid** or **Player** GameObject:

* **Snow Tilemap:** Drag the `Tilemap_Snow` reference here.
* **Grass Tilemap:** Drag the `Tilemap_ShortGrass` reference here.
* **Cut Grass Tile (Optional):** Leave empty to reveal the base dirt layer, or assign a flat grass tile asset.
* **FX Prefabs (Optional):** Assign particle prefabs for snow puffs or flying leaves.

## 4. Enemy Hiding Spots (`TallGrass` Prefab)

Unlike short grass, **Tall Grass** is an enemy interactive prefab with tactical concealment logic and continuous animations:

### Prefab Components

1. **SpriteRenderer**
2. **Collider2D (Box or Circle):** Must have **Is Trigger** **checked**.
3. **Layer:** Must be set to **Destructibles**.
4. **HidingSpot Component:**
  * Implements `IDamageable` (1 hit destroys the spot).
  * Holds a reference to its `Animator`.
  * When occupied: sets `isRustling = true`.
  * When destroyed: calls `OnSpotDestroyed` and forces any hidden archers out.

5. **Animator Component:**
  * Parameter: **isRustling** **(Bool)**.
  * **Idle** **state:** Empty motion state, set as Layer Default State.
  * **Rustle** **state:** Loops the Aseprite rustle animation clip (`Loop Time` checked).
  * Transitions:
    * `Idle` ➔ `Rustle`: Condition `isRustling = true` (`Has Exit Time: false`, `Duration: 0`).
    * `Rustle` ➔ `Idle`: Condition `isRustling = false` (`Has Exit Time: false`, `Duration: 0`).

## 5. Melee Weapon Configuration (`Mele.cs`)

On the Player's weapon component:

1. **Enemy Mask:** Set to **Enemy**.
2. **Destructible Mask:** Set to **Destructibles**.
3. **Terrain Clearing:** Drag the `TerrainClearing` component from the scene (or leave blank to auto-find).


## 6. Level Design Workflow (How to Place in Scenes)

1. **Painting Terrain:** Use the standard **Tile Palette** (`Window -> 2D -> Tile Palette`) to paint ground, snow, and short grass onto their respective tilemap layers.
2. **Placing Tall Grass Clumps:**
  * Select the **GameObject Brush** / **Prefab Brush** in the Tile Palette.
  * Assign the `TallGrass` prefab to the brush.
  * Paint clumps across the islands onto the grid, or drag prefabs directly into `Foliage_Props`.

## 7. Tilemap shape and size for all kinds of functions
Any tilemap you want to get the shape and size of for any possible reason. You just add 4 things:
  Tilemap Collider 2D (Set Composite Operation to Merge), 
  Rigidbody 2D(set Body type to Static), 
  Composite Collider 2D (tick Is Trigger, put Geometry Type as Polygons), 
  Island Zone Generator (add the Composite Collider 2D you just made by dragging it into the Source Composite and for the Parent For Islands its best to create another empty GameObject in the Hierarchy and add that in, else it will still work but the zones will be created under the tilemap layer you chose instead). 
Et voila
