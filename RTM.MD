# Requirement Traceability Matrix (RTM)

Matriz de trazabilidad del *Game Bible* (GDD) **v2026.10.14**, sección 10.
Para cada requisito o regla estable se indica dónde está implementado y cómo se comprueba.
Las rutas de código están en `src/AdventureGame/` y las pruebas en `tests/AdventureGame.Tests/`.

**Estados:** ✅ Implementado y probado · ⚠️ Implementado con una diferencia respecto al GDD (ver Notas)

## Requisitos funcionales, reglas y requisitos no funcionales del GDD

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | ✅ | `World/DungeonFactory.cs` (8 salas conectadas), `World/Dungeon.cs` (`ConnectRooms`), `Data/dungeon-map.txt` · Pruebas: `DungeonGenerationTests.All_rooms_are_connected_as_one_dungeon`, `Every_exit_has_a_matching_way_back` | Calabozo en cuadrícula: Entrada, Armería, Gran Salón, Sala del Pozo, Catacumbas, Cripta, Biblioteca, Cámara del Tesoro. |
| AGB-FR-002 | ✅ | `World/Room.cs` (`Describe`), `Core/Game.cs` (`HandleGo`, comando LOOK) · Pruebas: `MovementTests.Go_through_an_open_exit_moves_the_player`, `BaselineScenarioTests` | Muestra nombre, descripción, objetos, objetos fijos, criaturas visibles y salidas. |
| AGB-FR-003 | ✅ | `Core/Game.cs` (`HandleGo`), `World/Exit.cs` (`CanTraverse`), `Objects/Door.cs` · Pruebas: `MovementTests.Go_through_an_open_exit_moves_the_player`, `A_closed_door_blocks_the_exit_until_it_is_opened` | Acepta `GO NORTH` y atajos `N`, `S`, `E`, `W`. |
| AGB-FR-004 | ✅ | `Core/Game.cs` (`HandleGo`) · Pruebas: `MovementTests.Go_where_there_is_no_exit_fails_and_player_stays`, `A_closed_door_blocks_the_exit_until_it_is_opened`, `LeverTests.Hidden_passage_is_not_available_before_pulling_the_lever` | Sin salida, puerta cerrada o pasaje oculto: el jugador se queda y recibe un mensaje. |
| AGB-FR-005 | ✅ | `World/Room.cs` (`Describe`, `IsIlluminatedFor`) · Pruebas: `LightingTests.Dark_room_without_light_is_not_illuminated`, `MapTests.Map_does_not_reveal_the_contents_of_a_dark_room_until_it_is_lit` | Sin luz solo se informa que la sala está oscura. |
| AGB-FR-006 | ⚠️ | `Core/Game.cs` (`ProcessCommand` paso 3, `IsUnsafeInDarkness`, `IsWayBack`, `ApplyDarknessDanger`), `Creatures/Grue.cs` · Pruebas: `DarknessRuleTests` | Cumple: solo es seguro encender la lámpara que llevas o volver por donde entraste; QUIT siempre disponible; comandos inválidos no despiertan al Grue; apagar o soltar la lámpara se completa y el peligro empieza en el siguiente comando. **Diferencia:** siguiendo la retroalimentación del profesor sobre el diseño, una acción bien formada con un objetivo inexistente (p. ej. `TAKE SWORD` sin espada) **sí** despierta al Grue, mientras que el GDD dice que los *invalid targets* no lo despiertan. |
| AGB-FR-007 | ⚠️ | `Items/Lamp.cs` (`Use`, `IsProvidingLight`), `Core/Game.cs` (`HandleUse`), `World/Room.cs` (`IsIlluminatedFor`, `HasLightSourceOnFloor`) · Pruebas: `ItemTests.Lamp_toggles_on_and_off`, `LightingTests`, `DarknessRuleTests.Entering_a_dark_room_with_a_lit_lamp_is_safe` | Cumple: hay que llevarla para usarla, `USE LAMP` la enciende y apaga, ilumina la sala actual y entrar con ella encendida es seguro. **Diferencia:** siguiendo la retroalimentación del profesor, una lámpara encendida **en el suelo** también ilumina su sala; el GDD dice que solo ilumina mientras el jugador la lleva. |
| AGB-FR-008 | ✅ | `World/Room.cs` (`Items`, `AddItem`, `RemoveItem`), `World/DungeonFactory.cs` | Las salas pueden tener cero o más objetos; la colocación es aleatoria (ver Requisitos adicionales). |
| AGB-FR-009 | ✅ | `Core/Game.cs` (`HandleTake`), `Characters/Player.cs` (`TakeItem`) · Pruebas: `InventoryTests.Take_moves_the_item_from_the_room_to_the_inventory`, `Take_an_item_that_is_not_here_fails` | |
| AGB-FR-010 | ✅ | `Characters/Inventory.cs` (`Describe`), comando INVENTORY en `Core/Game.cs` · Pruebas: `InventoryTests.Inventory_lists_carried_items` | |
| AGB-FR-011 | ✅ | `Core/Game.cs` (`HandleDrop`), `Characters/Player.cs` (`DropItem`) · Pruebas: `InventoryTests.Drop_moves_the_item_from_the_inventory_to_the_room`, `Drop_an_item_not_carried_fails` | |
| AGB-FR-012 | ✅ | `Interfaces/IUsable.cs`, `Core/Game.cs` (`HandleUse`) · Pruebas: `ItemTests.Use_an_item_that_is_not_carried_fails`, `Use_key_is_rejected_because_keys_are_not_usable` | Solo se usan objetos que se llevan y que implementan `IUsable`. |
| AGB-FR-013 | ✅ | `Items/Lamp.cs`, `Items/Potion.cs`, `Items/Weapon.cs` (cada uno con su `Use`) · Pruebas: `ItemTests.Lamp_toggles_on_and_off`, `Potion_heals_a_wounded_player_and_is_consumed`, `Potion_is_not_wasted_on_a_healthy_player`, `Sword_with_no_enemy_does_nothing`, `GoblinTests.Using_the_sword_makes_the_goblin_inactive_and_the_exit_passable` | Polimorfismo por la interfaz `IUsable`. |
| AGB-FR-014 | ✅ | `Model/LockableObject.cs`, `Objects/TreasureChest.cs`, `Objects/Door.cs` · Pruebas: `LockAndChestTests.Locked_chest_cannot_be_opened_without_the_key`, `MovementTests.A_closed_door_blocks_the_exit_until_it_is_opened` | El cofre y la puerta de hierro empiezan cerrados con llave. |
| AGB-FR-015 | ✅ | `Model/LockableObject.cs` (`Open`), `Characters/Inventory.cs` (`FindKeyFor`), `Items/Key.cs` (`Unlocks`) · Pruebas: `LockAndChestTests.Wrong_key_does_not_unlock_the_chest`, `Opening_the_chest_with_the_key_unlocks_it_and_places_the_treasure_in_the_room` | Las llaves no se consumen. |
| AGB-FR-016 | ✅ | `Interfaces/IOpenable.cs`, `Model/LockableObject.cs` (`Open`), `Core/Game.cs` (`HandleOpen`) · Pruebas: `LockAndChestTests.Opening_an_open_chest_again_fails`, `Things_that_are_not_openable_cannot_be_opened` | |
| AGB-FR-017 | ✅ | `Interfaces/IInteractable.cs`, `Objects/Lever.cs` (`Interact`), `World/Exit.cs` (`OpenPassage`) · Pruebas: `LeverTests.Interacting_with_the_lever_opens_the_passage_both_ways`, `Lever_works_only_once` | |
| AGB-FR-018 | ✅ | `World/Room.cs` (`Creatures`, `AddCreature`) | El goblin vive en el Gran Salón y hay un Grue en cada sala oscura. |
| AGB-FR-019 | ✅ | `Model/Creature.cs` (reacciones virtuales), `Creatures/Goblin.cs`, `Creatures/Grue.cs` · Pruebas: `GoblinTests`, `DarknessRuleTests` | Polimorfismo: cada criatura sobrescribe solo las reacciones que le importan. |
| AGB-FR-020 | ✅ | `Creatures/Goblin.cs` (`ReactToExitAttempt`, `ReactToWeapon`) · Pruebas: `GoblinTests.Healthy_player_is_wounded_and_does_not_pass`, `Wounded_player_is_defeated_when_trying_again`, `Using_the_sword_makes_the_goblin_inactive_and_the_exit_passable` | |
| AGB-FR-021 | ✅ | `Objects/TreasureChest.cs`, `World/DungeonFactory.cs` (Cámara del Tesoro) | |
| AGB-FR-022 | ✅ | `Objects/TreasureChest.cs` (`OnOpened`) · Pruebas: `LockAndChestTests.Treasure_cannot_be_taken_while_inside_the_closed_chest`, `Opening_the_chest_with_the_key_unlocks_it_and_places_the_treasure_in_the_room` | |
| AGB-FR-023 | ✅ | `Items/Treasure.cs` (`OnTaken`), `Core/Game.cs` (`UpdateState`) · Pruebas: `LockAndChestTests.Taking_the_treasure_wins_the_game`, `BaselineScenarioTests.Baseline_demonstration_scenario_ends_in_victory` | |
| AGB-FR-024 | ✅ | `Characters/Player.cs` (`Die`), `Core/Game.cs` (`UpdateState`) · Pruebas: `BaselineScenarioTests.Defeat_by_the_grue_scenario`, `Defeat_by_the_goblin_scenario` | |
| AGB-FR-025 | ✅ | `Core/Game.cs` (`HandleQuit`) · Pruebas: `BaselineScenarioTests.Quit_in_a_separate_run`, `DarknessRuleTests.Quit_and_help_are_safe_in_the_dark` | |
| AGB-RULE-001 | ✅ | `World/Room.cs`, `Characters/Inventory.cs`, `Objects/TreasureChest.cs` (el tesoro está dentro del cofre hasta abrirlo) · Pruebas: `DungeonGenerationTests.Every_item_appears_exactly_once` | |
| AGB-RULE-002 | ✅ | `Characters/Player.cs` (`TakeItem`, `DropItem`) · Pruebas: `InventoryTests.Take_moves_the_item_from_the_room_to_the_inventory`, `Drop_moves_the_item_from_the_inventory_to_the_room` | Un objeto nunca está en la sala y en el inventario a la vez. |
| AGB-RULE-003 | ✅ | Estado guardado en `Room`, `Exit`, `LockableObject`, `Creature`, `Lever` · Pruebas: `LeverTests.Interacting_with_the_lever_opens_the_passage_both_ways`, `GoblinTests.Using_the_sword_makes_the_goblin_inactive_and_the_exit_passable`, `MapTests.Map_symbols_update_when_things_change` | |
| AGB-RULE-004 | ✅ | `Core/Game.cs` (`HandleUse`, `HandleOpen`, `HandleInteract`, `HandleTake`) · Pruebas: `InventoryTests.Fixed_objects_cannot_be_taken`, `ItemTests.Use_key_is_rejected_because_keys_are_not_usable`, `LockAndChestTests.Things_that_are_not_openable_cannot_be_opened`, `LeverTests.Use_lever_is_not_the_right_command` | |
| AGB-RULE-005 | ✅ | `IUsable.Use` en `Lamp`, `Potion`, `Weapon`; `LockableObject.OnOpened` en `Door` y `TreasureChest` · Pruebas: `OopDesignTests`, `ItemTests` | |
| AGB-NFR-001 | ✅ | `Program.cs` (bucle de consola) | |
| AGB-NFR-002 | ✅ | `Core/ActionResult.cs`: cada comando devuelve un mensaje · Pruebas: `CommandParserTests.Malformed_commands_are_invalid` | |
| AGB-NFR-003 | ✅ | `Core/CommandParser.cs`, `Core/Game.cs` · Pruebas: `CommandParserTests.Malformed_commands_are_invalid`, `Null_input_is_invalid`, `DarknessRuleTests.Invalid_commands_in_the_dark_do_not_wake_the_grue` | |
| AGB-NFR-004 | ✅ | `Program.cs` (`--seed`), `World/DungeonFactory.cs` · Pruebas: `DungeonGenerationTests.Same_seed_produces_the_same_placement`, `BaselineScenarioTests` | `--seed 6` da siempre la misma partida; el recorrido del README cubre los 15 pasos del escenario de referencia. |
| AGB-NFR-005 | ✅ | `README.MD` (sección 2), `.github/workflows/dotnet.yml` | `git clone`, `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet run`. |

