# Abyss Diver

**Abyss Diver** es un videojuego 2D para un jugador desarrollado en **Unity**, ambientado en un entorno submarino. El jugador controla a un buzo que debe explorar distintos niveles, recolectar minerales, administrar su oxígeno, evitar o combatir enemigos y cumplir el objetivo correspondiente de cada escenario.

El proyecto fue desarrollado como aplicación práctica de programación orientada a objetos, físicas 2D, animaciones, generación de objetos, manejo de eventos, estados de juego, interfaces y audio dentro de Unity.

---

## Integrantes

### Justin

Responsable principalmente de:

- Nivel 2.
- Diseño y construcción del escenario del Nivel 2.
- Sistema de generación controlada de objetos del Nivel 2.
- Panel de bienvenida.
- Panel de victoria.
- Panel de Game Over.
- HUD e integración de puntuación, minerales, vidas y oxígeno.
- Música de fondo.
- Enemigos.
- Integración y balance de enemigos en el Nivel 2.
- Fondos y sistema visual/parallax.
- Integración general de los estados de juego.

### Xavier

Responsable principalmente de:

- Nivel 1.
- Nivel 3 / Boss.
- Diseño e implementación del combate contra el jefe.
- Mecánicas principales del jugador.
- Movimiento del jugador.
- Sistema de disparo.
- Interacción del jugador con enemigos.
- Efectos de sonido.
- Sonidos de daño.
- Sonidos de recolección.
- Sonidos de victoria y derrota.
- Integración de animaciones y comportamiento del boss.

---

# Descripción del juego

El jugador controla a un buzo dentro de diferentes zonas submarinas.

Durante la partida debe:

- desplazarse horizontal y verticalmente;
- administrar su oxígeno;
- evitar o combatir enemigos;
- recolectar minerales;
- recuperar oxígeno mediante tanques;
- acumular puntuación;
- conservar sus vidas;
- completar el objetivo correspondiente a cada nivel.

El juego cuenta con **tres niveles**, cada uno con una dificultad y estructura diferente.

---

# Controles

| Acción | Tecla |
|---|---|
| Mover hacia arriba | `W` |
| Mover hacia abajo | `S` |
| Mover hacia la izquierda | `A` |
| Mover hacia la derecha | `D` |
| Disparar | `E` |

---

# Niveles

## Nivel 1

Nivel introductorio encargado de presentar las mecánicas principales del juego.

Permite familiarizarse con:

- movimiento;
- exploración;
- recolección;
- oxígeno;
- enemigos;
- sistema de vidas;
- condición de victoria.

---

## Nivel 2

Nivel de mayor dificultad y exploración.

Incluye:

- una mayor cantidad de enemigos;
- mayor cantidad de minerales;
- diferentes tipos de amenazas;
- distintas rutas dentro del escenario;
- generación variable de objetos;
- gestión más importante del oxígeno;
- enemigos con diferentes comportamientos;
- necesidad de explorar para completar el objetivo.

El diseño evita que el nivel pueda completarse simplemente avanzando directamente hacia la salida.

### Generación de objetos

El mapa utiliza una geometría fija construida mediante Tilemaps.

Sin embargo, diferentes elementos se generan dinámicamente al comenzar la partida utilizando grupos de **SpawnPoints** previamente distribuidos por el escenario.

El sistema puede variar:

- enemigos;
- minerales;
- tanques de oxígeno;
- posiciones utilizadas.

De esta forma, distintas partidas pueden presentar pequeñas variaciones sin generar proceduralmente toda la geometría del mapa.

---

## Nivel 3 — Boss

El tercer nivel cambia el objetivo tradicional de exploración por un combate contra un jefe.

Características principales:

- arena cerrada;
- boss con mayor cantidad de vida;
- mayor alcance de ataque;
- combate basado en movimiento y disparos;
- tanque de oxígeno disponible durante el enfrentamiento;
- música propia;
- animaciones de ataque, daño y muerte.

En este nivel no se utilizan minerales ni una puerta de salida como condición de victoria.

La victoria ocurre directamente mediante:

```text
Boss derrotado
      ↓
EnemyBase.OnEnemyDefeated
      ↓
Victoria
      ↓
VictoryPanel
```

---

# Jugador

El jugador utiliza un personaje 2D con movimiento libre horizontal y vertical.

Entre sus principales sistemas se encuentran:

- `PlayerController`
- `PlayerAnimationController`
- `PlayerHealth`
- `OxygenController`
- `PlayerShooter`
- `PlayerProjectile`

---

## Movimiento

El personaje utiliza físicas 2D mediante `Rigidbody2D`.

El jugador puede desplazarse utilizando WASD y permanece dentro de los límites jugables y visibles de cada nivel.

---

## Sistema de vidas

El jugador dispone de una cantidad limitada de vidas.

Al recibir daño:

1. pierde una vida;
2. se reproduce el efecto correspondiente;
3. se activa temporalmente un período de invulnerabilidad;
4. si las vidas llegan a cero, se activa el estado de derrota.

---

## Oxígeno

El jugador posee una cantidad limitada de oxígeno que disminuye durante la partida.

