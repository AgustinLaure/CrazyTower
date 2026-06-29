# Corrección — TP02 "Tower Builder" (Físicas)

---

## 1. Resumen general

El proyecto es un juego tipo *Tower Builder* basado en físicas, bien estructurado y con
una arquitectura claramente por encima del promedio. La mecánica central (grúa con
péndulo que mueve el bloque, soltado del bloque, apilado con `Rigidbody` +
`ConfigurableJoint`, detección de aterrizaje perfecto, "bobbing" de la torre y derrumbe)
está implementada de forma completa y desacoplada mediante eventos.

El código muestra buen uso de:
- **Patrón Singleton** persistente entre escenas (`MonoSingleton<T>` con `DontDestroyOnLoad`).
- **ScriptableObjects** (`LevelScriptable`) para parametrizar cada nivel.
- **AudioMixer** + `PlayerPrefs` para configuración persistente.
- **Modelos 3D** reales (.fbx) como bloques, con materiales y SFX por colisión.

---

## 2. Checklist por tier

### TIER B (base, req. 1–4)

| Req                       | Estado                    | Justificación                                                                                                                                                                                                                                                                                                                         |
|---------------------------|---------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **B1** Mecánica y Físicas | ✓                         | `Crane.cs` mueve el péndulo de forma automática y constante (`PushPendulum`/`Swing` en `FixedUpdate`). Los bloques (`FloorModule`) usan `Rigidbody` + `BoxCollider` + `ConfigurableJoint`; se sueltan, caen y se apilan (`Tower.AddFloor`, `FixFloorPos`, `SetSnap`).                                                                 |
| **B2** Flujo de Escenas   | ✓                         | 5 escenas: `MainMenu` + `Level01..04`. Navegación vía `GameManager` (`Play`, `ChangeNextLevel`, `MoveToMainMenu`).                                                                                                                                                                                                                    |
| **B3** UI Básica          | ✓ (con observación menor) | Menú principal con Play, Settings, Credits y Exit funcionales (`MainMenu.cs`). HUD de gameplay muestra puntaje (`hudScoreText`), racha perfecta (`perfectRowText`) y altura (`hudTotalLandedText`). Observación: el botón "Settings" abre un canvas llamado `howToPlay` (nombre confuso) y la altura inicial está hardcodeada en `2`. |
| **B4** Manejo de assets   | ✓                         | Bloques con distintos modelos (4 prefabs .fbb en `floorModules`: City/Buildings/Props), materiales aplicados, SFX al colisionar (`floorSlamSound`, `floorMissSound`, `floorSnapSound`, `perfectSnapSound`, `break/beforeBreaking`); Git LFS presente (`.gitattributes` con obj/mp3/png/wav).                                          |

**Tier B: 4/4 — COMPLETO.**

> Nota menor sobre B4: `.gitattributes` no incluye `*.fbx`, `*.tga`, `*.psd` en LFS. No invalida el requisito, pero es mejorable.

### TIER A (req. 5–7) — sólo cuenta si TODO Tier B está completo (lo está)

| Req                            | Estado | Justificación                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
|--------------------------------|--------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **A1** Menú de Pausa con tecla | ✓      | `PlayerController` dispara `OnPauseRequest` con `KeyCode.Escape`; `Level.HandlePauseRequest` → `LevelUI.TogglePause` → `GameManager.TogglePause` (con `Time.timeScale`).                                                                                                                                                                                                                                                                                                                                                        |
| **A2** Configuración y Mixers  | ✗      | Hay menú de opciones desde el menú principal con sliders de **Master, Música y SFX** gestionados por `AudioMixer` (`GameManager.MasterVolume/SfxVolume/MusicVolume`). **PERO falta el slider/canal "UI"**: el `AudioMixer.mixer` sólo expone `MasterVolume`, `MusicVolume`, `SfxVolume`. Además **no se observa acceso al menú de opciones desde la pausa** (la consigna lo exige explícitamente "desde menú principal y desde pausa"). Por faltar el canal UI y el acceso desde pausa, el requisito **no se cumple completo**. |
| **A3** Persistencia            | ✓      | `GameManager` guarda/recupera volúmenes y mejor puntaje con `PlayerPrefs` (`SaveConfig`, `GetBestScore`, `SaveScore`, `Save()`).                                                                                                                                                                                                                                                                                                                                                                                                |

**Tier A: 2/3 cumplidos, pero A2 incompleto ⇒ Tier A NO está completo.**

### TIER S (req. 8–10) — sólo cuenta si TODO Tier A está completo (NO lo está)

| Req                                 | Estado | Justificación (informativa, NO suma por compuerta)                                                                                                                                                                                                                                                                                                                                                                                       |
|-------------------------------------|--------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **S1** Singleton/Managers           | ✓      | `MonoSingleton<T>` con `DontDestroyOnLoad`, `GameManager` persiste entre escenas.                                                                                                                                                                                                                                                                                                                                                        |
| **S2** Observer y ScriptableObjects | ✗      | Observer: ✗ `Level.cs` llama a `LevelUI.cs` rompe encapsulamiento. ScriptableObjects: ✓ para parámetros de nivel (`LevelScriptable`: MaxFloors, CraneAngle, CraneSpeed, MaxScorePerLand) pero **la consigna pide la config base de bloques (masa, velocidad de caída, colores) en SO**, y eso NO está centralizado en un ScriptableObject (la masa/gravedad viven en cada prefab).                                                       |
| **S3** GitHub/Build/Itch.io         | ✗      | **No hay `README.md`** (no existe en el repo). **No hay tag de versión** en Git (verificado: `git tag` vacío). Release ejecutable / publicación en Itch.io / linkeo circular: **no verificable localmente** y sin evidencia (no hay README con links). El botón Exit **no se oculta en WebGL** (`GameManager.QuitGame` no contempla `UNITY_WEBGL`). Hay 48 commits (versionado correcto), lo cual es positivo pero insuficiente para S3. |

