# Guía de diagnóstico y arreglos de Level1

Esta guía responde a los cuatro puntos de [prompt1.md](prompt1.md). Está basada en la escena y los scripts actuales del proyecto, que usa Unity `6000.6.3f1`.

El análisis se ha hecho leyendo los archivos, sin ejecutar el gameplay en Play Mode. Los errores de lógica descritos están comprobados en el código; el motivo concreto de cada atravesamiento necesita reproducirse con los colliders visibles. Los ejemplos siguientes son propuestas para implementar: no se han aplicado a los scripts, las escenas ni los ajustes del proyecto.

Se consultó Context7 para la documentación de Unity. Como sus resultados no cubrieron bien algunas propiedades de `Rigidbody2D`, se contrastaron también con la documentación oficial de Unity 6.6 enlazada junto a las explicaciones.

## 1. El personaje atraviesa el suelo al caer

### Qué hay configurado ahora

En [Level1.unity](../Scenes/Level1.unity), el objeto `Player` tiene esta configuración:

| Propiedad | Valor actual | Dónde verlo en el archivo |
| --- | --- | --- |
| Rigidbody2D | Dynamic, Simulated activado | Líneas 10682-10683 |
| Collision Detection | Discrete (`m_CollisionDetection: 0`) | Línea 10699 |
| Use Auto Mass | Activado | Línea 10685 |
| Masa serializada | Aproximadamente 2.235419 | Línea 10686 |
| Gravity Scale | 1.5 | Línea 10689 |
| Linear Damping | 0 | Línea 10687 |
| Angular Damping | 10 | Línea 10688 |
| Collider de la tabla | CapsuleCollider2D horizontal, no trigger | Líneas 10701-10737 |
| Tamaño de la tabla | `(3.3864064, 0.6903141)` | Línea 10736 |
| Offset de la tabla | `(0.04, -1.27)` | Línea 10735 |
| Collider de la cabeza | CircleCollider2D, no trigger | Líneas 10769-10804 |

El suelo es `Level Sprite Shape`, en la capa `Floor` (capa 6). Tiene un `EdgeCollider2D`, con `Edge Radius = 0`, y un `SurfaceEffector2D` que mueve al jugador cuando está en contacto con el terreno. La velocidad del effector es 20; el boost la cambia a 35. El paso de física es `0.02` segundos, es decir, 50 pasos por segundo.

Estos datos proceden de la escena, [TimeManager.asset](../../ProjectSettings/TimeManager.asset) y [Physics2DSettings.asset](../../ProjectSettings/Physics2DSettings.asset).

### Por qué puede atravesar el terreno

La combinación de detección discreta, velocidad elevada y un collider de suelo definido por una línea es compatible con el problema de *tunneling*: entre dos pasos de física, el cuerpo puede pasar de estar encima del borde a estar debajo sin que se resuelva a tiempo el contacto que debía detenerlo.

Como ejemplo de magnitud, una caída a 40 unidades por segundo recorre `40 * 0.02 = 0.8` unidades en un paso. La tabla mide aproximadamente 0.69 unidades de alto en su orientación inicial, y al hacerse pequeña mide la mitad. Este cálculo ilustra el riesgo; no demuestra por sí solo que todos los fallos observados tengan esa causa.

`Continuous` detecta los contactos a lo largo del desplazamiento del cuerpo y es el primer ajuste que conviene probar para este caso. Tiene un coste mayor, por lo que basta con activarlo en el jugador inicialmente. [Documentación de CollisionDetectionMode2D.Continuous](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/CollisionDetectionMode2D.Continuous.html).

También hay que distinguir atravesar el collider físico de penetrar visualmente en el dibujo de la nieve. El `SpriteShapeController` tiene `Collider Offset = 0.5` y `Collider Detail = 16` (líneas 1375-1377). La línea física puede estar separada del borde que ves. Hay que comprobar esa separación en la escena; no se puede concluir que ese offset sea incorrecto solo por su valor.

### La muerte actual no depende de un trigger bajo el suelo

En esta escena no aparece un volumen independiente debajo del terreno conectado al script de muerte. Lo que ejecuta [CrashDetector.cs](../Scripts/CrashDetector.cs), líneas 16-22, es esto:

