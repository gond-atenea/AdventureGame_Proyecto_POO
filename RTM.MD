# Requirement Traceability Matrix (RTM)

Cada requisito del juego se conecta con la clase/método que lo implementa y las pruebas que lo verifican.
Todas las pruebas están en `tests/AdventureGame.Tests/`.

> **Nota:** los identificadores `REQ-xx` son propios de este proyecto. Si el GDD numera sus requisitos,
> agrega esa referencia en la columna **GDD**.

| ID | GDD | Requisito | Implementación | Pruebas | Estado |
|---|---|---|---|---|---|
| REQ-01 | | Los comandos de texto se interpretan sin distinguir mayúsculas (verbo + objeto; atajos N/S/E/W) | `CommandParser.Parse` | `CommandParserTests` | ✅ |
| REQ-02 | | Un comando inválido o mal formado se rechaza con un mensaje y no cambia el juego | `CommandParser.Parse`, `Game.ProcessCommand` (paso 2) | `CommandParserTests.Malformed_commands_are_invalid`, `DarknessRuleTests.Invalid_commands_in_the_dark_do_not_wake_the_grue` | ✅ |
| REQ-03 | | El calabozo es un conjunto de salas conectadas en ambos sentidos | `Dungeon.ConnectRooms`, `DungeonFactory.Create` | `DungeonGenerationTests.All_rooms_are_connected_as_one_dungeon`, `Every_exit_has_a_matching_way_back`, `MovementTests.Rooms_are_connected_in_both_directions` | ✅ |
| REQ-04 | | `GO` mueve al jugador por una salida disponible; si no hay salida, falla | `Game.HandleGo`, `Room.GetExit`, `Player.MoveTo` | `MovementTests` | ✅ |
| REQ-05 | | `LOOK` describe la sala: objetos, objetos fijos, criaturas visibles y salidas | `Room.Describe` | `MovementTests.Go_through_an_open_exit_moves_the_player`, `LeverTests.Hidden_passage_is_not_available_before_pulling_the_lever` | ✅ |
| REQ-06 | | `TAKE` mueve un objeto de la sala al inventario; nunca está en los dos lugares | `Game.HandleTake`, `Player.TakeItem` | `InventoryTests.Take_moves_the_item_from_the_room_to_the_inventory`, `Take_an_item_twice_fails_the_second_time` | ✅ |
| REQ-07 | | `DROP` mueve un objeto del inventario a la sala actual | `Game.HandleDrop`, `Player.DropItem` | `InventoryTests.Drop_moves_the_item_from_the_inventory_to_the_room`, `Drop_an_item_not_carried_fails` | ✅ |
| REQ-08 | | `INVENTORY` lista los objetos que lleva el jugador | `Inventory.Describe` | `InventoryTests.Inventory_lists_carried_items` | ✅ |
| REQ-09 | | Los objetos fijos (palanca, puerta, cofre) no se pueden recoger | `Game.HandleTake` | `InventoryTests.Fixed_objects_cannot_be_taken` | ✅ |
| REQ-10 | | `USE LAMP` enciende y apaga la lámpara | `Lamp.Use` | `ItemTests.Lamp_toggles_on_and_off` | ✅ |
| REQ-11 | | Una lámpara encendida ilumina la sala donde está, en el inventario **o en el suelo** | `Room.IsIlluminatedFor`, `Room.HasLightSourceOnFloor`, `Inventory.HasActiveLight` | `LightingTests` | ✅ |
| REQ-12 | | Una sala oscura sin luz solo informa que está oscura | `Room.Describe` | `LightingTests.Dark_room_without_light_is_not_illuminated`, `DarknessRuleTests` | ✅ |
| REQ-13 | | En la oscuridad solo son seguros: volver a la sala anterior, encender la lámpara que se lleva, `HELP` y `QUIT` | `Game.IsUnsafeInDarkness`, `Game.IsWayBack` | `DarknessRuleTests.Going_back_to_the_previous_room_is_safe`, `Lighting_a_carried_lamp_is_safe_and_lights_the_room`, `Quit_and_help_are_safe_in_the_dark` | ✅ |
| REQ-14 | | Una acción válida en la oscuridad despierta al Grue **aunque no pueda completarse** | `Game.ProcessCommand` (paso 3), `Game.ApplyDarknessDanger`, `Grue.ReactToUnsafeAction` | `DarknessRuleTests.Well_formed_actions_in_the_dark_are_fatal_even_if_they_could_not_succeed`, `Using_a_lamp_that_is_not_carried_is_fatal` | ✅ |
| REQ-15 | | La regla se revisa al inicio de cada comando: apagar o soltar la lámpara no causa derrota inmediata | `Game.ProcessCommand` | `DarknessRuleTests.Turning_the_lamp_off_in_the_dark_completes_and_the_danger_starts_on_the_next_command`, `Dropping_a_lit_lamp_in_the_dark_is_never_dangerous_because_it_keeps_lighting_the_room` | ✅ |
| REQ-16 | | Entrar a una sala oscura (con o sin lámpara) no causa derrota | `Game.HandleGo` | `DarknessRuleTests.Entering_a_dark_room_with_a_lit_lamp_is_safe`, `InDarkRoom` (helper) | ✅ |
| REQ-17 | | El goblin protege una salida: el jugador sano queda herido y no pasa | `Goblin.ReactToExitAttempt`, `Player.Wound` | `GoblinTests.Healthy_player_is_wounded_and_does_not_pass`, `Goblin_only_guards_its_own_exit` | ✅ |
| REQ-18 | | El jugador herido que intenta pasar es derrotado por el goblin | `Goblin.ReactToExitAttempt`, `Player.Die` | `GoblinTests.Wounded_player_is_defeated_when_trying_again`, `BaselineScenarioTests.Defeat_by_the_goblin_scenario` | ✅ |
| REQ-19 | | `USE SWORD` deja inactivo al goblin y libera la salida | `Weapon.Use`, `Goblin.ReactToWeapon` | `GoblinTests.Using_the_sword_makes_the_goblin_inactive_and_the_exit_passable`, `ItemTests.Sword_with_no_enemy_does_nothing` | ✅ |
| REQ-20 | | La poción cura al jugador herido y se consume; no se gasta si está sano | `Potion.Use`, `Player.Heal` | `ItemTests.Potion_heals_a_wounded_player_and_is_consumed`, `Potion_is_not_wasted_on_a_healthy_player` | ✅ |
| REQ-21 | | Las llaves no se usan con `USE`; se aplican con `OPEN` y no se consumen | `Key`, `LockableObject.Open`, `Inventory.FindKeyFor` | `ItemTests.Use_key_is_rejected_because_keys_are_not_usable`, `LockAndChestTests.Opening_the_chest_with_the_key_unlocks_it_and_places_the_treasure_in_the_room` | ✅ |
| REQ-22 | | Una puerta cerrada bloquea la salida hasta abrirla (con la llave correcta si está bloqueada) | `Door`, `Exit.CanTraverse`, `Game.HandleGo` | `MovementTests.A_closed_door_blocks_the_exit_until_it_is_opened`, `BaselineScenarioTests` | ✅ |
| REQ-23 | | `INTERACT LEVER` revela un pasaje oculto (una sola vez) | `Lever.Interact`, `Exit.OpenPassage` | `LeverTests` | ✅ |
| REQ-24 | | El cofre empieza bloqueado; abrirlo con su llave coloca el tesoro en la sala; antes no se puede tomar | `TreasureChest.OnOpened`, `LockableObject.Open` | `LockAndChestTests` | ✅ |
| REQ-25 | | Recoger el tesoro gana el juego | `Treasure.OnTaken`, `Game.UpdateState` | `LockAndChestTests.Taking_the_treasure_wins_the_game`, `BaselineScenarioTests.Baseline_demonstration_scenario_ends_in_victory` | ✅ |
| REQ-26 | | La partida termina en Won, Defeated o Quit; después se ignoran los comandos | `GameState`, `Game.ProcessCommand`, `Game.EndMessage` | `DarknessRuleTests.Commands_are_ignored_after_the_game_is_over`, `Quit_and_help_are_safe_in_the_dark` | ✅ |
| REQ-27 | | Los objetos se colocan al azar; la misma semilla produce el mismo calabozo | `DungeonFactory.Create`, `Program.ParseSeed` | `DungeonGenerationTests.Same_seed_produces_the_same_placement`, `Different_seeds_produce_different_placements`, `Every_item_appears_exactly_once` | ✅ |
| REQ-28 | | La lámpara siempre aparece en una sala iluminada | `DungeonFactory.Create` | `DungeonGenerationTests.Lamp_is_always_placed_in_a_lit_room` | ✅ |
| REQ-29 | | Todo calabozo generado se puede ganar | `DungeonFactory.Create` (zonas permitidas) | `DungeonGenerationTests.Every_random_dungeon_can_be_won` (300 semillas) | ✅ |
| REQ-30 | | Clases abstractas, herencia e interfaces coinciden con el diseño | `Model/`, `Interfaces/` | `OopDesignTests` | ✅ |
| REQ-31 | | **BONO:** `MAP` muestra las salas exploradas, la actual y las vecinas conocidas | `Game.RenderMap`, `TileMapRenderer.Render` | `MapTests.Map_shows_the_player_the_current_room_and_the_dungeon_exit`, `Map_command_shows_the_whole_dungeon_from_the_start`, `Map_command_does_not_change_the_game` | ✅ |
| REQ-33 | | **BONO:** el mapa se muestra automáticamente al cambiar de sala | `Program.Main`, `Program.ShowMap` | Verificación manual (demo video) | ✅ |
| REQ-34 | | **BONO:** el mapa muestra objetos, criaturas, puertas cerradas, salud e inventario; no revela salas oscuras no iluminadas ni al Grue | `GameObject.MapTile`, `GameObject.MapSymbol`, `Player.LookAround`, `Player.HasSeen`, `TileMapRenderer.Render` | `MapTests.Map_shows_items_and_creatures_of_rooms_seen_with_light`, `Map_symbols_update_when_things_change`, `Map_does_not_reveal_the_contents_of_a_dark_room_until_it_is_lit`, `Closed_door_is_drawn_and_disappears_when_opened`, `The_grue_has_no_map_symbol` | ✅ |
| REQ-35 | | **BONO:** el mapa se dibuja sobre un plano de cuadros (`0` piso, `1` pared, `2` entrada) con niebla de exploración; sus salas y pasillos coinciden con las salidas del juego y el pasaje oculto no se ve hasta accionar la palanca | `TileMap.Parse`, `TileMap.LoadDefault`, `Room.Area`, `TileMapRenderer.Layout`, `Data/dungeon-map.txt` | `TileMapTests`, `MapTests.Map_shows_the_player_the_current_room_and_the_dungeon_exit`, `Automatic_map_is_a_window_around_the_player`, `Map_command_shows_the_whole_dungeon_from_the_start`, `Hidden_passage_looks_like_a_wall_on_the_full_map_until_the_lever_is_pulled`, `Dungeons_without_a_tile_map_use_the_simple_grid_map` | ✅ |
| REQ-32 | | Escenario de demostración completo de principio a fin | Todo el juego | `BaselineScenarioTests` | ✅ |