**Tier S: bloqueado por compuerta (Tier A incompleto). No suma puntos.**

---

## 3. Qué tiene / Qué le falta

### Qué tiene
- Mecánica de físicas completa y pulida (péndulo, snap, perfect, bobbing, crumble).
- 5 escenas con flujo correcto vía un `GameManager` Singleton persistente.
- Menú principal completo (Play/Settings/Credits/Exit funcionales) y HUD con puntaje, racha y altura.
- Modelos 3D reales como bloques (sin primitivas visibles), con materiales y SFX por colisión.
- Git LFS configurado; 48 commits.
- Menú de pausa con Escape.
- Sliders de volumen (Master/Música/SFX) con AudioMixer + persistencia con PlayerPrefs (volumen y mejor puntaje).

### Qué le falta
- **Canal/slider de volumen "UI"** en el AudioMixer (la consigna pide 4: general, música, SFX y UI).
- **Acceso al menú de opciones desde la pausa** (sólo está desde el menú principal).
- **ScriptableObject para la config base de los bloques** (masa, velocidad de caída, colores).
- **`README.md`** (inexistente).
- **Tag de versión** en Git y release con build ejecutable.
- **Ocultar botón Exit en WebGL**.
- Arquitectura desacoplada por eventos (Observer) y ScriptableObjects para niveles.
- **linkeo circular** README↔Itch (cómo jugar, créditos, ≥3 imágenes, video 20–40s) y .

---

## 4. Hallazgos de código más importantes (buenas prácticas)

Resumen de los comentarios insertados en línea (`// Error:`, `// Warning:`, `// Sugestion:`):

**Errores / bugs (`// Error:`)**
- `GameManager.ChangePrevLevel`: mensaje de `Debug.LogError` copiado mal ("next level" en el caso de prev).
- `LevelUI.OnDestroy`: se intenta `RemoveListener(HandleMenuButtonPressed)` sobre `resumeButton`, pero ese handler se suscribió a `menuButton`; el listener de `menuButton` nunca se remueve (copy-paste).

**Malas prácticas / riesgos (`// Warning:`)**
- `FloorModule.ColliderGlobalSize/Extents`: `GetComponent<BoxCollider>()` dentro de getters (se ejecuta en cada acceso, varias veces por colocación); además multiplica los 3 ejes por `localScale.y` (incorrecto si el bloque no es cúbico).
- `Tower.Crumble`: `GetComponent<Rigidbody>()` repetido pudiendo usar la propiedad cacheada `RigidBody`.
- `Tower.CheckShouldCrumble`: `Debug.Log` de depuración dejado en producción (corre en cada colocación).
- `Level.CreateFloor`: `Random.Range(0, Length-1)` con int excluye el último índice; el ultimo modelo nunca aparece en el juego.
- `GameManager.GetBestScore`: usa el nombre de escena como clave de PlayerPrefs (frágil ante renombres).
- `GameManager.QuitGame`: no oculta/inhabilita Exit en WebGL (incumple S3).
- `MainMenu`: el botón "Settings" abre el canvas `howToPlay` (nombre engañoso) y no hay opciones desde pausa (A2).
- `LevelUI`: altura inicial hardcodeada `2`; métodos `HandlePausePrev/NextButtonPressed` son código muerto.
- `Singleton<T>`: clase no usada y no thread-safe.

**Sugerencias de estilo (`// Sugestion:`)**
- Claves de PlayerPrefs deberían ser `const`.
- Literales de `Level` (craneAngle, maxFloors, etc.) son números mágicos que siempre se sobreescriben con el SO.
- Propiedades con `private set { }` vacío → usar solo-lectura.
- Bloque grande de código comentado en `MonoSingleton`.
- Duplicación entre `ChangeNextLevel`/`ChangePrevLevel`.
- Registrar listeners en `OnEnable`/`OnDisable`.

---

## 5. Cálculo de la nota (regla de compuerta)

La nota es la suma de puntos válidos (1 por requisito), pero un tier superior **sólo suma si TODOS los requisitos de los tiers inferiores están cumplidos**.

**Paso 1 — Tier B (req. 1–4):**
- B1 ✓, B2 ✓, B3 ✓, B4 ✓ → **4/4. Tier B COMPLETO.** → suma **4 puntos**.

**Paso 2 — Tier A (req. 5–7):** habilitado porque Tier B está completo.
- A1 ✓ (+1)
- A2 ✗ (falta canal/slider UI y acceso a opciones desde pausa) → no suma
- A3 ✓ (+1)
- → **2 puntos válidos** de Tier A. Pero **Tier A NO está completo** (A2 falla).

**Paso 3 — Tier S (req. 8–10):** la compuerta exige **TODO Tier A completo**. Como A2 no
se cumple, **Tier S queda bloqueado**: aunque S1 esté ✓ y S2 parcial, **no suman ningún punto**.
(Y de hecho S3 tampoco se cumpliría: sin README ni tag.)

**Suma de puntos válidos:**
- Tier B: 4
- Tier A: 2 (A1 + A3)
- Tier S: 0 (bloqueado)
- **Total: 6**

---

## **NOTA FINAL: 6/10**