```csharp
if (other.otherCollider == headCollider)
{
    playerControler.CanControlPlayer = false;
    crashEffect.Play();
    Invoke(nameof(ReloadScene), 1f);
}
```

La cabeza es un collider sólido, con `Is Trigger` desactivado. Cuando colisiona con otro collider sólido, el juego interpreta que el personaje ha chocado. No se filtra la capa del otro objeto.

Por tanto, una muerte durante un aterrizaje puede tener dos explicaciones diferentes: que la tabla haya cruzado el borde y después choque la cabeza, o que la cabeza toque realmente el terreno antes de un aterrizaje válido. Una hitbox de cabeza mal ajustada al personaje elegido también puede causar la segunda situación.

### Cómo lo arreglaría, en orden

1. En `Level1`, selecciona `Player` y cambia `Rigidbody2D > Collision Detection` a `Continuous`.
2. Activa los Gizmos y selecciona el terreno y el jugador durante la prueba. Comprueba dónde están la línea del suelo, la cápsula de la tabla y el círculo de la cabeza respecto a los sprites.
3. Repite una caída que falle, primero sin cruzar el portal. Esto permite comprobar las colisiones del tamaño normal antes de introducir el cambio de tamaño.
4. Revisa las curvas, uniones y cambios bruscos de la spline donde ocurra el fallo. Comprueba el collider generado, además de la imagen del terreno.
5. Corrige la aplicación de fuerzas para ejecutarla en `FixedUpdate`, como se explica debajo.
6. Si sigue habiendo fallos con la geometría bien alineada, prueba `Fixed Timestep = 0.01`. Esto duplica la frecuencia de física y aumenta el trabajo de simulación; compara el resultado y el rendimiento antes de dejarlo.

Un `EdgeCollider2D` puede ser válido para este juego. Si necesitas un suelo con interior sólido, puedes estudiar un `PolygonCollider2D` generado por el Sprite Shape. En ese caso, sustituye el collider anterior y comprueba de nuevo `Used By Effector` y el comportamiento del `SurfaceEffector2D`; dejar dos suelos superpuestos puede crear contactos duplicados. Un pequeño `Edge Radius` también puede ayudar en determinadas uniones, pero cambia el perfil físico y requiere comprobar su alineación.

La interpolación del Rigidbody sirve para suavizar su representación entre pasos de física. No sustituye a `Continuous` ni arregla por sí sola un collider atravesado.

### El torque está aplicado en el ciclo equivocado

[PlayerControler.cs](../Scripts/PlayerControler.cs), líneas 45-51, llama a `PlayerTorque()` desde `Update()`. Ese método llama a `rb.AddTorque()`.

`Update` depende de los frames renderizados. Acumular fuerzas desde allí hace que el resultado pueda variar según cuántas llamadas haya entre pasos de física. Conviene leer la entrada en `Update` y aplicar el torque en `FixedUpdate`. Unity recomienda este ciclo para las operaciones de física. [Documentación de FixedUpdate](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/MonoBehaviour.FixedUpdate.html).

Este fragmento muestra cómo repartir las responsabilidades dentro de `PlayerControler`; sustituiría los métodos correspondientes, no se añadiría un segundo `Update`:

```csharp
void Update()
{
    if (!canControlPlayer)
    {
        snowEffect.Stop();
        return;
    }

    moveInput = moveAction.ReadValue<Vector2>();
    SnowEffect();
}

void FixedUpdate()
{
    if (!canControlPlayer) return;

    PlayerTorque();
    BoostPlayer();
    CalculateFlips();
}
```

Para completar esa adaptación, quita la lectura de `moveAction` de `PlayerTorque`, porque ya está en `Update`. En `CalculateFlips`, usa `rb.rotation` como rotación física e inicializa `previousRotation = rb.rotation` después de preparar el jugador. Al cambiar de ciclo puede hacer falta ajustar una vez `torqueAmount` para recuperar la sensación de control deseada.

### Qué comprobar después

Prueba caídas altas con ambos personajes, con y sin boost, aterrizando con la tabla y con la cabeza, y después repite con el tamaño pequeño. Para diagnosticar una muerte, registra temporalmente el nombre del collider propio que chocó, el collider del terreno y `rb.linearVelocity`. El criterio de éxito es que un aterrizaje válido se resuelva sobre el collider del suelo y que un impacto real de cabeza siga provocando la muerte.

