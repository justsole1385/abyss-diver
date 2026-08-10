# Abyss Diver — handoff de estado real

> Inspección: 2026-08-09. Este documento describe lo encontrado en los assets y escenas actuales, no el diseño deseado. Salvo indicación contraria, los nombres son exactos.

## 1. Estado actual

- Escenas existentes: `MenuPrincipal`, `SeleccionNiveles`, `NivelBase`, `Nivel1_Xavier`, `Nivel2_Justin`. Todas están habilitadas en **Scenes in Build**, en ese orden; `MenuPrincipal` es índice 0.
- La ruta real del logo es `Assets/Art/UI/abyssdiver_logo.png` (minúsculas), no `AbyssDiver_Logo.png`.
- Nivel2 es el nivel integrado con HUD, estados de fin y WelcomePanel. Nivel1 existe como escena jugable, pero su YAML no contiene `GameStateManager`, `ScoreManager`, `HudController`, `ExitDoor` ni esos paneles; no asumir paridad con Nivel2.
- `MeleeEnemy.cs` **no existe** actualmente. Tampoco existe `Nivel3_Boss`.
- El proyecto usa URP 2D, Tilemaps, uGUI + TextMeshPro para pantallas nuevas, y `UnityEngine.UI.Text` para SCORE/MINERALS del HUD existente.

## 2. Arquitectura

### Singletons y estado

- `ScoreManager.Instance`: singleton por escena; mantiene `CurrentScore` y `MineralsCollected`; emite `OnScoreChanged(int)` y `OnMineralsChanged(int)`. No llama `DontDestroyOnLoad`.
- `OxygenController.Instance`: singleton por escena; drena oxígeno y emite `OnOxygenChanged(float,float)` y `OnOxygenDepleted`. Tampoco persiste entre escenas.
- `HighScoreManager`: clase `static`, no `MonoBehaviour` ni singleton de escena. Persiste en `PlayerPrefs` con la clave `AbyssDiver_HighScore` y usa `PlayerPrefs.Save()` al superar el récord.
- `GameStateManager`, `PlayerHealth`, `HudController`, `ExitDoor`, `EnemyBase`, controladores de menú y spawners **no son singletons**. Mantenerlos así; no crear managers/globales para responsabilidades locales.

### Eventos y acoplamientos importantes

- `MineralCollectible` -> `ScoreManager.AddScore/AddMineral`.
- `ExitDoor` escucha `ScoreManager.OnMineralsChanged`, desbloquea con su `requiredMinerals` y emite `OnVictoryTriggered` al entrar el jugador.
- `GameStateManager` escucha `OxygenController.OnOxygenDepleted`, `PlayerHealth.OnPlayerDeath` y `ExitDoor.OnVictoryTriggered`; muestra el panel correspondiente, actualiza High Score y pausa con `Time.timeScale = 0`.
- `HudController` solo escucha oxígeno, vidas y score; no controla gameplay.
- `EnemyBase.OnEnemyDefeated` es el punto de extensión para una victoria de boss sin alterar `ExitDoor`.

## 3. Escenas y navegación

Flujo implementado:

`MenuPrincipal` -> `SeleccionNiveles` -> `Nivel1_Xavier` / `Nivel2_Justin` -> (en Nivel2) `WelcomePanel` -> gameplay -> `VictoryPanel` / `GameOverPanel` -> reintentar / niveles / menú.

- `MainMenuController.PlayGame()` carga `SeleccionNiveles`; `QuitGame()` detiene Play Mode en Editor y hace `Application.Quit()` en build.
- `LevelSelectController` tiene `LoadLevel1()` -> `Nivel1_Xavier`, `LoadLevel2()` -> `Nivel2_Justin`, `BackToMenu()` -> `MenuPrincipal`.
- `EndScreenController.RestartLevel()` recarga índice activo; `GoToLevelSelect()` carga `SeleccionNiveles`; `GoToMainMenu()` carga `MenuPrincipal` y restablece escala de tiempo.
- `MenuPrincipal`: raíz `MenuPrincipal`, `Main Camera`, `Canvas`, `EventSystem`, `MusicPlayer`. Canvas contiene `StaticBackground`, `Logo`, `PlayButton`, `ExitButton`.
- `SeleccionNiveles`: `Canvas`, `EventSystem`, `LevelSelectController`, `Background`, `Logo`, `TitleText`, `Level1Button`, `Level2Button`, `BackButton`. No contiene `MusicPlayer`: comparte el del menú en runtime.