Los tanques de oxígeno permiten recuperar parte del recurso.

Si el oxígeno llega a cero, se activa una condición de derrota.

Esto obliga al jugador a equilibrar:

- exploración;
- combate;
- búsqueda de minerales;
- búsqueda de oxígeno.

---

## Sistema de disparo

El jugador puede disparar utilizando la tecla:

```text
E
```

Los proyectiles:

- se desplazan horizontalmente;
- detectan enemigos;
- aplican daño mediante `EnemyBase`;
- desaparecen después de impactar;
- también poseen un tiempo máximo de vida para evitar que permanezcan indefinidamente en la escena.

---

# Enemigos

Los enemigos comparten comportamientos comunes mediante una arquitectura basada en herencia.

```text
EnemyBase
   │
   ├── enemigos de contacto
   ├── KamikazeEnemy
   ├── ShootingEnemy
   └── Boss
```

`EnemyBase` centraliza aspectos como:

- vida;
- recepción de daño;
- estado de derrota;
- evento `OnEnemyDefeated`.

Cada enemigo implementa posteriormente su propio comportamiento.


---

## Boss

Enemigo principal del Nivel 3.

Cuenta con una resistencia y alcance superiores a los enemigos normales.

Su derrota representa directamente la condición de victoria del nivel.

---

# Objetos recolectables

Los objetos recolectables utilizan una clase base:

```text
Collectible
   │
   ├── MineralCollectible
   └── OxygenPickup
```

Esto permite reutilizar la lógica común de detección y eliminación.

---

## Minerales

Al recolectar un mineral:

- desaparece de la escena;
- aumenta el contador de minerales;
- aumenta la puntuación;
- reproduce un efecto de sonido.

Existen minerales con diferentes valores de puntuación.

---

## Tanques de oxígeno

Al recolectar un tanque:

- desaparece de la escena;
- aumenta el oxígeno disponible;
- reproduce su efecto de sonido correspondiente.

---

# Gestión y eliminación de objetos

Abyss Diver utiliza mapas fijos diseñados manualmente, por lo que no todos los objetos generados necesitan eliminarse al abandonar temporalmente el área visible de la cámara.

Los elementos generados permanecen dentro de los límites de la escena para que el jugador pueda encontrarlos posteriormente durante la exploración.

La eliminación de objetos se gestiona según su función:

- los recolectables se destruyen cuando son recogidos;
- los enemigos se destruyen al ser derrotados;
- los proyectiles se destruyen al impactar o cuando termina su tiempo de vida;
- al cambiar de nivel, Unity descarga la escena anterior junto con los objetos pertenecientes a ella.

De esta forma se evita mantener objetos innecesarios en memoria sin perjudicar la exploración de los niveles.

---

# Puntuación

El juego utiliza un `ScoreManager` encargado de administrar:

- puntuación actual;
- minerales recolectados;
- eventos de actualización del HUD.

Diferentes minerales pueden otorgar diferentes cantidades de puntos.

---

# High Score

El proyecto incluye almacenamiento persistente de la puntuación más alta.

Se utiliza:

```text
PlayerPrefs
```

mediante `HighScoreManager`.

De esta manera, el récord puede conservarse incluso después de cerrar y volver a ejecutar el juego.

---

# Interfaz y HUD

Durante la partida se muestra información relevante para el jugador:

- vidas;
- oxígeno;
- puntuación;
- minerales recolectados.

El proyecto también incluye diferentes interfaces dependiendo del estado de la partida.

---

## Menú principal

Permite:

- comenzar el juego;
- acceder a la selección de niveles;
- salir de la aplicación.

---

## Selección de niveles

Permite acceder a:

- Nivel 1;
- Nivel 2;
- Nivel 3 / Boss;
- menú principal.

---

## Welcome Panel

Antes de comenzar determinados niveles se muestra una pantalla de bienvenida con:

- nombre del nivel;
- objetivo;
- controles;
- botón para comenzar.

Mientras esta pantalla está activa, el gameplay permanece pausado.

---

## Victory Panel

Se muestra cuando se cumple la condición de victoria.

Incluye:

- puntuación;
- High Score;
- reiniciar;
- volver a selección de niveles;
- regresar al menú.

---

## Game Over Panel

Se muestra cuando el jugador:

- pierde todas sus vidas;
- o agota completamente su oxígeno.

Incluye opciones para:

- reiniciar;
- volver a selección de niveles;
- regresar al menú.

---

# Estados del juego

El proyecto administra diferentes estados:

```text
Inicio
  ↓
Welcome
  ↓
Gameplay
  ├── Victoria
  └── Derrota
```

El sistema evita que el gameplay continúe ejecutándose una vez finalizada la partida.

---

# Música y efectos de sonido

Abyss Diver cuenta con música de fondo y efectos de sonido para proporcionar retroalimentación al jugador.

## Música

Se utilizan pistas distintas dependiendo del contexto:

- menú principal;
- niveles;
- combate contra el boss.

El sistema de música del menú puede mantenerse durante la transición hacia la selección de niveles y se elimina al entrar en una escena jugable.

---

## SFX

