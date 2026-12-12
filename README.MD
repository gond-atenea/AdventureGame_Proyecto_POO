# Adventure Game — COMP2400 Capstone: *La mazmorra del rey Aldric*

Juego de aventura de texto en consola (C# / .NET 8). El jugador explora un calabozo de salas
conectadas, recoge objetos, enfrenta a un goblin, evita al Grue en la oscuridad, abre puertas y un
cofre con llaves, y gana al recoger el tesoro.

**Historia:** hace cien años, el rey Aldric de Valdoria escondió su tesoro en lo más profundo de su
fortaleza. Elena, aprendiz de cartógrafa, encuentra un plano antiguo y una nota del rey, y baja a la
mazmorra. La reja de la entrada se cierra tras ella: la única salida es encontrar el tesoro.
La historia, las descripciones de las salas y los finales están en español; **los comandos se
escriben en inglés** (cada objeto muestra entre paréntesis la palabra que hay que usar, por ejemplo
`una espada corta (SWORD)`). Los textos de la historia están en `src/AdventureGame/Core/Story.cs`.

**Autora:** Gabriela C. Díaz Rivera — COMP2400 Object Oriented Programming — Prof. Henry Bruckman

---

## 1. Requisitos

| Herramienta | Versión | Comprobar con |
|---|---|---|
| .NET SDK | 8.0 o superior | `dotnet --version` |
| Git | cualquiera | `git --version` |

## 2. Clonar, restaurar, compilar, probar y ejecutar

```bash
git clone https://github.com/gond-atenea/AdventureGame_Proyecto_POO.git
cd AdventureGame_Proyecto_POO
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

Para jugar siempre el mismo calabozo (útil para el video demo), pasa una semilla:

```bash
dotnet run --project src/AdventureGame -- --seed 6
```

Sin `--seed`, los objetos se colocan al azar y el juego muestra la semilla usada al inicio.

## 3. Cómo jugar

| Comando | Qué hace |
|---|---|
| `GO NORTH` / `N`, `S`, `E`, `W` | Moverse por una salida |
| `LOOK` | Describir la sala |
| `TAKE <objeto>` / `DROP <objeto>` | Recoger / soltar |
| `USE <objeto>` | Usar la lámpara, la poción o la espada |
| `OPEN <cosa>` | Abrir puertas y cofres (las llaves se usan solas) |
| `INTERACT <cosa>` (o `PULL`) | Accionar la palanca |
| `INVENTORY` / `I` | Ver lo que llevas |
| `MAP` | **(Bono)** Mapa de las salas exploradas (también aparece solo cada vez que te mueves) |
| `HELP` / `QUIT` | Ayuda / salir |

Los comandos no distinguen mayúsculas de minúsculas.

### El mapa

El calabozo está dibujado en el plano `src/AdventureGame/Data/dungeon-map.txt`
(`0` = piso, `1` = pared, `2` = entrada; 72 × 48 cuadros). Cada cuadro se dibuja con 2 caracteres:

| Se ve | Significa |
|---|---|
| `[]` | pared |
| `  ` (dos espacios) | piso |
| `..` | piso de una sala oscura que todavía no iluminaste |
| `PL` | tú |
| `::` | puerta cerrada |
| `<>` | entrada/salida del calabozo |
| `LA` `SW` `PO` `KE` `CH` `$$` `LV` `GO` | lámpara, espada, poción, llave, cofre, tesoro, palanca, goblin (`go` = derrotado) |

- **Cada vez que cambias de sala** aparece una **ventana** del mapa centrada en ti (31 × 15 cuadros).
- **`MAP`** muestra **el plano completo** del calabozo (144 columnas × 48 filas: maximiza la consola).
  Se ven todas las paredes y pisos, pero los objetos y criaturas solo en salas que ya viste con luz,
  y el pasaje secreto parece pared hasta que accionas la palanca.
- En la ventana automática hay niebla de exploración: solo se ven las salas que visitaste y los
  pasillos que salen de ellas. Una sala oscura sin iluminar no muestra su contenido, el pasaje oculto no aparece hasta accionar
  la palanca y el Grue nunca aparece.

```
Sala: Gran Salón   Salud: Sano   Llevas: LA
          [][][][][][][][][][][]  [][][][][][][][][][]
          []                                        []
          []      []      []        []      []      [][][][][]
[][][][][][]                                        [][]
[]                        SW  PL  GO                [][]  [][]
    [][][][]                                              []
          []      []      []        []      []      []
          [][][][][][][][][][]  [][][][][][][][][][][]
```

### El calabozo

Las salas forman una cuadrícula fija; los objetos recogibles se colocan **al azar** en cada partida,
siempre de forma que el juego se pueda ganar. **La lámpara siempre aparece en una sala iluminada.**

```
                        [Cámara del Tesoro]*        * = sala oscura (hay un Grue)
                                |  pasaje oculto (palanca de la Biblioteca)
   [Catacumbas]*           [Biblioteca]
        |                       |  puerta de hierro (llave de hierro)
   [Sala del Pozo] ------ [Gran Salón] ------ [Cripta]*
                                |        goblin protege el paso al este
                           [Entrada] -------- [Armería]
```

| Objeto | Dónde puede aparecer |
|---|---|
| Lámpara | Entrada, Armería, Gran Salón, Sala del Pozo (solo salas iluminadas) |
| Espada, poción | Cualquier sala antes del goblin y la puerta |
| Llave de hierro (puerta) | Antes de la puerta (puede estar en la Cripta, detrás del goblin) |
| Llave dorada (cofre) | Cualquier sala menos la Cámara del Tesoro |
| Palanca / cofre | Fijos: Biblioteca / Cámara del Tesoro |

### Reglas de oscuridad

1. Un **comando inválido** (mal escrito: `dance`, `go up`, `take`) se rechaza y no tiene consecuencias.
2. En una sala oscura sin luz, una **acción válida** es peligrosa **aunque no se pueda completar**
   (`TAKE SWORD` sin espada, `GO WEST` sin salida): el Grue devora al jugador.
3. Solo son seguras: volver a la sala anterior, `USE LAMP` con la lámpara que llevas, `HELP` y `QUIT`.
4. Una lámpara encendida ilumina la sala donde está, **en el inventario o en el suelo**.
5. La regla se comprueba al inicio de cada comando: apagar la lámpara en la oscuridad se completa
   normalmente y el peligro empieza con el siguiente comando.

## 4. Escenario de demostración (video demo)

Este recorrido cubre los 15 pasos del *Baseline Demonstration Scenario* del GDD (sección 9).
Ejecuta `dotnet run --project src/AdventureGame -- --seed 6`, presiona Enter después de la historia
y escribe los comandos en este orden:

| Paso del GDD | Comandos |
|---|---|
| 1. Iniciar el juego | (la partida empieza en la Entrada) `look` |
| 3. Movimiento inválido | `go west` |
| 2. Moverse por varias salas | `go east`, `go west`, `go north`, `go west` |
| 4. Sala oscura sin luz y volver por donde entraste | `go north` (advertencia de oscuridad), `go south` |
| 5. Lámpara: tomar, encender, explorar, apagar y volver a encender | `take lamp`, `use lamp`, `go north`, `look`, `use lamp`, `use lamp` |
| 6. Tomar, ver y soltar objetos | `take potion`, `inventory`, `go south`, `drop potion`, `look`, `take potion` |
| 7. El goblin te hiere | `go east`, `take sword`, `go east` |
| 8. La poción te cura | `use potion` |
| 9. Derrotar al goblin y pasar | `use sword`, `go east`, `take iron key`, `go west`, `go north` (puerta cerrada), `open door`, `go north` |
| 10. La palanca abre el pasaje | `go north` (no hay pasaje), `interact lever`, `map` (bono) |
| 11. Intentar abrir el cofre sin la llave | `go north`, `take treasure` (sigue en el cofre), `open chest` |
| 12. Conseguir la llave | `go south`, `take golden key`, `go north` |
| 13. Abrir el cofre | `open chest` |
| 14. `TAKE TREASURE` y ganar | `take treasure` |
| 15. Salir en otra partida | vuelve a ejecutar el juego y escribe `quit` |

Derrotas que también puedes mostrar (con la misma semilla):

- **Grue:** `go north`, `go west`, `go north` (sin lámpara), `take potion`.
- **Goblin:** `go north`, `go east`, `go east`.

Este mismo escenario está automatizado en `tests/AdventureGame.Tests/BaselineScenarioTests.cs`.

## 5. Estructura del proyecto

```
AdventureGame.sln
src/AdventureGame/
  Program.cs              Punto de entrada: bucle de consola
  Core/                   Game, CommandParser, Command, CommandType, ActionResult, Direction, GameState,
                          Story (historia y finales en español)
  Interfaces/             IUsable, IOpenable, IInteractable, ILightSource
  Model/                  Clases abstractas: GameObject, Item, InteractiveObject, LockableObject, Creature
  Items/                  Lamp, Key, Potion, Weapon, Treasure
  Objects/                Door, TreasureChest, Lever
  Creatures/              Goblin, Grue
  Characters/             Player, Inventory, HealthState
  Data/dungeon-map.txt    Plano del calabozo (0 piso, 1 pared, 2 entrada), incluido en el programa
  World/                  Room, Exit, Dungeon, DungeonFactory, TileMap, TileMapRenderer (bono: mapa),
                          DungeonMap (mapa simple para calabozos sin plano)
tests/AdventureGame.Tests/  Pruebas xUnit (una clase por área del juego)
RTM.MD                    Matriz de trazabilidad de requisitos
.github/workflows/        Compilación y pruebas automáticas en GitHub Actions
```

## 6. Conceptos de POO en el código

| Concepto | Dónde verlo |
|---|---|
| Encapsulación | `Player` (setters privados; se cambia solo con `MoveTo`, `Wound`, `Heal`, `Die`), `Inventory`, `Room` (listas privadas, solo lectura hacia afuera) |
| Herencia | `GameObject` → `Item` → `Lamp`, `Key`, `Potion`, `Weapon`, `Treasure`; `InteractiveObject` → `LockableObject` → `Door`, `TreasureChest`; `Creature` → `Goblin`, `Grue` |
| Clases abstractas | `GameObject.Describe()` abstracto; `LockableObject.Open()` es un método plantilla que llama al abstracto `OnOpened()` |
| Interfaces | `IUsable` (Lamp, Potion, Weapon), `IOpenable` (LockableObject), `IInteractable` (Lever), `ILightSource` (Lamp) |
| Polimorfismo | `GameObject.MapTile` / `MapSymbol` (cada clase elige cómo se ve en el mapa; el Goblin cambia de `GO` a `go` al ser derrotado), `Game.HandleGo` y `Game.ApplyDarknessDanger` recorren `Creature` sin saber su tipo; `Weapon.Use` llama a `ReactToWeapon`; `Game.HandleUse` llama a `IUsable.Use` sin saber si es lámpara, poción o espada |

## 7. Ciclo de vida de un comando

```
Program.Main
  └─ Console.ReadLine()
  └─ Game.ProcessCommand(texto)
       1. CommandParser.Parse(texto)            -> Command (o inválido)
       2. Validar: comando inválido -> ActionResult.Fail (fin)
       3. Room.IsIlluminatedFor(player) + IsUnsafeInDarkness(command)
             -> Creature.ReactToUnsafeAction (Grue)
       4. Execute(command) -> HandleGo / HandleTake / HandleUse / HandleOpen ...
       5. UpdateState()  (¿murió? ¿tiene el tesoro?)
  └─ Console.WriteLine(result.Message)
  └─ vuelve al bucle mientras game.IsOver == false
```

Ejemplos buenos para el video del código:

- **`GO EAST` frente al goblin:** `Game.HandleGo` → `Room.GetExit` → `Goblin.ReactToExitAttempt` →
  `Player.Wound` → `ActionResult.Fail` → `Program`.
- **`OPEN CHEST`:** `Game.HandleOpen` → `IOpenable.Open` (`LockableObject.Open`) →
  `Inventory.FindKeyFor` → `Key.Unlocks` → `TreasureChest.OnOpened` → `Room.AddItem(treasure)`.

## 8. Cambios respecto al diseño original (retroalimentación del profesor)

1. **Iluminación:** `Room.IsIlluminatedFor()` revisa también las fuentes de luz en el suelo
   (`Room.HasLightSourceOnFloor()`). Pruebas: `LightingTests`.
2. **Reglas de oscuridad:** `Game.ProcessCommand` separa *comando inválido* (paso 2, sin consecuencias)
   de *acción reconocida que no puede completarse* (paso 3, despierta al Grue). Pruebas: `DarknessRuleTests`.
3. **Consistencia de interfaces:** cada interfaz declara exactamente las operaciones que implementan sus
   clases (`IOpenable` = `Open` + `IsOpen`, etc.). Pruebas: `OopDesignTests`.

> **Nota sobre el GDD v2026.10.14.** Los puntos 1 y 2 siguen la retroalimentación del profesor, que en
> esto difiere del texto del GDD: según AGB-FR-007, la lámpara solo ilumina mientras el jugador la lleva,
> y según AGB-FR-006, los *invalid targets* no despiertan al Grue. Las dos diferencias están señaladas
> con ⚠️ en `RTM.MD`. El escenario de demostración (sección 4) no depende de ellas: es válido con
> cualquiera de las dos reglas.