## 4. Player y HUD

- Prefab: `Assets/Prefabs/Prefab_Player.prefab`; layer física **Player (6)**; incluye `Rigidbody2D`, `CapsuleCollider2D`, `Animator`, `PlayerController`, `PlayerAnimationController`, `OxygenController`, `PlayerHealth` y un hijo `PlayerShooter` / `ProjectileSpawn`.
- `PlayerController`: WASD/ejes `Horizontal`/`Vertical`; mueve Rigidbody2D con `MovePosition`.
- `PlayerAnimationController`: parámetros `IsMoving`, `Horizontal`, `Vertical`; cambia flip X y orientación/tamaño del CapsuleCollider2D.
- `PlayerHealth`: vidas, daño, invulnerabilidad visual y eventos `OnDamageTaken`, `OnLivesChanged`, `OnPlayerDeath`.
- `OxygenController`: valores por defecto 100 máximo / drenaje 5 s⁻¹; `OxygenPickup` suma oxígeno. `LevelConfig`/`LevelObjectSpawner` existen, pero no hay evidencia YAML de que Nivel2 los use.
- HUD reusable: `Assets/Prefabs/Prefab_HUD.prefab`; contiene `LivesPanel`, `OxygenPanel`, `ScorePanel`, `ScoreText`, `MineralsText`, tres corazones y `HudController`. El HUD usa texto UI legacy para score/minerals. En Nivel2 debe quedar un único `ScorePanel` visual.

### Disparo del jugador — YA IMPLEMENTADO

- Tecla `E`; `PlayerShooter` tiene cooldown 0.4 y conserva dirección horizontal (inicia hacia derecha).
- Instancia `Assets/Prefabs/PlayerProjectile.prefab`, layer **PlayerProjectile (11)**, trigger + `Rigidbody2D` + `PlayerProjectile`.
- `PlayerProjectile.Launch(Vector2)` mueve horizontalmente; al trigger busca `EnemyBase` en collider o padre y llama `TakeDamage(1)`. Se destruye al golpear enemigo, entorno configurado o tras 3 s.
- `Projectile.prefab` (layer **EnemyProjectile (10)**) es otro sistema: `EnemyProjectile` + `DamageSource`; no mezclarlo con `PlayerProjectile`.
- No hay animación de disparo del jugador. Al cambiar el prefab no romper la referencia `projectilePrefab` ni `ProjectileSpawn` de `PlayerShooter`.

## 5. Enemigos y combate

- `EnemyBase`: base de vida, `TakeDamage(int=1)`, `IsDefeated`, `OnEnemyDefeated`; `TryMarkDefeated()` garantiza una sola notificación. Defeat por defecto destruye inmediatamente.
- `Jellyfish.prefab`: layer **Enemies (8)**; `JellyfishPatrol` patrulla/balancea, sin detección; el daño por contacto lo aplica `DamageSource`.
- `KamikazeFish.prefab`: `KamikazeEnemy : EnemyBase`, vida 1; persigue y explota una sola vez mediante `OverlapCircleAll` sobre layer Player, con animación Death antes de destruirse.
- `Triton.prefab`: layer Enemies, collider trigger, `ShootingEnemy : EnemyBase`, `maxHealth: 5`, hijo `ProjectileSpawn`, usa `Projectile.prefab` enemigo.
- `ShootingEnemy`: detección, cooldown, disparo y flip existentes; una vez derrotado corta Update, velocidad, colliders y proyectiles futuros.