Se utilizan efectos de sonido para:

- recolección de minerales;
- recolección de oxígeno;
- daño causado a enemigos;
- daño recibido por el jugador;
- victoria;
- derrota.

---

# Fondos y ambientación

El juego utiliza un estilo visual submarino construido mediante:

- sprites 2D;
- Tilemaps;
- iluminación 2D;
- fondos por capas;
- elementos decorativos;
- efectos de profundidad.

Algunas escenas utilizan un sistema de **parallax** para generar una mayor sensación de profundidad durante el desplazamiento.


---

# Dificultad progresiva

El proyecto implementa una progresión entre sus niveles.

### Nivel 1

Presenta las mecánicas principales.

### Nivel 2

Incrementa la dificultad mediante:

- mayor cantidad de minerales;
- mayor número de enemigos;
- variedad de enemigos;
- rutas diferentes;
- administración más estricta del oxígeno;
- generación variable de contenido.

### Nivel 3

Introduce un combate contra un boss con:

- mayor vida;
- mayor alcance;
- ataques propios;
- necesidad de utilizar continuamente movimiento, evasión y disparos.

---

# Tecnologías utilizadas

- Unity
- C#
- Unity 2D
- Universal Render Pipeline 2D
- Tilemaps
- Rigidbody2D
- Collider2D
- Animator
- TextMeshPro
- Unity UI
- PlayerPrefs
- Git
- GitHub

---

# Estructura general del proyecto

```text
Assets/
├── Animations/
├── Art/
│   ├── Enemies/
│   ├── Player/
│   ├── Environment/
│   └── UI/
├── Audio/
│   ├── BGM/
│   └── SFX/
├── Fonts/
├── Prefabs/
├── Scenes/
│   ├── MenuPrincipal.unity
│   ├── SeleccionNiveles.unity
│   ├── Nivel1_Xavier.unity
│   ├── Nivel2_Justin.unity
│   └── Nivel3_Boss.unity
└── Scripts/
    ├── Enemies/
    ├── Player/
    ├── UI/
    ├── Managers/
    ├── Collectibles/
    └── Audio/
```

> La organización exacta de algunas carpetas puede variar según la versión final del proyecto.

---

# Flujo principal

```text
MenuPrincipal
      ↓
SeleccionNiveles
      │
      ├── Nivel1_Xavier
      │
      ├── Nivel2_Justin
      │
      └── Nivel3_Boss
                ↓
             Gameplay
             ↙      ↘
        Victoria    Derrota
             ↓         ↓
       VictoryPanel  GameOverPanel
```

---

# Cómo ejecutar el proyecto

## Desde Unity

1. Clonar el repositorio:

```bash
git clone <URL_DEL_REPOSITORIO>
```

2. Abrir **Unity Hub**.

3. Seleccionar:

```text
Add project from disk
```

4. Elegir la carpeta del repositorio.

5. Abrir el proyecto utilizando la versión de Unity correspondiente al proyecto.

6. Abrir la escena:

```text
Assets/Scenes/MenuPrincipal.unity
```

7. Presionar **Play**.

---

# Ejecutable

El proyecto incluye una versión compilada para ejecutar el juego sin necesidad de abrir Unity.


Para ejecutar el juego:

```text
AbyssDiver.exe
```

> El ejecutable y su carpeta `_Data` deben permanecer juntos.

---

# Requisitos del proyecto

Para editar el proyecto se necesita:

- Unity Hub.
- La versión de Unity utilizada por el proyecto.
- Soporte para proyectos 2D.
- Git, en caso de trabajar directamente con el repositorio.

Para jugar mediante la build no es necesario instalar Unity.

---

# Entregables

El proyecto contempla los siguientes entregables:

- Proyecto completo en Unity.
- Repositorio de código fuente.
- Ejecutable del videojuego.
- Video demostrativo del funcionamiento del juego.

---

# Créditos

## Desarrollo

**Justin**

- Nivel 2.
- Paneles e interfaces de gameplay.
- BGM.
- Enemigos.
- Fondos y ambientación.

**Xavier**

- Nivel 1.
- Nivel 3 / Boss.
- Mecánicas del jugador.
- Sistema de disparo y movimiento.
- SFX.

---

# Estado del proyecto

El proyecto incluye actualmente:

- [x] Movimiento horizontal y vertical.
- [x] Animaciones del jugador.
- [x] Sistema de disparo.
- [x] Sistema de vidas.
- [x] Sistema de oxígeno.
- [x] Sistema de puntuación.
- [x] Minerales recolectables.
- [x] Tanques de oxígeno.
- [x] Generación dinámica de objetos.
- [x] Diferentes tipos de enemigos.
- [x] Combate contra boss.
- [x] Tres niveles.
- [x] Dificultad progresiva.
- [x] HUD.
- [x] Menú principal.
- [x] Selección de niveles.
- [x] Pantalla de victoria.
- [x] Pantalla de derrota.
- [x] Reinicio de niveles.
- [x] BGM.
- [x] SFX.
- [x] High Score persistente mediante PlayerPrefs.
- [x] Aplicación de conceptos de POO.

-