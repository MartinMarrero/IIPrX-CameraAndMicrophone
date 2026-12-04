# IIPrX — Cámara y micrófono en Unity

En este proyecto se exploran distintas formas de incorporar dispositivos del
equipo a una escena de Unity. La cámara web muestra su imagen sobre el material
de un objeto que hace de televisor y permite guardar capturas; el micrófono
graba audio para reproducirlo después; y un personaje reproduce un sonido al
entrar en contacto con un objetivo.

La demostración reúne el funcionamiento del proyecto en un único vídeo:

[Ver la demostración completa](video/Execution.mp4)

## Qué incluye

### Cámara web y capturas

El script `TV` obtiene el material del objeto, crea una `WebCamTexture` y
consulta las cámaras disponibles. Al pulsar **S**, asigna la imagen de la cámara
al material y empieza la transmisión. **P** la detiene. Mientras está activa,
**X** guarda una captura PNG.

La lógica de captura comprueba que la cámara esté transmitiendo y que haya
llegado un fotograma nuevo antes de guardar la imagen:

```csharp
if (webcamTexture.isPlaying &&
    webcamTexture.didUpdateThisFrame)
{
    Texture2D snapshot = new Texture2D(
        webcamTexture.width,
        webcamTexture.height
    );

    snapshot.SetPixels(webcamTexture.GetPixels());
    snapshot.Apply();

    System.IO.File.WriteAllBytes(
        savePath + captureCounter.ToString() + ".png",
        snapshot.EncodeToPNG()
    );
}
```

Los archivos se guardan en la carpeta persistente de la aplicación, indicada
por `Application.persistentDataPath`. El contador empieza en `1` cada vez que
se ejecuta el proyecto, por lo que las capturas pueden reemplazar archivos con
el mismo nombre de una ejecución anterior.

### Grabación y reproducción de audio

`Recorder` inicia la captura del micrófono al arrancar la escena. Unity graba en
bucle en un clip de 10 segundos y usa una frecuencia de muestreo de 44.100 Hz.
Al pulsar **R**, el clip se asigna al `AudioSource` y se reproduce; al pulsar
**C**, se detiene la captura del micrófono.

```csharp
recordedClip = Microphone.Start("", true, 10, 44100);
```

En esta llamada, el primer argumento vacío deja que Unity elija el dispositivo
predeterminado y `true` habilita la grabación en bucle. El objeto que lleva
`Recorder` debe tener también un componente `AudioSource`.

### Sonido al alcanzar un objetivo

El script `WarriorSound` escucha las entradas a un trigger. Solo reproduce el
sonido cuando el objeto que entra tiene la etiqueta `Objective`:

```csharp
private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Objective"))
    {
        audioSource.Play();
    }
}
```

Así, el sonido queda ligado al evento de la escena, en lugar de reproducirse
continuamente. El objeto con este script necesita un `AudioSource` con un clip
asignado; además, configura el collider correspondiente como trigger y asigna
la etiqueta `Objective` al objeto que debe activarlo. Para que Unity envíe el
evento de trigger, al menos uno de los dos objetos involucrados debe tener un
`Rigidbody`.

## Cómo probarlo en Unity

1. Abre la escena del proyecto y comprueba que los objetos tienen sus
   componentes configurados.
2. Para la prueba de cámara, añade `TV` al objeto que actuará como pantalla.
   Debe tener un `Renderer` y un material visible. Pulsa **S** para iniciar la
   cámara, **X** para guardar una captura y **P** para detenerla.
3. Para la prueba de micrófono, añade `Recorder` a un objeto con `AudioSource`.
   Inicia la escena, habla durante la grabación y pulsa **R** para escuchar el
   clip. Pulsa **C** para detener la captura.
4. Para probar el sonido del personaje, configura el `AudioSource`, el trigger
   y la etiqueta `Objective`, y luego haz que el personaje entre en ese trigger.

Los controles de teclado se leen con `Input.GetKeyDown`, así que se ejecutan
una vez por pulsación:

| Tecla | Acción |
| --- | --- |
| **S** | Iniciar la cámara web y mostrar su imagen en el televisor |
| **P** | Detener la cámara web |
| **X** | Guardar una captura de la cámara activa |
| **R** | Reproducir el clip capturado por el micrófono |
| **C** | Detener la captura del micrófono |

## Requisitos y notas

- Concede a Unity o a la aplicación los permisos para usar la cámara y el
  micrófono. Sin esos permisos, los dispositivos pueden no entregar imagen o
  audio.
- La cámara se crea sin seleccionar un dispositivo concreto. Si hay varias
  cámaras, el script las muestra en la consola, pero utiliza la selección
  predeterminada de Unity.
- Las capturas se guardan fuera de la carpeta del proyecto, en
  `Application.persistentDataPath`; la ubicación exacta depende de la
  plataforma.
- `Recorder` captura en bucle en un clip de 10 segundos. La tecla **C** llama
  a `Microphone.End`, pero el script no reinicia la captura después de
  detenerla; para grabar otra vez, vuelve a iniciar la escena.

## Scripts

- [`scripts/TV.cs`](scripts/TV.cs): muestra la cámara web sobre un material y
  guarda capturas PNG.
- [`scripts/Recorder.cs`](scripts/Recorder.cs): captura audio del micrófono y
  permite reproducirlo o detener la grabación.
- [`scripts/WarriorSound.cs`](scripts/WarriorSound.cs): reproduce un sonido
  cuando el personaje entra en contacto con un objeto etiquetado como
  `Objective`.