### Triton — YA IMPLEMENTADO

- Prefab usa `Assets/Animations/Triton.controller` (no `Triton_Controller.controller`, que también existe como asset separado).
- Clips existentes: `Triton_Idle.anim`, `Triton_Shoot.anim`, `Triton_Hurt.anim`, `Triton_Death.anim`.
- Parámetros Animator: triggers `Shoot`, `Hurt`, `Death`; estados `Idle`, `Shoot`, `Hurt`, `Death`.
- `ShootingEnemy.TakeDamage()` muestra Hurt solo en impactos no letales. `Defeat()` usa `TryMarkDefeated`, desactiva colliders, dispara Death y destruye tras `deathDuration` (0.6 s).
- Mantener PPU homogéneo entre sprites de Triton; los clips no deben regenerarse sin revisar escala visual.

## 6. Nivel2_Justin y generación controlada

- El mapa es fijo/artesanal: `Grid`, `Ground`, `Obstacles`, `Decoration` y Tilemaps; no es procedural.
- `ParallaxBackground` tiene capas con `ParallaxController`; `Main Camera` usa `CameraFollow` y un `AudioListener`.
- `LevelZones` organiza macrozonas: `Zone01_Intro`, `Zone02_Passage`, `Zone03_Fork` con `UpperRoute`/`LowerRoute`, `Zone04_Danger`, `Zone05_Exit`.
- `Level2Spawner` usa `Level2ObjectSpawner`: selecciona aleatoriamente cantidades/prefabs **dentro de SpawnPoints fijos por grupo**, y evita repetir un punto durante la pasada. No convertirlo en generación de mapa.
- Los grupos encontrados incluyen medusas en 01/02/05; Triton, kamikaze y medusas en rutas Upper/Lower y Zone04. Minerales y oxígeno también parten de puntos fijos por zona.
- Hay `ExitDoor`, `MusicPlayer` (`nivel2_bgm.mp3`, loop activo observado), `ScoreManager`, jugador, HUD y `GameStateManager`.
- **Discrepancias a resolver antes de balancear:** la intención documentada era 7 minerales y 2 vidas; el HUD tiene meta 7, pero `ExitDoor.requiredMinerals` tiene default de código 5 y no aparece override de escena; `Nivel2_Justin` serializa `PlayerHealth.maxLives: 3`. Verificar en Inspector/runtime antes de asumir 7/2.

## 7. UI, Welcome y end screens

- En `Nivel2_Justin/Canvas`: `HUD`, `WelcomePanel` activo, `VictoryPanel` inactivo y `GameOverPanel` inactivo.
- `WelcomePanelController.Start()` pausa si el panel está visible; `StartGame()` restaura `Time.timeScale` y desactiva el panel. `StartButton` apunta a ese método.
- Welcome incluye `LogoImage`, `LevelText`, `ObjectiveText`, `ControlsText`, `StartButton`; el logo mantiene aspect ratio.
- Victory/GameOver contienen `TitleText`, `ScoreText`, `HighScoreText`, `RestartButton`, `LevelSelectButton`, `MainMenuButton` y `EndScreenController` para sus botones.
- `EndScreenView` se ejecuta al habilitarse y asigna `SCORE: X` / `HIGH SCORE: Y` desde `ScoreManager`/`HighScoreManager`.
- Fuente TMP funcional usada en estas pantallas: `Assets/Fonts/PressStart2P-Regular Fixed SDF.asset`. Existe también `PressStart2P-Regular SDF.asset`; no sustituir sin comprobar atlas/material, pues fue causa previa de texto invisible.

## 8. Audio