## 2. Cambiar la hitbox según el personaje seleccionado

### Por qué ahora solo cambia la imagen

La jerarquía relevante de `Level1` es:

```text
Player
  Rigidbody2D
  CapsuleCollider2D de la tabla
  CircleCollider2D de la cabeza
  PlayerControler
  CrashDetector
  Characters
    Character_0: Transform + SpriteRenderer
    Character_1: Transform + SpriteRenderer
  Efectos de partículas
```

Los dos colliders están en `Player`, fuera de los objetos que se activan al seleccionar personaje. Los hijos `Character_0` y `Character_1` solo tienen Transform y SpriteRenderer. La línea 35 de `PlayerControler` activa uno de esos hijos, pero no modifica ninguna forma de colisión.

Además, los personajes no tienen exactamente la misma transformación: `Character_0` está en `(0, 0)` con escala 1, mientras que `Character_1` está en aproximadamente `(-0.21, 0.56)` con escala 0.9. Ambos siguen usando la cabeza con offset `(1.46, 0.91)` y radio `1.0778275`. Cambiar de sprite no recoloca automáticamente ese círculo.

### Propuesta para este proyecto: perfiles sobre los colliders actuales

Mantendría los dos colliders en `Player` y guardaría una configuración para cada personaje. Así, `boardCollider` en `PlayerControler` y `headCollider` en `CrashDetector` siguen apuntando a los mismos componentes.

Cada perfil necesita estos datos, medidos en el espacio local de `Player` y para el tamaño normal:

| Dato | Para qué sirve |
| --- | --- |
| Objeto visual | Activar únicamente el personaje seleccionado |
| Tamaño de la cápsula | Ajustar la tabla o los esquís |
| Offset de la cápsula | Colocar la tabla bajo el sprite |
| Radio del círculo | Ajustar la zona de impacto de la cabeza |
| Offset del círculo | Colocar la cabeza sobre el personaje |

Una definición posible sería:

```csharp
[System.Serializable]
public class CharacterHitboxProfile
{
    public GameObject visual;
    public Vector2 boardSize;
    public Vector2 boardOffset;
    public float headRadius;
    public Vector2 headOffset;
}
```

Después, un array serializado de estos perfiles permite configurar los dos personajes desde el Inspector. Puedes empezar el perfil 0 con los valores actuales de la escena y ajustarlo visualmente. El perfil 1 debe medirse sobre su propio sprite; no basta con asumir que todos los offsets son los del perfil 0 multiplicados por 0.9.

El proceso de inicialización sería:

1. Obtén las referencias al Rigidbody y a los dos colliders.
2. Lee `PlayerPrefs.GetInt("SelectedCharacter", 0)` y valida que esté dentro del array de perfiles. Si no lo está, usa el perfil 0.
3. Desactiva todos los objetos visuales y activa solo el elegido.
4. Asigna `size` y `offset` a la cápsula, y `radius` y `offset` al círculo según ese perfil.
5. Guarda esas dimensiones como la geometría base del personaje; el portal utilizará esa base.
6. Inicializa las propiedades físicas y la referencia de inercia después de configurar el personaje, con una única secuencia de inicialización.

No repartas esa secuencia entre varios `Start` que dependan del orden de ejecución. Puede centralizarse en un método de preparación del jugador. Si la selección puede cambiar durante un nivel, aplica el perfil nuevo con el multiplicador de tamaño actual.

### Alternativa: colliders dentro de cada personaje

También se pueden crear colliders propios dentro de `Character_0` y `Character_1`. Sin Rigidbody adicional, esos colliders se asocian al Rigidbody del padre. [Documentación de Collider2D.attachedRigidbody](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Collider2D-attachedRigidbody.html).

Esa alternativa requiere más cambios: desactivar o retirar los colliders compartidos, actualizar las referencias de tabla y cabeza al personaje activo y adaptar la identificación del jugador en portales, metas y power-ups. Los hijos actualmente tienen tag `Untagged`, así que `other.CompareTag("Player")` dejaría de identificar esos contactos.

