# PSEB-Assignment-Week2
3D MAze

# Unity Week 3 – 3D Maze with Animated Obstacles, COIN COLLECTION, HEALTH MANAGEMENT, NAVMESH ENEMY, PANELS AND LEVEL COMPLETION 

A playable 3D maze. The player walks from START to FINISH while avoiding obstacles animated by custom C# scripts, collecting coins avoiding enemy and finishing level after collecting all coins.

# WEEK 3 VIDEO LINK
UPLOADED ON GOOGLE DRIVE:
https://drive.google.com/file/d/1_GQAuxoNDDwku3YdV4ruclnmWBHI7FUu/view?usp=sharing

# Unity Week 2 – 3D Maze with Animated Obstacles

A playable 3D maze. The player walks from START to FINISH while avoiding obstacles animated by custom C# scripts.

# WEEK 2 VIDEO LINK
UPLOADED ON GOOGLE DRIVE:
https://drive.google.com/file/d/1KmEu0CyN-a4V1VrIepHRvYRLYlJ6Frw8/view?usp=sharing

## Project Information

| Item | Value |
|---|---|
| **Unity version** | 6.1 (6000.1.15f1) |
| **Render pipeline** | Universal Render Pipeline (URP) |
| **Maze scene** | `Assets/Scenes/3DMaze.unity` |
| **Starter Assets package** | Starter Assets – ThirdPerson (Unity Technologies), version **2.0.2** *(check Window > Package Management > Package Manager > In Project)* |


## Player Controls

The player uses the third-person controller from Unity Starter Assets, with its supplied Cinemachine camera.

| Action | Control |
|---|---|
| Move | `W` `A` `S` `D` |
| Look / rotate camera | Mouse |
| Sprint | `Left Shift` |
| Jump | `Space` |
| Release mouse cursor | `Esc` |

## How to Play

- Start on the green **START** pad.
- Follow the one continuous route to the red **FINISH** pad.
- The maze has dead ends and animated obstacles. Time your movement to get past them.
- Reaching the marked FINISH area completes the maze. Automatic win detection is not included in this assignment.

## Scripts

All scripts are in `Assets/Scripts`. Each script is reused on multiple objects, and each instance keeps its own Inspector settings. All animation uses `Update` and `Time.deltaTime` and moves objects through `Transform`. No obstacle uses a dynamic Rigidbody.

### `ScalingObstacle`

Grows and shrinks a cube's uniform local scale between a minimum and maximum. A `bool` remembers whether the cube is growing or shrinking, and the scale is clamped so it never leaves the limits.

| Field | Description |
|---|---|
| `animationEnabled` | Turns the scaling animation on or off |
| `minScale` | Smallest local scale (must be greater than 0) |
| `maxScale` | Largest local scale (must be greater than `minScale`) |
| `scaleSpeed` | Scale change per second (must be positive) |

*Used on 2 obstacles, with different limits and speeds.*

### `MovingObstacle`

Moves a cube back and forth between two assigned points. A `bool` stores the travel direction, and an `if` condition reverses it at each endpoint.

| Field | Description |
|---|---|
| `movementEnabled` | Turns the movement on or off |
| `pointA` | First endpoint (a Transform outside the moving cube's hierarchy) |
| `pointB` | Second endpoint (a Transform outside the moving cube's hierarchy) |
| `moveSpeed` | Movement speed in units per second (must be positive) |

*Used on 2 obstacles, with different endpoints and speeds.*

### `RotatingObstacle`

Continuously rotates a cube, cylinder or bar around a chosen local axis.

| Field | Description |
|---|---|
| `rotationEnabled` | Turns the rotation on or off |
| `rotationAxis` | Local axis to rotate around (must not be zero) |
| `rotationSpeed` | Rotation speed in degrees per second (must be positive) |

*Used on 2 obstacles, with different axes and speeds.*

## Maze Features

- Floor, outer boundary walls, corridors, junctions and more than two dead ends
- One continuous route from START to FINISH
- Reusable `Wall` prefab used for all maze walls
- START and FINISH marked with labels and different materials
- Six animated obstacles (2 scaling, 2 moving, 2 rotating)

## Third-Party Content

- **Starter Assets – ThirdPerson** by Unity Technologies, used under the Unity Asset Store / Unity licence terms. The supplied player and camera scripts are used as provided.
- **AllSky Free (1.1.0)** skybox, used under its Asset Store licence. Please re-import it from the Asset Store if it is not in the repository.

## Notes

- Obstacle animation is driven only by the scripts above, using `Transform`.
- Obstacle settings can be edited in the Inspector on each object.