## Escenario de demostración de referencia (GDD sección 9)

| Paso | Cubierto en |
|---|---|
| 1–14 | `BaselineScenarioTests.Baseline_demonstration_scenario_ends_in_victory` (comentado paso por paso) y README sección 4 |
| 15 | `BaselineScenarioTests.Quit_in_a_separate_run` |

## Requisitos adicionales (fuera del GDD)

| ID | Status | Evidence | Notes |
|---|---|---|---|
| EXT-001 | ✅ | `World/DungeonFactory.cs` · `DungeonGenerationTests.Lamp_is_always_placed_in_a_lit_room`, `Every_random_dungeon_can_be_won`, `Different_seeds_produce_different_placements` | Objetos en posiciones aleatorias; la lámpara siempre en una sala iluminada y toda partida se puede ganar. |
| EXT-002 | ✅ | `World/TileMap.cs`, `World/TileMapRenderer.cs`, `Data/dungeon-map.txt`, `Program.cs` · `MapTests`, `TileMapTests` | **BONO:** comando `MAP` (plano completo) y mapa automático alrededor del jugador al cambiar de sala. |
| EXT-003 | ✅ | `Core/Story.cs`, `World/Room.cs` · `BaselineScenarioTests` | Historia, finales y descripciones de salas en español; los comandos siguen en inglés. |
| EXT-004 | ✅ | `Core/CommandParser.cs` · `CommandParserTests` | Comando `HELP` y atajos (`N`, `I`, `PULL`, `GET`…). |
| EXT-005 | ✅ | `OopDesignTests` | Correcciones del profesor al diseño: interfaces coherentes con sus implementaciones. |