Para solo dos personajes y las dos hitboxes actuales, los perfiles mantienen el cambio más pequeño. Si en el futuro cada personaje necesita formas muy diferentes, la alternativa de colliders por personaje puede resultar más cómoda.

### Qué comprobar después

Selecciona cada personaje desde el menú y comprueba en `Level1` que hay un único visual activo y que tabla y cabeza coinciden con él. Repite un aterrizaje válido y un choque de cabeza con ambos. Prueba también un índice guardado fuera del rango: debería recuperarse el personaje por defecto, sin una excepción de `GetChild`.

## 3. Desbloqueo y paso al siguiente nivel

### Qué significa actualmente unlockedLevel

[LevelSelector.cs](../Scripts/LevelSelector.cs), líneas 8-15, interpreta `unlockedLevel` como el número del nivel más alto desbloqueado. Si vale 1, activa el primer botón; si vale 2, activa los dos primeros.

Esa interpretación es razonable para niveles consecutivos. Lo que falla es cómo [FinishLine.cs](../Scripts/FinishLine.cs) actualiza ese dato y lo utiliza para navegar.

### Qué ocurre al cruzar la meta

1. `OnTriggerEnter2D` comprueba si el collider tiene el tag `Player`.
2. Reproduce las partículas.
3. Lee el máximo desbloqueado y le suma 1, sin consultar qué nivel se ha completado.
4. Programa `NextLevel` mediante `Invoke`.
5. `NextLevel` vuelve a leer el valor, lo escribe sin modificarlo y guarda las preferencias.
6. Si el valor supera 4, carga `Menu`. En otro caso, carga `Level{unlockedlevel + 1}`.

Ejemplos del resultado actual, suponiendo una única entrada en el trigger:

| Escena completada | Valor antes | Valor después | Escena que intenta cargar |
| --- | --- | --- | --- |
| Level1 | 1 | 2 | Level3 |
| Level1 repetido | 2 | 3 | Level4 |
| Level2 | 2 | 3 | Level4 |
| Cualquier nivel | 4 | 5 | Menu |

Hay una suma al guardar y otra al construir el nombre de escena. Además, el progreso global está sustituyendo al número de la escena actual. Repetir un nivel antiguo acaba desbloqueando niveles que no has completado.

### Otros problemas relacionados

`Player` tiene dos colliders activos con el mismo tag. Cada collider puede generar una entrada en el trigger de la meta; salir y volver a entrar también puede repetirla. No hay un `hasFinished` que impida procesar una segunda llegada. El número exacto de entradas debe comprobarse en Play Mode, pero la ausencia de protección está confirmada.

La meta tampoco desactiva el control ni coordina su estado con la muerte. Si das un tiempo de celebración, el jugador puede seguir moviéndose y otro contacto puede programar una recarga mientras está pendiente el cambio de nivel. En `Level1`, `reloadDelay` es actualmente 0, así que tampoco hay una espera configurada para ver el efecto.

En [EditorBuildSettings.asset](../../ProjectSettings/EditorBuildSettings.asset) solo están registradas `Level1` y `Level2` como escenas de gameplay. El selector muestra botones para `Level1` a `Level6`, pero no existen escenas `Level3` a `Level6` en `Assets/Scenes`. El límite fijo `> 4` no coincide con ninguna de esas dos cantidades.

El selector, además, depende de que los hijos del contenedor estén ordenados por número de nivel. Ahora ese orden es coherente, pero una reordenación en la jerarquía puede cambiar qué botón se desbloquea.

### Cómo debería funcionar

Mantén separados estos dos valores:

| Valor | Significado | Uso |
| --- | --- | --- |
| currentLevel | Número del nivel que se acaba de completar | Elegir la siguiente escena |
| highestUnlocked | Máximo nivel disponible para el jugador | Habilitar botones y guardar progreso |

Con `N` niveles disponibles:

```text
nextLevel = currentLevel + 1
highestUnlocked = max(highestUnlocked, min(nextLevel, N))
```

Si `nextLevel <= N`, carga la escena de ese nivel. Si `nextLevel > N`, vuelve al menú o a una escena de victoria que realmente exista. Terminar el último nivel no necesita guardar `N + 1` como nivel disponible. Si quieres recordar que se terminó el juego, guarda otro dato para ello.