- `MenuPrincipal/MusicPlayer`: `menu_bgm.mp3` y componente `MenuMusicPersistence`.
- `MenuMusicPersistence` aplica `DontDestroyOnLoad` solo entre `MenuPrincipal` y `SeleccionNiveles`, evita duplicados y al entrar a cualquier otra escena detiene/desactiva/destruye el BGM de menú.
- `Nivel1_Xavier/MusicPlayer`: `nivel1_bgm.mp3`; `Nivel2_Justin/MusicPlayer`: `nivel2_bgm.mp3`.
- No hay `AudioManager`. Conservar este patrón simple; no introducir uno salvo una necesidad transversal real.

## 9. Layers y Physics 2D

Layers definidas: Default(0), Water(4), UI(5), Player(6), Environment(7), Enemies(8), Collectibles(9), EnemyProjectile(10), PlayerProjectile(11). Sorting layers: Background, Environment, Collectibles, Enemies, Player, Effects, UI, Default.

- La Collision Matrix está configurada en `ProjectSettings/Physics2DSettings.asset` como bitmask serializado; revisar en **Project Settings > Physics 2D** antes de cambiar capas. No se documenta como matriz legible en este handoff para evitar inferencias erróneas.
- Reglas críticas: PlayerProjectile debe detectar Enemies y Environment; EnemyProjectile/`DamageSource` debe poder alcanzar Player y entorno según LayerMask del prefab; los enemigos/pickups usan triggers.

## 10. Prefabs importantes

- `Prefab_Player.prefab`, `PlayerProjectile.prefab`, `Projectile.prefab` (enemigo).
- `Triton.prefab`, `Jellyfish.prefab`, `KamikazeFish.prefab`.
- `ExitDoor.prefab`, `Prefab_HUD.prefab`.
- `Prefab_MineralAmber.prefab`, `Prefab_MineralRare.prefab`, `Prefab_OxygenTank.prefab`.

## Plan recomendado para Nivel3_Boss

### Escena y navegación — PLAN

- Crear posteriormente `Assets/Scenes/Nivel3_Boss.unity` y añadirla a Scenes in Build.
- Añadir `Level3Button` / texto `NIVEL 3 / BOSS` a `SeleccionNiveles`; extender **el mismo** `LevelSelectController` con una carga a `Nivel3_Boss`. No crear otro flujo de navegación.

### Jugador, UI y audio — PLAN

- Reutilizar exactamente `Prefab_Player`, `PlayerShooter`, `PlayerProjectile`, HUD, `PlayerHealth` y, si la arena conserva recurso temporal, `OxygenController`.
- Reutilizar Welcome/Victory/GameOver/`EndScreenController`; Welcome debe decir derrota al boss, WASD y E.
- Crear un `MusicPlayer` local de Nivel3 con BGM propio: 2D, Play On Awake, loop, más intenso que Nivel1/2. No reutilizar menú ni crear AudioManager.

### Boss — PLAN (basado en estado real)

- Recursos disponibles con Idle/Attack/Hurt/Death están en `Assets/Art/Enemies/Fish/`. No hay recurso/código nombrado Boss.
- `MeleeEnemy.cs` solicitado por el plan **no existe**: antes de crear un `BossController`, buscar si se añade en otra rama o evaluar extender `EnemyBase` con el cambio mínimo.
- El boss debe derivar de `EnemyBase`; reutilizar `maxHealth`, `TakeDamage`, `TryMarkDefeated` y `OnEnemyDefeated`. `PlayerProjectile` ya funcionará si hay `EnemyBase` en el objeto/padre.
- Animator mínimo: Idle, Attack, Hurt, Death; Hurt para no letales, Death para letal y destrucción solo al terminar. No duplicar sistema de vida/proyectiles.
- **Riesgo de assets:** Fish/Idle, Hurt y Death están importados a 100 PPU, Attack a 32 y Walk a 16; normalizar PPU/slicing/escala antes de crear clips para evitar tamaños inconsistentes.

### Arena y victoria — PLAN

