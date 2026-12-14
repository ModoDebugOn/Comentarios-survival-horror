# Lo habéis dicho vosotros

Dos comentarios de espectadores convertidos en dos demos de Unity con ambientación de survival horror: una
compañera a la que los enemigos pueden ver o no, y un personaje que gira la cabeza hacia lo que tiene cerca.

![El cono de visión pasa sobre la compañera invisible y la cabeza gira hacia una nota](Docs/demo.gif)

**Las reglas y sus números son de estas demos**, no de ningún juego comercial. Proyecto de divulgación; todo lo que
sale en pantalla es propio.

## Qué muestra
- **La escolta:** qué ve cada enemigo (cono de visión tapado por los muebles), a quién elige como objetivo y qué
  cambia cuando la compañera es invisible para ellos. Se le puede pedir que espere o que se esconda.
- **La mirada:** cada objeto de interés tiene una zona en el suelo; dentro de ella la cabeza gira hacia él, con un
  tope en el cuello y prioridades cuando hay varios.

## Cómo probarlo
1. Clona el repositorio y ábrelo con Unity 6000.6.8f1.
2. Abre `Assets/_Project/Scenes/Escort/Escort.unity` (escolta) o `Assets/_Project/Scenes/Gaze/Hallway.unity`
   (mirada) y pulsa Play.

## Controles
| Acción | Entrada |
|---|---|
| Moverse | WASD |
| Capturar el ratón / soltarlo | clic / Esc |
| Apuntar y disparar (`Escort`) | botón derecho y botón izquierdo |
| Pedir a la compañera que espere / que se esconda (`Escort`) | E / F |
| Compañera invisible (`Escort`) · giro de cabeza sí o no (`Hallway`) | V |
| Cambiar de cámara | C |
| Examinar | Espacio |
| Capas de debug: todas / una a una | Tab / 1-4 |
| Reiniciar | R |

## Estructura
- `Assets/_Project/Scripts` — código: Domain, Application, Presentation, Infrastructure y el generador de escenas
  (`Editor`). Las pruebas en EditMode están en `Scripts/Tests`.
- `Assets/_Project/Scenes` — las dos escenas.
- `Docs` — imágenes del README.

## Licencia
MIT — consulta [LICENSE](LICENSE). La tipografía Courier Prime tiene su propia licencia (SIL OFL), en
`Assets/_Project/Fonts`.