Para el estado actual del proyecto, `N = 2`. Al completar `Level1`, se desbloquea y carga `Level2`. Al completar `Level2`, se vuelve a `Menu`. Si repites `Level1` con el nivel 2 ya desbloqueado, el máximo se mantiene en 2 y la siguiente escena sigue siendo `Level2`.

### Ejemplo de FinishLine corregido

Este es un ejemplo completo de sustitución del script para la convención de nombres que usa el proyecto. No está aplicado ni probado en Unity. Conserva los campos existentes `reloadDelay` y `finishEffect`, y añade el número del nivel, el total disponible y una protección contra entradas repetidas.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float reloadDelay;
    [SerializeField] private ParticleSystem finishEffect;
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int totalLevels = 2;

    private bool hasFinished;
    private string nextScene;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished) return;

        Rigidbody2D body = other.attachedRigidbody;
        if (body == null || !body.CompareTag("Player")) return;

        PlayerControler player = body.GetComponent<PlayerControler>();
        if (player == null || !player.CanControlPlayer) return;

        if (currentLevel < 1 || currentLevel > totalLevels)
        {
            Debug.LogError("Invalid level configuration.", this);
            return;
        }

        int nextLevel = currentLevel + 1;
        nextScene = nextLevel <= totalLevels
            ? $"Level{nextLevel}"
            : "Menu";

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogError($"Scene unavailable: {nextScene}", this);
            return;
        }

        hasFinished = true;
        player.CanControlPlayer = false;

        int highestUnlocked = Mathf.Clamp(
            PlayerPrefs.GetInt("unlockedLevel", 1), 1, totalLevels);
        int candidate = Mathf.Min(nextLevel, totalLevels);

        PlayerPrefs.SetInt("unlockedLevel",
            Mathf.Max(highestUnlocked, candidate));
        PlayerPrefs.Save();

        if (finishEffect != null) finishEffect.Play();
        Invoke(nameof(NextLevel), Mathf.Max(0f, reloadDelay));
    }

    private void NextLevel()
    {
        SceneManager.LoadScene(nextScene);
    }
}
```

En el Inspector, configura `currentLevel = 1` en `Level1` y `currentLevel = 2` en `Level2`; `totalLevels = 2` en ambas. El valor inicial 1 del campo no permite distinguir automáticamente una escena duplicada, por eso hay que ajustar cada instancia.

La comprobación de escena evita programar una transición a un nombre que no se puede cargar. [Documentación de Application.CanStreamedLevelBeLoaded](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Application.CanStreamedLevelBeLoaded.html).

Cuando amplíes el juego, conviene tener una única lista de niveles con su número y su escena, compartida por la meta y el selector. Para los dos niveles actuales, no hace falta introducir un sistema grande de guardado: el problema principal es la lógica, no el coste de usar un entero en `PlayerPrefs`.

En el selector, usa el número explícito de cada botón y comprueba también la disponibilidad de la escena. Los botones de los niveles 3 a 6 deberían quedar deshabilitados mientras sus escenas no existan y no estén incluidas en el build. No uses el índice de build como número de nivel: antes de `Level1` están las escenas de menú, selección y créditos.

### La recarga al morir también necesita corregirse

En `CrashDetector`, línea 28, se usa:

```csharp
SceneManager.LoadScene(SceneManager.GetSceneByName("Level1").buildIndex);
```

`GetSceneByName` busca entre las escenas cargadas. En una carga normal de `Level2`, `Level1` ya no tiene por qué estar cargada, así que esa búsqueda puede devolver una escena inválida. [Documentación de GetSceneByName](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.SceneManager.GetSceneByName.html).

Para el flujo actual de una única escena de juego, la recarga debería utilizar la escena activa:

```csharp
SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
```

Además, añade a `CrashDetector` un estado `hasCrashed` y comprueba `CanControlPlayer` antes de procesar el choque. Con esa coordinación, si la meta ya terminó el nivel no se programa una muerte, y si el jugador murió primero la meta no desbloquea un nivel. Filtra también las capas que deben causar un choque de cabeza, según las reglas que quieras para suelo y obstáculos.

### Qué comprobar después

| Prueba | Resultado esperado |
| --- | --- |
| Partida sin progreso guardado | Solo Level1 disponible |
| Completar Level1 | Máximo 2, una transición a Level2 |
| Repetir Level1 | Máximo sigue en 2 |
| Ambos colliders entran en la meta | Se procesa una única llegada |
| Salir y volver a entrar durante la celebración | No se guarda ni programa otra llegada |
| Morir en Level2 | Se recarga Level2 |
| Terminar Level2 | Se vuelve a Menu |
| Botones Level3-Level6 | Deshabilitados mientras no haya escenas |

Para una prueba limpia, elimina únicamente la clave `unlockedLevel` en un entorno de prueba. No hace falta borrar todas las preferencias ni perder la selección del personaje.

## 4. Portal pequeño con el mismo comportamiento de movimiento

### Qué hace ahora el portal

[SizePortal.cs](../Scripts/SizePortal.cs), línea 11, ejecuta:

```csharp
other.transform.localScale = Vector3.one * sizeMultiplier;
```

En esta escena los dos colliders del jugador están en `Player`, por lo que `other.transform` es el Transform que contiene también el Rigidbody. El portal pone su escala absoluta a 0.5 y escala sus hijos. Esto modifica los sprites, los colliders, sus offsets y la jerarquía de efectos.

No está multiplicando la escala anterior: entrar otra vez en el mismo portal vuelve a asignar 0.5. Sin embargo, tampoco conserva una escala base propia ni centraliza la operación. Si los colliders se trasladaran a los hijos, pasaría a escalar el hijo que entró, en vez de todo el personaje.

### La gravedad no es la causa directa del cambio de giro

El portal no modifica `gravityScale`. La aceleración gravitatoria actual en caída libre es aproximadamente `-9.81 * 1.5 = -14.715` unidades por segundo al cuadrado. Reducir la masa no hace por sí solo que un Rigidbody caiga más rápido bajo esa misma gravedad. [Documentación de Rigidbody2D.gravityScale](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Rigidbody2D-gravityScale.html).

Sí cambia la geometría de contacto y, con `Use Auto Mass` activado, la masa calculada a partir del área y la densidad. En la escena, la cápsula tiene densidad 1 y la cabeza densidad 0: la cápsula aporta la masa, aunque la cabeza sigue colisionando. [Documentación de Rigidbody2D.useAutoMass](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Rigidbody2D-useAutoMass.html).

La inercia también depende de la distribución de la masa. Es la resistencia del cuerpo a cambiar su velocidad angular. Unity permite establecerla explícitamente. [Documentación de Rigidbody2D.inertia](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Rigidbody2D-inertia.html).

### La compensación de torque actual está invertida

En `PlayerControler`, línea 79, aparece:

```csharp
float adjustedTorque = torqueAmount * originalInertia / rb.inertia;
```

La relación física aproximada, antes de amortiguación y contactos, es:

```text
aceleración angular = torque / inercia
```

Si la inercia disminuye, la misma fuerza de giro ya acelera más. El código actual aumenta además el torque porque divide por esa inercia menor. Por eso amplifica el cambio que pretendía compensar. Unity documenta esa división por la inercia al aplicar `AddTorque`. [Documentación de Rigidbody2D.AddTorque](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Rigidbody2D.AddTorque.html).

Por derivación física, para una forma 2D escalada uniformemente por un factor `s`, con densidad constante, la masa varía aproximadamente con `s²` y la inercia con `s⁴`. A tamaño 0.5, la masa pasa aproximadamente a un cuarto y la inercia a un dieciseisavo. Con la fórmula actual, el torque se multiplica por 16 y la aceleración angular ideal llega a multiplicarse por 256. Es una estimación del modelo, no una medición del gameplay: amortiguación, contactos y límites de velocidad alteran el resultado observado.

Si dejas que la inercia cambie, la compensación para mantener la misma aceleración de control sería:

```csharp
float adjustedTorque = originalTorque * rb.inertia / originalInertia;
```

Ahora, al reducirse la inercia, se reduce también el torque en la misma proporción. `originalInertia` debe ser positiva y capturarse después de preparar el personaje a tamaño normal. Esta solución estabiliza la respuesta al input, pero no mantiene por sí sola la masa ni la respuesta a los impactos.

### Propuesta para cumplir el objetivo de cambiar solo el tamaño

Para este juego, separaría la geometría del jugador de sus parámetros de movimiento. Mantendría `Player.localScale = (1, 1, 1)` y aplicaría el tamaño mediante un único método del jugador:

1. Escala el contenedor visual `Characters` respecto a su escala base. Así se conserva la escala propia 0.9 y el desplazamiento del segundo personaje.
2. Modifica directamente el tamaño y el offset de la cápsula, y el radio y el offset de la cabeza, desde el perfil seleccionado.
3. Desactiva `Use Auto Mass` y utiliza una masa fija. Como punto de partida, mide la masa normal en Play Mode; la escena serializa aproximadamente 2.235419.
4. Define un centro de masa y una inercia de referencia a tamaño normal, y restáuralos después de cambiar la geometría. Desactivar la masa automática no basta para garantizar una inercia constante.
5. Conserva `linearVelocity` y `angularVelocity` en el instante de la transformación. No cambies gravedad, damping, velocidad del effector, boost, restricciones ni materiales.
6. Aplica el torque en `FixedUpdate`. Con inercia fija, utiliza el torque normal, sin la compensación invertida.

El centro de masa se expresa en coordenadas locales. Conviene alinear el punto elegido para girar y el pivote desde el que escalas las formas. Si congelas un centro de masa muy desplazado, puede quedar fuera del personaje pequeño y hacer que visualmente gire alrededor de un punto extraño. Define ese punto al preparar el estado normal y úsalo en ambos tamaños. [Documentación de Rigidbody2D.centerOfMass](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Rigidbody2D-centerOfMass.html).

Este fragmento ilustra la operación central de tamaño. Requiere un componente del jugador con las referencias `rb`, `characters`, `board` (CapsuleCollider2D) y `head` (CircleCollider2D), y los valores base del perfil elegido. No es un script completo para añadir directamente:

```csharp
public void SetSizeMultiplier(float multiplier)
{
    float size = Mathf.Clamp(multiplier, 0.1f, 1f);
    if (Mathf.Approximately(size, currentSize)) return;

    Vector2 velocityBefore = rb.linearVelocity;
    float angularVelocityBefore = rb.angularVelocity;

    characters.localScale = baseVisualScale * size;
    board.size = baseBoardSize * size;
    board.offset = baseBoardOffset * size;
    head.radius = baseHeadRadius * size;
    head.offset = baseHeadOffset * size;

    rb.useAutoMass = false;
    rb.mass = normalMass;
    rb.centerOfMass = normalCenterOfMass;
    rb.inertia = normalInertia;
    rb.linearVelocity = velocityBefore;
    rb.angularVelocity = angularVelocityBefore;

    currentSize = size;
}
```

Antes de usarlo, inicializa `currentSize = 1`, guarda las escalas y dimensiones normales y establece `normalMass`, `normalCenterOfMass` y `normalInertia` después de preparar los colliders del personaje. Una entrada repetida no vuelve a transformar un cuerpo que ya tiene ese tamaño.

Al modificar formas, Unity puede recalcular propiedades físicas. Comprueba masa, centro e inercia tanto justo después del cambio como en el siguiente paso de física. Si en tu versión la reconstrucción sobrescribe las referencias, reaplica esas tres propiedades después de actualizar las formas y antes del siguiente torque. No restaures la velocidad antigua cada frame: eso cancelaría la gravedad y los impactos posteriores.

Si en lugar de modificar las dimensiones escalas un Transform que contiene colliders y necesitas realizar una consulta física inmediatamente, debes sincronizar ese cambio con `Physics2D.SyncTransforms()`. No lo llames cada frame por defecto. El proyecto tiene `Auto Sync Transforms` desactivado. [Documentación de Physics2D.SyncTransforms](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Physics2D.SyncTransforms.html).

Para el torque con inercia fija, una versión que conserva el control actual por dirección sería:

```csharp
void PlayerTorque()
{
    if (Mathf.Approximately(moveInput.x, 0f)) return;

    float direction = -Mathf.Sign(moveInput.x);
    rb.AddTorque(direction * torqueAmount, ForceMode2D.Force);
}
```

Con `ForceMode2D.Force`, no multipliques ese torque por `Time.deltaTime` al trasladarlo a `FixedUpdate`; la integración temporal corresponde al motor físico.

### El portal solo debería solicitar la transformación

Su responsabilidad sería identificar el Rigidbody del jugador y pedir `SetSizeMultiplier(sizeMultiplier)` al componente que controla la forma. Usa `other.attachedRigidbody` para llegar a `Player`, incluso si más adelante sus colliders pasan a ser hijos. El método de tamaño debe ser seguro ante varias entradas de los colliders.

Un segundo portal puede solicitar tamaño 1 para restaurar la forma. Las dimensiones siempre se calculan desde la base del personaje, sin multiplicar repetidamente las dimensiones actuales. Antes de agrandar al jugador dentro de un túnel, comprueba que la forma resultante cabe; si no, aplaza la restauración hasta una zona libre.

### Relación con las vueltas y los puntos

`CalculateFlips`, líneas 54-67, acumula cambios de ángulo, cuenta una vuelta cuando supera 340 grados en valor absoluto y reinicia el acumulador a 0. La escala por sí sola no cambia el ángulo; el aumento de giro provocado por la inercia y el torque sí altera la velocidad a la que se alcanzan los puntos.

Hay detalles propios de esa mecánica que conviene tener presentes: el umbral actual es 340, se descarta el ángulo sobrante al reiniciar a 0, y las vueltas se cuentan también estando sobre el suelo. Si quieres vueltas completas y aéreas, habrá que definir 360 grados, conservar el sobrante y utilizar un estado de contacto fiable para delimitar el salto. No es necesario cambiar estas reglas para arreglar el tamaño.

Además, `ScoreManager.AddScore` sustituye el texto por el valor recibido; no suma una puntuación interna. Actualmente `flipCount * 100` funciona como total de vueltas de la sesión, aunque el nombre del método sugiera que añade puntos.

### Qué se puede mantener igual y qué cambia al ser más pequeño

Se pueden conservar la aceleración gravitatoria, las velocidades en el instante del portal, la respuesta al input de giro y los parámetros de boost y amortiguación. La caída libre y el control en el aire deberían resultar equivalentes entre tamaños.

Al cambiar la hitbox sí cambian los lugares y los momentos de contacto con suelo y obstáculos. Por eso no se puede garantizar una trayectoria idéntica después de colisionar: pasar por un hueco antes imposible es precisamente un cambio de interacción. La transformación tampoco debería borrar las partículas activas ni escalar sus emisores accidentalmente; conservar la raíz de `Player` evita propagar esa escala a todos los efectos.

### Qué comprobar después

1. En una caída sin contactos, cruza el portal y compara `mass`, `inertia`, `centerOfMass`, `gravityScale`, `linearVelocity` y `angularVelocity` antes y después. Solo debe cambiar la geometría; las velocidades seguirán evolucionando normalmente en los pasos posteriores.
2. Compara el giro al mantener la misma dirección durante el mismo tiempo, lejos del terreno, a tamaño 1 y a tamaño 0.5.
3. Comprueba que repetir una entrada mantiene 0.5, en vez de producir 0.25, y que un portal de restauración recupera las dimensiones originales.
4. Repite con ambos personajes. Comprueba que el multiplicador se aplica sobre su propio perfil y que la cabeza sigue alineada.
5. Prueba el túnel estrecho y la restauración, incluyendo una salida con poco espacio.
6. Repite las caídas rápidas a tamaño pequeño con `Continuous`, porque el collider reducido aumenta el riesgo de atravesamientos con detección discreta.

## Orden recomendado de implementación

1. Ajusta la detección continua y confirma la geometría del suelo con una caída reproducible.
2. Traslada las fuerzas a `FixedUpdate` y establece una sensación de giro normal como referencia.
3. Implementa los perfiles de hitbox y una única inicialización del jugador.
4. Corrige la meta, el máximo desbloqueado, los botones disponibles y la recarga de la escena al morir.
5. Centraliza el tamaño, conserva los parámetros físicos y retira la compensación de torque invertida.
6. Ejecuta las pruebas de cada apartado en `Level1` y `Level2` antes de ampliar los niveles.

La guía solo añade este documento. Los resultados del gameplay y los ejemplos propuestos necesitan validación en Unity al implementar los cambios.