- Arena artesanal pequeña, una sala, equivalente conceptual a Zone01 + Zone05 de Nivel2: movimiento horizontal/vertical, sin fork, sin recorrido largo, geometría simple, tiles existentes y cámara limitada con `CameraFollow`.
- No usar generación procedural ni `Level2ObjectSpawner` salvo motivo concreto.
- Recomendación de victoria: **sin `ExitDoor`**. Suscribirse de manera aislada al `OnEnemyDefeated` del boss y activar victoria por esa condición. Es más fiel al objetivo y no modifica `ExitDoor` ni niveles actuales.
- Alternativa secundaria si esa integración fuese desproporcionada: objetivo específico de 1 mineral; evitarla si solo simula artificialmente la victoria.
- Evitar ScriptableObjects nuevos, pooling, otro GameStateManager, salud/proyectiles nuevos, AudioManager o FSM compleja sin una necesidad demostrable.

## 12. Archivos probables para implementar Nivel3 (PLAN)

1. `Assets/Scenes/Nivel3_Boss.unity` y Build Settings.
2. `Assets/Scripts/UI/LevelSelectController.cs` + `Assets/Scenes/SeleccionNiveles.unity`.
3. Prefab de boss nuevo o extensión mínima de `EnemyBase`; Animator y clips de boss.
4. Integración aislada de victoria del nivel con `EnemyBase.OnEnemyDefeated` (preferible sin modificar `ExitDoor`).
5. Nuevo AudioClip BGM y `MusicPlayer` local.

## 13. Sistemas que no deberían tocarse para Nivel3

- `PlayerShooter`, `PlayerProjectile`, daño base del proyectil y layers PlayerProjectile/EnemyProjectile.
- `ScoreManager`, `HighScoreManager`, `GameStateManager` global de Nivel2 y `ExitDoor` de Nivel1/Nivel2, salvo que una integración aislada verificable lo exija.
- `Level2ObjectSpawner`, `LevelZones`, tilemaps/balance de Nivel2, navegación existente más allá de añadir el tercer botón.
- HUD y `EndScreenController` existentes: reutilizar, no duplicar.

## 14. Checklist recomendado de Nivel3 (PLAN)

1. Confirmar que no llegó `MeleeEnemy.cs` desde otra rama y revisar sprites Fish/PPU/slicing.
2. Crear escena/arena artesanal y límites de cámara.
3. Instanciar `Prefab_Player`, HUD, GameState/UI existentes y BGM local.
4. Crear boss sobre `EnemyBase`; fijar Animator Idle/Attack/Hurt/Death y comprobar daño con PlayerProjectile.
5. Conectar `OnEnemyDefeated` a victoria aislada; no usar ExitDoor salvo decisión explícita.
6. Añadir botón NIVEL 3 / BOSS, método en `LevelSelectController` y Build Settings.
7. Probar rutas menú -> selección -> Nivel3, derrota, victoria, reintento, volver a menú; revisar audio y consola.

## 15. Riesgos / verificaciones manuales

- Corregir o confirmar la contradicción Nivel2: HUD=7, `ExitDoor` default=5, `maxLives` serializado=3 vs objetivo citado de 2.
- Comprobar en Play Mode suscripciones de `HudController`: registra error si `ScoreManager.Instance`/`OxygenController.Instance` no existen a tiempo.
- Confirmar que Time.timeScale vuelve a 1 al abandonar end screens y WelcomePanel.
- Validar transiciones de Animator del Triton y duración real de Death frente a `deathDuration=0.6`.
- Confirmar matriz de colisiones en Inspector tras cualquier cambio de layer; el YAML usa bitmask no legible de forma segura.
- La inspección por Unity MCP se interrumpió durante esta sesión; los hallazgos posteriores proceden de YAML/scripts en modo solo lectura. Revalidar en Editor antes de una modificación amplia.

## 16. Git / pendientes

- `git status` no pudo consultarse: Git marca el directorio como *dubious ownership* para el usuario de automatización. No se infiere estado limpio/sucio.
- Pendientes evidentes: alinear requisitos reales de Nivel2 (meta/vidas), decidir continuidad de Nivel1 con el flujo UI y planificar Nivel3 conforme a la sección anterior.
