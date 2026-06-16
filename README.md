# Forest Strike

Forest Strike is a 3D first-person rescue mission game made in Unity.

The player is a lone soldier sent into an abandoned forest outpost. The mission is to survive enemy patrols, find and stabilize a wounded ally, collect supplies, repair the outpost, escort the ally through enemy waves, and reach the evacuation vehicle.

## Gameplay Features

- First-person player movement, sprinting, jumping, mouse look, zoom, and optional third-person camera.
- Health system with damage, death, and gradual healing.
- Weapon system with automatic fire, reload, ammo count, recoil, muzzle flash, and hit feedback.
- Enemy AI that detects the player, chases, attacks at range, and can kill the player or wounded soldier.
- Wave-based combat across forest and escort checkpoints.
- Item collection for bandage, wood, ammo, and supply interaction.
- Inventory backend and frontend UI.
- Quest flow with checkpoint objectives, wounded soldier rescue, outpost repair, escort mission, and mission complete state.
- Main menu, difficulty selection, intro story screen, pause menu, HUD, and result screens.

## Controls

- `WASD` - Move
- `Shift` - Sprint
- `Space` - Jump
- `Mouse` - Look / aim
- `Left Mouse` - Shoot
- `Right Mouse` - Zoom
- `R` - Reload
- `I` - Open inventory
- `E` - Command wounded soldier to follow or wait
- `F` - Take ammo from wounded soldier
- `V` - Switch camera mode
- `Esc` - Pause

## Main Scripts

- `PlayerMovement.cs` - Handles player movement, sprinting, jumping, and gravity.
- `MouseLook.cs` - Handles first-person camera rotation.
- `PlayerCameraMode.cs` - Switches between first-person and third-person camera and adds walking camera motion.
- `PlayerHealth.cs` - Handles player health, damage, healing, and death.
- `PlayerWeapon.cs` - Handles shooting, reload, ammo, recoil, muzzle flash, and raycast damage.
- `EnemyAI.cs` - Handles enemy detection, chase, shooting, and basic movement behavior.
- `EnemyHealth.cs` - Handles enemy damage and defeat.
- `PlayerInventory.cs` and `InventoryUI.cs` - Handle collected items and inventory display.
- `StoryQuestManager.cs` - Controls the main quest flow, waves, objectives, and mission completion.
- `InjuredSoldierFollower.cs` and `InjuredSoldierHealth.cs` - Handle the wounded ally escort system.
- `GameHUD.cs` - Creates and updates the in-game HUD.
- `GameMenu.cs` - Handles the main menu, intro, difficulty selection, pause, and result screens.

## Assets Used

The project uses ready-made Unity assets for the forest, soldiers, weapon, vehicle, outpost buildings, props, barricades, and medical supply objects.

## Submission Notes

The submitted project should include the complete Unity project folder with `Assets`, `Packages`, and `ProjectSettings`.

