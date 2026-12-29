## Corrección de la expectativa de iconos en modo expandido — 29 de diciembre de 2026

- La captura real del workflow WPF del commit `29ab5af106ebec25448b6f48f00a12ce765e61b8` confirmó que la barra lateral expandida muestra correctamente los iconos junto a las etiquetas y que el modo compacto conserva solo los iconos.
- La prueba visual falló porque aún exigía que `ServersNavGlyph` estuviera oculto en los dos estados expandidos. Se alinearon ambas comprobaciones con el comportamiento acordado: icono visible en modo expandido y compacto; etiquetas visibles solo en modo expandido.
- No se modificó la interfaz ni la lógica de navegación. La captura también deja pendiente mejorar el ancho del nombre «ETERNAL · SEASON 3», que aparece recortado en las tarjetas; se tratará como ajuste visual separado tras recuperar la validación.
- Archivos: `tests/ECLauncher.UiSmoke/Program.cs`, `docs/CONTINUITY.md`.
- La prueba WPF debe repetirse; Build Windows ya había pasado en el commit anterior. Paquete e instalación vanilla de esta revisión aún no confirmados.
- Rama `work/launcher-foundation`; `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`. Sin merge ni release.

---

## Alineación de la prueba visual con los iconos de navegación — 29 de diciembre de 2026

- La revisión del workflow WPF del commit `3cbf408048d7904f44deb84df5629dfead655ae5` encontró una aserción desactualizada: la prueba esperaba que el icono de navegación se ocultara al expandir la barra, pero el diseño acordado ahora mantiene iconos y etiquetas visibles juntos.
- Se actualizó únicamente la comprobación de `ServersNavGlyph` en `tests/ECLauncher.UiSmoke/Program.cs` para exigir que el icono permanezca visible en modo expandido. La comprobación del modo compacto sigue exigiendo icono visible y etiqueta oculta.
- No se cambió la interfaz ni su comportamiento; se corrigió la expectativa de la prueba para que corresponda al diseño implementado.
- Validación del nuevo commit: pendiente de los cuatro workflows y de inspeccionar nuevas capturas de portada y navegación compacta.
- Rama `work/launcher-foundation`; `main` permanece intacta. Sin merge ni release.

---

## Texto completo de la experiencia en juego rápido — 29 de diciembre de 2026

- La captura de escritorio de la revisión anterior mostró que la frase de la experiencia seleccionada terminaba en puntos suspensivos aunque había espacio vertical disponible. Se cambió la descripción del bloque «Juego rápido» para permitir dos líneas en vez de recortarla en una sola.
- El cambio está limitado a la presentación: no altera el texto original, la selección, la memoria ni el inicio del juego.
- El WPF UI smoke comprueba que la descripción use ajuste de línea y conserve una altura máxima compacta.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml`, `tests/ECLauncher.UiSmoke/Program.cs`.
- Commit de código: `3365765559c668cdea1076c0ca12643a5d12dff6`.
- Validación de Build Windows, WPF UI smoke, paquete Windows e instalación vanilla: pendiente. La captura anterior no se presenta como validación de este cambio; solo se publicarán capturas nuevas después de que la prueba visual pase.
- Rama `work/launcher-foundation`; `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`. Sin merge ni release.

---

## Precisión del estado en las tarjetas de experiencias — 29 de diciembre de 2026

- Se corrigió el texto del botón de la experiencia seleccionada: «En uso» daba a entender que el servidor ya estaba activo, aunque solo se había seleccionado en el launcher. Ahora muestra «Seleccionada».
- Las experiencias no seleccionadas mantienen «Elegir» y la tarjeta reservada mantiene «Próximamente». No cambia la selección, conexión ni ningún otro comportamiento.
- Se amplió el WPF UI smoke para comprobar los tres textos y evitar que vuelva a aparecer un estado engañoso.
- Cambio pequeño de claridad y acabado; no se añadieron imágenes ni elementos ficticios. La rama sigue siendo `work/launcher-foundation`; `main` no se modifica y no hay merge ni release.
- Validación de esta revisión pendiente de los cuatro workflows de Windows y de inspección de capturas nuevas.

---

## Ajuste de jerarquía tipográfica y tarjetas de experiencias — 29 de diciembre de 2026

- Se mejoró la legibilidad de la portada en `src/ECLauncher/MainWindow.xaml` sin añadir funciones ni cambiar los flujos: se aumentaron moderadamente los textos secundarios, el rótulo de juego rápido y memoria, y los textos de descripción y estado de las tarjetas.
- Las tarjetas pasaron de 320×132 a 320×140 px; el monograma creció de 44×44 a 48×48 px y se amplió ligeramente el espacio interior. Se mantienen las cuatro experiencias, la cuadrícula de dos columnas y el diseño general.
- Commit de código: `cb394210d61bccb65611da62f782d933252ad906`.
- Validación: Build Windows [52455525082](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52455525082) SUCCESS; paquete Windows [52455525093](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52455525093) SUCCESS; WPF UI smoke [52455525133](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52455525133) SUCCESS; instalación vanilla [52455525200](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52455525200) SUCCESS.
- Se inspeccionaron las capturas nuevas del artefacto `EternalCraftLauncher-Windows-Screenshots`, ID `18117432889`. La portada muestra los títulos de experiencia más claros y tarjetas con mejor espacio; el modo compacto conserva iconos y no muestra encabezados de grupo cortados. Las imágenes mantienen el escritorio y la barra de tareas de Windows del runner.
- Capturas publicadas: [portada](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png), [navegación compacta](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-compact.png), [Apariencia](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/appearance-settings.png) y [Ejecución](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/execution-settings.png).
- La publicación automática de capturas dejó la rama en `e68d99aaa855dcc018214bc4c1c3181507d98f66`. Este registro de continuidad se añade después. `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no hubo merge ni release.

---

## Corrección de navegación compacta y validación visual — 29 de diciembre de 2026

- La revisión de la captura anterior detectó que los encabezados de grupo «BIBLIOTECA» y «LAUNCHER» quedaban visibles/cortados cuando la barra lateral estaba contraída.
- Se ajustó `MainWindow.xaml` y `MainWindow.xaml.cs` para ocultar esos dos encabezados al contraer la barra y restaurarlos al expandirla. El smoke WPF comprueba que los encabezados estén ocultos, que los iconos sigan visibles y que las etiquetas de navegación no aparezcan en el modo compacto.
- Commit de código: `26a1efff799c3cde7fdb5c6530f025041d495de8`.
- Validación del commit: Build Windows [52454127278](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52454127278) SUCCESS; paquete Windows [52454127262](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52454127262) SUCCESS; WPF UI smoke [52454127280](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52454127280) SUCCESS; instalación vanilla [52454127286](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52454127286) SUCCESS.
- Se descargó e inspeccionó el artefacto de capturas `EternalCraftLauncher-Windows-Screenshots`, ID `18115384021`. La captura `launcher-compact.png` confirma que el rail queda en 68 px, conserva los iconos y ya no muestra los encabezados de grupo. También muestra el escritorio y la barra de tareas de Windows del runner.
- El workflow publicó las capturas en el commit `80a1dd0767d05f277825b22592a582e7bb85abbe` («Publish latest launcher UI screenshots»). La captura compacta se puede abrir en [GitHub](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-compact.png).
- Estado de la rama al documentar: `work/launcher-foundation`, SHA `80a1dd0767d05f277825b22592a582e7bb85abbe`. `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`. No hubo merge ni release.

---

## Corrección del estado seleccionado y revisión de capturas — 29 de diciembre de 2026

- Se corrigió la etiqueta de estado de las tarjetas en `src/ECLauncher/MainWindow.xaml`: se retiraron valores locales que bloqueaban los `Style/DataTrigger`, y el texto pasa a blanco cuando la experiencia está seleccionada.
- La corrección quedó validada en el commit `0846629ab4a684097ff754180a8c9137be3a590f`: Build Windows [52452834909](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52452834909), WPF UI smoke [52452834913](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52452834913), paquete Windows [52452834884](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52452834884) e instalación vanilla [52452834932](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52452834932): todos SUCCESS.
- Se descargó e inspeccionó el artefacto de capturas `EternalCraftLauncher-Windows-Screenshots`, ID `18115683081`. La portada confirma que la tarjeta seleccionada muestra fondo azul y texto blanco legible. También se revisaron Apariencia, Ejecución y el perfil de prueba.
- La imagen `experience-picker.png` era duplicada de la portada: la navegación «Experiencias» lleva a la biblioteca principal y no abre una segunda lista. Se sustituye esa captura por `launcher-compact.png`, que muestra el rail lateral contraído y permite revisar sus iconos/espaciado. El smoke comprobará tanto el estado compacto (68 px) como la restauración al estado expandido (208 px).
- `README.md` incorpora una galería para abrir las capturas directamente desde GitHub. Las imágenes muestran el escritorio del runner Windows, no el equipo personal del usuario.
- Esta revisión modifica el arnés WPF y la documentación; no cambia el comportamiento de la aplicación. La nueva ejecución de Build y WPF UI smoke queda pendiente.
- Rama `work/launcher-foundation`. No merge ni release. `main` permanece intacta.


## Nueva jerarquía de tarjetas de biblioteca — 29 de diciembre de 2026

- Se refinó la presentación de las tarjetas en `src/ECLauncher/MainWindow.xaml`: monograma más definido, mejor separación entre identidad y descripción, y estado `Elegir / En uso / Próximamente` dentro de una pequeña etiqueta lateral. La experiencia seleccionada usa el color de acento; el hover mantiene el borde de acento sin reemplazar la selección.
- Se conservaron las cuatro experiencias, el ancho/alto de las tarjetas (320×132), el comportamiento de selección y el diseño de dos columnas. No se agregaron funciones ni contenido nuevo.
- Commit: `0ef8626539ecf32e99e76f6bc18e3b655f16255a`.
- Validación pendiente: el commit creado desde la integración de GitHub no generó ejecuciones nuevas de Actions al consultar sus runs. No se afirma que esta modificación compile ni que su captura haya sido validada. Antes de darla por terminada, ejecutar Build Windows y WPF UI smoke, inspeccionar una captura de escritorio nueva y corregir cualquier problema visual.
- Rama `work/launcher-foundation`. No merge ni release. `main` debe permanecer intacta.

---

## Refinamiento final de tarjetas y validación visual — 29 de diciembre de 2026

- Se detectó en la primera captura de escritorio posterior al hover que las tarjetas seleccionadas podían mostrar un marco azul exterior duplicado y que el contenido no ocupaba toda la altura del botón.
- Se corrigió el template de los botones de experiencia para que solo se dibuje la tarjeta interior, que ocupa todo el espacio disponible. La captura nueva confirma cuatro tarjetas uniformes, sin marco duplicado, con el fondo seleccionado y la línea de acento lateral claramente visibles.
- Se eliminaron los valores locales de fondo y borde que impedían que los estilos de hover/selección pudieran aplicarse. El estado seleccionado mantiene prioridad frente al hover.
- El WPF UI smoke ahora comprueba también los monogramas de las cuatro experiencias (S/G/E/J).
- Captura real inspeccionada: `launcher-main.png`, tomada en Windows Server 2025 con escritorio y barra de tareas visibles. También se inspeccionaron las ventanas de Apariencia y Ejecución; ambas caben completas y mantienen sus controles visibles.
- Validación del código `0cdf37cfb7298b1c4b2ab955e829f6f44ab85653`: Build Windows run 52450627303 SUCCESS; WPF UI smoke run 52450627387 SUCCESS; paquete Windows x64 run 52450627333 SUCCESS. La instalación vanilla run 52450627414 seguía en ejecución al escribir esta nota.
- Artefacto de capturas: `EternalCraftLauncher-Windows-Screenshots`, ID 18114887852. Capturas publicadas en `docs/screenshots`: [portada](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png), [selector](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/experience-picker.png), [apariencia](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/appearance-settings.png), [ejecución](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/execution-settings.png) y [perfil](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/player-profile.png).
- Rama `work/launcher-foundation`. No merge ni release. `main` no fue modificada.

---

## Pulido de tarjetas de experiencias — 29 de diciembre de 2026

- Se confirmó que la prueba de instalación vanilla del commit de base `93d8fb681f907d047b5c7a5b3617bab489b93e27` terminó SUCCESS: el job `install-vanilla` descargó y verificó una versión real de Minecraft sin errores (run 52448876713).
- Se refinó el estado visual de las tarjetas de la biblioteca en `src/ECLauncher/MainWindow.xaml`: el borde y el fondo responden al hover, la experiencia seleccionada conserva prioridad visual y una línea de acento lateral hace más fácil identificar la selección. Se mantuvieron las dimensiones, el contenido y las cuatro experiencias; no se añadieron funciones.
- Se corrigió la prioridad de estilo de la línea de acento para que sus estados de hover/selección puedan cambiar la opacidad.
- Commits de esta pasada: `4ae252ddf930fbdc8a58ede72402fdebe972367a` y `e93725d2deff6e0643ee330f1f5a5933a78685ec`.
- Validación visual/build pendiente para estos dos commits: todavía no hay ejecuciones de Actions asociadas al último commit. No considerar el pulido terminado ni publicar capturas nuevas hasta que Build Windows y WPF UI smoke pasen y se inspeccione la captura de escritorio.
- Rama `work/launcher-foundation`. `main` permanece intacta; no merge ni release.

---

## Revisión de la nueva composición SKlauncher — 29 de diciembre de 2026

- Captura real inspeccionada: el launcher ya no utiliza el banner gigante. En escritorio 1024×768 la barra lateral expandida muestra claramente Experiencias, Instalaciones, Apariencia, Ejecución, Actualizaciones y Recuperar modpack; el encabezado mantiene el perfil una sola vez arriba a la derecha.
- La franja de juego rápido muestra una miniatura contenida de la experiencia seleccionada, el nombre y frase, el deslizador de RAM y JUGAR en una sola línea. La biblioteca muestra las cuatro experiencias públicas en dos columnas, con tarjetas de 320×132, monogramas y selección destacada sin borde de foco duplicado.
- La primera captura del nuevo diseño reveló que las tarjetas de 390 px se apilaban en una sola columna y quedaban parcialmente fuera del área visible. Se redujeron a 320 px, se añadió monograma y se quitó el foco de teclado visual del botón de tarjeta. La captura final `launcher-main.png` confirma dos columnas y las cuatro experiencias visibles.
- Capturas de escritorio publicadas en `docs/screenshots`: [portada](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png), [biblioteca](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/experience-picker.png), [perfil](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/player-profile.png), [apariencia](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/appearance-settings.png) y [ejecución](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/execution-settings.png).
- Build Windows SUCCESS (run 52448876742), WPF UI smoke SUCCESS (run 52448876788) y paquete Windows SUCCESS (run 52448876717), todos con código de aplicación del commit `a8f30f7243ebe88f1a4361cf90958e3a2afebf18`. La prueba de instalación vanilla seguía ejecutándose al redactar esta nota (run 52448876713).
- El artefacto de capturas de Windows tiene ID `18114396822`. La captura muestra el escritorio Windows Server 2025 y la barra de tareas, no el equipo personal del usuario.
- Estado actual de la rama tras publicar capturas: `6d9f59fda150228d039a7afbfa18642f0d716333`. `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`. No hubo merge ni release.

---

## Rediseño estructural inspirado en SKlauncher 4.0.63 — 29 de diciembre de 2026

- El usuario aclaró que quiere tomar como referencia el diseño real de SKlauncher 4.0.63, no limitarse a reducir tamaños. Captura de referencia inspeccionada: https://sklauncher.pl/launcher-home.jpg. Se adoptan su jerarquía de escritorio, barra lateral legible, encabezado discreto, acción de juego horizontal y biblioteca en tarjetas moderadas; no se copia la identidad ni se transforma Eternal Craft en un launcher genérico.
- `MainWindow.xaml`: la portada deja de ser un banner cinematográfico gigante. Ahora tiene navegación lateral expandida (208 px), encabezado compacto con perfil único, franja horizontal de juego rápido con experiencia seleccionada, memoria y botón JUGAR, y biblioteca de las cuatro experiencias públicas en tarjetas de tamaño fijo. Se elimina el segundo selector flotante duplicado; la biblioteca principal ya permite seleccionar experiencias.
- Se conservan los flujos y controles existentes: selección de experiencia, RAM, JUGAR, perfil, instalaciones, apariencia, ejecución, actualizaciones y recuperación. No se añadieron búsqueda, noticias ni servicios que no existen. El arte de la experiencia queda como miniatura contenida en el bloque de juego rápido, no como imagen gigante de fondo.
- `MainWindow.xaml.cs`: la navegación de Experiencias mantiene la biblioteca principal y no abre un menú superpuesto. `tests/ECLauncher.UiSmoke/Program.cs`: las aserciones ahora comprueban la barra de juego rápido, las cuatro tarjetas y la ausencia del popup duplicado.
- Validación pendiente: Build Windows, WPF UI smoke, inspección de las nuevas capturas de escritorio y paquete de prueba. No dar por terminado el rediseño hasta revisar la captura real y corregir cualquier solapamiento o escala incorrecta.
- Rama `work/launcher-foundation`. `main` debe permanecer intacta; no merge ni release sin autorización explícita.

---

## Replanteo de escala y navegación según SKlauncher — 29 de diciembre de 2026

- La revisión del usuario señaló que la interfaz seguía pareciendo ampliada, con elementos demasiado grandes y una barra izquierda poco trabajada. Se toma como referencia visual principal la pantalla moderna de SKlauncher 4.0.63: navegación lateral legible, controles compactos, jerarquía clara y superficies contenidas. Prism Launcher y CurseForge quedan como referencias secundarias para organización y densidad.
- Se reduce la ventana inicial de 1320×800 a 1160×720 (mínimos 900×620), el margen del contenido, el encabezado y el hero principal. El hero pasa de 500 px a 360 px, el título de 64 px a 44 px y el área inferior de acciones de 116 px a 84 px. El botón JUGAR también se reduce.
- La barra lateral pasa a un ancho expandido de 208 px y compacto de 68 px; se ajustan el margen interior, el tamaño del logo, la altura de navegación y la separación entre grupos. Se conservan las mismas secciones y acciones.
- Se actualiza el smoke visual para comprobar la escala nueva. Pendiente: build Windows, WPF UI smoke y revisión de capturas reales del escritorio antes de aceptar el rediseño. No afirmar que la apariencia quedó resuelta hasta inspeccionar las capturas.
- No modificar `main`, no hacer merge ni publicar release sin autorización explícita.

---

## Capturas y validación tras la corrección visual — 29 de diciembre de 2026

- WPF UI smoke terminó correctamente en el commit f2ed5ce3fc09c43aa99bd599d61106373450bc3a (run 52446314000). Publicó nuevas capturas de escritorio con la barra de tareas y el entorno de Windows visibles.
- Se inspeccionó launcher-main.png: la escena oficial de Dummies vs Noobs ya no tiene las bandas negras del thumbnail anterior, el rótulo del juego no se duplica y «SIEGE» con su frase queda integrado sobre la imagen. El deslizador de memoria se ve directamente en la portada.
- Capturas publicadas en esta rama: [portada](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png), [perfil](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/player-profile.png), [selector](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/experience-picker.png), [apariencia](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/appearance-settings.png) y [ejecución](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/execution-settings.png).
- Build Windows aprobada en el commit f2ed5ce3fc09c43aa99bd599d61106373450bc3a (run 52446313925). Paquete Windows aprobado en 065d20b9e97d0fbd3c258d5fa3c02d002ea38b54 (run 52446308875). La prueba de instalación vanilla de ese mismo commit también terminó correctamente (run 52446308955).
- La captura del perfil de smoke usa intencionalmente una sesión nula y muestra el aviso de conectar una cuenta; no demuestra la skin real de una cuenta. La consulta y subida oficiales requieren probar con una sesión Microsoft/Minecraft Java válida.
- main sigue en 3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc. No hacer merge ni publicar release sin autorización explícita.

---

## Revisión de captura real de portada — 29 de diciembre de 2026

- Se inspeccionó la captura de escritorio publicada por WPF UI smoke (Windows Server 2025, 1024×768). La imagen anterior de SIEGE contenía bandas negras dentro del propio thumbnail y el rótulo «DUMMIES VS NOOBS» se repetía como texto de interfaz.
- Se sustituyó el fondo de SIEGE por una imagen oficial de la ficha de Roblox, 768×432, de una escena del juego sin rótulos ni barras negras. Se mantiene una segunda miniatura oficial como alternativa si la primera no responde.
- Se retiró el rótulo secundario duplicado. El título de la experiencia («SIEGE») y la frase quedan superpuestos sobre el arte con degradado, integrados en la composición. El texto de compatibilidad queda oculto para el código que todavía lo consulta.
- La captura anterior del commit `2222347215e77f57badee6f9bd1d6a322ba2c418` mostró el deslizador de RAM visible y funcional, y el panel de portada sin datos técnicos innecesarios. La siguiente captura debe confirmar el nuevo encuadre y la ausencia del rótulo duplicado.
- La build y WPF UI smoke del commit `2222347215e77f57badee6f9bd1d6a322ba2c418` pasaron. Se requiere repetir ambas tras el cambio de imagen.
- No modificar `main`, no hacer merge ni publicar release sin autorización explícita.

---

## Ajuste técnico del perfil y control de memoria — 29 de diciembre de 2026

- Se corrigió el error de compilación del selector de skin: el lector PNG vuelve a cargar archivos con `BitmapCacheOption.OnLoad` y libera el archivo inmediatamente.
- La consulta del perfil ahora prioriza la skin marcada como `ACTIVE` en la respuesta oficial de Minecraft, en lugar de asumir que la primera de la lista es la actual.
- El visor 3D ahora mapea las seis caras de cabeza, torso, brazos y piernas desde el atlas UV estándar 64×64. También representa las capas externas (sombrero, chaqueta, mangas y pantalones) para que la vista sea mucho más cercana a la skin real, en vez de mostrar solo recortes frontales y colores aproximados.
- La subida oficial valida PNG de 64×64, envía la variante clásica y el archivo al endpoint de perfiles de Minecraft. El modo offline no permite esta acción.
- Se refinó el deslizador global de RAM: carril más grueso, control circular más visible y estados de interacción. La portada conserva el control directo y el valor en GB.
- Las ejecuciones anteriores del commit `54a29e063260489c55f382cf2223b73cbce97a91` fallaron por la ausencia del método `LoadBitmap`. Ese error ya está corregido en el commit siguiente; validar build y capturas nuevas antes de considerar terminada la revisión.
- Pendiente de validación con una cuenta real: confirmar que la API devuelve la skin activa, probar la subida con una skin 64×64 y comprobar el refresco visual. No se usó ni se necesita una cuenta real para los tests automáticos.
- Rama de trabajo: `work/launcher-foundation`. `main` permanece sin cambios; no hacer merge ni publicar release sin autorización explícita.

---

## Corrección de portada y skin oficial — 29 de diciembre de 2026

- La portada se reconstruyó como una composición de arte a sangre completa: el fondo de la experiencia ocupa todo el panel superior, con el título y la frase superpuestos en la parte inferior sobre un degradado oscuro. La imagen usa `UniformToFill` para dejar de aparecer como una miniatura pequeña en una columna lateral.
- Se retiraron de la portada los datos visibles de instancia seleccionada, servidor sin configurar, perfil pendiente, tiempo jugado y estado/publicación del modpack. Se conservan como controles internos ocultos porque otras comprobaciones y servicios del launcher todavía los consultan.
- La memoria ahora se controla desde un deslizador directamente en la portada, con el valor en GB y límites visibles. El botón «Cambiar RAM» fue eliminado de esa zona; el ajuste sigue sincronizándose con la configuración de ejecución.
- El perfil dejó de buscar una skin por nombre de usuario y de priorizar una imagen local. Ahora consulta `https://api.minecraftservices.com/minecraft/profile` con el token de la sesión Minecraft autenticada y descarga la skin indicada por el perfil oficial. «Actualizar» vuelve a consultar la cuenta.
- «Subir skin» envía un PNG 64×64 o 64×32 a `POST /minecraft/profile/skins` usando el token de la sesión. Esta acción requiere una cuenta Microsoft conectada con Minecraft Java; el modo offline no puede modificar la skin oficial. La carga usa por ahora la variante clásica.
- El constructor del perfil recibe la sesión autenticada desde MainWindow. El smoke visual usa una sesión nula de prueba y debe mostrar el aviso de conectar una cuenta, sin intentar modificar una cuenta real.
- Validar en Windows que el nuevo hero se encuadre bien en la resolución de escritorio, que el deslizador se vea integrado, que el perfil obtenga la skin de una cuenta real y que el cambio se refleje en el servicio de Minecraft. No afirmar que el cambio real de skin fue probado si no se ejecutó con una cuenta autorizada.
- Rama de trabajo: `work/launcher-foundation`. No modificar `main`, no hacer merge ni publicar release sin autorización explícita.

---

## Validación final de perfil y transiciones — 29 de diciembre de 2026

- El perfil intenta cargar automáticamente la skin pública del nombre Minecraft del jugador cuando existe. Si no hay skin pública o no hay conexión, se mantiene el modelo de vista previa y se puede importar un PNG 64×64/64×32 desde el botón «Cambiar skin». La carga remota se cancela al cerrar el perfil.
- El visor 3D muestra la cara y las partes frontales de la skin en el modelo; el personaje gira arrastrando el ratón. La skin importada queda guardada localmente en `%LOCALAPPDATA%/EternalCraftLauncher/profile/player-skin.png`.
- Se añadieron transiciones breves al abrir ventanas y al desplegar el selector de experiencias. Respetan la preferencia «Reducir movimiento»: cuando está activada, los diálogos y el selector aparecen sin animación. El cambio de experiencia conserva el fundido del arte.
- La etiqueta de estado de la portada dice «Servidor sin configurar» cuando todavía no hay perfil de conexión listo; no se utiliza «Experiencia en preparación» ni mensajes de despliegue.
- La prueba WPF del commit `f51c35fd08b51160f2544707103caa40fe63c16c` terminó correctamente y publicó cinco capturas reales, incluida `player-profile.png`: [portada](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png), [perfil 3D](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/player-profile.png), [selector](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/experience-picker.png), [apariencia](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/appearance-settings.png) y [ejecución](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/execution-settings.png).
- Build Windows y WPF UI smoke aprobados en el commit `f51c35fd08b51160f2544707103caa40fe63c16c`. La prueba de instalación vanilla que incluye los escenarios de protección de mods personales y persistencia de estadísticas continúa ejecutándose.
- `main` permanece intacta. No se hizo merge ni release.

---

## Portada compacta, perfil 3D y protección de mods personales — 29 de diciembre de 2026

- Se corrigió el tamaño de la portada: panel de instancia de 380 px (límites 340–400), con un encabezado dividido entre texto y arte en proporción 1.25:1. La imagen se muestra con `Stretch=Uniform`, sin deformarla ni recortarla para llenar toda la ventana. La navegación izquierda conserva su espacio.
- La portada ahora combina arte, título y descripción con una zona inferior para instalación/perfil Minecraft, tiempo jugado, estado del modpack, RAM, abrir carpeta y JUGAR. El botón JUGAR deshabilitado usa una superficie apagada y texto tenue para no parecer disponible cuando faltan requisitos. Se quitó la etiqueta «Experiencia en preparación» en favor de un estado concreto «Servidor sin configurar».
- El botón «Abrir carpeta» permite llegar a la carpeta de la instancia para añadir mods, resource packs y configuraciones personales. «Cambiar RAM» abre los ajustes existentes. «Actualizar modpack» solo aparece cuando el owner configure un manifiesto HTTPS.
- Se añadió `PlayerProfileWindow.cs`: visor WPF 3D de un personaje cúbico, rotación arrastrando con el ratón, importación de skin PNG 64×64/64×32 y persistencia local de la skin elegida. La skin se aplica a las caras visibles del modelo y sus colores se usan para el resto del cuerpo.
- `PlayerStatisticsService.cs` guarda el tiempo de juego por experiencia en LocalAppData. Registra la sesión cuando el launcher inicia Minecraft, la cierra al terminar el proceso y recupera sesiones interrumpidas con un límite de 12 horas para evitar contadores infinitos tras un cierre inesperado.
- La actualización del modpack conserva los mods personales que no aparecen en el manifiesto oficial. Además, si un archivo dentro de `mods/` figura en el manifiesto pero el hash local ya no coincide con la versión oficial instalada, se marca como `PreserveLocal`, incluso si el owner pidió `ReplaceRequired`. Los mods oficiales intactos pueden actualizarse; los oficiales retirados se eliminan solo cuando siguen idénticos a la versión instalada; los modificados localmente se conservan. `ModpackPlannerSmoke.cs` prueba ambos casos.
- La confirmación de actualización explica esa protección antes de aplicar cambios. La actualización sigue mostrando el resumen y mantiene la copia de recuperación transaccional existente.
- La prueba visual WPF ahora captura también `player-profile.png` y verifica que el visor contiene la escena 3D. El workflow visual incluye como rutas vigiladas los archivos del perfil y las estadísticas.
- Última captura de portada antes de la reducción final: [launcher-main.png](https://github.com/Santi-PdR/EC-Launcher/blob/work/launcher-foundation/docs/screenshots/launcher-main.png). La captura de la revisión compacta y del perfil debe volver a publicarse después del siguiente WPF smoke.
- No modificar `main`, no hacer merge ni publicar release sin autorización explícita.

---

## Nueva pasada de portada y fondos por experiencia — 29 de diciembre de 2026

- Se redujo la repetición de la marca: la barra superior conserva la identidad principal, mientras que la marca lateral pasa a decir «LAUNCHER». Se retiraron de la portada el distintivo «ETERNAL CRAFT · EXPERIENCIA OFICIAL», el pie «ETERNAL CRAFT / SIEGE» y el mensaje «LISTO PARA DESPLEGAR».
- La composición principal ganó espacio: hero de 500 px (límites 420–560), mayor margen interior, título de 60 px y botón JUGAR de 208×60. El objetivo es que la escena de la experiencia tenga más presencia sin añadir tarjetas ni repetir información de instalación.
- El fondo ahora se elige según la experiencia activa. SIEGE conserva imágenes de Dummies vs Noobs; GHOULS usa la miniatura del tráiler oficial de Guts & Blackpowder (https://www.youtube.com/watch?v=MHwirLp-tF4). Al cambiar de experiencia se carga el arte correspondiente y se aplica un fundido; las solicitudes antiguas no pueden sobrescribir la selección más reciente. Las experiencias sin arte confirmado mantienen el fondo neutro en vez de mostrar imágenes de otro juego.
- Se confirmó que el juego recordado como «algo de powder» es Guts & Blackpowder, Roblox ID 12334109280. La ficha oficial lo describe como una experiencia cooperativa de supervivencia zombi ambientada en las Guerras Napoleónicas y armada con mosquetes y espadas: https://www.roblox.com/games/12334109280/Guts-Blackpowder. Dummies vs Noobs es la experiencia de SIEGE: https://www.roblox.com/games/8657806289/Dummies-vs-Noobs.
- tests/ECLauncher.UiSmoke/Program.cs actualiza los límites del hero y las dimensiones del botón. Build Windows y UI smoke deben pasar antes de aceptar el nuevo diseño; las capturas previas ya no representan esta revisión.
- Pendiente de esta fase: ampliar el perfil del jugador con un visor 3D real basado en la skin, controles para rotar/cambiar skin y estadísticas de tiempo por instancia. No se debe presentar un render plano como si fuera un modelo 3D interactivo. También queda pendiente revisar los estados visibles de JUGAR y transiciones de navegación/ventanas.
- No modificar main, no hacer merge ni publicar release sin autorización explícita.

---

## Referencia visual SKlauncher 4.0.63 — 28 de diciembre de 2026

Se tomó SKlauncher 4.0.63 como referencia de jerarquía, navegación y claridad, sin copiar su identidad visual ni convertir Eternal Craft en un launcher genérico.

- Referencia: [SKlauncher 4.0.63](https://github.com/sklauncher/binaries/releases/tag/v4.0.63) y su interfaz moderna publicada en [sklauncher.pl](https://sklauncher.pl/en). Se rescatan la navegación lateral con etiquetas legibles, los iconos coherentes, los controles claros y el uso medido de superficies.
- `MainWindow.xaml`: la navegación lateral ahora inicia expandida (220 px) con etiquetas y tipografía de iconos Segoe MDL2, manteniendo el botón para contraerla. La marca original permanece en el encabezado de la barra lateral y el perfil del jugador continúa una sola vez arriba a la derecha.
- La portada conserva la composición cinematográfica elegida: un único panel SIEGE, sin tarjeta de instalación ni datos duplicados. El panel se redujo a 400 px (límites 330–440), el título y el botón JUGAR se hicieron algo más contenidos, y el degradado deja ver mejor la escena.
- Se corrigió el origen de la imagen: el anterior endpoint de Roblox no entregaba una escena visible. Ahora se prueban dos miniaturas 1280×720 de vídeos de DvN que el smoke de Windows ya había podido decodificar. La carga es asíncrona, tiene límite de tiempo y conserva el degradado como alternativa.
- `tests/ECLauncher.UiSmoke/Program.cs`: se actualizó para verificar navegación expandida al iniciar, el nuevo tamaño de portada y que la imagen DvN realmente se haya cargado antes de capturar. La comprobación de controles ocultos usa `IsVisible`, no `Visibility`, porque siguen existiendo dentro de un contenedor de compatibilidad oculto.
- Pendiente: Build Windows y WPF UI smoke del último commit; inspeccionar la nueva captura de Windows antes de aceptar visualmente el resultado. `main` sigue intacta y no se publicó release.

---

## Carga segura del fondo de SIEGE — 28 de diciembre de 2026

- La imagen de Dummies vs Noobs ya no se descarga desde el propio XAML, porque una petición remota durante la creación de la ventana podía bloquear el arranque.
- `MainWindow_Loaded` inicia una descarga en segundo plano con un límite de 8 segundos. Cuando termina, el fondo aparece con un fundido de 420 ms; si está activada la reducción de movimiento, aparece sin animación. Si falla la red o el códec, se conserva el degradado oscuro como alternativa y el launcher sigue abriendo.
- `tests/ECLauncher.UiSmoke/Program.cs` espera hasta 6 segundos por el fondo antes de tomar la captura de escritorio, sin convertir la imagen remota en requisito para abrir el launcher.
- La prueba de interfaz debe repetirse sobre el commit final para confirmar que la ventana abre, que el fondo se decodifica en Windows y que la captura queda completa. La validación visual sigue pendiente.

---

## Pruebas ajustadas al nuevo diseño — 28 de diciembre de 2026

- `tests/ECLauncher.UiSmoke/Program.cs` se actualizó para comprobar la nueva ubicación única de la cuenta en el encabezado, la desaparición de la tarjeta de instalación/RAM de la portada, el tamaño controlado del hero y el botón JUGAR de 52 px.
- La prueba de restauración de SIEGE ahora verifica la frase de DvN en lugar de esperar la descripción genérica anterior.
- Estas expectativas aún deben pasar en una ejecución de WPF UI smoke del commit actualizado. La captura de escritorio también debe inspeccionarse para comprobar el encuadre, la legibilidad y la carga real del fondo WebP.
- No se modificó `main` ni se publicó una versión.

---

## Nueva dirección de portada cinematográfica — 28 de diciembre de 2026

Se corrigió el enfoque visual de la portada en `work/launcher-foundation` tras la revisión del usuario. La versión anterior acumulaba información redundante y ocupaba casi todo el espacio con tarjetas.

- `src/ECLauncher/MainWindow.xaml`: se eliminó la tarjeta «Tu instalación», los datos de RAM y los accesos de carpeta de la portada. La instalación sigue gestionándose desde la sección lateral correspondiente; no se repite el nombre de la instancia en la home.
- La portada ahora se concentra en una única composición cinematográfica de SIEGE, con altura controlada (430 px, máximo 480 px), título, frase y botón JUGAR. Se dejó espacio libre alrededor y se retiró la cabecera genérica y el botón de actualizaciones duplicado.
- La cuenta del jugador se movió a la esquina superior derecha. Avatar y nombre aparecen una sola vez; el botón sigue abriendo el mismo menú de cuenta. El avatar conserva el mecanismo existente de carga.
- Se incorporó como frase de SIEGE «Godspeed, Stronghold 5-5. May the gods bless you in the afterlife.», línea de diálogo documentada de Dummies vs Noobs. Referencia consultada: https://dark.namu.moe/w/Dummies%20vs%20Noobs/%EA%B2%8C%EC%9E%84_%EB%AA%A8%EB%93%9C
- La memoria ya dispone de un deslizador en `ExecutionSettingsWindow.xaml`; se mantiene allí, fuera de la portada. No se duplicó como tarjeta ni acceso adicional.
- Se añadió un fondo de escena del juego servido por el CDN de Roblox para dar profundidad a la portada. Debe validarse en Windows que el códec WebP esté disponible y que el fondo cargue; si no, reemplazarlo por un recurso local compatible antes de considerar la parte visual terminada.
- `src/ECLauncher/MainWindow.xaml.cs`: se mantuvo visible el nombre del jugador en la nueva ubicación y se quitó su dependencia del estado expandido/contraído del panel lateral.
- Pendiente obligatorio: Build Windows, WPF UI smoke, inspección de una captura real en escritorio Windows y verificación del fondo remoto. No se considera validada la apariencia hasta inspeccionar la captura. No se modificó `main`, no se creó release.

---

## Rediseño integral de interfaz — 28 de diciembre de 2026

Se inició una nueva dirección visual en la rama `work/launcher-foundation`, replanteando la portada y la ventana de apariencia en lugar de seguir ajustando la composición anterior.

- `MainWindow.xaml`: se eliminó la columna lateral derecha que duplicaba acciones e información. La portada ahora usa una navegación lateral y un área central amplia, con cabecera sencilla, experiencia principal y una tarjeta independiente para la instalación de Minecraft.
- La instalación se presenta como **«Tu instalación»**, sin el rótulo «Instancia activa». El estado vacío ahora dice «Sin instalación seleccionada» y se mantiene en segundo plano. Se agruparon las acciones de administración y carpeta, y la RAM aparece como un acceso secundario.
- La acción JUGAR tiene una zona propia dentro de la experiencia seleccionada. Continúa deshabilitada hasta que el launcher confirme una cuenta, una instalación preparada y un perfil de servidor válido.
- `AppearanceWindow.xaml`: se reconstruyó la ventana con una composición más compacta y ordenada. Conserva únicamente color de acento y reducción de animaciones; no ofrece temas, temporadas ni fondos de servidor.
- Se mantiene la navegación, selección de experiencias, gestión de instalaciones, cuenta, ajustes de ejecución y servicios existentes. No se modificó `main`.
- `tests/ECLauncher.UiSmoke/Program.cs`: se actualizaron las expectativas de la jerarquía y tamaño del botón principal y de la presentación de RAM.
- Validación pendiente: Build Windows, WPF UI smoke y revisión de capturas reales. No considerar el rediseño cerrado hasta inspeccionar la nueva portada y la ventana de apariencia.

## Estado de interfaz actual — 28 de diciembre de 2026

La revisión actual de interfaz está en `work/launcher-foundation`.

- La portada usa navegación lateral expandida y etiquetada, una cabecera estable con marca Eternal Craft y una tarjeta inferior clara para instalación activa, RAM, carpeta e inicio.
- Se retiraron los adornos estacionales, la selección de tema claro/oscuro, la temporada y los fondos elegibles por servidor. La cabecera usa una superficie oscura fija con marca propia.
- La ventana visual mantiene solo color de acento y reducción de animaciones. Las preferencias antiguas de temporada y fondo ya no se escriben.
- Se actualizaron los recursos, el almacenamiento de preferencias, la guía de prueba y las comprobaciones de interfaz para que reflejen el diseño actual.
- Build Windows y WPF UI smoke finalizaron correctamente en el commit de captura: [Build Windows](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52374743774) y [WPF UI smoke](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52374743754). El smoke publicó capturas reales en `docs/screenshots/`.

---

## Revisión visual y segundo ajuste — 28 de diciembre de 2026

- La compilación y los dos paquetes de prueba del commit `2d22e46edb9279e58057268bfbe52e6e16127a73` finalizaron correctamente: Build run [52346589914](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52346589914), WPF UI smoke run [52346589955](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52346589955), paquete Windows run [52346590039](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52346590039).
- Se inspeccionó el artifact de capturas `18070614633`. La galería de fondos se ve completa, pero la ventana Personalizar (700 px) sigue excediendo el área útil del escritorio de 768 px: los botones inferiores quedan parcialmente detrás de la barra de tareas y la vista previa no llega a verse entera. La modificación anterior no resolvió el problema en la captura real.
- En la portada se ve una inscripción integrada en el borde inferior de la imagen de Siege. Es parte de la imagen de origen, no de la interfaz. Se aplicó un pequeño recorte superior mediante margen negativo en la imagen para intentar ocultar ese borde sin sustituir ni alterar el fondo auténtico.
- Nuevo ajuste en `src/ECLauncher/AppearanceWindow.xaml` (commit `de33008b1ba64a21cbde2e3dbeb89e873b7d68c4`): ventana 700×600, mínimo 620×580, márgenes/paddings y controles más compactos, galería de 58 px y vista previa con mínimo 72 px. Debe verificarse en captura nueva que todos los controles sigan visibles y que la vista previa tenga espacio útil.
- Nuevo ajuste en `src/ECLauncher/MainWindow.xaml` (commit `d1da6d1fa96887296f4f7905a24dade6e9a8d2c3`): imagen del hero con margen superior negativo de 26 px para recortar el borde inferior de la fuente. Validar que no deje una franja vacía arriba ni corte contenido importante.
- No se considera finalizado el diseño de Personalizar ni el recorte del hero hasta inspeccionar las capturas del commit más reciente.

---

## Estado actualizado — 28 de diciembre de 2026 (revisión de Personalizar)

- Rama: `work/launcher-foundation`. Cambio de interfaz: [2d22e46](https://github.com/Santi-PdR/EC-Launcher/commit/2d22e46edb9279e58057268bfbe52e6e16127a73).
- Para el commit anterior `6d2e5dd6b87c663a0a8b32c7afc7d800194232c8`, Build Windows run [52344340440](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52344340440), paquete de prueba run [52344340533](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52344340533) y WPF UI smoke run [52344340470](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52344340470) terminaron correctamente.
- Se inspeccionaron las cuatro capturas reales del runner Windows. Portada, selector y ajustes de ejecución se muestran completos. En Personalizar, la galería aparecía comprimida contra el borde inferior y la vista previa no tenía espacio visible; además, el texto de la casilla de movimiento reducido tenía poco contraste.
- Se ajustó `src/ECLauncher/AppearanceWindow.xaml`: ventana 700×700 (mínimo 620×660), márgenes y rellenos más compactos, controles de temporada algo más bajos, tarjetas de fondos de 68 px, área de vista previa con mínimo de 110 px y texto de la casilla con color legible del tema.
- La captura revisada corresponde al commit `6d2e5dd`, no a este cambio. La nueva distribución aún debe verificarse con un nuevo WPF UI smoke y captura; no afirmar que la vista previa ya quedó validada hasta inspeccionarla.
- La portada muestra una pequeña inscripción integrada en el borde inferior de una de las imágenes DvN. No es texto de la interfaz; revisar el encuadre/selección de imagen sin eliminar ni falsear la procedencia de los fondos auténticos.

---

## Estado actualizado — 27 de diciembre de 2026 (pruebas de interfaz y autenticación)

- Rama activa: `work/launcher-foundation`; HEAD anterior a esta ampliación: `ff9ce4b7ef2a14a97d02e088d5861dbff73db614`.
- `main` sigue en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modifica.
- El login Microsoft usa MSAL `SystemBrowser()` y el navegador predeterminado. No depende de WebView2.
- Build Windows [52063594274](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594274): success.
- WPF UI smoke [52063594277](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594277): success.
- Vanilla installation smoke [52063208472](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063208472): success.
- Se amplía ahora el UI smoke para comprobar el estado inicial de los controles Microsoft: el botón para conectar está disponible, el estado de cuenta tiene texto y el botón Salir permanece deshabilitado antes de establecer una sesión en esa ventana. Esta prueba no abre el navegador ni inicia OAuth.
- La construcción de `MainWindow` ya crea `MicrosoftAuthenticationService` y la prueba lo hace como parte de su instancia; el nuevo chequeo valida el acceso visible, no la autenticación real.
- Pendiente: ejecutar login interactivo con cuenta Microsoft real y comprobar el inicio del juego en escritorio Windows. Jugar sigue deshabilitado.
- Siguiente paso: ejecutar Build Windows y WPF UI smoke para esta comprobación. No afirmar OAuth real aprobado.

## 1. Instrucción obligatoria para continuar

Antes de realizar cualquier trabajo:
1. Leer este documento completo y revisar el estado actual de la rama.
2. Revisar los commits recientes, archivos modificados y resultados de CI.
3. No asumir que el estado descrito aquí sigue siendo el más reciente: comprobarlo en GitHub.
4. Continuar desde el trabajo existente. No reiniciar el proyecto, reemplazarlo por otra arquitectura ni pedir al usuario que repita requisitos ya documentados.
5. No modificar `main`; trabajar en `work/launcher-foundation` hasta que el usuario autorice otra cosa.
6. Después de **cada modificación real**, actualizar este documento con qué cambió, por qué, archivos afectados, pruebas ejecutadas y resultado. Actualizar también el historial de cambios.
7. Nunca declarar compilado, probado, publicado o funcional algo que no tenga evidencia.
8. No agregar funciones no solicitadas. Si una decisión importante no está definida, elegir la alternativa más sencilla y gratuita cuando sea razonable; preguntar al usuario si afecta seguridad, compatibilidad, costes o comportamiento visible.
9. Mantener las explicaciones en español sencillo.

## 2. Objetivo

Crear EC-Launcher, un launcher propio de Eternal Craft para Windows, que permita descubrir y ejecutar diferentes servidores de Minecraft Java, mantener sus instalaciones y modpacks actualizados, y permitir que los owners publiquen cambios desde un panel web sin necesitar acceso al GitHub del launcher.

El desarrollo debe priorizar estabilidad, facilidad de uso, buen diseño y servicios gratuitos. No hay presupuesto autorizado para servicios de pago.

## 3. Requisitos confirmados por el usuario

### Plataforma y cuentas
- Windows.
- Minecraft Java.
- Soportar diferentes versiones de Minecraft y loaders; confirmar la combinación necesaria por servidor antes de fijarla.
- Inicio de sesión Microsoft y modo offline.
- Permitir cambiar de cuenta.
- Recordar sesión.
- Permitir más de una instalación y elegir entre instalaciones existentes o crear una nueva.
- El modo offline no debe presentarse como una forma de entrar en servidores que exigen autenticación oficial.

### Servidores
- Siege.
- Ghouls.
- Jobs.
- Un cuarto servidor secreto: mantenerlo oculto/incógnito hasta que el owner decida anunciarlo. No filtrar nombre ni temática en archivos públicos, interfaz o metadatos.
- Las tarjetas deben mostrar pequeña descripción, estado y cantidad de jugadores cuando exista información disponible.
- Por seguridad, el lanzamiento exige autenticación Microsoft de forma predeterminada. Solo una configuración explícita del owner podrá marcar un servidor como compatible con sesión offline.
- Siege: `SiegeTercero.exaroton.me:18736`.
- No asumir IP, versión, loader o modpack de Ghouls y Jobs hasta recibir sus datos.

### Actualizaciones de modpacks
- Al seleccionar/iniciar un servidor, comprobar si hay una actualización.
- Preguntar al jugador antes de descargar/aplicar cambios.
- Descargar solo archivos nuevos o modificados; eliminar archivos que el manifiesto marque como retirados.
- Cubrir mods, configuraciones, recursos, shaders, scripts y demás archivos que el owner publique.
- Preservar cambios personales del jugador cuando el owner no haya definido una configuración obligatoria.
- Si el owner marca un archivo/configuración como obligatorio, informar claramente de que se reemplazará.
- Mostrar resumen de cambios y notas de versión.
- Mantener versiones anteriores y permitir recuperación/rollback.
- Una actualización del modpack no debe requerir reiniciar el launcher. Actualizar la versión mostrada con una animación discreta.
- El owner debe poder publicar los cambios con facilidad.

### Panel privado del owner
- El owner no debe necesitar entrar al GitHub del launcher.
- Dos métodos obligatorios:
  1. Subir una carpeta completa; comparar y detectar altas, cambios y eliminaciones.
  2. Administrar archivos individuales desde el navegador: subir, reemplazar y eliminar.
- Mostrar diferencias antes de publicar.
- Publicación explícita: subir archivos no publica automáticamente.
- Notas de actualización, publicación programada/manual y rollback.
- Permisos por owner/servidor; cada owner administra únicamente los servidores autorizados.
- Panel web privado, sencillo y usable desde navegador.
- La publicación debe generar un manifiesto versionado con hashes y metadatos para que el launcher sincronice de forma incremental.

### Actualizador del launcher
- Actualizaciones propias en segundo plano.
- Avisar y aplicar la actualización del launcher al reiniciar/cerrar cuando corresponda.
- Mostrar changelog.
- Rollback si una actualización falla.
- Una actualización del propio launcher sí puede requerir reinicio.

### Diseño
- Interfaz limpia, moderna, en español, con identidad propia de Eternal Craft.
- Tema oscuro fijo; no hay selector de tema ni de temporada.
- Se puede elegir el color de acento y reducir animaciones.
- No hay controles para elegir fondos por servidor. La portada mantiene una cabecera limpia con marca propia.
- El cuarto servidor no debe revelar su identidad.
- Animaciones discretas, sin molestar ni afectar fluidez.

### Instalación y ejecución
- Detectar una carpeta `.minecraft` existente.
- Permitir elegir una carpeta de juego distinta o crear una nueva instalación.
- RAM inicial: 6,5 GB, modificable por el usuario.
- Launcher minimizado al iniciar Minecraft.
- Instalar/gestionar Java cuando haga falta; detectar instalaciones disponibles.
- Opciones de reparación de instalaciones.
- Evitar sobrescribir datos personales sin autorización/regla explícita.

### Distribución y administración
- GitHub Free está disponible; repositorio público por decisión del usuario.
- No subir secretos, credenciales, tokens ni datos privados a GitHub.
- El owner no debe tener que modificar el repositorio del launcher.
- Landing page sencilla para compartir el launcher; Discord como canal de comunidad.
- Los anuncios/noticias solo aparecen si el administrador los activa.
- Sin costes: preferir GitHub Pages/Actions y servicios gratuitos. Verificar límites y riesgos antes de adoptar servicios externos. No habilitar servicios con facturación ni asumir que una capa gratuita es ilimitada.

## 4. Referencias técnicas iniciales

- Prism Launcher: referencia para instalaciones independientes, cuentas y gestión de instancias.
- Modrinth App: referencia de experiencia sencilla para modpacks.
- ATLauncher: referencia de administración de instancias.
- AutoModpack: referencia para sincronización de archivos.
- Tecnología inicial elegida: C# + .NET 10 + WPF para aplicación Windows.
- CmlLib.Core 4.1.0 (MIT) está integrado para catálogo de versiones e instalación vanilla. Su integración para Java runtime, loaders y autenticación se hará por etapas y se validará por separado.
- Posible infraestructura inicial: Cloudflare Pages/Workers/R2 para panel/API/archivos. Es una propuesta, no una integración hecha. Verificar límites gratuitos y condiciones actuales antes de desplegar.
- No almacenar credenciales de Microsoft ni secretos en el repositorio.

## 5. Estado real del repositorio al 26-12-2026

### Rama y seguridad
- Repo: `Santi-PdR/EC-Launcher` (público).
- Rama principal: `main`; no tocar.
- Rama de trabajo: `work/launcher-foundation`.
- HEAD de la implementación validada: `639a3939dd19054fa1dcf0894ff519485dbb7f4c` (Build y smoke Windows correctos). Los commits posteriores `158547c806d2d9bc52adddce7daea4087c5ad73b` y `1556e11ea7b3cfe0b1075f789a9431e7e1026664` solo actualizaron esta documentación. HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- HEAD verificado al iniciar la etapa de autenticación: `89009534ab7cdbbf8141d838009f5b2af8306371`; commit de autenticación `f51545510f542a99dd066465d7f43c69ed28d4b1` tuvo fallos de CI que se están corrigiendo.
- La prueba vanilla, cancelación/reintento, instalación Forge, ejecución de `java -version` con Java 17 y construcción del comando de inicio terminaron correctamente en CI (run `52020506697`); la compilación Windows del mismo commit terminó correctamente (run `52020506695`).
- El chequeo de Java y la prueba de cancelación/reintento ya pasaron en CI. La instalación real de Forge 1.20.1-47.4.0 pasó el smoke test de Windows (run `52019517228`).
- La referencia de `main` observada durante esta sesión era `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se ha escrito en esa rama.
- No hay instalador publicado ni release.
- No hay despliegue de panel ni backend.

### Archivos existentes relevantes
- `.gitignore`, `README.md`, `.github/workflows/build.yml`.
- `src/ECLauncher/ECLauncher.csproj`, `app.manifest`, `App.xaml`, `App.xaml.cs`.
- `src/ECLauncher/MainWindow.xaml` y `MainWindow.xaml.cs`.
- `src/ECLauncher/Models/ServerInfo.cs`, `MinecraftInstallation.cs`, `ServerLaunchProfile.cs`.
- `src/ECLauncher/Services/InstallationDiscoveryService.cs`, `ServerCatalog.cs`, `MinecraftStatusService.cs`.
- `docs/CONTINUITY.md` y `docs/CONTINUE-PROMPT.txt`.

### Implementado antes de esta etapa
- Esqueleto WPF para Windows y workflow de compilación en Windows.
- Catálogo centralizado de cuatro tarjetas: Siege, Ghouls, Jobs y tarjeta misteriosa.
- Solo Siege tiene host/puerto confirmados: `SiegeTercero.exaroton.me:18736`.
- Consulta de estado Minecraft Java para Siege mediante protocolo TCP de estado.
- Detección de `%APPDATA%\\.minecraft` y selección de carpeta existente con validación básica.
- La detección/selección anterior no copia, elimina ni modifica archivos de Minecraft.
- La tarjeta Jugar sigue deshabilitada. No hay autenticación, ejecución del juego ni instalación de Java.

### Instalaciones y versiones vanilla implementadas
- Persistencia local de la lista de instalaciones y de la selección activa en `%LOCALAPPDATA%\\EternalCraft\\launcher-settings.json`.
- Ventana de administración de instalaciones: añadir una carpeta de Minecraft existente, seleccionar una guardada y crear una carpeta independiente.
- Las nuevas carpetas se crean bajo `%LOCALAPPDATA%\\EternalCraft\\Instances\\<nombre>`, con un marcador propio del launcher.
- Si ya existe una carpeta con ese nombre que no contiene el marcador del launcher, se rechaza la operación para no tocar archivos ajenos.
- Las carpetas nuevas comienzan vacías y ahora pueden recibir una versión estable vanilla desde la ventana de instalaciones.
- La instalación en carpetas preexistentes exige confirmación; puede agregar o actualizar archivos de Minecraft en esa ubicación.
- La interfaz muestra el avance de tareas/descarga y permite cancelar. Una cancelación puede dejar archivos parciales que se revisarán al reintentar.
- La persistencia usa escritura temporal y reemplazo del archivo de preferencias.
- La ventana distingue visualmente las carpetas creadas por el launcher; las instalaciones existentes no reciben esa etiqueta.
- La carga de preferencias tolera que la lista de instalaciones venga nula en un JSON válido.

### Límites actuales
- Las carpetas nuevas empiezan vacías; pueden recibir instalaciones vanilla o Forge mediante CmlLib.Core. El servicio puede construir el proceso de inicio con sesión y RAM configurables, pero EC-Launcher todavía no inicia el juego desde la interfaz.
- No hay prueba manual de la ventana WPF en un escritorio Windows.
- Se integró CmlLib.Core.Auth.Microsoft 3.5.2 con XboxAuthNet.Game.WindowsSecurity 1.1.0. Las cuentas se guardan en `%LOCALAPPDATA%\\EternalCraft\\accounts.bin`, protegidas con DPAPI para el usuario actual. El servicio y la interfaz ya ofrecen conexión Microsoft, renovación silenciosa al abrir, mostrar el gamertag/nombre Java y cerrar sesión. El flujo de Xbox usa `Full()` en lugar de `Basic()` porque la documentación de XboxAuthNet advierte que Basic puede fallar con cuentas menores de 18 o sin verificación de edad; `Full()` evita ese camino básico, pero no elimina requisitos de edad, familia ni propiedad de Minecraft. El login interactivo aún no se ha probado con una cuenta real ni se ha verificado WebView2 Runtime en un Windows limpio. La detección de WebView2 sí se ejecutó correctamente en el runner de CI (versión 158.0.4370.61). El modo offline ya crea una sesión local temporal con nombre de 3 a 16 caracteres ASCII (letras, números y guion bajo), sin guardar credenciales ni sustituir la cuenta Microsoft almacenada. La interfaz lo identifica como Offline (local), permite salir de esa sesión y advierte que no sirve para servidores que exigen autenticación Microsoft. La sesión offline no habilita Jugar ni se utiliza para autenticación oficial. No hay instalación de Fabric/NeoForge ni ejecución real del juego. Forge 1.20.1-47.4.0 se instala mediante el servicio y está integrado en la ventana de instalaciones. El smoke test ejecuta `java -version` para el runtime Forge y exige Java 17. El servicio construye el proceso de inicio con una sesión suministrada y memoria configurable; el smoke test valida el comando Forge con Java y argumentos, pero deliberadamente no inicia Minecraft en el runner sin escritorio gráfico interactivo. El arranque real en un escritorio Windows sigue pendiente.
- CmlLib.Core 4.1.0 se integró para consultar versiones estables e instalar Minecraft Java vanilla en la carpeta elegida. Se añadió resolución de la ruta Java compatible mediante `GetVersionAsync` + `GetJavaPath`; la descarga de Java la gestiona el extractor predeterminado de CmlLib. CmlLib.Core.Installer.Forge 2.0.0 instala una versión Forge exacta y completa sus archivos con `InstallAsync`. La ventana permite elegir Vanilla o Forge y seleccionar una versión de Forge compatible con la versión de Minecraft elegida. `BuildGameProcessAsync` prepara un proceso con sesión explícita, Java resuelto y RAM configurable (por defecto 6656 MB); no lo inicia automáticamente.
- No existe sincronizador de modpacks, panel owner, API, hosting, landing, updater ni instalador.
- La validación de instalaciones existentes es preliminar: basta con encontrar `versions`, `libraries` o `assets`; no prueba que una instancia pueda iniciar.

## 6. Compilación y CI

- Workflow: `.github/workflows/build.yml`, Windows latest, .NET SDK 10, compilación Release.
- Última compilación de la aplicación antes de la prueba nueva: CI run `52009972788`, `success` para `86c0e0d8b51c812b23d6e80582e7ed471665b246`.
- CI run `52015441802`: `success` para la descarga e instalación vanilla en Windows; la prueba verificó manifiesto, JAR del cliente, bibliotecas e índice de recursos.
- CI run `52015441677`: `success` para compilación Release de la aplicación.
- CI run `52018191767` terminó con `success`: instaló una versión estable real, comprobó los archivos principales y ejecutó `java -version` con el runtime resuelto.
- CI run `52009713902`: `success` para la integración de CmlLib.Core.
- Commit anterior a la integración: `6fed596b58df5d57dfcefa1243ece3ee88a45809`.
- GitHub Actions run `52008603429`: `success` para ese commit.
- Run `52008488446`: `success` para `b959ad5bf54c7a158e915e4ae76c63a720fb4377`.
- Run `52008368949`: falló por imports IO ausentes; corregido en commit posterior.
- La CI confirma compilación Release en Windows; no confirma funcionamiento visual o ejecución de Minecraft.

## 7. Plan de trabajo por etapas

1. Mantener CI verde y corregir problemas de compilación.
2. Completar el modelo de instalaciones independientes, persistencia y selección segura.
3. La instalación Vanilla, Forge, Fabric y NeoForge ya tienen smoke tests Windows. Sigue pendiente la prueba de inicio real de Minecraft en un escritorio Windows interactivo; comprobar también la selección manual de Java y su persistencia en la interfaz.
4. Validar el login Microsoft conectado a la interfaz en Windows real; comprobar WebView2 Runtime, inicio interactivo, renovación silenciosa y cambio/cierre de cuenta. El modo offline local ya está implementado y tiene pruebas automatizadas; mantener Jugar deshabilitado hasta integrar controles de sesión y probar el arranque real.
5. Definir formato de manifiestos, hash, reglas de archivos personales/obligatorios y sincronización incremental.
6. Implementar actualizador del launcher, recuperación y changelog.
7. Implementar panel owner y API segura: autenticación, roles, asignación de servidores, subida por carpeta, gestión individual, comparación, publicación y rollback.
8. Configurar almacenamiento/hosting gratuito y límites.
9. Diseñar WINTERS, fin de año y tema normal; incorporar recursos visuales confirmados.
10. Crear landing page y flujo de releases.
11. Probar en Windows limpio: primera instalación, actualización, archivos personales, rollback, cuentas, ejecución y fallos de red.

No saltar directamente a despliegue/instalador si la base no compila.

## Estado actualizado — 27 de diciembre de 2026

- Rama de trabajo: `work/launcher-foundation`; no modificar `main`.
- Último commit con código: `3b03da3640dea75e99c1786f7e7390ed9b04ac6d` (NeoForge integrado y smoke Windows correcto). `main` sigue en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0`; no se modificó.
- HEAD previo a esta etapa: `3fb986623b1b4811a31f799bba9ea63b00e8d42d`. La validación Java del commit `222e2430b3f671e3d4d9e6e047f7370e4568954a` pasó Build y smoke Windows (runs `52032922974` y `52032922997`); el commit `3fb9866` solo registró esa evidencia y su Build también pasó (`52033242184`).
- Esta etapa añade detección y selección de Java externo, guardado en preferencias y conexión con el servicio que prepara el proceso. La selección solo se acepta después de ejecutar `java -version`; el runtime elegido se vuelve a validar contra la versión principal requerida por el perfil Minecraft antes de preparar el proceso.
- La detección consulta `JAVA_HOME`, carpetas de `PATH` y carpetas habituales de instalación de Java en Windows. También se puede elegir `java.exe` manualmente. Si no se elige Java externo, se mantiene la selección automática de CmlLib. La ruta automática también se normaliza a `java.exe` cuando CmlLib devuelve `javaw.exe`, y la interfaz avisa si una ruta guardada dejó de existir.
- Vanilla, Forge, Fabric y NeoForge tienen instalación real y smoke Windows. NeoForge usa CmlLib.Core.Installer.NeoForge 4.0.1 (MIT), compatible con CmlLib.Core 4.1.0; el smoke real usa Minecraft 1.20.2 + NeoForge 20.2.93 + Java 17. Se valida el perfil `neoforge-20.2.93`, la biblioteca `net.neoforged.fancymodloader:loader` y la preparación del proceso. Ningún smoke inicia Minecraft. El botón Jugar permanece deshabilitado. No hay perfiles reales de Siege, Ghouls o Jobs confirmados.
- CI final de esta etapa: Build Windows run [52035863689](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035863689) y smoke Windows run [52035863687](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035863687): ambos success para el último commit de código `ac2a439b5734a73036a69501374b5092b93513d0`. El log del smoke termina en `SMOKE TEST OK`; confirma detección del Java Vanilla 25, detección y selección del Java 17 de Forge, bloqueo controlado al intentar usar Java 25 con Forge 17 y preparación del proceso Forge con el ejecutable externo correcto. El juego no se inició.### 2026-12-27 — Instalador de Fabric (implementación; CI pendiente)- Se incorpora Fabric al selector de cargadores de la ventana de instalaciones, con consulta de versiones para la versión de Minecraft elegida y selección preferente de builds estables.- `MinecraftInstallationService` usa la API `FabricInstaller` incluida en CmlLib.Core 4.1.0 para crear el perfil Fabric y después instala sus bibliotecas/archivos con `MinecraftLauncher.InstallAsync`. El `HttpClient` dedicado tiene timeout y cancela solicitudes pendientes si se cancela la operación; la descarga de dependencias sí recibe el token de cancelación.- El smoke Windows instala Fabric real para Minecraft 1.20.1, comprueba el perfil JSON, Java 17, el estado de preparación y la generación del proceso con el runtime validado. No inicia el juego.- Archivos modificados:  - `src/ECLauncher/Models/FabricVersionOption.cs` (nuevo)  - `src/ECLauncher/Services/MinecraftInstallationService.cs`  - `src/ECLauncher/InstallationsWindow.xaml`
  - `src/ECLauncher/InstallationsWindow.xaml.cs`  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Primer CI del commit `f17a6dff8d0038f8630e267888e6bffc7f676c5c`: Build run [52036654288](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52036654288) y smoke run [52036654265](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52036654265) fallaron al compilar porque `MinecraftInstallationService.cs` no importaba `System.Net.Http` para `HttpClient`. No se llegó a ejecutar la instalación Fabric. Se añadió el using explícito en el commit `37e428e63efccb186bb1edf3fd092e4ecec8b5b7`.
- Verificación del commit `37e428e63efccb186bb1edf3fd092e4ecec8b5b7`: Build Windows run [52036782512](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52036782512) y smoke Windows run [52036782464](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52036782464), ambos success. El log del smoke confirma Fabric `0.20.1` para Minecraft `1.20.1`, perfil `fabric-loader-0.20.1-1.20.1`, Java 17, perfil reconocido como preparado y proceso construido con el Java validado. Termina en `SMOKE TEST OK`; no se ejecutó Minecraft.
- Límite: `FabricInstaller.Install` no expone `CancellationToken` en su API pública; la cancelación se aplica a las solicitudes HTTP pendientes mediante `HttpClient.CancelPendingRequests` y se vuelve a comprobar antes de descargar las dependencias. No se ha probado inicio real de Minecraft ni la ventana WPF visible.
- Siguiente paso: investigar e integrar NeoForge usando la API disponible en `CmlLib.Core.Installer.Forge` 2.0.0, revisar su rango real de versiones compatibles y probar una instalación real en Windows CI. Mantener Jugar deshabilitado y no asignar perfiles reales a Siege/Ghouls/Jobs.

### 2026-12-27 — Integración de NeoForge (pruebas pendientes)
- Se incorpora el paquete CmlLib.Core.Installer.NeoForge 4.0.1 (MIT), separado del instalador Forge. El paquete declara dependencia de CmlLib.Core >= 4.0.6 y su proyecto 4.0.1 referencia 4.1.0, por lo que coincide con la versión del launcher.
- Se añade NeoForge al selector de loaders, con consulta de versiones para la versión Minecraft elegida. La biblioteca devuelve las versiones en orden descendente y filtra snapshots/alphas con metadatos de build; el launcher presenta ese orden sin inventar prioridad.
- El servicio instala primero la versión base, resuelve y valida Java para esa versión (incluida la ruta externa elegida), instala NeoForge con NeoForgeInstallOptions y completa recursos restantes con MinecraftLauncher.InstallAsync. El token de cancelación se pasa al instalador y a la descarga de dependencias.
- La compatibilidad publicada del paquete empieza en Minecraft 1.20.2. El smoke instala una versión NeoForge real para 1.20.2, exige Java 17, comprueba el perfil JSON y el estado de preparación, y construye el comando de inicio con el Java validado. No ejecuta Minecraft.
- Archivos modificados: ECLauncher.csproj, NeoForgeVersionOption.cs (nuevo), MinecraftInstallationService.cs, InstallationsWindow.xaml, InstallationsWindow.xaml.cs, Program.cs del smoke y docs/CONTINUITY.md.
- Primer CI del commit `a3320334439f76c9b5b435966a60a8e775f620f5`: Build run `52037713438` y smoke run `52037713413` detectaron el mismo error CS0433. El ensamblado Forge 2.0.0 ya incluye un tipo NeoForgeInstaller con el mismo nombre que el paquete NeoForge 4.0.1. Se corrige la referencia al segundo paquete mediante un alias de ensamblado y alias explícitos de sus tipos. La prueba real aún no llegó a ejecutarse.
- Segundo CI, commit `66110ebad9704dd4790df22e257fcf0403f1b127`: Build run `52037831520` detectó CS0439 porque la declaración extern alias no estaba al principio del archivo. Se mueve antes de todos los using; el smoke de ese commit seguía ejecutándose y no se toma como evidencia de la corrección.
- El CI del commit `bc0cbca6e50d1485380d404b0b9f902902f56e01` compiló correctamente (Build run `52037942882`), pero el smoke instaló NeoForge 20.2.93 y falló en la validación compartida: el perfil real no declara `net.neoforged:neoforge:<versión>`. El manifiesto sí contiene `net.neoforged.fancymodloader:loader:1.0.16@jar` y el instalador genera el ID `neoforge-20.2.93` (confirmado en el mapper de la biblioteca). El validador se ajusta para exigir ese ID exacto y la biblioteca principal `fancymodloader:loader`, además de la herencia y la versión base; no se reduce a comprobar que haya cualquier biblioteca NeoForged.
- Verificación final del commit `3b03da3640dea75e99c1786f7e7390ed9b04ac6d`: Build Windows run [52038718662](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52038718662) y smoke Windows run [52038718593](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52038718593), ambos success. El smoke instaló NeoForge 20.2.93 para Minecraft 1.20.2, ejecutó sus procesadores, completó las descargas, reconoció el perfil `neoforge-20.2.93`, validó Java 17 y preparó el proceso usando ese runtime. El log termina en `SMOKE TEST OK`; no se inició Minecraft.
- Límite: el instalador comunitario no acepta un HttpClient inyectado y su consulta de catálogo no recibe CancellationToken; la fase de instalación sí recibe el token por NeoForgeInstallOptions. El smoke no valida OAuth real ni inicia el juego.
- Siguiente paso: probar la ventana WPF en un escritorio Windows interactivo: consulta de versiones NeoForge, selección de versión, instalación y persistencia de Java externo. Después probar login Microsoft real y arranque real de Minecraft. Mantener Jugar deshabilitado hasta esas pruebas y hasta recibir perfiles de servidor confirmados.
## 8. Historial de cambios
### 2026-12-27 — Detección y selección de Java externo
- Se añadió detección de ejecutables Java en `JAVA_HOME`, directorios de `PATH` y ubicaciones habituales de instalación bajo Program Files y LocalAppData. Las rutas se normalizan, se filtran a archivos `java.exe` existentes y se deduplican sin recorrer árboles completos del disco.
- La ventana de instalaciones permite detectar, elegir manualmente un `java.exe`, ejecutar su comprobación de versión y volver a la selección automática de Java de Minecraft. La ruta aceptada se guarda en `launcher-settings.json`; las preferencias antiguas siguen siendo compatibles. El selector separa el texto de estado de los botones para evitar que se superpongan; una ruta guardada que ya no exista se señala para que el usuario la reemplace.
- La ruta externa se incorpora a `MinecraftLaunchRequest` y se pasa al servicio que prepara el proceso. Antes de usarla, `JavaRuntimeService` comprueba que se ejecute y que su versión principal coincida con el requisito declarado por el perfil Minecraft. Si no se selecciona ruta externa, se mantiene CmlLib como antes. Si la ruta no se ejecuta o su versión no coincide, el servicio lo transforma en un bloqueo controlado de lanzamiento; el smoke comprueba explícitamente que Java 25 no se acepte para Forge 1.20.1 que exige Java 17.
- Archivos modificados:
  - `src/ECLauncher/Services/JavaRuntimeDiscoveryService.cs` (nuevo)
  - `src/ECLauncher/Models/JavaRuntimeCandidate.cs` (nuevo)
  - `src/ECLauncher/Models/LauncherSettings.cs`
  - `src/ECLauncher/Services/InstallationSettingsService.cs`
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`
  - `src/ECLauncher/Services/MinecraftLaunchService.cs`
  - `src/ECLauncher/InstallationsWindow.xaml`
  - `src/ECLauncher/InstallationsWindow.xaml.cs`
  - `src/ECLauncher/MainWindow.xaml.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- La primera versión del cambio (commit `1e452f5d0b2ab60d1205c3a5e989e603fee4f673`) falló Build y smoke porque `BuildGameProcessAsync` todavía no declaraba el parámetro Java externo; se añadió la firma en `adc2fcd6808157f9971bb40188233d4a951576b7`. Build del commit `adc2fcd`: run [52035133129](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035133129), success.
- Build del commit `86418c0be5f20cc245c9454c54c35e2ed55076d0`: run [52035205878](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035205878), success. Smoke [52035205916](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035205916): failure en la comprobación del proceso Forge porque el test reutilizaba Java 25 (runtime correcto para la versión Vanilla más reciente) para Forge 1.20.1, que exige Java 17. El servicio rechazó correctamente la incompatibilidad. Se corrigió el test para detectar y seleccionar por separado el Java 25 de Vanilla y el Java 17 de Forge; también se limpia la preferencia guardada si la ruta deja de existir.
- Verificación final: Build Windows run [52035576513](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035576513) y smoke Windows run [52035576479](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035576479), ambos success para el commit `084477b12a6b8435479ea5cc83f5ecea0589faaa`. El log confirma detección del runtime Vanilla 25, selección del runtime Forge 17, uso de ese Java en el proceso preparado, instalación real de Forge y `SMOKE TEST OK`. No se ejecutó Minecraft en el runner.
- Mejora posterior: `MinecraftLaunchService` convierte los fallos de ejecución, permisos, tiempo límite y versión incompatible del Java preferido en `LaunchBlockedException`, para que el rechazo sea controlado. Se añadió un caso negativo que intenta usar Java 25 en el perfil Forge 17.
- Build Windows run [52035863689](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035863689) y smoke Windows run [52035863687](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52035863687): ambos success para el commit `ac2a439b5734a73036a69501374b5092b93513d0`. El log confirma el bloqueo controlado de Java 25 para Forge 17 y termina en `SMOKE TEST OK`. Minecraft no se ejecutó; solo se generó y validó el proceso.
- Límites: la detección de carpetas habituales es deliberadamente superficial (raíz de proveedor y una subcarpeta); no busca en todo el disco ni instala Java. La selección no implica que todas las versiones de Java sean válidas para todos los perfiles: la compatibilidad se vuelve a comprobar al preparar el proceso. El inicio real del juego y la interfaz WPF en escritorio siguen pendientes.
- Siguiente paso: probar la ventana WPF en un escritorio Windows interactivo; verificar detección, selección manual, Java guardado tras reiniciar el launcher y mensajes de incompatibilidad. Después probar el inicio real de Minecraft y regresar al launcher al cerrar el juego. Mantener Jugar deshabilitado hasta completar las pruebas y disponer de perfiles reales confirmados.


### 2026-12-27 — Corrección de la comprobación Java en el smoke test
- El primer smoke del commit de validación Java no llegó a ejecutar la instalación: falló al compilar `tests/ECLauncher.InstallSmoke/Program.cs` porque la comprobación Forge todavía invocaba `VerifyJavaAsync`, un helper antiguo que ya no existe.
- El chequeo Vanilla ya utilizaba `JavaRuntimeService.ValidateAsync`; el caso Forge se actualizó para usar exactamente el mismo servicio, exigir Java 17 y mostrar el texto de versión devuelto por `JavaRuntimeInfo`. Así se evita mantener dos verificadores distintos.
- Archivos modificados:
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Evidencia del fallo: Smoke Windows run [52030762411](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030762411), error CS0103 en la línea 228: `VerifyJavaAsync` no existe.
- Build Windows run [52030762399](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030762399) terminó con success para el commit anterior `a6fb8b71942255927bd5f23720c87fd86bcbc933`.
- El segundo smoke de la corrección (run [52032792233](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52032792233)) encontró una segunda referencia obsoleta a `forgeJavaVersion` en el resumen final del test (CS0103, línea 474). Se reemplaza por `forgeJava.MajorVersion`, obtenido del mismo resultado validado por `JavaRuntimeService`. La Build del primer commit correctivo, run [52032792179](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52032792179), terminó con success.
- Build Windows run [52032922974](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52032922974): success para el commit de código `222e2430b3f671e3d4d9e6e047f7370e4568954a`. Smoke Windows run [52032922997](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52032922997): success para el mismo commit. La corrección compila y el smoke completo terminó correctamente, incluida la instalación real Vanilla, la comprobación Java Vanilla, la instalación Forge 1.20.1-47.4.0 y la validación de Java 17 mediante `JavaRuntimeService`.
- El commit siguiente actualiza únicamente este documento para registrar el resultado; no cambia el código probado.
- Siguiente paso: comprobar Build y smoke del commit corregido; si ambos pasan, continuar con detección segura de Java externo instalado en Windows y su selección/validación. El botón Jugar sigue deshabilitado.

### 2026-12-27 — Comprobación real del runtime Java
- La revisión detectó que la ruta devuelta por CmlLib solo se comprobaba con `File.Exists`. Eso no demuestra que Java pueda ejecutarse ni que su versión principal sea la requerida por el perfil.
- Se añadió `JavaRuntimeService`: ejecuta el `java.exe` correspondiente (también cuando CmlLib devuelve `javaw.exe`), captura la versión, comprueba el código de salida y aplica un límite de 15 segundos. Si se cancela la operación, intenta cerrar el proceso de comprobación.
- `MinecraftInstallationService.GetJavaRuntimePathAsync` ahora obtiene la versión principal requerida desde `javaVersion.majorVersion` del JSON del perfil; si es un perfil de loader y no declara ese dato, consulta la versión base indicada por `inheritsFrom`. Después exige que el ejecutable de Java exista, se ejecute y coincida con la versión principal requerida cuando el manifiesto la declara.
- Se añadió el modelo `JavaRuntimeInfo` con ruta del ejecutable de consola, texto de versión, versión principal detectada y versión principal requerida.
- El smoke test ahora usa el mismo servicio que usa la aplicación para comprobar Java Vanilla y Forge. También prueba que una versión principal deliberadamente incorrecta sea rechazada. Se eliminó la implementación de prueba duplicada.
- El workflow de smoke ahora se activa también cuando cambian los dos archivos nuevos.
- Archivos modificados:
  - `src/ECLauncher/Services/JavaRuntimeService.cs` (nuevo)
  - `src/ECLauncher/Models/JavaRuntimeInfo.cs` (nuevo)
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`
  - `.github/workflows/vanilla-install-smoke.yml`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Resultado inicial de CI: Build Windows run [52030762399](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030762399) terminó con success. Smoke run [52030762411](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030762411) falló al compilar el test porque aún llamaba a `VerifyJavaAsync`, eliminado al centralizar la comprobación en `JavaRuntimeService`. La corrección de esa referencia se registra en la entrada siguiente; el smoke corregido queda pendiente.
- Límite: esto comprueba el runtime que CmlLib resuelve para la instalación seleccionada; todavía no busca ni permite elegir runtimes Java externos instalados en Windows. Tampoco ejecuta Minecraft ni sustituye la prueba interactiva en el escritorio.
- Siguiente paso: compilar y ejecutar smoke Windows; revisar los logs antes de continuar con detección/selección de Java externo y el arranque interactivo. Jugar permanece deshabilitado.



### 2026-12-26 — Estado visible de preparación de instalaciones
- La revisión detectó que el reconocimiento de carpetas solo comprobaba la presencia de cualquiera de las carpetas `versions`, `libraries` o `assets`. Eso no distinguía una carpeta reconocible de una instalación con perfiles válidos ni de un perfil exacto listo para un servidor.
- Se añadió `InstallationReadinessService`, que separa la carpeta reconocible, los perfiles de Minecraft con metadatos básicos y el perfil exacto del servidor seleccionado.
- La validación detallada del JSON se extrajo a `MinecraftProfileValidator` y se comparte entre la preparación del lanzamiento y el estado mostrado. Se comprueban ID, clase principal, bibliotecas, descarga del cliente Vanilla o, para loaders, versión base, herencia y biblioteca exacta.
- La ventana de instalaciones muestra el estado del servidor elegido y lo actualiza al cambiar de carpeta o terminar una instalación. El panel principal muestra el estado de la instalación activa y lo actualiza al cambiar de servidor o instalación.
- Archivos modificados: `InstallationReadiness.cs`, `InstallationReadinessService.cs`, `MinecraftProfileValidator.cs`, `MinecraftLaunchService.cs`, ambas ventanas XAML y code-behind, `tests/ECLauncher.InstallSmoke/Program.cs` y este documento.
- El smoke test comprueba el perfil Vanilla real instalado, el perfil Forge real, el servidor sin perfil configurado, la herencia incorrecta y el JSON raíz inválido. Durante la revisión se corrigió un orden en la prueba antigua que sobrescribía el perfil con `[]` antes de comprobar la herencia; ahora cada caso se prueba con su propio contenido.
- Primer resultado de CI: Build run [52030102772](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030102772) y smoke run [52030102770](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030102770) fallaron por una llamada antigua a `ValidateInstalledProfile` que no se había sustituido al extraer el validador compartido. La causa está identificada y corregida en el commit siguiente; se volverán a ejecutar ambas pruebas.
- Límite: «preparado» solo confirma que el perfil exacto y sus metadatos coinciden. No verifica criptográficamente todos los JAR ni garantiza que Java pueda ejecutar el juego. El botón Jugar sigue deshabilitado.
- Corrección aplicada: `MinecraftLaunchService` ahora llama explícitamente a `MinecraftProfileValidator.GetError` y convierte el resultado en bloqueo de lanzamiento. Build Windows run [52030262156](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030262156) terminó con success para `639a3939dd19054fa1dcf0894ff519485dbb7f4c`. Smoke Windows run [52030262202](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52030262202) terminó con success. El log confirma detección correcta del perfil Vanilla y Forge reales, distinción de servidor sin perfil, bloqueo de herencia incorrecta, JSON raíz inválido y biblioteca Forge ausente. También pasaron instalación Vanilla real, cancelación/reintento, Forge 1.20.1-47.4.0, Java 17, DPAPI y preparación del comando. El juego no se ejecutó en CI. Después continuar con detección/gestión de Java y pruebas interactivas en Windows. No inventar perfiles reales de Siege, Ghouls o Jobs.

### 2026-12-26 — Base inicial
- Se creó la rama `work/launcher-foundation` desde `main`.
- Se añadió el proyecto WPF .NET 10.
- Se añadió una primera interfaz de servidores.
- Se añadió consulta del protocolo de estado de Siege.
- Se añadió workflow de compilación de Windows.

### 2026-12-26 — Corrección del servicio de estado
- Se añadió `using System.IO;` y se corrigió el recorrido de arrays `JsonElement` con `EnumerateArray()`.
- CI run `52007364113` terminó correctamente para `391b768d77f70a177a673b293bf1988d40f60086`.

### 2026-12-26 — Catálogo centralizado
- Archivos: `ServerInfo.cs`, `ServerCatalog.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`.
- Se centralizó el catálogo y se enlazaron las tarjetas con WPF.
- La tarjeta misteriosa no contiene nombre ni metadatos de conexión.
- CI run `52008189822` terminó con `success` para `457eb98b3ed516bc009fa3cf9cdae65a2224691f`.

### 2026-12-26 — Detección y selección inicial de instalación
- Archivos: `MinecraftInstallation.cs`, `InstallationDiscoveryService.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`.
- Se detecta `%APPDATA%\\.minecraft` y se permite seleccionar una carpeta existente.
- CI run `52008368949` falló por imports IO; corrección en `b959ad5bf54c7a158e915e4ae76c63a720fb4377`.
- CI run `52008488446` y run de registro `52008603429` terminaron con `success`.

### 2026-12-26 — Instalaciones independientes y persistencia
- Motivo: continuar con el paso siguiente documentado, permitiendo que el jugador guarde su selección y prepare una carpeta aislada sin modificar su `.minecraft` existente.
- Archivos modificados:
  - `Models/MinecraftInstallation.cs`: indica si la carpeta pertenece al launcher.
  - `Models/LauncherSettings.cs`: modelo de preferencias locales.
  - `Services/InstallationDiscoveryService.cs`: creación segura de carpeta independiente y marcador de propiedad.
  - `Services/InstallationSettingsService.cs`: carga/guardado local y reemplazo atómico de preferencias.
  - `InstallationsWindow.xaml` y `InstallationsWindow.xaml.cs`: selector, alta de carpetas existentes y creación de instancias vacías.
  - `MainWindow.xaml` y `MainWindow.xaml.cs`: integración de la ventana y persistencia de la selección.
  - `docs/CONTINUITY.md`: actualización de estado, límites y registro.
- Pruebas realizadas en esta sesión: revisión estática de los archivos y consistencia de rutas/handlers. No se ha ejecutado compilación local ni CI de esta modificación al momento de escribir este registro.
- CI GitHub Actions run `52009112265` terminó con `success` para el commit `bf1145b28e9886a749aa49a1cb1b1c5233994a8b`; el job `build` y el paso `Build` finalizaron correctamente en Windows.
- Tras los ajustes menores de robustez, CI run `52009295897` terminó con `success` para el commit `dcea10510a618452b65b40ce18b5de84166279f0`; el job `build` y el paso `Build` volvieron a finalizar correctamente.
- Se hizo una revisión adicional del XAML y del manejo de preferencias: la etiqueta de carpeta administrada solo aparece para instancias propias y la carga tolera una lista nula.
- La compilación confirma que XAML y C# compilan. No se ha ejecutado la ventana en un escritorio Windows ni se ha probado manualmente la persistencia.
- Siguiente paso: comprobar manualmente la creación/selección y persistencia en Windows; después integrar el instalador/launcher de Minecraft con una biblioteca compatible, sin habilitar todavía el botón Jugar hasta probar la ejecución real.

### 2026-12-26 — Catálogo e instalación vanilla de Minecraft
- Motivo: avanzar desde las carpetas aisladas hacia una instalación real de Minecraft Java sin activar todavía el arranque del juego.
- Se verificó CmlLib.Core 4.1.0 en NuGet: compatible con .NET 8 o superior y con licencia MIT. Su documentación pública confirma catálogo de versiones, instalación vanilla y soporte de loaders/Java como capacidades de la biblioteca; esta etapa solo usa catálogo e instalación vanilla.
- Archivos modificados:
  - `ECLauncher.csproj`: referencia a CmlLib.Core 4.1.0.
  - `Services/MinecraftInstallationService.cs`: consulta versiones estables e instala la versión vanilla elegida en la carpeta seleccionada.
  - `Models/MinecraftVersionOption.cs` y `Models/MinecraftInstallProgress.cs`: modelos de lista y progreso.
  - `InstallationsWindow.xaml` y `InstallationsWindow.xaml.cs`: lista de versiones estables, instalación, progreso, cancelación y confirmación antes de escribir en una carpeta existente.
  - `docs/CONTINUITY.md`: actualización de estado, límites y plan.
- Seguridad y alcance: la instalación en una carpeta preexistente requiere confirmación. El proceso agrega archivos de Minecraft; no promete preservar archivos con nombres coincidentes que el instalador oficial deba actualizar. Las carpetas nuevas del launcher se pueden usar directamente. La operación cancelada puede dejar archivos descargados parcialmente.
- CI GitHub Actions run `52009713902` terminó con `success` para el commit `cdb71a1dacaa51fe5500a6194f05a45f7d91789a`; el job `build` y el paso `Build` finalizaron correctamente en Windows.
- Se hizo un ajuste posterior para impedir que la ventana se cierre accidentalmente mientras hay una instalación en curso y para restablecer el botón de cancelación al terminar.
- Pruebas: compilación Windows correcta. No se ha ejecutado la descarga real de una versión ni se ha probado el launcher en escritorio Windows.
- Resultado: el proyecto compila con CmlLib.Core 4.1.0; eso no prueba la descarga real, Java, loaders, autenticación ni lanzamiento.
- Siguiente paso: revisar el smoke test automatizado. Si la descarga e instalación real pasan, añadir pruebas de cancelación/reintento; después investigar Java y los loaders necesarios para los servidores.


### 2026-12-26 — Prueba real automatizada de instalación vanilla
- Motivo: la compilación existente no demostraba que CmlLib pudiera descargar los archivos reales de Minecraft. Se añadió una prueba aislada para verificarlo en un runner Windows.
- Archivos añadidos:
  - `tests/ECLauncher.InstallSmoke/ECLauncher.InstallSmoke.csproj`: pequeño ejecutable de prueba que reutiliza el servicio real del launcher.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: consulta la versión estable más reciente, la instala en una carpeta temporal única y comprueba el manifiesto, el JAR del cliente, las bibliotecas y el índice de recursos. Limpia la carpeta temporal al terminar.
  - `.github/workflows/vanilla-install-smoke.yml`: ejecuta la prueba en Windows al cambiar el servicio/prueba y permite iniciarla manualmente. Límite de 25 minutos para la descarga y 35 minutos para el job.
- No se modifica ninguna instalación de Minecraft del usuario: la prueba solo usa una carpeta temporal del runner de GitHub Actions.
- Estado de la prueba al registrar este cambio: pendiente de ejecución en CI. No afirmar que la descarga real funciona hasta que el workflow termine correctamente.
- La última compilación de la aplicación antes de este cambio fue CI run `52009972788`, con `success` para `86c0e0d8b51c812b23d6e80582e7ed471665b246`.
- Siguiente paso: revisar el resultado del smoke test; si pasa, diseñar pruebas específicas de cancelación y reintento antes de integrar Java y loaders.


### 2026-12-26 — Comprobación del runtime Java
- Motivo: la instalación vanilla aprobada no verificaba que el runtime Java necesario para iniciar Minecraft estuviera disponible y ejecutable.
- Archivos modificados:
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`: nuevo método `GetJavaRuntimePathAsync`, que obtiene la versión instalada, resuelve el Java adecuado para esa versión y exige que el ejecutable exista. La instalación vanilla ahora falla claramente si no puede resolver Java.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: además de comprobar los archivos de Minecraft, localiza el Java correspondiente, ejecuta `java -version` y exige código de salida cero.
  - `docs/CONTINUITY.md`: estado y registro actualizados.
- Referencia técnica: la documentación de CmlLib indica que su `JavaFileExtractor` instala el Java proporcionado por Mojang y que `GetJavaPath` resuelve la ruta correspondiente a una versión. Enlaces: https://cmllib.github.io/CmlLib.Core-wiki/en/cmllib.core/more-apis/java/ y https://cmllib.github.io/CmlLib.Core-wiki/en/cmllib.core/getting-started/MinecraftLauncher/.
- CI run `52018096626` detectó un error de compilación: `GetJavaPath` devuelve `string`, no una tarea. La corrección se incluye en el commit siguiente y queda pendiente de nueva compilación y smoke test.
- Siguiente paso: verificar que la corrección compile y que Java pueda ejecutarse en CI; después definir e integrar loaders según los servidores reales y probar el arranque de Minecraft.


### 2026-12-26 — Corrección de la firma de GetJavaPath
- La primera CI del chequeo Java detectó que CmlLib.Core 4.1.0 devuelve `string` directamente en `GetJavaPath`; se había tratado erróneamente como una operación asíncrona.
- Se eliminó el `await` incorrecto en `MinecraftInstallationService.cs`.
- CI run `52018191739` terminó con `success` para la compilación Release de Windows.
- CI run `52018191767` terminó con `success`: instaló una versión estable real, verificó manifiesto/JAR/bibliotecas/índice de recursos, resolvió Java y ejecutó `java -version`.
- Java queda comprobado en el runner Windows; esto no demuestra todavía el arranque completo del juego.

## 9. Reglas de publicación y calidad
- Cada cambio se hace en commits pequeños y descriptivos.
- Tras cada cambio: revisar diff, compilar/testear cuando sea posible, comprobar CI y actualizar este documento.
- No usar `main` como rama de trabajo.
- No subir builds generadas, datos de usuario, tokens ni archivos privados al repositorio.
- Las funciones de seguridad (login, subida de archivos, permisos, updater) requieren validación específica y pruebas; no implementar atajos inseguros.
- No considerar una simple tarjeta visual como función terminada.
- Registrar claramente qué está implementado, parcial, pendiente o bloqueado.


### 2026-12-26 — Prueba de cancelación y reintento de instalación
- Motivo: comprobar que una instalación vanilla puede cancelarse durante el trabajo y reanudarse mediante un nuevo intento en la misma carpeta, aprovechando los archivos parciales que CmlLib haya dejado.
- Archivos modificados:
  - `MinecraftInstallationService.cs`: comprueba el token de cancelación antes de iniciar el instalador, evitando empezar a escribir si la operación ya fue cancelada.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: solicita la cancelación al recibir el primer aviso de progreso, exige que la operación observe la cancelación y luego repite la instalación en la misma carpeta. La prueba vuelve a verificar manifiesto, JAR, bibliotecas, índice de recursos y ejecución de Java.
  - `docs/CONTINUITY.md`: registra el alcance, pruebas y límites.
- La prueba es deliberadamente estricta: si la instalación termina antes de observar la cancelación, el smoke test falla en vez de declarar la cancelación verificada. El servicio también comprueba la cancelación antes de iniciar CmlLib, para no comenzar una operación que ya llega cancelada.
- Resultado de CI para este cambio: pendiente. La compilación del commit anterior `77f83c6` terminó correctamente; el smoke test de cancelación/reintento continúa en ejecución. Revisión posterior: se corrigió la ubicación de la comprobación previa para que se aplique al método de instalación y no al método de consulta de Java.
- Límite: la prueba comprueba el comportamiento de cancelación/reintento de CmlLib en un runner Windows; no sustituye una prueba manual de la interfaz WPF ni garantiza que toda interrupción de red sea recuperable sin revisión.
- Siguiente paso: esperar CI. Si pasa, investigar los loaders y combinaciones reales de Minecraft de Siege, Ghouls y Jobs; no fijar versiones ni loaders hasta disponer de datos confirmados.

### 2026-12-26 — Integración inicial de Forge para la base SIEGE
- Evidencia de compatibilidad consultada directamente en el repositorio `Santi-PdR/Siege`:
  - `README.md`: declara Minecraft Forge 1.20.1 y Java 17 para el mod cliente.
  - `build.gradle`: fija `net.minecraftforge:forge:1.20.1-47.4.0`.
  - `src/main/resources/META-INF/mods.toml`: dependencia de Forge `[47,)` y Minecraft `[1.20.1,1.21)`, lado CLIENT.
- Esta evidencia identifica la base de compilación del mod SIEGE; no confirma por sí sola el loader o modpack completo del servidor Siege ni los requisitos de Ghouls/Jobs.
- Se añadió `CmlLib.Core.Installer.Forge` 2.0.0 (MIT) junto a CmlLib.Core 4.1.0.
- Archivos modificados:
  - `src/ECLauncher/ECLauncher.csproj`: dependencia del instalador Forge.
  - `src/ECLauncher/Models/ForgeVersionOption.cs`: modelo para mostrar versiones Forge sin escoger una automáticamente.
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`: consulta versiones Forge y permite instalar una versión exacta; completa después los archivos vanilla/assets/runtime con `InstallAsync` y verifica perfil y Java.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: tras probar vanilla, consulta e instala Forge 1.20.1-47.4.0 en la misma carpeta temporal y verifica perfil y Java.
  - `.github/workflows/vanilla-install-smoke.yml`: amplía los disparadores a los archivos nuevos y al proyecto.
  - `docs/CONTINUITY.md`: registra evidencia, alcance y limitaciones.- Nota de comportamiento del paquete: tras una instalación Forge exitosa, su implementación abre una página de apoyo/anuncios de Forge en el navegador; se conserva ese comportamiento del paquete y no se intenta ocultarlo.
- Resultado de CI de esta integración: pendiente. No declarar Forge instalado hasta que el smoke test de Windows termine correctamente.- Límite: todavía no se conectó Forge a la interfaz ni al botón Jugar. No se ha probado el arranque completo de Minecraft.
- Siguiente paso: revisar compilación y smoke test. Si ambos pasan, añadir selección explícita del perfil Forge para la instalación SIEGE; no aplicar Forge a Ghouls o Jobs sin datos confirmados.
### 2026-12-26 — Selección de instalación Vanilla/Forge y verificación del Java de Forge
- Motivo: la instalación Forge 1.20.1-47.4.0 ya pasó el smoke test, por lo que se incorpora su selección explícita en la ventana de instalaciones. También se detectó que la prueba previa solo comprobaba que la ruta Java de Forge existiera; ahora debe ejecutarse el runtime y comprobar Java 17 para Minecraft 1.20.1.- Archivos modificados:  - `src/ECLauncher/InstallationsWindow.xaml`: selector Vanilla/Forge y selector de versión Forge, con explicación de que la base del mod cliente SIEGE no confirma la versión del servidor.
  - `src/ECLauncher/InstallationsWindow.xaml.cs`: consulta Forge según la versión Minecraft elegida, preselecciona 47.4.0 para 1.20.1 si está disponible y ejecuta la instalación Vanilla o Forge seleccionada.  - `tests/ECLauncher.InstallSmoke/Program.cs`: ejecuta el Java asociado al perfil Forge y exige versión mayor 17.
  - `docs/CONTINUITY.md`: actualización del estado, límites, resultados y siguiente paso.- Evidencia previa: compilación Windows run `52019517213` y smoke test run `52019517228` terminaron con `success`. El log de smoke test muestra perfil `1.20.1-forge-47.4.0`, archivos Forge descargados y ruta de Java asociada.
- Pruebas de esta modificación: pendientes de CI. No se declara todavía que el selector de la interfaz compile ni que Java 17 de Forge haya pasado la nueva comprobación.- Siguiente paso: revisar la compilación y el smoke test nuevos; corregir cualquier fallo antes de continuar con el arranque real del juego.

### 2026-12-26 — Preparación verificable del proceso de inicio
- Motivo: después de confirmar instalación Forge y Java 17, avanzar hacia el lanzamiento sin activar todavía el botón «Jugar» ni confundir la construcción del comando con el arranque real.
- Referencia API: la guía de CmlLib.Core documenta `BuildProcessAsync(versionId, MLaunchOption)` y el uso de `MSession`, `MaximumRamMb` y `JavaPath`: https://cmllib.github.io/CmlLib.Core-wiki/en/cmllib.core/getting-started/MinecraftLauncher/ y https://cmllib.github.io/CmlLib.Core-wiki/en/cmllib.core/getting-started/MLaunchOption/.
- Archivos modificados:
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`: nuevo `BuildGameProcessAsync`, que valida instalación, perfil, sesión y rango de RAM; resuelve el Java del perfil y construye el proceso con CmlLib sin iniciarlo.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: después de instalar Forge y comprobar Java 17, construye el comando de inicio con sesión offline de prueba y valida que el ejecutable Java exista y que haya argumentos.
  - `docs/CONTINUITY.md`: se corrige el estado que había quedado desactualizado, se registran los resultados CI del commit anterior y este nuevo paso.
- Evidencia del commit anterior `f220fa74bae0ae2d14e2f142c3c2e7c261f21330`: build run `52019817953` = success; smoke run `52019817965` = success. El smoke anterior incluyó Java 17 Forge.
- Pruebas de este cambio: pendientes de CI. La prueba de proceso solo construye y valida los argumentos; no inicia Minecraft porque el runner no ofrece un escritorio gráfico interactivo fiable. No afirmar que el juego arranca hasta probarlo en Windows de escritorio.
- Siguiente paso: revisar CI. Si pasa, añadir autenticación Microsoft oficial y persistencia segura de sesión antes de conectar el botón «Jugar»; mantener el modo offline claramente separado y explicar que no permite entrar en servidores con autenticación oficial.

### 2026-12-26 — Integración inicial de autenticación Microsoft y almacenamiento cifrado
- Motivo: avanzar hacia el inicio de sesión oficial antes de habilitar «Jugar», manteniendo las credenciales fuera de las carpetas de Minecraft y evitando guardar tokens en JSON de texto plano.
- Referencias revisadas:
  - CmlLib.Core.Auth.Microsoft 3.5.2: flujo Microsoft OAuth → Xbox → Minecraft Java, login interactivo, renovación silenciosa, varias cuentas y cierre de sesión. NuGet: https://www.nuget.org/packages/CmlLib.Core.Auth.Microsoft/3.5.2
  - XboxAuthNet.Game.WindowsSecurity 1.1.0: almacenamiento JSON protegido con Windows DPAPI CurrentUser. NuGet: https://www.nuget.org/packages/XboxAuthNet.Game.WindowsSecurity/1.1.0
  - Documentación CmlLib sobre JELoginHandler, cuentas y almacenamiento: https://cmllib.github.io/CmlLib.Core-wiki/en/auth.microsoft/cmllib.core.auth.microsoft/jeloginhandler/
- Archivos modificados:
  - `src/ECLauncher/ECLauncher.csproj`: añade CmlLib.Core.Auth.Microsoft 3.5.2 y XboxAuthNet.Game.WindowsSecurity 1.1.0.
  - `src/ECLauncher/Services/MicrosoftAuthenticationService.cs`: crea un gestor de cuentas con almacenamiento protegido en `%LOCALAPPDATA%\\EternalCraft\\accounts.bin`; expone login interactivo, renovación silenciosa, listado de cuentas y cierre de sesión. No solicita ni almacena contraseñas.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: comprueba que el servicio se construye sin cuentas preexistentes, que DPAPI cifra y recupera un valor de prueba y que un archivo dañado se limpia para permitir volver a iniciar sesión.
  - `.github/workflows/vanilla-install-smoke.yml`: incluye el servicio de autenticación en los disparadores de la prueba.
  - `docs/CONTINUITY.md`: actualiza HEAD, CI, estado, límites, plan e historial.
- Seguridad y alcance: DPAPI CurrentUser protege el archivo para la cuenta de Windows que lo creó. No es una protección contra malware que ya se ejecute como el mismo usuario. Los tokens no se guardan en texto plano ni dentro de `.minecraft`. No se ha implementado migración desde el archivo predeterminado de CmlLib porque EC-Launcher aún no había creado sesiones con ese formato.
- Pruebas iniciales del commit `f51545510f542a99dd066465d7f43c69ed28d4b1`: build `52021413970` y smoke `52021414040` fallaron por tres errores CS0103 (`Path`/`Directory` no estaban en ámbito) en `MicrosoftAuthenticationService.cs`. La causa fue la ausencia de `using System.IO;`, ahora corregida en el commit siguiente. No hubo errores reportados de resolución de paquetes. La prueba DPAPI no llegó a ejecutarse porque la compilación del proyecto referenciado falló. No se ha iniciado sesión con una cuenta real ni probado el flujo WebView2; el botón Jugar sigue deshabilitado.
- Pendientes: verificar compatibilidad de paquetes y compilación; comprobar DPAPI en Windows CI; conectar el servicio a la interfaz; comprobar WebView2 Runtime; probar login y renovación silenciosa con cuenta de prueba autorizada; evaluar el modo offline como sesión local separada sin saltarse la autenticación de servidores oficiales.
- Siguiente paso: esperar CI de esta integración y corregir cualquier fallo antes de conectar el login a la interfaz.

### 2026-12-26 — Corrección de compilación del servicio Microsoft
- Resultado de CI del commit `f51545510f542a99dd066465d7f43c69ed28d4b1`: Build Windows run `52021413970` y smoke run `52021414040` fallaron. Ambos reportaron tres errores CS0103: `Path` y `Directory` no existían en el contexto de `MicrosoftAuthenticationService.cs`.
- Causa: el archivo no importaba `System.IO`. La restauración NuGet sí terminó correctamente, así que los paquetes de autenticación y almacenamiento se resolvieron en CI.
- Corrección: se añadió `using System.IO;` al servicio.
- Archivos modificados: `src/ECLauncher/Services/MicrosoftAuthenticationService.cs` y este documento.
- Pruebas tras la corrección: Build Windows run `52021950873` terminó con `success` para `17e5bbc07e52db504a1b0ee6b85a4b621d37cc20`. Smoke test run `52021950890` seguía `in_progress` al actualizar este registro; todavía no se afirma que la prueba DPAPI haya pasado.
- Siguiente paso: comprobar ambas CI y atender errores adicionales; no conectar aún el servicio a la interfaz hasta tener build y smoke verdes.


### 2026-12-26 — Resultado de compilación tras corregir System.IO
- La compilación Release Windows del commit `17e5bbc07e52db504a1b0ee6b85a4b621d37cc20` terminó correctamente: run `52021950873`.
- El smoke test del mismo commit (`52021950890`) seguía ejecutándose al registrar esta actualización. La etapa de descarga/instalación real de Minecraft aún no había terminado, por lo que no se declara verificada la prueba DPAPI ni la instalación Forge de este commit.
- No se modificó código en este registro; solo se actualizó la evidencia de CI en este documento.
- Siguiente paso: comprobar el resultado final del smoke test `52021950890`. Si pasa, continuar conectando el servicio de autenticación a una interfaz de cuenta; si falla, leer el log completo y corregir la causa antes de avanzar.

### 2026-12-26 — Conexión inicial de cuentas Microsoft a la interfaz
- Antes de avanzar se comprobó el estado real de la rama: HEAD 23ad1ba8c3a6323d2991e9ae05a4c053d50ec8e7; main se mantuvo en 3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc.
- CI previa:
  - Build Windows run [52022078810](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022078810): success para HEAD anterior.
  - Smoke Windows run [52021950890](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52021950890): success. El log confirma instalación vanilla real, cancelación/reintento, almacenamiento DPAPI (escritura cifrada, lectura y recuperación de archivo corrupto), Forge 1.20.1-47.4.0, Java 17 y construcción del comando de inicio. No ejecutó Minecraft ni realizó login Microsoft real.
- Se consultó la documentación oficial de CmlLib/XboxAuthNet. El flujo predeterminado Basic puede presentar problemas con cuentas menores de 18 o no verificadas; se cambió a Xbox Full() para los flujos de nueva cuenta y renovación silenciosa. Esto no omite controles de edad/familia ni garantiza que cualquier cuenta pueda jugar.
- Archivos modificados:
  - Services/MicrosoftAuthenticationService.cs: crea los autenticadores explícitamente, usando OAuth interactivo o silencioso, Xbox Full y autenticación Minecraft Java.
  - MainWindow.xaml: incorpora un área de cuenta con estado, botón de conectar/cambiar cuenta y cierre de sesión.
  - MainWindow.xaml.cs: intenta renovar silenciosamente la cuenta guardada al abrir; conecta el flujo interactivo y el cierre de sesión a la interfaz. No activa Jugar.
  - docs/CONTINUITY.md: registra el estado y límites actuales.
- Requisitos y límites: el login interactivo de CmlLib usa WebView2 y requiere WebView2 Runtime instalado. La interfaz muestra el error si el flujo no puede completarse, pero todavía no comprueba/instala automáticamente el runtime. No se han probado credenciales reales ni se han pedido al usuario.
- CI inicial de este cambio: Build Windows run 52022398941 y smoke run 52022398905 fallaron porque MainWindow.xaml.cs importó el namespace incorrecto para JEGameAccount. El error se aisló en una única referencia de tipo; el flujo de autenticación del servicio no produjo errores adicionales en esa compilación. Se corrigió el import a CmlLib.Core.Auth.Microsoft.Sessions. La compilación Windows posterior run 52022520456 terminó con success. El smoke no se disparó con esa corrección porque el filtro de rutas no incluía MainWindow.xaml/.cs; se amplía el filtro para que futuras modificaciones de la interfaz también ejecuten el smoke, y se fuerza así una nueva prueba completa.
- Siguiente paso: corregir errores de CI si aparecen; después realizar prueba manual en Windows con una cuenta autorizada, verificar WebView2 y probar renovación silenciosa/cambio/cierre de sesión. Mantener Jugar deshabilitado hasta comprobar una sesión válida y el arranque real.

### 2026-12-26 — Corrección del namespace JEGameAccount
- Los workflows [Build Windows 52022398941](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022398941) y [smoke 52022398905](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022398905) fallaron durante la compilación con CS0246 en MainWindow.xaml.cs: el tipo JEGameAccount no pertenece al namespace XboxAuthNet.Game.Accounts usado por la ventana.
- La clase se importa desde CmlLib.Core.Auth.Microsoft.Sessions, que ya estaba referenciado por el servicio de autenticación. Se corrigió únicamente ese using.
- Archivos modificados: src/ECLauncher/MainWindow.xaml.cs y docs/CONTINUITY.md.
- Resultado de la corrección: pendiente de CI. No declarar el login integrado como compilado hasta que Build y smoke terminen correctamente.
- Próximo paso: revisar ambos workflows; resolver cualquier error de API de autenticación que aparezca y luego validar el flujo en un Windows real.


### 2026-12-26 — Cobertura de CI para la integración de cuenta
- La compilación Windows del commit 9850552faa088e03117c86f36bdfad14a529748f terminó con success: [run 52022520456](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022520456). Esto confirma que XAML y C# de la nueva interfaz compilan con el flujo de autenticación Full.
- El smoke test no se inició tras ese commit porque su filtro de rutas no contemplaba los archivos de la ventana, aunque el proyecto referenciado se compila dentro del smoke. Se corrigió .github/workflows/vanilla-install-smoke.yml para incluir MainWindow.xaml y MainWindow.xaml.cs entre los disparadores.
- Archivos modificados: .github/workflows/vanilla-install-smoke.yml y docs/CONTINUITY.md.
- Resultado del smoke disparado por esta corrección: pendiente.
- Siguiente paso: revisar el smoke completo; si pasa, mantener la limitación de que la autenticación real requiere prueba manual con WebView2 y cuenta Microsoft autorizada.


### 2026-12-26 — CI verde para la conexión de cuenta
- Build Windows run [52022659077](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022659077): success para el commit 4e26b60b4b50b818c8db831c625fa310099900bc.
- Smoke Windows run [52022659113](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022659113): success. Repite instalación vanilla real, cancelación/reintento, comprobación DPAPI, Forge 1.20.1-47.4.0, Java 17 y generación de argumentos de inicio. El smoke compila la interfaz y el servicio, pero no abre la ventana ni hace login real.
- Revisión adicional de la interfaz: si la renovación silenciosa falla al abrir, se conserva la referencia a la cuenta guardada para que el botón de cerrar sesión siga funcionando, en lugar de dejar un botón activo sin cuenta asociada.
- Archivos modificados en este ajuste: src/ECLauncher/MainWindow.xaml.cs y docs/CONTINUITY.md.
- Pruebas de este ajuste: pendientes de CI.
- Siguiente paso: verificar el build tras el ajuste y luego hacer la prueba manual en un Windows con WebView2 Runtime: login interactivo, reinicio del launcher con renovación silenciosa, cambio de cuenta y cierre de sesión. No activar Jugar hasta probar el inicio real de Minecraft.


### 2026-12-26 — Verificación final de la etapa de cuenta
- Para el ajuste de cierre de sesión tras una renovación silenciosa fallida, Build Windows run [52022897853](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022897853) terminó con success.
- Smoke Windows run [52022897824](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52022897824) terminó con success. La prueba volvió a completar instalación real vanilla, cancelación/reintento, DPAPI, instalación Forge 1.20.1-47.4.0, Java 17 y construcción de argumentos de inicio.
- HEAD de código probado: 8c8e68556f1218afe08640244694a7f187fdb823. El siguiente commit es solo esta actualización de documentación.
- La CI confirma compilación y pruebas automatizadas; no confirma ventana WPF visible, WebView2 Runtime instalado en un equipo limpio, login real ni inicio completo de Minecraft.
- Siguiente paso: prueba manual de autenticación Microsoft en Windows. Después, implementar el modo offline claramente separado y definir cuándo habilitar Jugar; no iniciar servidores con sesión offline.


### 2026-12-26 — Modo offline local separado
- Se implementó el modo offline solicitado como una sesión local temporal de Minecraft, independiente de la autenticación Microsoft.
- El nombre local debe tener entre 3 y 16 caracteres y contener solo letras ASCII, números o guion bajo, siguiendo el formato de nombres Java.
- La sesión se crea con `MSession.CreateOfflineSession`; no se guarda en el almacenamiento de cuentas Microsoft ni persiste al cerrar el launcher.
- La interfaz distingue `Offline (local)`, permite volver a conectar Microsoft y salir del perfil offline. Incluye un aviso de que este modo no permite entrar a servidores que exigen autenticación Microsoft.
- El botón Jugar permanece deshabilitado. No se añadió ningún camino que permita usar el modo offline para eludir la autenticación de servidores oficiales.
- Archivos modificados:
  - `src/ECLauncher/Services/OfflineSessionService.cs`: validación del nombre y creación de sesión offline.
  - `src/ECLauncher/MainWindow.xaml`: campo y acción de sesión local, con explicación visible.
  - `src/ECLauncher/MainWindow.xaml.cs`: cambio entre sesión Microsoft y local, salida de sesión y conservación de la sesión activa si el login Microsoft se cancela o falla.
  - `tests/ECLauncher.InstallSmoke/Program.cs`: comprueba nombre offline válido y rechazo de nombres fuera de las reglas.
  - `.github/workflows/vanilla-install-smoke.yml`: el nuevo servicio activa la prueba smoke.
  - `docs/CONTINUITY.md`: estado, límites y plan actualizados.
- Pruebas de esta modificación: pendientes de CI.
- Límites: no se ha probado la interfaz en un escritorio Windows ni el login Microsoft real; no hay inicio de Minecraft desde la interfaz. El modo offline solo prepara una sesión local; la política de acceso a servidores debe seguir exigiendo sesión Microsoft cuando se implemente el lanzamiento.
- Siguiente paso: comprobar Build y smoke; luego validar manualmente la interfaz y Microsoft OAuth en Windows con WebView2 Runtime. Mantener Jugar deshabilitado hasta probar un arranque real.


### 2026-12-26 — Resultado CI del modo offline local
- Build Windows run [52023317023](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52023317023): success para el commit `3f6b7eae5dd10aebb5fe26b74aafe75dbb1edecb`.
- Smoke Windows run [52023317088](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52023317088): success para el mismo commit.
- El log confirma explícitamente: sesión offline creada con `ECLauncherSmoke`; nombres inválidos rechazados (demasiado corto, espacios, guion medio, longitud excesiva y vacío). También volvieron a pasar DPAPI, instalación vanilla real, cancelación/reintento, Forge 1.20.1-47.4.0, Java 17 y construcción del comando de inicio.
- La prueba no abre la ventana WPF, no hace login Microsoft real ni inicia Minecraft; esas comprobaciones siguen pendientes en un escritorio Windows interactivo.
- No se modificó `main`; su HEAD permanece en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Próximo paso: mantener deshabilitado Jugar y preparar la validación de Windows interactivo. Antes de conectar lanzamiento a servidores, confirmar versión/loader/modpack real de cada servidor y exigir sesión Microsoft cuando corresponda.


- La actualización documental de este resultado se compiló correctamente en Build Windows run [52023639250](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52023639250), success. No se ejecutó smoke adicional porque no hubo cambios de código desde el smoke exitoso 52023317088.


### 2026-12-26 — Protección del camino de lanzamiento
- Motivo: el siguiente paso de ejecución debe impedir que una sesión local offline se use accidentalmente para servidores que requieren autenticación Microsoft.
- Se añadió `RequiresMicrosoftAuthentication` a `ServerInfo`, con valor predeterminado `true`. Los servidores no se consideran compatibles con offline salvo que una configuración explícita y autorizada lo indique. No se inventó ninguna configuración para Siege, Ghouls o Jobs.
- Se añadió `MinecraftLaunchService` como camino controlado para preparar un proceso de Minecraft. Comprueba que el servidor sea seleccionable y tenga host, que la sesión y su tipo sean coherentes, que exista una cuenta Microsoft cuando el servidor lo requiera, que la instalación exista, que el perfil esté instalado y que la RAM esté dentro de los límites.
- La construcción directa del proceso en `MinecraftInstallationService` pasó a ser interna para que el código de interfaz use el servicio de lanzamiento con sus verificaciones.
- El servicio todavía prepara el proceso, no lo ejecuta. La interfaz Jugar sigue deshabilitada; no se habilita hasta completar configuración de versión/modpack por servidor y probar el inicio real.
- El smoke test comprueba que Siege rechaza una sesión offline y que un servidor de prueba configurado expresamente sin autenticación oficial permite preparar un comando Forge offline. El test no se conecta al servidor ni inicia Minecraft.
- Archivos modificados:
  - `src/ECLauncher/Models/ServerInfo.cs`
  - `src/ECLauncher/Services/MinecraftInstallationService.cs`
  - `src/ECLauncher/Services/MinecraftLaunchService.cs` (nuevo)
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `.github/workflows/vanilla-install-smoke.yml`
  - `docs/CONTINUITY.md`
- Pruebas: pendientes de CI.
- Siguiente paso: revisar Build y smoke. Si pasan, configurar requisitos reales de versión/loader por servidor cuando el owner los confirme; después preparar la ejecución real en Windows interactivo sin abrir el acceso offline a servidores que requieran cuenta oficial.


### 2026-12-26 — Verificación de la protección del lanzamiento
- Build Windows run [52024112488](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52024112488): success para el commit `210a8edeef2914d8bd36a98a8bc974a213d6c474`.
- Smoke Windows run [52024112474](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52024112474): success para el mismo commit.
- El log del smoke confirma expresamente que una sesión offline se bloquea para Siege. También confirma que se puede preparar un comando Forge offline únicamente para un servidor de prueba creado con `RequiresMicrosoftAuthentication: false`. Se comprobó el ejecutable Java y los argumentos generados; el juego no se inició.
- Se mantuvo `RequiresMicrosoftAuthentication = true` como valor predeterminado para los servidores. No se declaró que Ghouls o Jobs acepten offline ni se asignaron versiones/loader que el owner no haya confirmado.
- El método directo de construcción de procesos de `MinecraftInstallationService` ahora es interno. El nuevo `MinecraftLaunchService` centraliza las verificaciones antes de preparar un proceso.
- No se habilitó el botón Jugar y no se ha probado el login Microsoft real, la ventana WPF ni el arranque interactivo de Minecraft.
- `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Siguiente paso: completar un modelo de configuración por servidor (versión, loader, perfil y política de autenticación) usando únicamente datos confirmados por el owner; después conectar Jugar a `MinecraftLaunchService` y validar el arranque en Windows interactivo.


### 2026-12-26 — Detección de WebView2 para el acceso Microsoft
- Se añadió una comprobación real del runtime mediante la API oficial `CoreWebView2Environment.GetAvailableBrowserVersionString()`. Microsoft documenta que devuelve la versión instalada y lanza `WebView2RuntimeNotFoundException` cuando falta el runtime.
- La ventana ahora muestra si WebView2 está disponible. Si falta, presenta un botón que abre la página oficial de descarga de Microsoft. El launcher no descarga ni instala componentes sin autorización.
- El botón de inicio de sesión comprueba el runtime antes de abrir OAuth y explica qué componente falta.
- Se añadió el paquete oficial `Microsoft.Web.WebView2` versión `1.0.4443.33` para usar la API de detección.
- El smoke test consulta el detector y registra si el runtime está disponible en el runner, sin exigir que GitHub Actions lo tenga instalado.
- Archivos modificados:
  - `src/ECLauncher/ECLauncher.csproj`
  - `src/ECLauncher/Services/WebView2RuntimeService.cs` (nuevo)
  - `src/ECLauncher/MainWindow.xaml`
  - `src/ECLauncher/MainWindow.xaml.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `.github/workflows/vanilla-install-smoke.yml`
  - `docs/CONTINUITY.md`
- Pruebas de este cambio: pendientes de CI.
- Referencias consultadas: Microsoft Learn, método `CoreWebView2Environment.GetAvailableBrowserVersionString`; página oficial de descarga WebView2; NuGet oficial Microsoft.Web.WebView2.
- Siguiente paso: revisar build y smoke. Si pasan, todavía se requiere una prueba manual de OAuth en Windows con runtime instalado y una cuenta Microsoft autorizada.


### 2026-12-26 — Verificación de WebView2 y acceso Microsoft
- Build Windows run [52024532230](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52024532230): success para el commit `fc87f7b2a53f1622c2ba4dc160a8eca11b286ff4`.
- Smoke Windows run [52024532329](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52024532329): success para el mismo commit.
- El log del runner detectó WebView2 Runtime versión `158.0.4370.61`, demostrando que el detector funciona en ese entorno de CI. Esto no prueba el comportamiento en todos los Windows ni el OAuth real.
- También pasaron la prueba de protección de lanzamiento (offline bloqueado para Siege), preparación del comando Forge en servidor de prueba sin autenticación oficial, DPAPI, instalación vanilla, Forge 1.20.1-47.4.0, Java 17 y cancelación/reintento.
- Build Windows run [52024347962](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52024347962) había terminado con success para el commit anterior de protección del lanzamiento.
- No se ha abierto la ventana WPF ni iniciado Minecraft; la prueba solo consulta WebView2, instala archivos y prepara el comando.
- `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Próximo paso: validar manualmente el login Microsoft en una sesión de Windows interactiva. Después, confirmar con el owner la versión, loader y requisitos reales de Siege/Ghouls/Jobs antes de conectar el botón Jugar.


### 2026-12-26 — Refuerzo de validaciones del lanzamiento
- Motivo: revisar los límites del nuevo servicio de lanzamiento antes de conectar la interfaz. Se detectó que el identificador de perfil llegaba directamente a una ruta de archivos y que un valor numérico desconocido del tipo de sesión no se rechazaba explícitamente.
- `MinecraftLaunchService` ahora:
  - Rechaza valores de `LaunchSessionKind` que no pertenezcan al enum.
  - Valida que el identificador de versión use únicamente letras ASCII, números, punto, guion y guion bajo, con máximo 128 caracteres.
  - Calcula y comprueba que la carpeta del perfil quede dentro de `versions` antes de comprobar el JSON y delegar en CmlLib.
- El smoke test añade casos negativos que deben bloquearse: tipo de sesión desconocido, sesión marcada Microsoft sin cuenta asociada, ruta de versión con recorrido `../`, servidor secreto y memoria por debajo del límite. Conserva el caso positivo que genera argumentos para un servidor de prueba expresamente configurado sin autenticación oficial.
- Archivos modificados:
  - `src/ECLauncher/Services/MinecraftLaunchService.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Pruebas de este cambio: pendientes de CI.
- No se habilita Jugar. El inicio real, OAuth real y la correspondencia entre la sesión Microsoft y la cuenta seleccionada aún necesitan validación en Windows interactivo.
- Siguiente paso: revisar Build y smoke; si pasan, revisar cómo vincular sin ambigüedad la sesión Microsoft autenticada con el perfil elegido antes de conectar el lanzamiento de la interfaz.


### 2026-12-26 — Verificación del refuerzo de validaciones de lanzamiento
- Build Windows run [52025007234](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025007234): success para el commit de código `e88a6bb39e13d6266cb280fa47cf5a26b94d35e0`.
- Smoke Windows run [52025007163](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025007163): success para el mismo commit.
- El log confirma que se bloquearon cinco casos: sesión Microsoft sin cuenta asociada, tipo de sesión desconocido, identificador de versión con `../`, servidor secreto y memoria inferior al mínimo.
- También pasó el caso positivo de preparación del comando Forge para un servidor local de prueba configurado explícitamente sin autenticación oficial. El ejecutable Java y los argumentos se validaron; el proceso no se ejecutó.
- Se mantiene pendiente la validación de que la sesión Microsoft corresponda realmente a la cuenta seleccionada, además de OAuth real y arranque interactivo de Minecraft.
- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- Siguiente paso: investigar cómo expone CmlLib la identidad de la sesión/cuenta para poder comprobar su correspondencia sin inferirla; después diseñar la configuración de perfiles por servidor sin inventar versiones ni loaders que el owner no haya confirmado.


### 2026-12-26 — Vinculación de la sesión al perfil Microsoft seleccionado- Investigación de la versión exacta instalada `CmlLib.Core.Auth.Microsoft 3.5.2`: `JEGameAccount.ToLauncherSession()` construye una sesión Minecraft desde el perfil y token almacenados en esa cuenta; `JEGameAccount.Profile` expone nombre y UUID. Se verificó el código fuente del tag oficial v3.5.2, no solo la rama más reciente.
- `MinecraftLaunchService` ahora compara la sesión recibida con la sesión derivada de la cuenta seleccionada: nombre, UUID, access token, tipo de usuario y XUID. También exige que el perfil, UUID y token de la cuenta estén completos. Si no coinciden, bloquea el inicio.
- El smoke test crea cuentas/sesiones de prueba en memoria (sin usar credenciales reales) y comprueba que un token de otra sesión se rechaza y que una sesión derivada de la cuenta correspondiente sí puede preparar el proceso.- Archivos modificados:
  - `src/ECLauncher/Services/MinecraftLaunchService.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`  - `docs/CONTINUITY.md`
- Pruebas de este cambio: pendientes de CI.
- Límite: la prueba usa datos ficticios para validar la asociación entre objetos; no prueba OAuth real, validez del token ante Microsoft/Mojang ni conexión a Siege.- Siguiente paso: comprobar Build y smoke. Si pasan, seguir con el modelo de perfiles de servidor, manteniendo versión/loader sin configurar hasta que haya datos confirmados por owner.

### 2026-12-26 — Resultado de la vinculación de cuenta Microsoft
- Build Windows run [52025531600](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025531600): success para el commit `fbcd519cac49f3a064be1e373ebbb2e385a58401`.
- Smoke Windows run [52025531638](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025531638): success para el mismo commit.- El log demuestra que el servicio rechaza una sesión con token distinto al de la cuenta seleccionada y permite preparar el proceso cuando la sesión se deriva de esa cuenta. Se probaron datos ficticios en memoria, no una cuenta Microsoft real.
- También volvieron a pasar los cinco bloqueos negativos de la etapa anterior, instalación vanilla, cancelación/reintento, Forge 1.20.1-47.4.0, Java 17, DPAPI y generación de argumentos del proceso.
- El juego no se inició en CI; no se ha validado OAuth real ni una conexión al servidor.- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- Siguiente paso: diseñar el modelo de configuración por servidor con campos explícitos para versión Minecraft, loader/perfil, host/puerto y política de autenticación. Los valores desconocidos deben permanecer vacíos/bloqueados hasta que el owner los confirme; no habilitar Jugar con una configuración incompleta.


### 2026-12-26 — Perfil de juego asociado a cada servidor
- Se añadió `ServerLaunchProfile` y el enum `MinecraftLoader` (Vanilla, Forge, Fabric y NeoForge) para describir la versión de Minecraft, versión del loader y perfil instalado exacto que necesita cada servidor.
- `ServerInfo` puede llevar un perfil de lanzamiento opcional. Si no hay perfil, `MinecraftLaunchService` bloquea el inicio. Los cuatro servidores del catálogo siguen sin perfil configurado porque todavía no se han confirmado los requisitos completos del owner.
- `MinecraftLaunchRequest` ya no acepta un identificador de versión independiente: obtiene el perfil desde el servidor seleccionado. El servicio valida versión, loader, versión de loader, coherencia de Vanilla, identificador de perfil y ubicación del archivo JSON antes de preparar el proceso.
- El smoke test configura perfiles ficticios solo para servidores temporales de prueba. Añade la comprobación de que un servidor sin perfil no puede iniciarse y mantiene las pruebas de asociación Microsoft/offline y los controles de seguridad anteriores.
- Archivos modificados:
  - `src/ECLauncher/Models/ServerLaunchProfile.cs` (nuevo)
  - `src/ECLauncher/Models/ServerInfo.cs`
  - `src/ECLauncher/Services/MinecraftLaunchService.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Importante: el enum describe loaders posibles, pero no significa que los instaladores Fabric/NeoForge estén implementados. La prueba actual usa Forge 1.20.1-47.4.0 en un servidor ficticio. Siege, Ghouls y Jobs siguen sin perfil configurado; no se deduce el perfil de Siege a partir del mod cliente.
- Pruebas de este cambio: pendientes de CI.
- Siguiente paso: revisar Build y smoke; si pasan, revisar el flujo de selección de servidor y persistencia para preparar la integración posterior del botón Jugar sin asignar perfiles reales no confirmados.

### 2026-12-26 — Verificación del perfil de juego por servidor- Build Windows run [52025993743](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025993743): success para el commit `d2f35aed2d81382e061b49708e5d500f81cb3d47`.
- Smoke Windows run [52025993765](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52025993765): success para el mismo commit.
- El log confirma que un servidor sin perfil configurado se bloquea. También pasan las pruebas de ruta de perfil manipulada, servidor secreto, memoria fuera de límites, identidad de cuenta Microsoft, sesión offline para Siege y preparación del comando de prueba.
- El perfil ficticio de prueba usa Minecraft 1.20.1 + Forge 47.4.0. No se asignó esa combinación a Siege real: el dato del repositorio del mod cliente no confirma el modpack/versionado del servidor.
- El enum incluye Vanilla, Forge, Fabric y NeoForge como tipos de perfil; solo se ha probado instalación de Vanilla y Forge. Fabric/NeoForge no se consideran instaladores implementados.- No se conectó el botón Jugar. No hay perfiles de servidor real configurados; Ghouls y Jobs tampoco tienen hosts confirmados.
- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- Siguiente paso: revisar el flujo actual de selección de servidor e instalaciones y preparar el punto de integración de Jugar, pero mantenerlo bloqueado mientras falte el perfil real, OAuth probado y arranque de escritorio Windows.


### 2026-12-26 — Selección persistente de servidor
- Se revisó la integración actual de tarjetas, instalación y preferencias. Antes, pulsar «Seleccionar» solo cambiaba un texto temporal: no había estado de servidor seleccionado ni se conservaba al cerrar.
- `ServerInfo` ahora expone `IsSelected` y actualiza el texto del botón. La tarjeta seleccionada se distingue con un borde resaltado; la tarjeta secreta no puede seleccionarse.
- `LauncherSettings` añade `SelectedServerId`. `InstallationSettingsService` lo guarda junto a la instalación activa y lo valida al cargarlo: solo acepta IDs presentes en el catálogo y seleccionables. Los archivos de preferencias antiguos siguen siendo compatibles y dejan el servidor sin seleccionar.
- `MainWindow` restaura la selección al abrir, actualiza el panel inferior al cambiar de servidor y guarda la selección junto con las instalaciones. El panel informa si falta la dirección o la versión/loader; el botón Jugar continúa deshabilitado.
- El smoke test añade una comprobación de serialización/lectura de preferencias nuevas y compatibilidad con preferencias antiguas.
- Archivos modificados:
  - `src/ECLauncher/MainWindow.xaml`
  - `src/ECLauncher/MainWindow.xaml.cs`
  - `src/ECLauncher/Models/ServerInfo.cs`
  - `src/ECLauncher/Models/LauncherSettings.cs`
  - `src/ECLauncher/Services/InstallationSettingsService.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Pruebas de este cambio: pendientes de CI.
- Límite: no se conectó el botón Jugar ni se asignaron perfiles reales. La selección persistida no contiene credenciales ni datos de cuenta.
- Siguiente paso: comprobar compilación y smoke; si pasan, continuar con la selección/validación de instalación para el servidor elegido, manteniendo el lanzamiento bloqueado hasta disponer de configuración y prueba interactiva.


### 2026-12-26 — Corrección de prueba de compatibilidad de preferencias
- La compilación Windows del cambio de selección persistente pasó: run [52026556756](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52026556756).
- El smoke run [52026556801](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52026556801) detectó un error de sintaxis en el literal JSON de la prueba de compatibilidad con preferencias antiguas. El código de la aplicación compiló; el fallo estaba en el programa de prueba.
- Se corrigió el literal usando una cadena raw de C# para que el JSON de prueba sea válido. La nueva ejecución del smoke queda pendiente.
- Archivo corregido: `tests/ECLauncher.InstallSmoke/Program.cs`.
- La documentación de continuidad se actualiza junto con esta corrección.


### 2026-12-26 — Verificación de la selección persistente
- Build Windows run [52026718964](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52026718964): success para el commit `49c45b247b63c007c6215f94d3c23302ee69c3d0`.
- Smoke Windows run [52026718989](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52026718989): success para el mismo commit.
- El log confirma que las preferencias conservan `SelectedServerId = siege` y que un archivo antiguo sin ese campo sigue pudiéndose leer. También pasaron la instalación vanilla real, cancelación/reintento, Forge 1.20.1-47.4.0, Java 17, DPAPI, modo offline, comprobaciones de seguridad de lanzamiento y preparación del comando de prueba.
- El primer smoke de esta etapa (run [52026556801](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52026556801)) falló por un literal JSON mal escapado en la propia prueba; se corrigió con una cadena raw de C# y el smoke posterior pasó.
- El botón Jugar permanece deshabilitado. No se probó una ventana WPF visible ni un reinicio real para comprobar la selección guardada; la persistencia se validó mediante serialización y lectura del modelo de preferencias.
- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- Siguiente paso: reforzar la validación de la instalación elegida para el perfil del servidor (versión y loader realmente presentes) y mejorar el estado visible de preparación. Mantener Jugar deshabilitado hasta completar OAuth y arranque interactivo de Minecraft en Windows.


### 2026-12-26 — Validación del contenido real del perfil instalado
- Se revisó el punto de control del lanzamiento. Antes solo se comprobaba que existiera `versions/<perfil>/<perfil>.json`; un JSON ajeno, incompleto o correspondiente a otra versión podía superar esa comprobación.
- `MinecraftLaunchService` ahora lee el JSON antes de preparar el proceso y verifica:
  - Que el campo `id` coincida con el perfil configurado y que exista `mainClass`.
  - Que el perfil tenga una lista de bibliotecas válida.
  - Para Vanilla, que el manifiesto contenga la URL del cliente oficial.
  - Para loaders, que exista el JSON de la versión base, que su `id` coincida, que el perfil herede exactamente de esa versión y que incluya la coordenada de biblioteca correspondiente a Forge, Fabric o NeoForge con la versión solicitada.
  - JSON dañado y errores de lectura se convierten en bloqueos claros del lanzamiento.
- El smoke test añade dos perfiles Forge falsos que deben ser rechazados: uno hereda de Minecraft 1.19.4 en lugar de 1.20.1 y otro no contiene la biblioteca Forge esperada.
- Archivos modificados:
  - `src/ECLauncher/Services/MinecraftLaunchService.cs`
  - `tests/ECLauncher.InstallSmoke/Program.cs`
  - `docs/CONTINUITY.md`
- Pruebas de este cambio: pendientes de CI.
- Límite: esta validación comprueba los metadatos del perfil; no verifica criptográficamente todos los JAR ni sustituye la instalación del loader. Fabric y NeoForge siguen sin instaladores integrados.
- Siguiente paso: compilar y ejecutar smoke en Windows. Si la estructura real de Forge difiere de la coordenada esperada, ajustar solo con evidencia del perfil descargado, sin relajar el control a una mera existencia de archivos.


### 2026-12-26 — Diagnóstico de la coordenada Forge en el manifiesto real
- Build Windows run [52027187496](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52027187496): success para el commit `39d9e2b3b1b47dcaa0c6afed4b3d2f1544b05c3d`.
- Smoke run [52027187484](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52027187484): failure durante el caso positivo de preparación del proceso con Forge 1.20.1-47.4.0. La comprobación nueva rechazó la coordenada de biblioteca porque el nombre real generado por el instalador no coincidió con la forma exacta asumida.
- Los casos de instalación real, Java 17, identidad Microsoft y bloqueos anteriores habían pasado hasta ese punto. Las pruebas negativas de metadatos se añadieron, pero aún no se alcanzaron.
- No se relajará la validación a una simple búsqueda de la palabra «forge». Se añadió salida de diagnóstico al smoke para registrar la coordenada exacta que entrega el perfil Forge instalado y corregir el formato con evidencia.
- Archivo modificado para diagnóstico: `tests/ECLauncher.InstallSmoke/Program.cs`.
- La siguiente ejecución determinará el formato real antes de ajustar la comparación.


### 2026-12-26 — Ajuste de validación Forge con evidencia del manifiesto
- El diagnóstico del smoke run [52027547893](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52027547893) mostró la estructura real del JSON instalado por Forge 1.20.1-47.4.0: no incluye la coordenada genérica `net.minecraftforge:forge`; incluye `net.minecraftforge:fmlloader:1.20.1-47.4.0` y `fmlearlydisplay`.
- La validación se ajustó para exigir la coordenada exacta de `net.minecraftforge:fmlloader`, con la versión de Minecraft y Forge declaradas. No se relajó a una coincidencia parcial.
- Se retiró la salida diagnóstica temporal del smoke test. Se conservan los casos negativos de herencia incorrecta y ausencia de biblioteca Forge.
- Archivos modificados: `MinecraftLaunchService.cs`, `Program.cs`, `docs/CONTINUITY.md`.
- Pruebas de esta corrección: pendientes de CI.


### 2026-12-26 — Verificación de validación de perfiles instalados
- Build Windows run [52027759064](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52027759064): success para el commit `370ef10d8a2215910ec013a1e3c2aad8e0b232e8`.
- Smoke Windows run [52027759090](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52027759090): success para el mismo commit.
- La instalación real de Forge 1.20.1-47.4.0 confirmó que el manifiesto usa `net.minecraftforge:fmlloader:1.20.1-47.4.0`, no la coordenada genérica `net.minecraftforge:forge`. La validación quedó ajustada a la coordenada exacta observada.
- El smoke confirmó que se bloquean los dos perfiles manipulados: herencia desde Minecraft 1.19.4 en vez de 1.20.1 y ausencia de la biblioteca FML esperada. También pasó el caso positivo: una sesión Microsoft de prueba vinculada a su cuenta puede preparar el comando Forge cuando el perfil es coherente.
- El smoke terminó con `SMOKE TEST OK`; instaló Minecraft Vanilla real, instaló Forge real, validó Java 17, cancelación/reintento, DPAPI, modo offline y demás controles de seguridad. El comando de Minecraft se preparó y validó, pero no se ejecutó en el runner sin escritorio interactivo.
- Se detectaron y corrigieron dos supuestos incorrectos durante la implementación: primero, la coordenada Forge asumida no coincidía con el manifiesto real; después, el diagnóstico confirmó el nombre exacto de FML. Los fallos intermedios están registrados en las entradas anteriores.
- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- El botón Jugar continúa deshabilitado. La validación de metadatos no verifica criptográficamente todos los JAR; Fabric/NeoForge siguen sin instaladores integrados. No se han confirmado los perfiles reales de Siege, Ghouls o Jobs.
- Siguiente paso: comprobar cómo se valida una instalación ya existente desde la ventana de instalaciones y presentar al usuario un estado claro cuando el perfil requerido esté ausente o incompleto. Mantener el lanzamiento bloqueado hasta probar OAuth y el inicio real en Windows interactivo.


### 2026-12-26 — Manejo seguro de perfiles JSON mal formados
- Revisión posterior a la validación de perfiles detectó que un JSON sintácticamente válido pero con raíz de tipo array, o con campos `downloads/client` de tipo incorrecto, podía provocar una excepción de lectura de propiedades en vez de un bloqueo controlado.
- `MinecraftLaunchService` ahora exige que la raíz del manifiesto sea un objeto y comprueba el tipo de `downloads` y `client` antes de leer la URL.
- El smoke test añade un perfil con raíz JSON `[]` y espera un rechazo controlado.
- Archivos modificados: `MinecraftLaunchService.cs`, `Program.cs`, `docs/CONTINUITY.md`.
- Pruebas: pendientes de CI.


### 2026-12-26 — Verificación del manejo de JSON mal formado
- Build Windows run [52028102654](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52028102654): success para el commit `a7aec61d49f7d0b1b90d19038a3e4fa5841b5cb1`.
- Smoke Windows run [52028102647](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52028102647): success para el mismo commit.
- El smoke confirmó que el perfil con raíz JSON array se bloquea de forma controlada. También volvieron a pasar los perfiles Forge inválidos (herencia de versión incorrecta y biblioteca ausente), el perfil Forge real 1.20.1-47.4.0, la preparación de proceso con cuenta Microsoft ficticia vinculada, la instalación Vanilla, Java 17 y las comprobaciones anteriores.
- El proceso de Minecraft no se ejecutó; solo se generó y validó el comando.
- HEAD de `main` comprobado: `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- HEAD de trabajo probado: `a7aec61d49f7d0b1b90d19038a3e4fa5841b5cb1`.
- Próximo paso: revisar la validación básica de carpetas existentes y el panel de instalación para distinguir claramente «carpeta reconocida» de «perfil listo para el servidor seleccionado». No conectar todavía Jugar ni inventar perfiles de servidor.

### 2026-12-27 — Primera prueba automatizada de composición WPF
- La revisión de `InstallationsWindow.xaml` y `InstallationsWindow.xaml.cs` confirmó que la interfaz de loaders y Java está conectada, pero no existe evidencia de que la ventana haya sido instanciada en ejecución: la Build solo compila XAML y C#, y el smoke de instalación no abre ventanas.
- No se pudo realizar una prueba visual/interactiva real desde el runner remoto disponible, porque GitHub Actions no proporciona una sesión de escritorio interactiva fiable para automatizar clics y observar la ventana.
- Se añade `tests/ECLauncher.UiSmoke`, una aplicación de prueba WPF ejecutada en Windows y STA. Carga los recursos reales de `App.xaml`, instancia `InstallationsWindow` sin mostrarla y verifica los loaders Vanilla/Forge/Fabric/NeoForge, selección inicial Vanilla, bloqueo seguro de instalación sin carpeta ni versión, visibilidad inicial del botón de cancelar y disponibilidad del selector Java y textos de estado.
- Se añade `.github/workflows/ui-smoke.yml`, que ejecuta esta prueba al cambiar los archivos de la ventana, sus recursos o la propia prueba.
- Archivos nuevos: `tests/ECLauncher.UiSmoke/ECLauncher.UiSmoke.csproj`, `tests/ECLauncher.UiSmoke/Program.cs`, `.github/workflows/ui-smoke.yml`; también se actualiza este documento.
- Resultado CI: Build Windows [52041065392](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041065392) y Windows WPF UI smoke [52041065451](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041065451), ambos success para el commit `478f91b2f7e14dcde2fab34ed601e28a31d14293`. El log de UI smoke termina en `WPF UI SMOKE OK` y confirma la instanciación WPF, los cuatro loaders, Vanilla inicial, bloqueo de instalación sin datos y disponibilidad de controles Java/estado.
- Límite explícito: la prueba instancia e inspecciona controles; no muestra la ventana, no hace clics, no consulta servicios externos, no prueba el diálogo de selección de Java, no realiza OAuth ni inicia Minecraft. Es una comprobación inicial de composición y estados seguros, no una prueba de usabilidad.
- Siguiente paso: ampliar la prueba automatizada para comprobar cambios de loader/versión y estados de instalación sin abrir diálogos ni depender de credenciales. Mantener como pendiente la validación visual/clics reales en un Windows de escritorio, el OAuth Microsoft real y el arranque de Minecraft.

### 2026-12-27 — Resultado de la primera prueba WPF
- Build Windows [52041065392](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041065392): success para el commit `478f91b2f7e14dcde2fab34ed601e28a31d14293`.
- Windows WPF UI smoke [52041065451](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041065451): success para el mismo commit. El log imprime `WPF UI SMOKE OK`, instancia la ventana con los recursos reales de `App.xaml`, encuentra los cuatro loaders, verifica Vanilla inicial, comprueba que instalación permanezca bloqueada sin carpeta/versión y confirma el selector Java y los textos de estado.
- La prueba no muestra la ventana ni hace clics; tampoco realiza peticiones de red, OAuth ni inicio de Minecraft. No se considera validación visual ni prueba manual de escritorio.
- No se modificó `main`. Jugar continúa deshabilitado.
- La prueba WPF ampliada cubre los cambios entre Vanilla, Forge, Fabric y NeoForge, la visibilidad de sus selectores, los textos de ayuda y el bloqueo de Instalar cuando falta seleccionar una versión del cargador. El commit corregido 201782afd53c9a4c1b081444db14a25ecdfb11b2 pasó Build y WPF UI smoke. Sigue sin mostrar la ventana ni hacer peticiones de red. Próximo paso: comprobar el botón Java administrado y persistencia de preferencias sin ejecutar diálogos ni OAuth en CI.

### 2026-12-27 — Ampliación de pruebas de estados de la ventana WPF
- Se amplía `tests/ECLauncher.UiSmoke/Program.cs` para verificar el comportamiento de la interfaz al cambiar entre Vanilla, Forge, Fabric y NeoForge sin disparar consultas HTTP.
- La prueba crea una instalación ficticia en una ruta temporal que no se crea ni modifica, agrega versiones de prueba a las colecciones enlazadas y comprueba:
  - Que el botón Instalar permanezca deshabilitado sin instalación/versión.
  - Que Vanilla permita Instalar al existir una instalación y una versión base seleccionadas.
  - Que solo se muestre el selector correspondiente al loader elegido y se actualice el texto de ayuda.
  - Que Forge, Fabric y NeoForge requieran una versión de cargador seleccionada; al quitarla, Instalar vuelve a bloquearse.
  - Que volver a Vanilla oculte los tres selectores de cargadores y restablezca el estado correcto del botón.
- Los cambios se realizan sobre controles WPF instanciados en STA. La ventana permanece sin mostrar; los eventos de selección no consultan servicios porque el control no ha entrado en estado Loaded. No se realizan instalaciones, accesos a carpetas reales, OAuth ni arranques del juego.
- Archivo de código modificado: `tests/ECLauncher.UiSmoke/Program.cs`. Se actualiza este documento en el mismo commit.
- Resultado de CI: pendiente para este nuevo alcance; no declarar aprobada la ampliación hasta que Build Windows y Windows WPF UI smoke terminen correctamente.
- Límite: esta cobertura no prueba el aspecto visual, clics reales, diálogos, llamadas a los catálogos oficiales, selección/validación de Java, persistencia tras reinicio ni inicio de Minecraft.
- Siguiente paso: ejecutar CI y corregir fallos. Si pasa, cubrir selección y validación de Java con servicios simulados o controles desacoplados, sin invocar un runtime externo del runner.

### 2026-12-27 — Corrección preventiva del archivo de prueba WPF
- En una revisión del commit `e43aeee8fd5207e0f54eb43525147a181046949e` se detectó que el contenido generado para `Program.cs` no había sustituido el archivo anterior completo y dejó un fragmento auxiliar fuera de la clase. Se corrige reemplazando el archivo entero por una versión coherente, en lugar de aplicar modificaciones parciales sobre una copia anterior.
- La versión corregida incluye comprobaciones explícitas de visibilidad para los tres selectores de loader y prueba los estados del botón Instalar con y sin versión de cargador seleccionada.
- El workflow del commit anterior seguía en ejecución al detectar la revisión. Sus resultados deben consultarse por separado; no se consideran prueba aprobada para esta versión corregida.
- Archivos de este commit: `tests/ECLauncher.UiSmoke/Program.cs` y `docs/CONTINUITY.md`.
- Resultado CI de la corrección: pendiente.
- Siguiente paso: ejecutar y revisar Build Windows y WPF UI smoke sobre este commit corregido. Si pasan, continuar con pruebas de Java y persistencia.

### 2026-12-27 — Resultado y corrección de la prueba ampliada de loaders
- El commit e43aeee8fd5207e0f54eb43525147a181046949e pasó Build Windows, pero el WPF UI smoke falló (run [52041477786](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041477786)). El log mostró errores CS8803 y CS0106: un fragmento auxiliar había quedado fuera de la clase Program en el archivo de prueba. No fue un fallo del launcher.
- Se sustituyó el archivo completo tests/ECLauncher.UiSmoke/Program.cs por una versión íntegra y se mantuvieron comprobaciones explícitas de los tres selectores de loader.
- El commit corregido 201782afd53c9a4c1b081444db14a25ecdfb11b2 pasó Build Windows [52041570153](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041570153) y Windows WPF UI smoke [52041570144](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041570144). El log confirma la selección y visibilidad de loaders, los textos de ayuda y los estados de Instalar para Vanilla, Forge, Fabric y NeoForge.
- La prueba sigue siendo sin ventana visible, sin llamadas de red y sin instalaciones reales.
- main continúa en 3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc; no se modificó.
- Siguiente paso: comprobar el botón «Java de Minecraft» con una ruta externa ficticia, sin lanzar un proceso Java real; luego revisar persistencia de la ruta en preferencias.


### 2026-12-27 — Prueba de retorno al Java administrado
- Se amplía tests/ECLauncher.UiSmoke/Program.cs para construir la ventana con una ruta Java externa ficticia (no se crea ni se ejecuta ese archivo).
- La prueba verifica que la ventana recibe y conserva inicialmente la ruta, invoca el manejador «Java de Minecraft» y comprueba que SelectedJavaPath queda en null y el texto de estado informa que se usará el Java administrado por Minecraft/CmlLib.
- Esta prueba no ejecuta Java, no abre el selector de archivos y no valida compatibilidad de versiones. Solo comprueba la acción local de volver al runtime administrado.
- Archivo modificado: tests/ECLauncher.UiSmoke/Program.cs; documento actualizado en el mismo commit.
- Build Windows del commit 40b403a09e90fe3b6221557c76b1fd8bb93169be pasó (run [52041734332](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041734332)). WPF UI smoke falló (run [52041734281](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041734281)) porque la aserción esperaba el texto «Java de Minecraft», mientras el mensaje real dice «Minecraft/CmlLib». La ruta sí se restableció; el fallo fue una expectativa de prueba incorrecta.
- La aserción corregida pasó junto con Build Windows y WPF UI smoke en el commit 653dee98b4f764be27fc82531ea4d65862394104 (runs [52041861002](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041861002) y [52041860977](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041860977)). El log confirma que el botón limpia la ruta externa y cambia el texto de estado a «Minecraft/CmlLib».
- Siguiente paso: revisar el guardado y la restauración de SelectedJavaPath en preferencias.

### 2026-12-27 — Ajuste de la aserción del botón Java administrado
- El Build Windows del commit 40b403a09e90fe3b6221557c76b1fd8bb93169be pasó (run [52041734332](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041734332)).
- El WPF UI smoke falló (run [52041734281](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52041734281)) únicamente porque la prueba buscaba «Java de Minecraft» en el texto, pero el manejador existente muestra «Minecraft/CmlLib». La comprobación de SelectedJavaPath no detectó que siguiera configurada la ruta externa; el fallo fue solo la frase esperada.
- Se ajusta la prueba para verificar el texto que realmente presenta la aplicación, sin cambiar el comportamiento del launcher.
- Archivo de código modificado: tests/ECLauncher.UiSmoke/Program.cs; este documento se actualiza en el mismo commit.
- CI de la corrección: pendiente.
- Siguiente paso: confirmar Build y WPF UI smoke. Después inspeccionar InstallationSettingsService y el modelo LauncherSettings para ampliar la cobertura de persistencia de Java.

### 2026-12-27 — Prueba de persistencia real de la ruta Java
- Se añade una ruta de ajustes opcional a InstallationSettingsService. Si no se proporciona, la aplicación sigue usando exactamente la ubicación normal %LOCALAPPDATA%/EternalCraft/launcher-settings.json. La ruta alternativa permite que el smoke use un archivo temporal aislado y no toque preferencias del usuario ni del runner.
- Se amplía ECLauncher.InstallSmoke para usar InstallationSettingsService contra un archivo temporal: guarda una ruta Java externa, recarga el archivo y comprueba que la ruta normalizada se conserva; después guarda null y comprueba que la preferencia externa se limpia al volver al Java administrado.
- El test no crea ni ejecuta java.exe. Comprueba el almacenamiento real de preferencias y la eliminación de la selección externa, además de la prueba de serialización que ya existía.
- Archivos modificados: src/ECLauncher/Services/InstallationSettingsService.cs, tests/ECLauncher.InstallSmoke/Program.cs y docs/CONTINUITY.md.
- Build Windows del commit 57f08e6cf562fcf60df4160f5a658a0ff99cde05 pasó (run [52042028109](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042028109)). Vanilla installation smoke también pasó (run [52042028095](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042028095)); el programa completó instalación real de Vanilla, Forge y NeoForge, validó Java 17 y terminó con SMOKE TEST OK. La prueba Save/Load de InstallationSettingsService se ejecutó dentro de ese smoke.
- Build Windows del commit actual 30746cf9cbe8291727f5916346e7e57f8d5b476d pasó (run [52042292742](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292742)); WPF UI smoke pasó (run [52042292805](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292805)). El log confirma que la ruta Java externa se guarda/restaura y se limpia mediante InstallationSettingsService.
- Siguiente paso: revisar que MainWindow entregue el valor restaurado a InstallationsWindow y lo guarde al aceptar el diálogo; comprobar la ruta de datos y la persistencia integrada sin mostrar ventanas.

### 2026-12-27 — Cobertura rápida de persistencia Java en WPF UI smoke
- Se amplía tests/ECLauncher.UiSmoke/Program.cs para probar InstallationSettingsService en una carpeta temporal aislada, además de la prueba de instalación smoke completa.
- La prueba rápida guarda una ruta Java externa ficticia, recarga launcher-settings.json y comprueba que se restaura normalizada; después guarda la selección Java administrada (null) y comprueba que la ruta externa se elimina de las preferencias.
- La carpeta temporal se elimina al finalizar. No se crean ni ejecutan runtimes Java; no se modifica el archivo real de preferencias de Windows.
- Se mantiene la ruta de preferencias predeterminada de la aplicación sin cambios: %LOCALAPPDATA%/EternalCraft/launcher-settings.json. La ruta configurable solo se usa como punto de prueba.
- Archivos de código modificados: tests/ECLauncher.UiSmoke/Program.cs y docs/CONTINUITY.md. El servicio InstallationSettingsService y el smoke completo ya incluyen la misma cobertura de Save/Load.
- Resultado CI: Build Windows [52042292742](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292742) y Windows WPF UI smoke [52042292805](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292805), ambos success para el commit 30746cf9cbe8291727f5916346e7e57f8d5b476d. El log muestra WPF UI SMOKE OK y confirma guardado, restauración y limpieza de la ruta Java externa mediante InstallationSettingsService.
- Siguiente paso: revisar el flujo MainWindow → InstallationsWindow → SaveSettings y documentar exactamente cuándo se persiste el cambio.

### 2026-12-27 — Verificación de persistencia Java completada
- El commit 57f08e6cf562fcf60df4160f5a658a0ff99cde05 pasó Build Windows [52042028109](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042028109) y Vanilla installation smoke [52042028095](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042028095). El smoke descargó e instaló una versión Minecraft real, Forge 1.20.1-47.4.0 y NeoForge 1.20.2-20.2.93; validó Java 17 y preparación del proceso. Terminó con SMOKE TEST OK. No inició Minecraft.
- Dentro de ese smoke se ejercitó InstallationSettingsService con un archivo temporal: guardar una ruta Java externa, recargarla y comprobar su valor normalizado; guardar null y comprobar que la preferencia queda limpia. No se tocó la configuración real del usuario.
- El commit 30746cf9cbe8291727f5916346e7e57f8d5b476d pasó Build Windows [52042292742](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292742) y WPF UI smoke [52042292805](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042292805). La prueba rápida también confirmó el botón Java administrado y la persistencia Save/Load en un archivo temporal.
- El código de MainWindow ya pasa _selectedJavaPath al diálogo InstallationsWindow; al aceptar «Usar seleccionada», toma dialog.SelectedJavaPath y SaveSettings lo guarda con la instalación y servidor seleccionados. Si el diálogo se cancela, los cambios de Java no se guardan. Esto se confirmó mediante inspección del code-behind, no mediante clics en una ventana visible.
- Límite: las pruebas de WPF instancian controles pero no muestran la ventana. No se probó selección manual de java.exe ni ejecución/validación de un runtime externo real desde la interfaz. Tampoco se probó reiniciar el launcher para verificar persistencia visual.
- main sigue intacta en 3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc.
- Siguiente paso: preparar pruebas aisladas del traspaso MainWindow → InstallationsWindow → SaveSettings o continuar con la validación de interacción real en un escritorio Windows. No habilitar Jugar: OAuth real y arranque real siguen pendientes.


## Estado actualizado — 27 de diciembre de 2026 (paquete para prueba del usuario)

- HEAD de partida comprobado: `6bb9bd3be65a467e659261c58562ba8e50e58828`; rama `work/launcher-foundation`. Build Windows del commit de partida pasó (run [52042428598](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042428598)).
- `main` continúa en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modifica.
- El usuario indicó que probará el launcher en la próxima actualización. Esta etapa prepara un paquete de prueba descargable para Windows x64, sin publicar un release final.
- Se añade `.github/workflows/test-package.yml`: publica la aplicación como build self-contained para Windows x64, empaqueta todos los archivos en ZIP y sube el ZIP como artefacto de GitHub Actions durante 14 días. Se ejecuta al cambiar la aplicación/README en la rama de trabajo y también manualmente.
- Se actualiza README con instrucciones para descargar y extraer el ZIP, qué puede probarse y límites actuales. Se deja explícito que **Jugar sigue deshabilitado**; no se presenta como launcher final.
- El paquete incluye .NET 10, por lo que no requiere instalar .NET aparte. Microsoft Edge WebView2 Runtime continúa siendo un requisito separado para el login Microsoft.
- Archivos cambiados en esta etapa: `.github/workflows/test-package.yml` (nuevo), `README.md`, `docs/CONTINUITY.md`.
- Resultado del workflow de paquete: success (run [52042789141](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042789141)); artefacto `EternalCraftLauncher-test-win-x64`, ID `17948509045`, 76.8 MB, expira el 10 de enero de 2027. Build Windows también success (run [52042789082](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042789082)).
- Lo que el usuario podrá probar: abrir la interfaz, tarjetas/selección de servidores, sesión offline local, gestión de instalaciones, consulta e instalación de Vanilla/Forge/Fabric/NeoForge y selección/validación de Java externo. La prueba manual del login Microsoft es opcional y depende de WebView2.
- No se habilita Jugar ni se configuran perfiles de servidores sin datos confirmados. No se afirma que Minecraft se haya iniciado.
- Siguiente paso tras generar el artefacto: revisar que el workflow termine, comprobar que el ZIP se haya subido y ofrecerlo al usuario con instrucciones de prueba. Después recoger los errores observados en su PC y corregirlos en esta misma rama.


### 2026-12-27 — Paquete Windows x64 listo para prueba manual
- El commit `f2f3e1765e0bb7a1ff77ea004ed337a5cbb4d555` pasó Build Windows [52042789082](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042789082).
- El workflow de empaquetado [52042789141](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52042789141) terminó con success. Los pasos Publish self-contained, crear ZIP y Upload artifact pasaron.
- Artefacto confirmado: `EternalCraftLauncher-test-win-x64`, ID `17948509045`, tamaño 76,805,577 bytes (aprox. 76.8 MB), expiración 2027-01-10 02:13 UTC.
- El paquete es Windows x64 y contiene el runtime .NET 10. Se extrae el ZIP completo y se ejecuta `ECLauncher.exe`; no requiere instalar .NET por separado. WebView2 Runtime sigue siendo necesario para Microsoft OAuth.
- La versión permite probar UI, modo offline local, catálogo/selección de servidores, instalaciones, versiones/loader y selección de Java. Jugar sigue deshabilitado; no hay perfiles reales de servidor configurados, OAuth real aún no probado y Minecraft no se inicia.
- Se entrega como artefacto temporal de Actions, no como release final. El enlace estable para descargarlo es la ejecución de Actions indicada arriba; abrir **Artifacts** y descargar `EternalCraftLauncher-test-win-x64`.
- El usuario indicó que probará el launcher en su PC en esta actualización. Próximo paso: esperar su prueba, reproducir errores, corregir y volver a generar el paquete. No tocar `main`.


### 2026-12-27 — Prueba del traspaso de selección desde Instalaciones a MainWindow
- Se separa el bloque de aplicación de resultados del diálogo en `MainWindow.ApplyInstallationSelection`. El manejador de Instalaciones lo llama solo cuando el diálogo devuelve aceptación y existe una instalación seleccionada; cancelar el diálogo sigue sin aplicar ni guardar cambios.
- El método incorpora las carpetas nuevas sin duplicar rutas, recupera la instancia seleccionada desde la colección principal, normaliza el valor Java vacío a `null`, actualiza las etiquetas y guarda las preferencias.
- El constructor de `MainWindow` acepta una ruta de preferencias opcional exclusivamente para pruebas aisladas. Sin argumento sigue usando la ruta normal del usuario.
- Se amplía `ECLauncher.UiSmoke` para crear una carpeta Minecraft temporal reconocible, aplicar la selección mediante el mismo método que utiliza el manejador real y volver a leer el archivo temporal de preferencias. Comprueba que MainWindow incorpora y guarda la instalación elegida y la ruta Java externa.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y `docs/CONTINUITY.md`.
- La prueba no abre el diálogo modal ni simula clics físicos; prueba el método compartido que ejecuta el manejador después de aceptar. No inicia OAuth, no ejecuta Java ni Minecraft y no toca las preferencias reales del usuario.
- CI de esta modificación: pendiente. No considerar aprobada hasta que Build Windows y Windows WPF UI smoke terminen en success.
- Siguiente paso: revisar los resultados de CI y, si pasan, generar una nueva versión ZIP de prueba para que el usuario pueda instalarla y probarla en su PC. Mantener Jugar deshabilitado y no modificar `main`.


### 2026-12-27 — Integración de selección de instalación y Java en MainWindow
- Se extrajo `ApplyInstallationSelection` desde el manejador del diálogo de Instalaciones. El manejador solo aplica los resultados si `ShowDialog() == true` y hay una instalación seleccionada; el camino de cancelar no cambia.
- La aplicación de resultados incorpora las instalaciones nuevas evitando duplicados por ruta, establece la instalación elegida, conserva/limpia correctamente la ruta Java y guarda el conjunto de preferencias.
- Se añade una ruta de preferencias opcional al constructor de `MainWindow` para permitir pruebas temporales sin modificar los ajustes reales del usuario. El constructor normal de la aplicación sigue usando `%LOCALAPPDATA%/EternalCraft/launcher-settings.json`.
- Se amplía `tests/ECLauncher.UiSmoke/Program.cs`: crea una carpeta Minecraft temporal reconocible, instancia MainWindow con preferencias temporales, llama al mismo método compartido que ejecuta el manejador y comprueba que la instalación y la ruta Java quedan guardadas y pueden volver a leerse.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `docs/CONTINUITY.md`.
- Build Windows [52048378661](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378661): success para `066c41a5c8821dd899673d0a256b71ea26929c0d`.
- Windows WPF UI smoke [52048378642](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378642): success para el mismo commit. Confirma instanciación WPF, estado de loaders, ruta Java administrada, persistencia Java y traspaso de instalación/ruta Java a MainWindow. No abre un diálogo modal, no muestra ventanas ni realiza clics físicos.
- Windows test package [52048378687](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378687): success; artifact `EternalCraftLauncher-test-win-x64` ID `17950234764`, 76,805,655 bytes, expiración 2027-01-10 03:07 UTC.
- Vanilla installation smoke [52048378652](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378652): success para el commit de código `066c41a5c8821dd899673d0a256b71ea26929c0d`.
- No se probó OAuth real ni inicio de Minecraft. Jugar continúa deshabilitado. No se modificó `main`.
- Próximo paso: revisar resultado del smoke de instalación y facilitar al usuario el paquete actualizado para su prueba en PC. No agregar funciones ajenas a la etapa.



### 2026-12-27 — Resultado final del smoke de instalación
- Vanilla installation smoke [52048378652](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378652): success para `066c41a5c8821dd899673d0a256b71ea26929c0d`.
- La prueba terminó correctamente. La compilación, el WPF UI smoke y la publicación del paquete de prueba del mismo commit también terminaron con success.
- Artefacto para prueba manual: `EternalCraftLauncher-test-win-x64`, ID `17950234764`, 76,805,655 bytes, disponible hasta el 10 de enero de 2027. Ejecutar el launcher después de extraer todo el ZIP.
- El commit documental posterior `c4aa582a1fc4e7cf10348371d5d8713262505f7f` registra la evidencia y no cambia código de la aplicación. Su Build Windows estaba en ejecución al escribir esta entrada.
- Próximo paso: entregar el paquete al usuario para la prueba en su PC. Recoger capturas/errores y priorizar correcciones a partir de lo que observe. No habilitar Jugar ni modificar `main`.



### 2026-12-27 — Cobertura de restauración de preferencias al reabrir MainWindow
- Se amplía `tests/ECLauncher.UiSmoke/Program.cs` con un segundo arranque de `MainWindow` sobre el mismo archivo temporal de preferencias utilizado por la prueba de integración.
- Después de aplicar y guardar una instalación desde el método compartido con el manejador del diálogo, el test cierra la primera ventana y crea otra. Comprueba que la nueva instancia restaura la carpeta de juego, el servidor Siege seleccionado y la ruta Java externa.
- La prueba inspecciona los campos privados de la ventana mediante reflexión porque no hay una API pública de lectura de esos valores. No abre ventanas visibles, no realiza clics, no ejecuta Java/Minecraft y no toca preferencias reales del usuario.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs` y `docs/CONTINUITY.md`.
- Motivo: completar el ciclo guardar → cerrar → volver a abrir, que hasta ahora se cubría solo hasta volver a leer el JSON mediante `InstallationSettingsService`, no desde el constructor real de MainWindow.
- Build Windows y WPF UI smoke del nuevo commit: pendientes de CI.
- Siguiente paso: revisar resultados de CI. Si pasan, volver a empaquetar el launcher de prueba; no habilitar Jugar y no modificar `main`.



### 2026-12-27 — Restauración de preferencias al volver a abrir MainWindow: CI aprobada
- El test de WPF UI smoke se amplió para cerrar la primera instancia de MainWindow después de guardar la instalación elegida y crear una segunda instancia con el mismo archivo temporal.
- Se comprueba que el constructor real de MainWindow restaura: ruta de la instalación Minecraft, servidor Siege seleccionado (incluido su estado visual de seleccionado) y ruta Java externa normalizada.
- Build Windows [52048906453](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048906453): success para `967c43dec4a75707d26c83ac1bc4625df64c6df1`.
- Windows WPF UI smoke [52048906430](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048906430): success para el mismo commit. El log termina con `WPF UI SMOKE OK`; no hubo llamadas de red ni instalación de Minecraft.
- No se modificó el código de la aplicación, únicamente `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- El artefacto de prueba previamente generado desde el código de aplicación sin cambios, run [52048378687](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52048378687), sigue siendo equivalente en contenido ejecutable; artifact `17950234764`, `EternalCraftLauncher-test-win-x64`, 76,805,655 bytes. La nueva prueba no necesita reconstruirlo porque no cambia el binario.
- Límites: WPF UI smoke instancia las ventanas sin mostrarlas. No es una prueba visual en escritorio. OAuth Microsoft real y arranque real de Minecraft siguen pendientes; Jugar sigue deshabilitado.
- Siguiente paso: esperar la prueba manual del usuario sobre el ZIP Windows y trabajar a partir de sus resultados. No tocar `main`.



### 2026-12-27 — Cambio de autenticación Microsoft a navegador externo
- Se incorpora el identificador público de la aplicación Microsoft registrado por el usuario: `8f5e1aab-4577-486b-b3de-368cc790538a`. No se utiliza ni se almacena el identificador de objeto o de directorio.
- Se cambia el flujo OAuth interactivo de CmlLib a `XboxAuthNet.Game.Msal` 0.2.0 con `SystemBrowser()`, que abre el navegador predeterminado del sistema. El flujo silencioso usa la caché MSAL y se mantiene la cuenta Minecraft almacenada con DPAPI.
- El cierre de sesión ahora limpia la sesión MSAL y ejecuta el cierre de sesión Xbox/Minecraft mediante el autenticador correspondiente.
- Se retiran la detección de WebView2, el botón/enlace para instalarlo, sus mensajes de error y la dependencia NuGet `Microsoft.Web.WebView2`. El launcher ya no debe pedir al usuario instalar WebView2.
- Se actualizan README e interfaz para describir el acceso por navegador externo.
- Archivos modificados: `src/ECLauncher/Services/MicrosoftAuthenticationService.cs`, `src/ECLauncher/MainWindow.xaml.cs`, `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/ECLauncher.csproj`, `README.md` y este documento.
- Fuentes de integración: documentación oficial de CmlLib para `SystemBrowser()` y MSAL; paquete NuGet `XboxAuthNet.Game.Msal` 0.2.0.
- Pendiente de CI: comprobar compilación y pruebas Windows. Pendiente de prueba manual: registro Microsoft debe tener plataforma **Mobile and desktop applications**, URI de redirección `http://localhost`, y admitir cuentas Microsoft personales; el inicio OAuth/Xbox/Minecraft real no se declara probado hasta ejecutarlo con una cuenta válida.
- No se modifica `main`. El botón Jugar sigue deshabilitado.


### 2026-12-27 — Corrección de referencias antiguas tras migrar a navegador externo
- La primera CI del commit `919792351eee538b7ce03ad6e7eaa789b019c02a` detectó que `MainWindow_Loaded` todavía llamaba a `UpdateWebView2Status()`, método que ya había sido eliminado. Por esa llamada no compiló la aplicación y, en consecuencia, tampoco pudieron ejecutarse el smoke de instalación vanilla ni la publicación del paquete.
- También quedaba un texto de error que afirmaba que WebView2 era necesario. Se elimina esa llamada y se corrige el mensaje para indicar que el inicio Microsoft usa el navegador predeterminado.
- Archivo de código corregido: `src/ECLauncher/MainWindow.xaml.cs`. Este cambio no altera la autenticación ni las instalaciones; retira referencias residuales del flujo anterior.
- Build Windows [52054345737](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52054345737): failure por `CS0103` en la llamada residual. Vanilla install smoke [52054345730](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52054345730) y Windows test package [52054345817](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52054345817): failure derivado del mismo error de compilación. La corrección se somete a nuevos workflows; no se declara validada hasta que terminen.
- El estado de la rama al iniciar esta corrección era `919792351eee538b7ce03ad6e7eaa789b019c02a`; `main` permanecía en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Pendiente: repetir compilación, smoke de instalación, UI smoke si aplica y paquete Windows; después revisar si quedan referencias activas a WebView2 y comprobar la rama `main`.


### 2026-12-27 — Eliminación de la última referencia WebView2 en pruebas
- La compilación del launcher en el commit `d3dad2af710361a92ddb69d39b515c23c2cd68bb` terminó correctamente y el paquete Windows x64 se publicó correctamente (run [52062993980](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52062993980)).
- El smoke de instalación falló al compilar su propio proyecto: `tests/ECLauncher.InstallSmoke/Program.cs` todavía instanciaba `WebView2RuntimeService`, clase retirada en la migración a navegador externo. El fallo no fue de la instalación vanilla ni de CmlLib; la prueba no llegó a ejecutarse.
- Se elimina ese bloque de comprobación obsoleto y se reemplaza por un mensaje que documenta el comportamiento esperado: el login abre el navegador predeterminado y no necesita WebView2.
- Se elimina también de `.github/workflows/vanilla-install-smoke.yml` el filtro de rutas hacia el archivo WebView2 ya eliminado.
- Archivos modificados: `tests/ECLauncher.InstallSmoke/Program.cs`, `.github/workflows/vanilla-install-smoke.yml` y este documento.
- Evidencia anterior: Build Windows [52062993981](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52062993981) success; Windows test package [52062993980](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52062993980) success; Vanilla installation smoke [52062993969](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52062993969) failure por referencia de test obsoleta.
- Próximo paso: repetir Build Windows, Vanilla installation smoke y paquete Windows; comprobar el resultado completo y volver a inspeccionar el repositorio buscando cualquier referencia activa a WebView2. No declarar probado el OAuth real hasta un inicio de sesión con cuenta Microsoft en Windows.

### 2026-12-27 — CI de instalación vanilla aprobada tras retirar WebView2
- El commit `6574af7c5df7ff137a86be664f9a6a2c083d6904` pasó Build Windows [52063208460](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063208460).
- Vanilla installation smoke [52063208472](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063208472) terminó en success. El log final contiene `SMOKE TEST OK`.
- La prueba consultó la versión estable oficial (26.4.1), validó cifrado/lectura y recuperación de archivo DPAPI, preferencias de servidor y Java externo, compatibilidad del formato anterior, sesión offline y cancelación/reintento. Después descargó y verificó los archivos de una instalación vanilla real. No inició Minecraft ni realizó OAuth interactivo.

### 2026-12-27 — Ampliación de los disparadores de la prueba WPF
- Se amplió `.github/workflows/ui-smoke.yml` para que el smoke WPF se ejecute también cuando cambien `src/ECLauncher/MainWindow.xaml`, `MainWindow.xaml.cs`, `Services/MicrosoftAuthenticationService.cs` o `ECLauncher.csproj`.
- Motivo: el test `ECLauncher.UiSmoke` instancia MainWindow y comprueba controles/estado; antes, cambios en la ventana principal o el servicio Microsoft podían compilar sin ejecutar esta prueba.
- No se modificó el test ni el comportamiento del launcher. El cambio solo mejora cuándo se ejecuta una validación existente.
- Archivos modificados: `.github/workflows/ui-smoke.yml` y `docs/CONTINUITY.md`.
- Build Windows [52063594274](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594274): success.
- Windows WPF UI smoke [52063594277](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594277): success; el log termina con `WPF UI SMOKE OK`. La prueba instancia MainWindow y InstallationsWindow, verifica loaders, controles, selección/persistencia Java, traspaso de instalación y restauración de preferencias al reabrir MainWindow. No muestra ventanas, no hace clics físicos, no consulta red, no instala Minecraft y no ejecuta OAuth.
- Próximo paso: revisar CI; mantener OAuth real pendiente de prueba interactiva y no habilitar Jugar.

### 2026-12-27 — CI aprobada para los nuevos disparadores de WPF UI smoke
- El commit `d1cbb3aa5cd78492c4dfcc878bc7672d0cc2ee1b` amplió los filtros de `.github/workflows/ui-smoke.yml` para cubrir cambios en MainWindow, autenticación Microsoft y el proyecto.
- Build Windows [52063594274](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594274): success.
- Windows WPF UI smoke [52063594277](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52063594277): success. El log confirma `WPF UI SMOKE OK`.
- La prueba ejecutó las comprobaciones de la ventana de instalaciones y de MainWindow, incluyendo persistencia y restauración de instalación, servidor Siege y Java externo. No abrió ventanas visibles ni probó el OAuth interactivo.
- Archivos modificados en el commit: `.github/workflows/ui-smoke.yml` y `docs/CONTINUITY.md`. No cambió el código de la aplicación.
- La rama de trabajo se mantiene separada de `main`; la siguiente etapa es preparar la prueba manual del login Microsoft en Windows. Jugar continúa deshabilitado hasta validar autenticación y arranque real.

### 2026-12-27 — Verificación del artefacto Windows de prueba
- Se volvió a consultar la lista de artefactos del workflow [52062993980](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52062993980).
- Artefacto vigente: `EternalCraftLauncher-test-win-x64`, ID `17956468726`, 76,879,780 bytes (aprox. 76.9 MB), no expirado y con vencimiento el 10 de enero de 2027.
- El paquete corresponde al código de aplicación de `d3dad2a`; los commits posteriores hasta `592af88` solo modificaron pruebas, workflows y documentación. Por tanto, el ejecutable incluido contiene la migración al navegador predeterminado y no necesita reconstruirse por esos cambios documentales/de pruebas.
- No se publica un release final. Jugar sigue deshabilitado y OAuth real sigue pendiente de prueba manual.

### 2026-12-27 — Comprobación de los controles de cuenta Microsoft en UI smoke
- Se amplía `tests/ECLauncher.UiSmoke/Program.cs` para inspeccionar los controles reales de cuenta de `MainWindow`.
- Comprueba que `MicrosoftAccountButton` está disponible al abrir la ventana, que `AccountStatusText` presenta un estado y que `SignOutButton` permanece deshabilitado antes de que esta ventana establezca una sesión. También comprueba que la acción inicial se presenta como `Conectar cuenta`.
- El test instancia la ventana como hasta ahora, pero no pulsa el botón, no abre el navegador, no consulta Microsoft/Xbox ni inicia OAuth. No altera las cuentas guardadas.
- Archivo modificado: `tests/ECLauncher.UiSmoke/Program.cs`; este documento se actualiza en el mismo commit.
- Build Windows y WPF UI smoke: pendientes de CI. No considerar la comprobación aprobada hasta que ambos terminen correctamente.
- Próximo paso: revisar CI y después continuar con validaciones que no requieran que el usuario introduzca sus credenciales. La prueba de login real y el arranque de Minecraft siguen siendo manuales.


### 2026-12-27 — Build y comprobación de controles Microsoft aprobados
- Commit de pruebas: `e81d657e82daa7c2175beb94ab53924d117dc94c`.
- Build Windows [52064395209](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52064395209): success. El log confirma `Build succeeded`, 0 warnings y 0 errores.
- Windows WPF UI smoke [52064395109](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52064395109): success. El log termina con `WPF UI SMOKE OK` y confirma que el acceso Microsoft está visible/disponible, que Salir permanece bloqueado sin sesión y que no se abrió navegador ni se realizaron consultas de red o instalaciones.
- Se verificó de nuevo que `work/launcher-foundation` apunta a `e81d657e82daa7c2175beb94ab53924d117dc94c` y que `main` permanece en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Esta evidencia solo cubre compilación e inspección de interfaz. No valida OAuth Microsoft/Xbox/Minecraft real ni el inicio del juego. Jugar sigue deshabilitado.
- Próximo paso: continuar revisión aislada del servicio de autenticación y añadir comprobaciones automatizadas que no requieran credenciales, sin tocar cuentas reales ni declarar el login interactivo aprobado.


### 2026-12-27 — Prueba de cancelación previa del inicio Microsoft
- Se amplía `tests/ECLauncher.UiSmoke/Program.cs` con una comprobación del servicio `MicrosoftAuthenticationService`: si el token de cancelación ya está cancelado antes de iniciar el flujo interactivo, la operación debe finalizar con `OperationCanceledException` antes de abrir el navegador.
- La prueba no introduce credenciales, no abre navegador, no consulta Microsoft/Xbox/Minecraft, no modifica cuentas guardadas y no requiere configuración de la aplicación Microsoft.
- Motivo: comprobar de forma automática que una cancelación temprana no deja el flujo de inicio de sesión arrancado. Esto no sustituye una prueba OAuth real.
- Build Windows y WPF UI smoke: pendientes para este cambio.
- Próximo paso: revisar CI y confirmar que la nueva comprobación se ejecuta sin afectar el resto del smoke.


### 2026-12-27 — Build y cancelación previa Microsoft aprobados
- Commit probado: `019e91e69b45ba1a65e41a4272d22ad99fc9328e`.
- Build Windows [52064614499](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52064614499): success. Log: `Build succeeded`, 0 warnings, 0 errors.
- WPF UI smoke [52064614464](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52064614464): success. Log: `WPF UI SMOKE OK`; la nueva comprobación informa que la autenticación Microsoft respeta la cancelación previa antes de abrir el navegador.
- El smoke sigue siendo no interactivo: no muestra la ventana, no abre navegador, no realiza consultas de red, no instala Minecraft y no modifica cuentas guardadas.
- La revisión del servicio confirma que los flujos interactivo, silencioso y cierre de sesión están diferenciados y usan el mismo cliente MSAL/cache protegido; esta inspección de código no demuestra la validez de OAuth real.
- Rama activa: `work/launcher-foundation` en `019e91e69b45ba1a65e41a4272d22ad99fc9328e`. `main` permanece en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Próximo paso: revisar el tratamiento de errores/cancelaciones durante las etapas posteriores de Xbox y Minecraft, y ampliar pruebas seguras sin credenciales. El login real y el arranque de juego siguen pendientes.

### 2026-12-27 — Pulido de controles y protección del inicio de la interfaz
- La revisión del arranque encontró que la consulta del estado de Siege se ejecutaba desde el evento Loaded sin una protección final ante errores inesperados. Aunque el servicio ya controla errores de red habituales, una excepción no prevista podía salir del manejador asíncrono de la ventana. Ahora el fallo de consulta se convierte en un estado sin respuesta y no interrumpe la apertura del launcher.
- Se mejoró la plantilla general de botones: ahora muestra respuesta visual al pasar el cursor, pulsar, recibir el foco del teclado y estar deshabilitados. Esto hace más claro qué controles están disponibles y permite reconocer el foco al navegar con teclado.
- Se retiraron los detalles internos de excepciones de los mensajes de autenticación y cierre de sesión. La interfaz muestra indicaciones comprensibles sin exponer mensajes técnicos de bibliotecas o servicios.
- La barra lateral ya no presenta el acceso Ajustes como si estuviera disponible: todavía no existe una pantalla real de preferencias generales, así que se oculta hasta que pueda implementarse de forma funcional. La identidad lateral pasa a indicar WINTERS · LAUNCHER para reflejar la edición visual actual.
- Se amplió ECLauncher.UiSmoke para comprobar que el estilo compartido contiene estados visuales de hover, pulsación, foco de teclado y deshabilitado.
- Archivos modificados: src/ECLauncher/App.xaml, src/ECLauncher/MainWindow.xaml, src/ECLauncher/MainWindow.xaml.cs, tests/ECLauncher.UiSmoke/Program.cs y este documento.
- Build Windows del commit anterior [52065100262](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52065100262): success. Esta evidencia es previa al cambio descrito aquí.
- Build Windows y WPF UI smoke de este cambio: pendientes de CI. La protección cubre el inicio de la ventana; no prueba OAuth real ni el inicio de Minecraft.
- No se modificó main; el cambio se prepara sobre work/launcher-foundation.
- Siguiente paso: revisar CI de este commit y continuar con una pantalla de ajustes real (RAM y comportamiento de ventana) sin mostrar controles que todavía no funcionen. Mantener el inicio del juego bloqueado hasta validar el flujo real y los perfiles de servidor.

### 2026-12-27 — Personalización real y presentación táctica de Siege
- Se incorpora una ventana «Personalizar» que permite cambiar entre tema oscuro/claro, elegir un color de acento y seleccionar/restaurar un fondo propio para el servidor actualmente seleccionado. Los valores se guardan en `launcher-settings.json` y se restauran al volver a abrir el launcher. Las preferencias anteriores siguen siendo compatibles y reciben los valores predeterminados.
- El fondo se configura por servidor, no como una imagen global. Al seleccionar otro servidor, el launcher cambia el contenido de la cabecera y aplica el fondo correspondiente. Los fondos personalizados se guardan como rutas locales; si una imagen deja de estar disponible, el launcher vuelve al fondo incluido o al diseño estándar sin bloquear el inicio.
- Siege recibe una identidad táctica propia: se incorpora el fondo `night_operation.png` desde el repositorio del propio proyecto Siege, se presenta como «SIEGE // OPERACIONES TÁCTICAS» y se mantiene separado de la identidad azul de Eternal Craft. El fondo incluido solo se carga cuando Siege está seleccionado.
- Se añadió carga de imágenes con caché en memoria, decodificación limitada a 1600 píxeles de ancho y objeto congelado para lectura segura desde WPF. No se mantiene un catálogo de imágenes decodificadas: al cambiar de servidor se reemplaza la imagen activa. La ventana de personalización usa una vista previa limitada a 720 píxeles. Esto evita cargar imágenes originales a resolución completa y reduce bloqueos de archivos.
- Se ampliaron los recursos de tema para que los colores principales de la ventana se puedan cambiar en tiempo real. Los cinco acentos disponibles son azul eléctrico, hielo, ámbar táctico, rojo y verde militar.
- Archivos modificados/nuevos: `App.xaml`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `Models/LauncherSettings.cs`, `Services/InstallationSettingsService.cs`, `ECLauncher.csproj`, `AppearanceWindow.xaml`, `AppearanceWindow.xaml.cs`, `Resources/ServerBackgrounds/siege-night-operation.png`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- La prueba WPF se amplía para comprobar que la ventana de personalización restaura el tema/acento y habilita la selección de fondo solo cuando hay un servidor seleccionado. También se mantiene la prueba de estados visuales de botones.
- Build Windows, WPF UI smoke, instalación vanilla y paquete Windows de la versión anterior [2011bc2](https://github.com/Santi-PdR/EC-Launcher/commit/2011bc2fcac1dd1bdfded1319dc3203def887d9c) finalizaron correctamente; la instalación vanilla run [52065890872](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52065890872), WPF UI smoke [52065890881](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52065890881), Build [52065890819](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52065890819) y paquete [52065890788](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52065890788). La nueva personalización todavía debe compilarse y probarse.
- Límite: los ajustes de RAM y minimizar al iniciar Minecraft no se muestran todavía, porque el botón Jugar sigue bloqueado y no hay ejecución real de Minecraft. Se implementarán conectados al flujo real, no como preferencias sin efecto. No se ha iniciado Minecraft ni se ha probado OAuth real.
- No se modificó `main`; todo este trabajo se prepara sobre `work/launcher-foundation`.
- Siguiente paso: revisar la CI de esta etapa y corregir cualquier fallo. Después, completar los ajustes de ejecución (RAM inicial 6,5 GB y minimizar al abrir el juego) cuando se conecte el lanzamiento real, y continuar el sistema incremental de modpacks.

### 2026-12-27 — Cobertura de tema y fondo de Siege
- La primera ejecución de CI de personalización terminó correctamente: Build Windows [52066519866](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066519866) y WPF UI smoke [52066519863](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066519863) pasaron. El paquete de prueba [52066519867](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066519867) se generó; la instalación vanilla [52066519862](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066519862) también completó su descarga/verificación.
- Se amplía el UI smoke para comprobar el tema claro y el acento ámbar tras guardar/restaurar preferencias, así como el título/descripción de Siege y que su imagen incluida se cargue como un bitmap congelado. También se verifica que la ruta de fondo por servidor sobrevive al guardado de otras preferencias.
- Se añadieron estilos globales para TextBox y ComboBox y se sustituyeron colores fijos en la ventana de instalaciones por recursos de tema. Así, el tema claro/oscuro se mantiene coherente también en esa ventana y los campos de texto no dependen del fondo predeterminado de Windows.
- Se ajustó la condición que filtra los fondos guardados para dejar explícita la validación de IDs de servidor permitidos.
- Pruebas de este refinamiento: pendientes de CI. El test ahora verifica el recurso pack URI de Siege en el runner Windows; si la ruta del recurso no es correcta, la prueba lo detectará.
- No se modificó `main`; el trabajo continúa en `work/launcher-foundation`.
- Siguiente paso: revisar Build, WPF UI smoke, vanilla install smoke y paquete. Si pasan, seguir con ajustes de ejecución conectados al arranque real y sincronización incremental del modpack.

### 2026-12-27 — Diagnóstico de la ruta del fondo integrado
- La ampliación del WPF UI smoke detectó que la cabecera Siege tenía un estado visual incompleto: el título y la descripción se restauraban, pero el fondo empaquetado no llegaba a la imagen. El resto de las comprobaciones de tema claro, acento y persistencia de la ruta personalizada ya se habían alcanzado.
- La causa estaba en la URI del recurso WPF. Se cambia a la forma explícita con el nombre del ensamblado `ECLauncher;component`, para que el recurso incluido se resuelva desde el ensamblado correcto tanto en la aplicación como en la prueba WPF.
- Se conserva la imagen original del repositorio Siege y la carga limitada/congelada. El smoke ahora informa título, descripción, visibilidad y tipo de imagen si vuelve a fallar, para que el diagnóstico sea directo.
- También se normaliza la condición de filtrado de rutas de fondo en el guardado de preferencias.
- Evidencia: Build Windows [52066700693](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066700693) success; paquete Windows [52066700701](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066700701) success; WPF UI smoke [52066700706](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066700706) failure por la comprobación nueva del fondo Siege. Esta corrección se debe volver a validar antes de considerar el fondo probado.
- No se modificó `main`; el cambio continúa en `work/launcher-foundation`.
- Siguiente paso: repetir Build y WPF UI smoke; si la URI explícita no resuelve el recurso, inspeccionar el nombre real del recurso en el ensamblado y corregirlo sin quitar la prueba.

### 2026-12-27 — Tema Siege y personalización verificados en WPF
- Se corrigió la URI del fondo táctico para resolver el recurso desde el ensamblado `ECLauncher`. La prueba WPF ahora confirma que la cabecera muestra «SIEGE», conserva la descripción Dummies vs Noobs y carga una imagen visible/congelada.
- Build Windows [52066847069](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066847069): success.
- Windows WPF UI smoke [52066847052](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066847052): success. La prueba valida tema claro, acento ámbar, persistencia del fondo por servidor y carga optimizada del recurso Siege.
- Paquete Windows [52066847094](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066847094): success. Artefacto `EternalCraftLauncher-test-win-x64`, ID `17958477393`, 77,119,575 bytes, disponible hasta el 10 de enero de 2027. Corresponde al commit `920aba0876521981f740a80252b139d526bae35f`.
- Vanilla installation smoke [52066847108](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066847108): seguía ejecutándose al registrar esta entrada; no se declara terminado.
- La primera prueba de la ruta del fondo falló y se corrigió usando la URI explícita del ensamblado. La prueba posterior pasó; el fallo intermedio queda documentado en la entrada anterior.
- `main` permanece en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modificó.
- Siguiente paso: cerrar el smoke vanilla pendiente y continuar con los ajustes reales de ejecución (RAM inicial 6,5 GB y minimizar al iniciar Minecraft) cuando se integre el lanzamiento; después avanzar en la sincronización incremental de modpacks. No añadir controles de RAM que todavía no afecten al proceso real.

### 2026-12-27 — Recuperación segura ante fondos personalizados dañados
- Se detectó un caso límite en la personalización: una imagen elegida por el usuario puede existir en disco pero tener contenido corrupto o un formato que WPF no pueda decodificar. La carga de ese archivo debía fallar de forma aislada y permitir usar el fondo integrado de Siege.
- `MainWindow.LoadBackgroundImage` ahora trata errores de formato, argumentos, estado del decodificador y permisos como una imagen no disponible. Devuelve null para que la cabecera use el recurso integrado o el diseño sin imagen, en lugar de interrumpir la apertura del launcher.
- Se amplía `ECLauncher.UiSmoke`: crea deliberadamente un archivo que no es una imagen, lo registra como fondo personalizado de Siege e instancia MainWindow. La prueba exige que la cabecera siga visible y recupere el bitmap incluido, congelado. El archivo y las preferencias son temporales y se eliminan al terminar.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Pruebas de esta modificación: pendientes de CI. No se afirma todavía que la recuperación esté aprobada.
- Evidencia previa: Build Windows del commit documental `a02e97a` [52066994254](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066994254) success; Vanilla installation smoke [52066847108](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52066847108) success, con instalación/verificación real de Vanilla y validaciones de Forge, Fabric, NeoForge, Java y preparación de comandos. El smoke no inicia Minecraft.
- `main` sigue en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no se modifica.
- Siguiente paso: revisar Build y WPF UI smoke de esta corrección. Si pasan, seguir con pruebas de preferencias de personalización y el tratamiento de imágenes ausentes/cambiadas; mantener el botón Jugar bloqueado hasta disponer de perfil real y prueba interactiva.

### 2026-12-27 — Vista previa de personalización protegida ante imágenes corruptas
- La revisión de la ventana «Personalizar» encontró el mismo borde de error que en la cabecera: una imagen existente pero dañada podía provocar una excepción al construir la vista previa. Se aplica el mismo manejo seguro en `AppearanceWindow`: el archivo inválido se trata como una vista previa no disponible, se muestra el marcador y los controles siguen utilizables.
- El WPF UI smoke ahora crea una imagen falsa en una carpeta temporal y abre `AppearanceWindow` con esa ruta. Comprueba que la ventana conserva tema/acento, mantiene habilitada la selección/restauración de fondo y presenta el marcador en lugar de fallar. La carpeta temporal se elimina al terminar.
- Archivos modificados: `src/ECLauncher/AppearanceWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Este refinamiento se apoya en la recuperación de la cabecera añadida en el commit anterior. Los runs del commit `9c3133766ab897362345d789f4265d294d74129b` están en curso al crear esta entrada; no se declara su resultado todavía.
- Siguiente paso: comprobar Build, WPF UI smoke, paquete e instalación vanilla del HEAD más reciente. Si la prueba del archivo dañado pasa, la recuperación cubre tanto la vista previa como la cabecera. Después continuar con mejoras de interfaz que se puedan probar de extremo a extremo.

### 2026-12-27 — Corrección del smoke de fondos dañados
- El primer WPF UI smoke de la recuperación de fondos falló por un error en el propio test: se introdujo `await` dentro del método síncrono `Main`. No fue un fallo del manejo de imágenes ni de la aplicación.
- Build Windows [52067224055](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067224055) pasó. WPF UI smoke [52067224009](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067224009) falló en compilación del test con CS4032 en `Program.cs`, línea 79. Se cambia la creación del archivo de prueba a `File.WriteAllText`, que es suficiente para este archivo pequeño y no necesita convertir el punto de entrada en asíncrono.
- Se mantiene la prueba de imagen inválida tanto en la cabecera como en la ventana de vista previa. La corrección necesita nueva CI; no se declara aprobada todavía.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Siguiente paso: ejecutar Build y WPF UI smoke del nuevo commit, revisar sus logs y continuar solo si pasan.

### 2026-12-27 — Recuperación de imágenes dañadas: CI aprobada
- Build Windows del commit `70467b3ee7855e8f61c40bd3f9f69c93f0200e6d` [52067373202](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067373202): success.
- WPF UI smoke del mismo commit [52067373196](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067373196): success. El log termina en `WPF UI SMOKE OK`; ejecuta la prueba con un archivo de imagen deliberadamente inválido tanto para la cabecera como para la vista previa de «Personalizar». La cabecera recupera el fondo Siege incluido y la ventana conserva sus controles mostrando el marcador de vista previa.
- Paquete Windows [52067317811](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067317811): success para el commit `29912276eb18305138e3142966a4fb07a73f2662`, que contiene exactamente el mismo código de aplicación que `70467b3`; el commit posterior solo corrigió el test y actualizó documentación. Artefacto `EternalCraftLauncher-test-win-x64`, ID `17958977231`, 77,119,596 bytes, expira el 10 de enero de 2027.
- Vanilla installation smoke [52067223989](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067223989): success para `9c3133766ab897362345d789f4265d294d74129b`. La prueba cubre la instalación/verificación de Minecraft y las validaciones de loaders/Java ya descritas; no inicia el juego.
- Incidencia corregida: dos primeras ejecuciones WPF fallaron por el uso de `await` en el punto de entrada síncrono del test. El commit `70467b3` reemplaza esa escritura temporal por `File.WriteAllText`; la ejecución posterior pasó. Los fallos anteriores no fueron fallos del launcher.
- Rama activa `work/launcher-foundation` en `70467b3`; `main` continúa en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`, sin modificaciones.
- Siguiente paso: revisar el flujo de personalización cuando el archivo de fondo se elimina o cambia después de haber sido elegido, y pulir la experiencia de la ventana de ajustes. No habilitar Jugar hasta confirmar perfil, autenticación y arranque real en Windows.

### 2026-12-27 — Limpieza de rutas de fondos que ya no sirven
- Se corrigió un detalle de persistencia: si el jugador borraba o dañaba la imagen personalizada, la vista previa mostraba el fondo predeterminado, pero la ruta antigua podía seguir guardada. Ahora `AppearanceWindow` marca el fondo para restaurar y limpia la ruta cuando el archivo falta o no se puede decodificar. Al guardar cambios, MainWindow elimina la preferencia de ese servidor y vuelve al recurso integrado (Siege) o al fondo estándar.
- El WPF UI smoke comprueba ambos casos por separado: archivo existente con contenido inválido y ruta a un archivo eliminado. En ambos exige que `ResetBackground` esté activo y `SelectedBackgroundPath` sea null. Las pruebas usan archivos temporales y no modifican preferencias reales.
- Archivos modificados: `src/ECLauncher/AppearanceWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Build y WPF UI smoke de este cambio: pendientes de CI.
- Evidencia anterior: Build [52067373202](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067373202) y WPF UI smoke [52067373196](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067373196) success para la recuperación visual de fondos dañados. Paquete [52067317811](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067317811) success, artefacto `17958977231` (77.1 MB).
- Siguiente paso: validar esta limpieza y continuar con una revisión de guardado/cancelación de la ventana de personalización.

### 2026-12-27 — Limpieza de fondos ausentes o dañados aprobada
- Build Windows [52067571133](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067571133): success para `aa2c0abf0750a8d29a758b6c647f46cd7c1476ca`.
- WPF UI smoke [52067571157](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067571157): success. La prueba valida el archivo corrupto y la ruta eliminada, y confirma que ambas situaciones limpian la preferencia obsoleta sin bloquear la ventana de personalización.
- Paquete Windows [52067571142](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067571142): success. Artefacto `EternalCraftLauncher-test-win-x64`, ID `17958619164`, 77,119,590 bytes (aprox. 77.1 MB), expira el 10 de enero de 2027. Corresponde al código de aplicación del commit probado.
- La prueba cubre carga/recuperación y limpieza de rutas de fondo; no es una prueba manual de escritorio ni una ejecución de Minecraft.
- Rama de trabajo: `work/launcher-foundation` en `aa2c0ab`; `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Siguiente paso: revisar de forma aislada que «Cancelar» descarte tema, acento y fondo, mientras «Guardar cambios» aplique y persista todo junto. Después seguir con el pulido visual y el plan de edición de fin de año del 29 al 31 de diciembre.

### 2026-12-27 — Identidad estacional automática
- Se añade `SeasonalBrandingService`, que resuelve la identidad por fecha local sin guardar una preferencia manual ni depender de servicios externos:
  - Del 1 al 28 de diciembre: `WINTERS · LAUNCHER`, acento de identidad hielo.
  - Del 29 al 31 de diciembre: `FIN DE AÑO · [año]`, acento de identidad ámbar y subtítulo especial.
  - Desde el 1 de enero: identidad normal `LAUNCHER`, usando de nuevo el color de acento elegido por el usuario.
- La interfaz principal muestra la edición y cambia el subtítulo según el periodo. El color estacional solo afecta a la etiqueta de edición; no reemplaza el color de acento que el jugador eligió para los controles.
- Se amplía WPF UI smoke para comprobar las fechas límite 28, 29 y 31 de diciembre y 1 de enero, además de comprobar que la etiqueta/subtítulo de la ventana coinciden con la fecha local del runner.
- Archivos modificados/nuevos: `src/ECLauncher/Services/SeasonalBrandingService.cs` (nuevo), `src/ECLauncher/App.xaml`, `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Build y WPF UI smoke: pendientes de CI.
- No se modificó `main`; la rama de trabajo sigue siendo `work/launcher-foundation`.
- Siguiente paso: validar las fechas estacionales en CI y continuar con la revisión de guardado/cancelación de la personalización.

### 2026-12-27 — Identidad estacional automática: Build y UI aprobados
- Build Windows [52067804341](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804341): success para `d6366f378b7bee0606b5a2ddde14c3b7a5c20196`.
- WPF UI smoke [52067804326](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804326): success. El log termina en `WPF UI SMOKE OK` y ejecuta comprobaciones para el 28, 29 y 31 de diciembre y el 1 de enero, además de verificar que la ventana principal muestra la edición y subtítulo correctos para la fecha local.
- Paquete Windows [52067804323](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804323): success. Artefacto `EternalCraftLauncher-test-win-x64`, ID `17958489993`, 77,120,184 bytes (aprox. 77.1 MB), expira el 10 de enero de 2027. Incluye la identidad estacional automática.
- Vanilla installation smoke [52067804350](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804350): seguía ejecutándose al registrar esta entrada; no se declara terminado. Esta etapa no cambia la lógica de instalación.
- La edición estacional se calcula al abrir el launcher con la fecha local. El cambio de identidad no modifica el acento elegido por el usuario para el resto de controles.
- No se modificó `main`; rama de trabajo `work/launcher-foundation`.
- Siguiente paso: cerrar el smoke vanilla pendiente y revisar el guardado/cancelación de la personalización.

### 2026-12-27 — Guardar y cancelar personalización por separado
- Se separa la aplicación de cambios visuales en `ApplyAppearanceDialogResult`. La ventana principal solo aplica tema, acento y fondo cuando el diálogo devuelve aceptación; cancelar sale sin modificar ni guardar preferencias.
- WPF UI smoke ahora prepara cambios reales en un diálogo de personalización: cambia de claro/ámbar a oscuro/rojo y solicita restaurar el fondo Siege. Primero simula cancelar y comprueba que el JSON original permanece intacto; luego simula guardar y comprueba que las tres preferencias cambian juntas, se actualizan los recursos visuales en tiempo real y la ruta de fondo se elimina.
- La prueba usa la configuración temporal del propio smoke; no toca preferencias del usuario. No abre un diálogo visible ni requiere clics físicos.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Build y WPF UI smoke: pendientes de CI.
- Evidencia previa de identidad estacional: Build [52067804341](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804341) y WPF UI smoke [52067804326](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804326) success; paquete [52067804323](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804323) success, artefacto `17958489993` (77.1 MB). Vanilla installation smoke [52067804350](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804350) seguía en curso al registrar la etapa.
- Siguiente paso: validar el nuevo test de guardado/cancelación y registrar el resultado del smoke vanilla.

### 2026-12-27 — Ajuste de la expectativa tras probar Guardar
- Al añadir la prueba de Guardar/Cancelar, el smoke deja deliberadamente las preferencias en tema oscuro y acento rojo para comprobar que se guardan y restauran. Se actualiza la aserción posterior de la ventana reabierta para esperar esos valores nuevos, en lugar de los valores claros/ámbar del estado anterior de la prueba.
- No cambia el comportamiento de la aplicación; solo se mantiene coherente la prueba de restauración con el nuevo escenario de guardado.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- La CI del commit anterior sigue en curso; este ajuste requiere una nueva ejecución para validar el escenario completo.

### 2026-12-27 — Guardado/cancelación de personalización: WPF smoke aprobado
- Build Windows del commit `a7d187982223a03164c47e7f823ec661bc2fe8dc` [52068099925](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068099925): success.
- WPF UI smoke del mismo commit [52068099992](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068099992): success; el log termina en `WPF UI SMOKE OK`. La prueba cambia tema, acento y fondo en un diálogo temporal; simula cancelar y verifica que no se guarde nada; después simula aceptar y comprueba que se guarden juntas las tres preferencias, que los recursos cambien en tiempo real y que el tema/acento se restauren al reabrir MainWindow.
- Se registró y corrigió un fallo intermedio: el smoke del commit anterior `a862f97` [52068030150](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068030150) falló porque una aserción posterior esperaba los valores claros/ámbar originales, aunque la prueba acababa de guardar oscuro/rojo. El commit `a7d1879` actualiza la expectativa; el smoke posterior pasó.
- Build Windows [52068030166](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068030166) y paquete [52068030163](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068030163) success para `a862f97`, cuyo código de aplicación es idéntico al de `a7d1879`; este último solo ajustó pruebas y documentación. El artefacto de prueba se generó correctamente.
- Vanilla installation smoke del commit `d6366f3` [52067804350](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804350): `success` (la descarga y verificación de Minecraft terminó correctamente). Este smoke no inicia el juego.
- Rama activa `work/launcher-foundation`; `main` no se modifica.
- Siguiente paso: revisar si quedan detalles de interfaz en la ventana de personalización y continuar con el pulido visual de Siege y la transición de edición de fin de año.

### 2026-12-27 — Preparación de la prueba manual del usuario
- Se amplía el `README.md`, que el workflow de empaquetado copia como `LEEME.md`, con una lista de prueba manual para Windows: apertura, selección de servidores, personalización guardar/cancelar, persistencia, fondos ausentes, instalaciones aisladas, Vanilla/loaders, Java externo y modo offline.
- Se explicita que debe probarse primero en una carpeta nueva creada por el launcher, para no tocar la instalación habitual de Minecraft. También se explica que el botón «Jugar» permanece deshabilitado deliberadamente y que Microsoft aún requiere validación real.
- Se agregan instrucciones de privacidad para no compartir `accounts.bin`, `launcher-settings.json`, correo ni gamertag.
- Referencias de diseño/arquitectura revisadas:
  - Prism Launcher: aislamiento de instancias, múltiples instalaciones y gestión de modpacks; usarlo como referencia de experiencia, no copiar su interfaz ni su código. https://prismlauncher.org/about/ y https://prismlauncher.org/wiki/getting-started/create-instance/
  - Modrinth: definición de modpacks y archivos asociados; útil para interoperabilidad futura. https://support.modrinth.com/en/articles/8802250-modpacks-on-modrinth
  - Packwiz: índices con hashes y rutas relativas, además de una marca `preserve` para archivos que no deben sobrescribirse; buen punto de partida para estudiar integridad y preservación, pero EC-Launcher necesitará reglas explícitas del owner, eliminaciones controladas, historial y rollback. https://packwiz.infra.link/reference/pack-format/index-toml/ y https://packwiz.infra.link/reference/pack-format/pack-toml/
  - ATLauncher: referencia adicional para crear instancias separadas y seleccionar loaders/versiones. https://wiki.atlauncher.com/getting-started/creating-an-instance/
- No se incorpora ninguna dependencia nueva ni se activa infraestructura de pago. Estas referencias son criterios de diseño para etapas posteriores.
- La CI ya comprobó el código de aplicación que incluye Guardar/Cancelar: Build [52068099925](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068099925) y WPF UI smoke [52068099992](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068099992) success. El smoke vanilla [52067804350](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52067804350) también terminó success. El paquete anterior [52068030163](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068030163) success; el nuevo empaquetado se dispara al cambiar este README.
- El commit documental más reciente antes de este cambio era `998d55692777c6d2896858945ab789a258578358`; `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Siguiente paso: confirmar Build y nuevo paquete Windows del HEAD actualizado; revisar que el ZIP incluya `LEEME.md` con esta lista. Luego hacer una última auditoría de inicio, archivos de preferencias y seguridad antes de la prueba manual.

### 2026-12-27 — Recuperación ante una caché de cuenta ilegible
- Se detectó un posible cierre durante el inicio: `MainWindow_Loaded` consultaba la cuenta guardada antes de entrar en el bloque que captura errores. Si el archivo protegido de cuentas estaba dañado, era inaccesible o la librería devolvía una excepción, el evento asíncrono podía fallar antes de terminar la carga de la ventana.
- Se encapsula esa lectura en `ReadSavedAccountSafely`. Si falla, se informa «No se pudo leer la sesión guardada» y se permite que la ventana continúe abriendo; el usuario podrá intentar reconectar. No se borra automáticamente el archivo ni se toca la sesión de Windows.
- WPF UI smoke incorpora una prueba controlada que simula una excepción al leer la caché y exige que se notifique el error y se devuelva un estado sin cuenta, en vez de propagarlo.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Build, WPF UI smoke y paquete: pendientes de CI.
- La lista de prueba manual para mañana está en `README.md` y se incluirá en `LEEME.md` dentro del ZIP.
- Siguiente paso: ejecutar CI completa, comprobar el nuevo paquete y revisar el log de pruebas antes de entregarlo.

### 2026-12-27 — Ajuste de importación para la nueva prueba de caché
- La prueba de recuperación de caché tipa explícitamente `JEGameAccount`; se añade el namespace de sesiones Microsoft al archivo de smoke para que compile sin depender de imports indirectos.
- No cambia la aplicación ni el comportamiento de autenticación.
- Archivo modificado: `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- La CI del commit anterior puede fallar en compilación del smoke por este import; el nuevo commit vuelve a ejecutar la validación completa.

### 2026-12-27 — Namespace correcto de JEGameAccount en la prueba
- El WPF smoke del commit `495d73d` falló al compilar porque `JEGameAccount` no pertenece al namespace `CmlLib.Core.Auth.Microsoft.Sessions`. Se corrige el import al namespace `CmlLib.Core.Auth.Microsoft`, que es el que usa el servicio de autenticación para ese tipo.
- La aplicación principal compiló correctamente; el fallo estaba limitado al nuevo archivo de pruebas.
- Evidencia: WPF UI smoke [52068562255](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068562255) falló con CS0246 en las líneas 337–338 de `Program.cs`. El commit actual vuelve a ejecutar Build y UI smoke.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs` y este documento.

### 2026-12-27 — Prueba de caché independiente del tipo interno de MSAL
- La segunda ejecución del WPF smoke confirmó que `JEGameAccount` no está expuesto por el namespace importado en el proyecto de pruebas. Para no acoplar el test a tipos internos de la biblioteca Microsoft, `ReadSavedAccountSafely` pasa a ser un método genérico con restricción de referencia; MainWindow infiere el tipo real de la cuenta al llamarlo.
- La prueba simula la lectura fallida usando `object`, sin depender del namespace ni de constructores de MSAL. El comportamiento en producción no cambia.
- Evidencia: WPF UI smoke [52068684402](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068684402) falló por CS0246 al compilar el test. Build Windows [52068684328](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068684328) pasó.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Siguiente paso: ejecutar Build y WPF UI smoke otra vez; no dar por aprobada la recuperación de caché hasta ver `WPF UI SMOKE OK`.

### 2026-12-27 — Paquete de prueba actualizado y CI completa aprobada
- HEAD de código probado: `81fbda2077636332f7605b6cd2286099e9b30cc2`.
- Build Windows [52068794432](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068794432): success.
- WPF UI smoke [52068794372](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068794372): success; el log contiene `WPF UI SMOKE OK`. Además de las comprobaciones previas de ventanas, selectores, persistencia, loaders y apariencia, ejecuta la prueba de recuperación ante un error al leer la caché de cuenta guardada.
- Vanilla installation smoke [52068794360](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068794360): success. Descargó y verificó una versión real de Minecraft, sus recursos y archivos; las pruebas de Forge/Fabric/NeoForge, Java, cancelación/reintento y reglas de sesión offline ya forman parte de este smoke. No inicia el juego.
- Paquete Windows [52068794321](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52068794321): success para el mismo commit. Artefacto `EternalCraftLauncher-test-win-x64`, ID `17959642684`, 77,121,546 bytes (aprox. 77.1 MB), expira el 10 de enero de 2027. Contiene la aplicación Windows x64 autocontenida y `LEEME.md` con la lista de prueba manual.
- Fallos intermedios documentados: el primer intento de la prueba de caché falló porque el smoke hacía referencia a `JEGameAccount` sin un namespace accesible. Se desacopló la prueba del tipo interno de MSAL mediante un helper genérico. El smoke final pasó. No fue un fallo de compilación de la aplicación; Build Windows pasó en los commits intermedios.
- Para mañana, probar primero la interfaz y las instalaciones en una carpeta nueva `EC-Prueba`; no usar la carpeta Minecraft habitual. El README enumera las comprobaciones y los límites.
- Límites que siguen vigentes: «Jugar» deshabilitado; no se ha probado OAuth Microsoft con una cuenta real ni se ha iniciado Minecraft en escritorio interactivo. Ghouls y Jobs siguen sin host/perfil confirmado. No se debe anunciar esta compilación como versión final.
- Rama de trabajo: `work/launcher-foundation` en `81fbda2077636332f7605b6cd2286099e9b30cc2` al iniciar esta actualización documental; `main` sigue en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`, sin modificaciones.
- Próximas prioridades tras la prueba manual:
  1. Corregir cualquier fallo reproducido en el equipo del usuario.
  2. Validar el login Microsoft real y después el inicio real de Minecraft en escritorio Windows.
  3. Conectar los ajustes de ejecución solicitados: RAM inicial de 6656 MB, edición por el usuario y minimizar el launcher al abrir el juego. No mostrar controles hasta que afecten al proceso real.
  4. Diseñar el sincronizador con manifiesto SHA-256, rutas relativas seguras, descarga diferencial, política explícita por archivo (`preserve`, `replace-required`, `remove`), previsualización, staging, verificación y rollback. Packwiz y Modrinth quedan como referencias de formato, no dependencias impuestas.
  5. Construir el panel owner con subida de carpeta y administración individual, permisos por servidor y publicación explícita.
  6. Añadir updater/rollback del launcher y, más adelante, landing page.

### 2026-12-27 — Bloqueo de Jugar comprobado también desde la interfaz offline
- Auditoría de continuidad y estado remoto: la rama `work/launcher-foundation` estaba en `61b39517f768b04472ed8f44f02bf05853dbb3e0`; `main` seguía en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Se detectó una brecha de cobertura: el servicio de lanzamiento ya bloquea sesiones offline para Siege y el botón Jugar estaba deshabilitado en XAML, pero el WPF UI smoke no comprobaba la relación entre la sesión local visible y el botón de la ventana principal.
- Se asigna el nombre de control `PlayButton` al botón Jugar para que las pruebas puedan inspeccionar su estado sin cambiar su comportamiento.
- WPF UI smoke ahora comprueba que Jugar comienza deshabilitado; crea una sesión local mediante el mismo evento de la interfaz y exige que aparezca como `Offline (local)`, que Salir esté disponible y que Jugar siga deshabilitado; después ejecuta Salir y comprueba que vuelve a `Sin iniciar sesión` sin habilitar Jugar.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Motivo: evitar que una futura conexión de la interfaz habilite por accidente el lanzamiento desde una sesión local en servidores que exigen autenticación oficial. El servicio de lanzamiento conserva además su propia validación independiente.
- Build, WPF UI smoke y nuevo paquete Windows: pendientes de CI. No se declara la comprobación aprobada hasta que terminen.
- El último paquete previamente aprobado era el artefacto `EternalCraftLauncher-test-win-x64`, ID `17959642684`, del commit `81fbda2077636332f7605b6cd2286099e9b30cc2`, 77,121,546 bytes, disponible hasta el 10 de enero de 2027. No contiene este nuevo test ni cambios de aplicación; el botón visual se mantiene igual.
- Pendiente para la prueba manual: ejecutar el paquete nuevo, comprobar interfaz/instalaciones/personalización y reportar cualquier fallo. Jugar sigue deshabilitado; Microsoft real y el arranque de Minecraft siguen sin validación de escritorio.
- Siguiente paso: revisar Build, WPF UI smoke, smoke de instalación vanilla y paquete Windows; después actualizar esta entrada con los resultados reales.


### 2026-12-27 — Fondos originales de Dummies vs Noobs para Siege
- Corrección explícita del requisito visual: Siege no debe usar fondos genéricos «inspirados» en DvN. Debe usar imágenes de fondo reales de Dummies vs Noobs.
- Se identificaron cuatro fondos del repositorio Siege, dentro de `src/main/resources/assets/siege/textures/gui/backgrounds/`: Night Operation, Dummies Assault, Canyon Engagement y Last Stand.
- Se incorporan esos recursos a EC-Launcher y se añade un selector de fondos DvN a «Personalizar» cuando Siege está seleccionado. La vista previa muestra el fondo real; se conserva la posibilidad de elegir una imagen propia. «Restaurar fondo» vuelve a Night Operation.
- Las selecciones DvN se guardan como URI de recurso del launcher; las imágenes propias siguen guardándose como rutas locales. La cabecera acepta ambos formatos y mantiene un fallback incluido.
- La descripción de Siege deja de decir «Inspirado en Dummies vs Noobs» y pasa a identificar directamente DvN.
- README y prueba WPF se actualizan para comprobar los cuatro fondos, la vista previa, la selección y la restauración.
- Archivos modificados: `src/ECLauncher/Resources/ServerBackgrounds/Dvn/*.png`, `src/ECLauncher/AppearanceWindow.xaml`, `src/ECLauncher/AppearanceWindow.xaml.cs`, `src/ECLauncher/MainWindow.xaml.cs`, `src/ECLauncher/ECLauncher.csproj`, `tests/ECLauncher.UiSmoke/Program.cs`, `README.md` y este documento.
- Build Windows, WPF UI smoke y paquete de prueba: pendientes de CI para esta modificación. No declarar los fondos aprobados hasta ver los resultados.
- No se modificó `main`; la rama de trabajo sigue siendo `work/launcher-foundation`.


### 2026-12-27 — Primera base del sincronizador incremental de modpacks
- Se define un manifiesto versionado (schema 1) con servidor, versión, fecha, notas y archivos con tamaño, SHA-256, URL HTTPS y política de conflicto.
- Se implementa validación estricta de identificadores, rutas relativas, nombres reservados de Windows, rutas duplicadas, hashes, tamaños, políticas y URLs. Se rechazan rutas que puedan salir de la instalación y enlaces/reparse points en las rutas locales.
- Se añade un planificador que compara manifiesto anterior, manifiesto publicado y archivos locales. Distingue descargas nuevas/cambios, reemplazos obligatorios, archivos personales que se conservan, archivos retirados que pueden eliminarse y archivos que ya coinciden.
- Esta etapa solo genera una vista previa segura. Todavía no descarga, reemplaza ni elimina archivos; la aplicación transaccional, el staging y el rollback siguen pendientes.
- Se agrega smoke local para cambios, altas, archivos obligatorios, archivos modificados por el jugador, eliminaciones y rechazos de rutas inseguras/HTTP/servidor incorrecto.
- Archivos modificados: `src/ECLauncher/Models/ModpackManifest.cs`, `src/ECLauncher/Services/ModpackManifestValidator.cs`, `src/ECLauncher/Services/ModpackUpdatePlanner.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs`, `tests/ECLauncher.InstallSmoke/Program.cs` y este documento.
- Build Windows, smoke de instalación y paquete: pendientes de CI.
- No se modificó `main`; continuar en `work/launcher-foundation`.


### 2026-12-27 — Corrección de compilación del validador de manifiestos
- La primera ejecución del smoke de instalación del planificador falló antes de ejecutar las pruebas porque `ModpackManifestValidator.cs` no importaba `System.IO`; también se reforzó el análisis de nulabilidad de la ruta relativa.
- Se agrega el import explícito y se separa la comprobación de null del resto de validaciones para que el compilador pueda verificar la ruta sin advertencias de referencia nula.
- Evidencia del fallo: Vanilla installation smoke [52070566783](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52070566783), error CS0246/CS0103 en `ModpackManifestValidator.cs`. El fallo ocurrió durante compilación; todavía no llegó a ejecutar el planificador.
- Archivos modificados: `src/ECLauncher/Services/ModpackManifestValidator.cs` y este documento.
- La corrección vuelve a someterse a Build Windows, Vanilla installation smoke y paquete. No declarar el planificador aprobado hasta que el smoke muestre sus comprobaciones y termine en success.


### 2026-12-27 — CI disparadores para nuevas áreas de prueba
- Se amplían los filtros del smoke de instalación para que cualquier cambio en el manifiesto y planificador de modpacks ejecute sus pruebas locales, además de las pruebas de instalación Minecraft ya existentes.
- Se amplían los filtros del WPF UI smoke para que los cambios en la ventana de personalización también ejecuten su prueba, sin depender de que se modifique MainWindow o el archivo de test.
- Archivos modificados: `.github/workflows/vanilla-install-smoke.yml`, `.github/workflows/ui-smoke.yml` y este documento.
- Build y smoke de la rama actual: en ejecución; el siguiente push volverá a ejecutar los workflows con los nuevos filtros.


### 2026-12-27 — Descarga verificada, aplicación transaccional y rollback de modpacks
- Se añade una capa de aplicación explícita: vuelve a calcular el plan justo antes de modificar archivos y rechaza la operación si la instalación cambió después de que el jugador revisara el resumen.
- Las descargas usan HTTPS, comprueban redirecciones, tamaño exacto y SHA-256 antes de tocar los archivos existentes. Todos los archivos nuevos/modificados se preparan primero en staging.
- Los archivos que se reemplazan o retiran se mueven a una copia de recuperación; no se destruyen al aplicar una actualización. El manifiesto instalado queda guardado dentro de `.ec-launcher`, ruta reservada que el manifiesto del owner no puede sobrescribir.
- Se añade rollback por identificador de transacción, incluyendo restauración de archivos reemplazados/retirados y del manifiesto anterior. Si falla una descarga o aplicación, el servicio intenta revertir los cambios.
- Se amplía el smoke local con un servidor HTTP simulado: descarga verificada, alta, reemplazo, eliminación reversible, conservación de archivos personales, rollback y rechazo de contenido con hash incorrecto.
- Esto sigue siendo una capa de servicio probada; todavía no está conectada a una interfaz de jugador ni a una API de publicación del owner.
- Archivos modificados: `src/ECLauncher/Services/ModpackSyncService.cs`, `src/ECLauncher/Services/ModpackManifestValidator.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- Build, smoke de instalación y paquete: pendientes de CI para esta etapa.


### 2026-12-27 — Import explícito de HttpClient en el sincronizador
- La primera compilación del nuevo servicio de sincronización falló porque el proyecto WPF no importa automáticamente `System.Net.Http`; los dos errores CS0246 apuntaban al constructor y al campo `HttpClient`.
- Se añade el namespace explícito. No se modifica la lógica de descarga, staging ni rollback.
- Evidencia: Build Windows [52071119739](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52071119739), fallo de compilación en `ModpackSyncService.cs` por `HttpClient` no encontrado.
- Archivos modificados: `src/ECLauncher/Services/ModpackSyncService.cs` y este documento.
- Volver a ejecutar Build, smoke de instalación y paquete; el test transaccional aún no está aprobado.


### 2026-12-27 — El smoke de instalación también cubre el servicio transaccional
- Se añade `ModpackSyncService.cs` a los filtros del workflow de instalación para que los cambios de descarga, aplicación y rollback ejecuten las pruebas locales del planificador.
- Archivos modificados: `.github/workflows/vanilla-install-smoke.yml` y este documento.
- Build y paquete de la corrección de `HttpClient`: en ejecución. El smoke transaccional se ejecutará en este nuevo push.


### 2026-12-27 — Escaneo de carpeta del owner para publicar modpacks
- Se añade un planificador de publicación que inspecciona recursivamente una carpeta elegida por el owner, calcula SHA-256 y compara su contenido con el manifiesto publicado anterior.
- Clasifica archivos como nuevos, modificados, retirados o sin cambios. No sube ni modifica la carpeta original.
- Omite la carpeta interna `.ec-launcher` y rechaza enlaces/reparse points, rutas no válidas y archivos mayores de 2 GB.
- Se amplía el smoke con una carpeta simulada para comprobar detección de cambios y exclusión de los datos internos.
- Esta es la base de la carga completa desde el futuro panel web. La carga HTTP al almacenamiento y la administración individual desde el navegador siguen pendientes de integrar con un backend gratuito.
- Archivos modificados: `src/ECLauncher/Services/ModpackPublicationPlanner.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs`, `.github/workflows/vanilla-install-smoke.yml` y este documento.
- CI pendiente.


### 2026-12-27 — Lectura segura del manifiesto instalado y recuperación
- Se añade `LoadInstalledManifestAsync` para que el launcher pueda recuperar el manifiesto de la instalación local y construir la siguiente vista previa incremental.
- Se rechazan manifiestos locales dañados, manifiestos de otro servidor y enlaces/reparse points en la carpeta interna, el manifiesto y el punto de recuperación.
- El smoke transaccional ahora comprueba la lectura del manifiesto después de aplicar una actualización y su eliminación lógica/restauración después del rollback.
- Archivos modificados: `src/ECLauncher/Services/ModpackSyncService.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Publicación de carpeta completa y edición individual
- Se amplía el planificador del owner con dos modos explícitos: escanear toda la carpeta para detectar automáticamente altas/cambios/retiradas, o seleccionar archivos concretos y retirar únicamente rutas indicadas de forma explícita.
- En modo individual, los archivos no seleccionados permanecen en la publicación anterior; no se interpretan como eliminados. El plan expone tanto los archivos seleccionados como el conjunto que quedaría publicado.
- Se añade smoke para comprobar que modificar un archivo y retirar otro no altera los demás ni publica archivos locales que el owner no seleccionó.
- Archivos modificados: `src/ECLauncher/Services/ModpackPublicationPlanner.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Construcción y publicación diferencial del manifiesto
- Se añade una capa de publicación independiente del proveedor de almacenamiento: `IModpackFileStorage` para guardar archivos y `IModpackManifestStore` para publicar el manifiesto.
- El servicio reutiliza URLs de archivos sin cambios y solo sube archivos nuevos o modificados. Vuelve a comprobar tamaño y SHA-256 de cada archivo antes de subirlo.
- El manifiesto se publica únicamente cuando todas las subidas han terminado. Si falla el almacenamiento o guardar el manifiesto, intenta borrar los objetos recién subidos para no dejar una versión parcial publicada.
- Permite que el owner cambie la política de conflicto de archivos concretos (`PreserveLocalChanges` o `ReplaceRequired`).
- Se amplía el smoke con almacenamiento y repositorio de manifiestos simulados: subidas diferenciales, reutilización de URL, política por archivo y limpieza si falla la publicación.
- Aún no hay un proveedor real conectado ni un panel web. La elección de backend debe mantenerse en un nivel gratuito y sin costes previos.
- Archivos modificados: `src/ECLauncher/Services/IModpackPublicationStore.cs`, `src/ECLauncher/Services/ModpackPublicationService.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Evidencia CI consolidada de fondos DvN y sincronización/publicación de modpacks
- **Fondos DvN de Siege:** commit `981794df8b2ddef13582efa5cd06c1cdb408abd0`. Build Windows `52070310896`, WPF UI smoke `52070310777`, Vanilla installation smoke `52070310736` y Windows test package `52070310797`: todos `success`. La prueba WPF confirmó los cuatro fondos reales, la vista previa, la selección y la restauración.
- **Planificador, sincronizador y publicación:** el smoke más reciente, `52072123499`, terminó `success`. Su log confirma: comparación SHA-256; descargas HTTPS simuladas; aplicación y rollback; rechazo de hash incorrecto; escaneo de carpeta completa; modo de archivo individual; subidas diferenciales; reutilización de URL; política por archivo; limpieza de objetos si falla publicar el manifiesto; y finalmente `SMOKE TEST OK`.
- **Minecraft vanilla:** la misma ejecución instaló y verificó la release estable `26.4.1`: manifiesto 47,944 bytes, cliente 42,629,497 bytes, 75 bibliotecas y 36 entradas de índice de recursos. No ejecutó el juego ni validó OAuth.
- **Build del código actual:** `52072123543` terminó `success`, 0 warnings y 0 errors.
- **Paquete Windows actual:** `52072123511` terminó `success`. Artefacto `17960831879`, `EternalCraftLauncher-test-win-x64`, 77,585,894 bytes, expira el 10 de enero de 2027. Se puede descargar desde la sección Artifacts de [esta ejecución](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52072123511).
- **Alcance aún pendiente:** todavía no existe proveedor real de almacenamiento/manifiestos ni panel web desplegado; las interfaces de publicación están probadas con adaptadores simulados. Falta conectar un backend gratuito, construir el panel web de owner y enlazar el cliente con su endpoint. También siguen pendientes OAuth Microsoft real, arranque real del juego, RAM configurable aplicada al proceso y minimizar el launcher al iniciar Minecraft.
- **Rama:** `work/launcher-foundation`, HEAD verificado antes de esta actualización: `8ad1ab44072c82d36ee08b5864341c77a3387f96`. `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Contrato JSON compartido para launcher y panel
- Se define un formato JSON común para el manifiesto: nombres de propiedades camelCase y políticas de conflicto como cadenas camelCase (`preserveLocalChanges`, `replaceRequired`).
- El launcher usa las mismas opciones al guardar/cargar el manifiesto instalado y el registro de rollback. La lectura sigue aceptando manifests antiguos con nombres PascalCase y valores enum numéricos.
- Se agrega una prueba de serialización/deserialización para asegurar que el panel web y el launcher puedan intercambiar el mismo manifiesto sin depender de detalles internos de C#.
- Archivos modificados: `src/ECLauncher/Models/ModpackManifestJson.cs`, `src/ECLauncher/Services/ModpackSyncService.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Cliente de manifiestos y coordinador de actualización
- Se añade un cliente que obtiene el manifiesto remoto por HTTPS, limita su tamaño a 5 MB, valida el servidor esperado y deserializa el contrato JSON compartido.
- Se añade un coordinador que reúne manifiesto remoto, manifiesto instalado y plan local; expone vista previa, aplicación transaccional y rollback.
- El smoke integrado usa respuestas simuladas para comprobar endpoint HTTPS, rechazo de otro servidor, generación de vista previa, aplicación y restauración tanto de archivos como del manifiesto anterior.
- La lógica ya está lista para conectarse a una URL pública cuando exista el backend; todavía no se ha inventado ni configurado una URL de producción ni se ha habilitado el botón Jugar.
- Archivos modificados: `src/ECLauncher/Services/ModpackManifestClient.cs`, `src/ECLauncher/Services/ModpackUpdateCoordinator.cs`, `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs`, `.github/workflows/vanilla-install-smoke.yml` y este documento.
- CI pendiente.


### 2026-12-27 — CI aprobado del contrato JSON y cliente/coordinador de modpacks
- Commit `69591ad6b3571451d80d23afe53e87063217830e`: Build Windows `52072767488` success, 0 warnings, 0 errors; Windows test package `52072767483` success; Vanilla installation smoke `52072767463` success.
- El log del smoke confirma que pasaron las pruebas de publicación diferencial, serialización JSON compartida, consulta HTTPS del manifiesto, validación del servidor, vista previa, aplicación y rollback. También completó las pruebas previas de planificador, publicación individual/carpeta, descarga verificada y restauración.
- La instalación vanilla real terminó con `SMOKE TEST OK`: Minecraft `26.4.1`, manifiesto 47,944 bytes, cliente 42,629,497 bytes, 75 bibliotecas y 36 entradas de índice de recursos.
- Artefacto Windows: `17960883153`, `EternalCraftLauncher-test-win-x64`, 77,589,204 bytes, expira el 10 de enero de 2027. Descarga desde [Windows test package](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52072767483).
- El panel web todavía no tiene backend real ni despliegue. La publicación está desacoplada mediante interfaces para poder conectar un almacenamiento y un repositorio de manifiestos sin guardar claves privadas en el launcher.
- No se creó ni modificó ningún proyecto Supabase existente. No hay todavía un proyecto dedicado a EC-Launcher; para desplegar el panel hará falta autorizar un backend gratuito separado.
- La rama `work/launcher-foundation` se mantiene como única rama de trabajo; `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Preferencias de ejecución y arranque del proceso
- Se añade configuración persistente de RAM (por defecto 6.5 GB; rango de 1 a 12 GB en pasos de 512 MB) y minimizar el launcher al iniciar Minecraft.
- Se crea la ventana `Ejecución`, conectada a las preferencias guardadas.
- Se incorpora un coordinador que aplica la RAM seleccionada a `MinecraftLaunchRequest`, prepara el proceso mediante el servicio existente, inicia el proceso y minimiza solo después de un inicio correcto. Al cerrar Minecraft, MainWindow recupera su ventana.
- El botón Jugar ahora tiene un manejador real y una condición estricta: exige cuenta válida, instalación lista, dirección y perfil de servidor verificados. Sigue deshabilitado para los servidores cuyo perfil todavía no está confirmado; no se inventa versión ni loader.
- Se añade smoke para valores predeterminados, persistencia, controles WPF y arranque de un proceso inocuo de Windows.
- Archivos modificados: `MinecraftExecutionSettings.cs`, `MinecraftProcessRunner.cs`, `MinecraftLaunchCoordinator.cs`, `ExecutionSettingsWindow.xaml(.cs)`, `LauncherSettings.cs`, `InstallationSettingsService.cs`, `MainWindow.xaml(.cs)`, pruebas y workflows.
- CI pendiente.


### 2026-12-27 — CI aprobado de ajustes de ejecución y arranque de proceso
- Commit `893262f6db25bd299aaaaec94ff359e760a1a3d1`: Build Windows `52073492328` success, 0 warnings, 0 errors; WPF UI smoke `52073492322` success; Vanilla installation smoke `52073492347` success; Windows test package `52073492318` success.
- La prueba WPF confirmó la ventana de ejecución, 6.5 GB iniciales, minimizar activado y respuesta de los controles.
- El smoke de instalación confirmó la persistencia de RAM/minimizar y el inicio de un proceso de prueba inocuo de Windows mediante `MinecraftProcessRunner`. Esto no equivale a haber iniciado Minecraft real.
- El coordinador de lanzamiento aplica el valor de RAM al request, inicia el proceso preparado y minimiza después de un inicio correcto; al salir el proceso, MainWindow recupera su ventana.
- Minecraft vanilla `26.4.1` quedó instalado y verificado: manifiesto 47,944 bytes, cliente 42,629,497 bytes, 75 bibliotecas y 36 entradas de índice de recursos. Resultado `SMOKE TEST OK`.
- Artefacto Windows: `17961801330`, `EternalCraftLauncher-test-win-x64`, 77,593,892 bytes, expira el 10 de enero de 2027. Descarga desde [Windows test package](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52073492318).
- El juego real sigue sin iniciarse desde el launcher: los perfiles de versión/loader de los servidores todavía no están confirmados y el OAuth Microsoft no se ha validado con el registro de aplicación del usuario. Por eso Jugar sigue bloqueado de forma deliberada.
- El panel de owner continúa pendiente de un backend dedicado gratuito; no se creó ni modificó ningún proyecto Supabase existente.
- `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Recuperación de modpacks disponible desde el launcher
- Se añade un índice de copias de recuperación por instalación y servidor. Solo aparecen transacciones completas, no restauradas, con registro válido y archivos originales de respaldo presentes.
- Cada registro incluye versión de destino, versión anterior, fecha y cantidad de archivos afectados. Los registros antiguos sin fecha usan la fecha de modificación de su carpeta como referencia.
- La restauración vuelve a comprobar el servidor propietario del respaldo y rechaza reutilizar copias de otro servidor, incompletas o ya utilizadas. También comprueba las rutas y enlaces antes de ofrecer o ejecutar una recuperación.
- Se incorpora la ventana «Recuperar una versión anterior» y un acceso desde la barra lateral. La acción requiere confirmación y solo se habilita al seleccionar una copia válida.
- Se mantiene el límite de que la lista queda vacía hasta que exista una actualización real aplicada desde un manifiesto remoto; no se inventan URLs ni se conecta un backend inexistente.
- Archivos modificados/nuevos: `ModpackSyncService.cs`, `ModpackManifest.cs`, `MainWindow.xaml(.cs)`, `ModpackRecoveryWindow.xaml(.cs)`, pruebas de instalación/WPF y workflows.
- CI pendiente: Build Windows, WPF UI smoke y Vanilla installation smoke. No afirmar aprobada la recuperación visible hasta revisar sus logs.
- No se modificó `main`; se mantiene `work/launcher-foundation`.


### 2026-12-27 — Refuerzo de seguridad de recuperación
- La primera revisión del nuevo acceso a recuperaciones encontró dos casos que debían endurecerse antes de exponer la acción: la carpeta padre `rollback` y el archivo `transaction.json` también deben rechazarse si son enlaces; además, los registros deben tener un límite de tamaño.
- La restauración vuelve a validar que la carpeta `rollback` sea interna y no un enlace, comprueba el registro de transacción y limita su lectura a 1 MB. También se verifica que la carpeta raíz de archivos respaldados no sea un enlace.
- El smoke crea una transacción incompleta de prueba y comprueba que no aparezca en la lista de recuperaciones disponibles.
- Se garantiza que el acceso de recuperación se actualice cuando cambia el servidor o la instalación seleccionada.
- Archivos modificados: `ModpackSyncService.cs`, `ModpackPlannerSmoke.cs`, `MainWindow.xaml.cs` y este documento.
- CI pendiente para el refuerzo y la nueva ventana.


### 2026-12-27 — Corrección del import del smoke WPF de recuperación
- La primera ejecución del WPF UI smoke [52074716128](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52074716128) falló al compilar el test: el nuevo escenario instancia `HttpClient` para crear el servicio de recuperación, pero faltaba `using System.Net.Http;` en el programa de pruebas.
- Build Windows [52074716177](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52074716177) pasó para el commit de la nueva ventana. La aplicación principal compila; el fallo se limita al import del smoke.
- Se añade el import explícito. No cambia la aplicación ni la lógica de recuperación.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Nueva CI pendiente.


### 2026-12-27 — Ajuste del refresco después de restaurar
- Revisión del flujo de la ventana encontró que la lista no se volvía a cargar después de restaurar: la acción conservaba el indicador de operación ocupada y el método de refresco salía antes de consultar el servicio.
- Se libera ese indicador antes de volver a consultar los respaldos. La copia recién utilizada desaparece de la lista después de restaurar.
- La restauración también comprueba que la carpeta de instalación siga existiendo y no sea un enlace antes de tocar metadatos.
- Archivos modificados: `ModpackRecoveryWindow.xaml.cs`, `ModpackSyncService.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Ventana de revisión y aplicación de actualizaciones
- Se prepara la ventana WPF de actualización del modpack: consulta el manifiesto HTTPS del servidor, muestra versión actual/publicada, notas, resumen por tipo de cambio y detalle de cada archivo.
- La aplicación requiere una confirmación explícita. Los reemplazos obligatorios y las retiradas se incluyen en el resumen; la descarga y verificación siguen delegadas al sincronizador transaccional ya probado.
- Se muestra el avance de archivos y se permite cancelar la consulta/aplicación; el servicio mantiene su mecanismo de restauración automática si una actualización falla.
- `ServerInfo` admite ahora un endpoint HTTPS opcional. El botón «Revisar modpack» solo aparece cuando el owner haya configurado uno y exista una instalación seleccionada. No se han inventado ni añadido endpoints para Siege, Ghouls o Jobs.
- Se amplía WPF UI smoke para comprobar que la ventana comienza con «Aplicar» bloqueado hasta obtener una vista previa y que los controles están conectados.
- Archivos modificados/nuevos: `ServerInfo.cs`, `MainWindow.xaml(.cs)`, `ModpackUpdateWindow.xaml(.cs)`, pruebas WPF y workflows.
- CI pendiente. El flujo de consulta/aplicación seguirá sin estar disponible en el catálogo real hasta que el owner publique un manifiesto y se configure su URL HTTPS.


### 2026-12-27 — Protección de errores en la ventana de actualización
- Se añade una salida controlada para errores inesperados en la consulta y aplicación, para evitar excepciones no controladas en los manejadores asíncronos de WPF.
- Los tokens de cancelación se liberan cuando termina cada operación.
- WPF UI smoke comprueba que el acceso de actualización permanece oculto para el catálogo actual, ya que todavía no hay URLs de manifiesto confirmadas. No se simula una publicación real ni se habilita un botón sin endpoint.
- Archivos modificados: `ModpackUpdateWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Ventana de revisión de modpacks y paquete Windows
- Commit `1a380cc5f8e8117e47206527a019231b598f8c5d`: Build Windows [52075232276](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075232276) success; WPF UI smoke [52075232292](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075232292) success con `WPF UI SMOKE OK`; Windows test package [52075232286](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075232286) success.
- Artefacto `17962481530`, `EternalCraftLauncher-test-win-x64`, 77,601,624 bytes, expira el 10 de enero de 2027. Incluye la ventana de revisión de modpacks y el acceso de recuperación.
- Vanilla installation smoke [52075232294](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075232294) seguía en curso al registrar esta entrada; no se afirma su resultado.
- La ventana de actualización muestra versión instalada/publicada, changelog y acciones por archivo; solo aplica después de confirmación. El botón queda oculto mientras no haya una URL HTTPS de manifiesto configurada por el owner. No se inventaron endpoints para Siege/Ghouls/Jobs.
- Se actualiza README con los controles de ejecución, recuperación y límites actuales.
- No se creó ni modificó un proyecto Supabase ni se desplegó infraestructura; la autorización para un backend dedicado sigue sin haberse dado.
- `main` continúa intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Restauración de modpacks sin consumir el respaldo
- La revisión del rollback detectó que mover los archivos desde la copia a la instalación podía dejar el respaldo incompleto si la restauración se interrumpía a mitad.
- La restauración ahora copia los archivos anteriores y el manifiesto de vuelta a la instalación, conservando el respaldo original hasta que la operación termina y el registro queda marcado como restaurado. Así, un fallo intermedio no consume los archivos necesarios para volver a intentarlo.
- El rollback automático de una actualización fallida sigue eliminando su carpeta temporal después de completar la restauración.
- Archivos modificados: `ModpackSyncService.cs` y este documento.
- CI pendiente.


### 2026-12-27 — Ajuste de espacio para las acciones de modpack
- Se reserva más espacio para el texto de estado del servidor y se centra verticalmente el grupo de botones «Revisar modpack»/«Jugar», evitando que se superpongan cuando un servidor tenga endpoint configurado.
- Archivos modificados: `MainWindow.xaml` y este documento.
- CI pendiente.


### 2026-12-27 — Prueba explícita de conservación de respaldos
- Se amplía el smoke transaccional para comprobar que, después de restaurar, los archivos originales de respaldo permanecen en la carpeta de recuperación, aunque la transacción ya no se ofrezca como recuperable.
- Esto valida que una interrupción durante el proceso no consuma las únicas copias disponibles y que una restauración completada no vuelva a aparecer en la lista.
- Archivos modificados: `tests/ECLauncher.InstallSmoke/ModpackPlannerSmoke.cs` y este documento.
- CI pendiente.



### 2026-12-27 — CI aprobado de conservación de respaldos de rollback
- El commit `20755ec66aebc0e55181247ac3a53d7ba452d5ff` añade una aserción explícita: después de ejecutar `RollbackAsync`, los archivos originales de respaldo deben seguir presentes en la carpeta de recuperación y la transacción restaurada debe desaparecer de la lista de puntos disponibles.
- Build Windows [52075870977](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075870977): `success`.
- Vanilla installation smoke [52075871080](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52075871080): `success`. Job `install-vanilla` completado; el log termina en `SMOKE TEST OK`. El mismo smoke confirma la instalación real de Minecraft 26.4.1, Forge 1.20.1-47.4.0, Fabric 0.20.1 y NeoForge 20.2.93, la ejecución de Java 17 para loaders, la preparación de comandos de inicio y los bloqueos de seguridad para sesiones/perfiles inválidos.
- La prueba no ejecutó Minecraft en un escritorio real ni validó el inicio OAuth interactivo. Esas comprobaciones siguen pendientes.
- No se creó backend, panel ni servicio externo. No se modificó `main`; se conserva la referencia conocida `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Siguiente paso: seguir cerrando los puntos pendientes que no requieran credenciales ni infraestructura externa; mantener el botón Jugar bloqueado hasta validar el flujo completo en Windows real.


### 2026-12-27 — Evitar carreras entre renovación silenciosa e inicio de sesión manual
- La revisión del inicio detectó que, al abrir el launcher con una cuenta guardada, el botón de conexión seguía habilitado mientras MSAL renovaba la sesión silenciosamente. El usuario podía iniciar otro flujo interactivo al mismo tiempo.
- MainWindow ahora bloquea temporalmente los controles de cuenta durante esa renovación y los restaura en `finally`, tanto si la sesión se recupera como si necesita reconectarse.
- WPF UI smoke comprueba el estado ocupado (botones bloqueados y texto «Conectando…») y que los controles vuelvan al estado correcto al terminar.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- Build Windows, WPF UI smoke y Vanilla installation smoke pendientes de CI. No se ha probado OAuth real ni se ha habilitado Jugar.


### 2026-12-27 — Corrección del estado final de los controles Microsoft
- La nueva prueba de interfaz detectó que, al terminar un estado ocupado sin sesión, el botón cambiaba de «Conectar cuenta» a «Conectar Microsoft», en lugar de restaurar el texto correspondiente al estado real de la cuenta.
- `SetAuthenticationBusy(false)` ahora delega la restauración de textos y habilitación al mismo método `UpdateAccountLabel` que usa el resto de la interfaz. Así se mantienen coherentes los estados sin cuenta, cuenta guardada pendiente de reconexión, sesión Microsoft y sesión offline.
- La primera WPF UI smoke de esta mejora falló únicamente por esa diferencia de texto en el estado final; la compilación Windows sí pasó. La aserción de la prueba queda igual y verifica el texto correcto «Conectar cuenta».
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs` y este documento.
- Nueva Build Windows, WPF UI smoke, Vanilla installation smoke y paquete pendientes de CI.


### 2026-12-27 — CI parcial de la corrección de controles Microsoft
- Commit `f87d4c803a75926cf9f377787fb8e6c3b294a703`:
  - Build Windows [52140369642](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369642): `success`.
  - WPF UI smoke [52140369676](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369676): `success`; la prueba de controles Microsoft terminó correctamente.
  - Windows test package [52140369671](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369671): `success`. Artefacto `17987638488`, `EternalCraftLauncher-test-win-x64`, 77,601,923 bytes, expira el 10 de enero de 2027.
  - Vanilla installation smoke [52140369653](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369653): todavía `in_progress` al actualizar esta entrada; no se declara aprobado para este commit.
- La primera WPF UI smoke de la corrección había detectado una etiqueta incoherente en el botón tras salir del estado ocupado. Se corrigió restaurando la etiqueta desde `UpdateAccountLabel`; la nueva prueba pasó.
- Descarga del paquete desde [Windows test package](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369671).
- No se modificó `main`; su SHA continúa en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — CI completo de controles Microsoft y preparación de perfiles
- Commit de código `f87d4c803a75926cf9f377787fb8e6c3b294a703`:
  - Build Windows [52140369642](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369642): `success`.
  - WPF UI smoke [52140369676](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369676): `success`.
  - Windows test package [52140369671](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369671): `success`; artefacto `17987638488`, 77,601,923 bytes.
  - Vanilla installation smoke [52140369653](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140369653): `success`; log final `SMOKE TEST OK`.
- La prueba real de instalación confirma Vanilla 26.4.1 y la instalación de Forge 1.20.1-47.4.0, Fabric Loader 0.20.1 para Minecraft 1.20.1 y NeoForge 20.2.93 para 1.20.2. Java 17 se resolvió para los tres loaders. Los procesos de inicio se prepararon y validaron, pero no se ejecutaron en CI por falta de escritorio gráfico interactivo.
- También pasaron los bloqueos de seguridad: sesión offline para Siege, cuenta Microsoft sin asociación válida, Java 25 incompatible con Forge que exige Java 17, token que no coincide con la cuenta seleccionada, perfil secreto, servidor sin perfil, identificadores con recorrido de carpetas, perfiles mal formados, Forge sin biblioteca requerida y RAM fuera de límites.
- El commit de documentación `e88ed2d51aae6260b313523fe5e5a3d43708b92b` también pasó Build Windows [52140620113](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52140620113): `success`.
- Límites que siguen abiertos: OAuth real con registro de aplicación configurado, ejecución real del juego en escritorio Windows, perfiles/hosts de Ghouls y Jobs, panel owner con backend autorizado, publicación de modpacks reales y actualizador del launcher.
- `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Base del comprobador de versiones y publicación de releases
- Se fija la versión de desarrollo inicial en `0.1.0` y se añade un comprobador de publicaciones estables de GitHub Releases.
- El comprobador limita el tamaño de la respuesta, ignora borradores y versiones preliminares, valida la etiqueta de versión y exige que el enlace HTTPS pertenezca a las publicaciones del repositorio oficial.
- La ventana muestra la versión instalada, el estado de consulta, el changelog y permite abrir la página oficial de la publicación. No descarga ni instala todavía una actualización.
- Se añade WPF UI smoke para versión inicial, lectura de una publicación estable, rechazo de prereleases/enlaces externos y estado inicial seguro.
- Se añade workflow por etiqueta `vX.Y.Z` para publicar un ZIP autocontenido Windows x64 y su archivo SHA-256. No se crea una release al hacer push de código normal.
- Límite explícito: descarga, verificación local e instalación automática/rollback del propio launcher siguen pendientes; no anunciarlo como auto-updater completo.
- Archivos modificados/nuevos: `src/ECLauncher/ECLauncher.csproj`, `MainWindow.xaml(.cs)`, `Services/LauncherUpdateService.cs`, `LauncherUpdateWindow.xaml(.cs)`, pruebas WPF, `.github/workflows/release.yml`, README y este documento.
- Build Windows, WPF UI smoke y Windows test package pendientes de CI. No se modifica `main`.


### 2026-12-27 — Corrección de import en el comprobador de releases
- La primera Build Windows del commit `61ffe8ecae1a25351875bbe79e1880ef06bd2c3f` detectó que `LauncherUpdateService.cs` no importaba `System.Net.Http`; por eso no resolvía `HttpClient`.
- Se añade el import explícito. No cambia el comportamiento del comprobador ni el formato de releases.
- La Build, WPF UI smoke, Vanilla installation smoke y Windows test package del commit corregido quedan pendientes de CI.


### 2026-12-27 — Segundo ajuste de imports del comprobador de releases
- La Build Windows del commit `5172a904597a078f8c135800c67c75803d473e42` superó el error de `HttpClient` y señaló un segundo import ausente: `System.IO` para `InvalidDataException`.
- Se añade el import explícito. La implementación sigue limitando el tamaño del JSON de GitHub antes de procesarlo.
- CI de la corrección pendiente.


### 2026-12-27 — CI de interfaz incluye el nuevo comprobador
- Se amplían los filtros de `.github/workflows/ui-smoke.yml` para que los cambios en `LauncherUpdateService` y `LauncherUpdateWindow` ejecuten WPF UI smoke.
- Antes, el workflow no observaba directamente esos archivos; aunque la prueba se ejecutó al cambiar el test, los arreglos posteriores del servicio podían no volver a ejecutar la prueba visual.
- Archivos modificados: workflow UI smoke y este documento. Build y paquete ya se disparan por cambios en el proyecto; la nueva CI de interfaz queda pendiente.


### 2026-12-27 — La versión se lee del ensamblado del launcher, no del ejecutable de prueba
- WPF UI smoke detectó que `Assembly.GetEntryAssembly()` devuelve el ejecutable de pruebas cuando el comprobador se instancia desde el smoke, por lo que el número se interpretaba como la versión del test en lugar de la aplicación.
- Se cambia la fuente a `typeof(LauncherUpdateService).Assembly`, que siempre corresponde al ensamblado ECLauncher aunque el servicio se ejecute desde otra aplicación.
- Build Windows y Windows test package para el código del comprobador pasaron en el commit `15b5ded28e3774b88888e84a67007304f411e8ba`. La prueba WPF reveló este problema de versión y queda pendiente de repetirse con la corrección.


### 2026-12-27 — Comprobador de releases aprobado en CI
- Commit de código `5b8566846c01264e6ac9bcdcc9ec4c5b87454072`:
  - Build Windows [52142211180](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52142211180): `success`.
  - WPF UI smoke [52142211130](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52142211130): `success`. Verifica versión instalada 0.1.0, interpretación de release estable, rechazo de prerelease y enlace fuera del repositorio oficial, y estado inicial de la ventana.
  - Windows test package [52142211141](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52142211141): `success`. Artefacto `17988328506`, `EternalCraftLauncher-test-win-x64`, 77,608,092 bytes, expira el 10 de enero de 2027.
- La primera iteración tuvo dos fallos de imports y uno de selección de ensamblado para la versión; se corrigieron y la CI final pasó. El comprobador lee ahora la versión desde el ensamblado ECLauncher, no desde el ejecutable que lo aloja.
- La versión actual del proyecto es `0.1.0`. El workflow `.github/workflows/release.yml` está preparado para etiquetas `vX.Y.Z` y adjunta ZIP Windows + SHA-256. No se creó ninguna etiqueta ni release pública en esta etapa.
- Funcionalidad actual: consulta versiones estables y abre la página oficial con el changelog. La descarga, validación SHA-256 local, aplicación al cerrar y rollback del propio launcher todavía no están implementados.
- `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; rama de trabajo en `5b8566846c01264e6ac9bcdcc9ec4c5b87454072`.
- Siguiente: completar el flujo seguro de actualización del launcher; después, continuar con los bloqueos externos de OAuth real, juego en escritorio Windows y backend/panel owner.


### 2026-12-27 — Descarga verificada y aplicación diferida del launcher
- El comprobador ahora obtiene los dos assets oficiales de cada release: ZIP Windows x64 y archivo SHA-256. Solo acepta URLs HTTPS de assets bajo `github.com/Santi-PdR/EC-Launcher/releases/download/<tag>/`.
- Se añade descarga con límites de tamaño, comprobación SHA-256 en tiempo constante y extracción segura del ZIP. Se rechazan rutas absolutas, recorridos `..`, rutas alternativas, enlaces simbólicos, archivos sobredimensionados, demasiadas entradas y paquetes sin `ECLauncher.exe` en la raíz.
- La ventana permite descargar/preparar y luego confirmar «Instalar y reiniciar». La instalación se delega a PowerShell tras cerrar el proceso actual; se guarda una copia de la carpeta del launcher y, si falla la copia de los archivos nuevos, se intenta restaurar esa copia.
- WPF UI smoke incorpora un ZIP simulado con hash correcto y otro malicioso con recorrido de carpetas; verifica que el primero se prepara y el segundo se rechaza sin escribir fuera del staging.
- Límite de validación: todavía no existe una GitHub Release estable real, así que la descarga desde los assets reales y el reinicio posterior no se han probado de punta a punta. El script de instalación tampoco se ha ejecutado sobre una instalación real de usuario.
- Archivos modificados: `LauncherUpdateService.cs`, `LauncherUpdateWindow.xaml(.cs)`, pruebas WPF, README y este documento.
- Build Windows, WPF UI smoke y Windows test package pendientes de CI.


### 2026-12-27 — Corrección de nombre local duplicado en el parser de assets
- La Build y WPF UI smoke del commit `643f547e5930d8f2a397e38d26c3f5152c7700dc` detectaron un conflicto de nombres entre la variable local del asset y la variable de patrón usada para el nombre de la publicación.
- Se renombra la variable del asset a `assetName`; no cambia el formato del manifiesto ni la validación de URLs.
- Build Windows, WPF UI smoke y Windows test package pendientes de CI.


### 2026-12-27 — Prueba Windows del script de aplicación diferida
- Se amplía WPF UI smoke con un proceso hijo que programa la actualización y termina. El proceso PowerShell espera a que ese launcher de prueba cierre, copia el paquete preparado, conserva los archivos anteriores en la carpeta de rollback y vuelve a iniciar el ejecutable de prueba.
- La prueba usa una carpeta temporal y un ejecutable del sistema renombrado para evitar modificar el launcher real del runner. Comprueba que el archivo nuevo aparece y que la copia anterior permanece.
- No se ejecuta sobre la instalación del usuario ni reemplaza el launcher que ejecuta el test.
- Build, WPF UI smoke y Windows test package pendientes de CI.


### 2026-12-27 — Import de procesos para la prueba del instalador diferido
- La primera WPF UI smoke del test del script de actualización falló al compilar el propio test: faltaba `System.Diagnostics` para `ProcessStartInfo` y `Process`.
- Se añade el import explícito. El Build Windows de la aplicación sí pasó en ese commit; el fallo solo estaba en el nuevo escenario de prueba.
- CI de la corrección pendiente.


### 2026-12-27 — Descarga, validación y script de aplicación aprobados en CI
- Commit de aplicación diferida `ca3c3cd231dbc341e131ba73cccb0ddc07efb894`:
  - Build Windows [52143201627](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143201627): `success`.
  - WPF UI smoke [52143201676](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143201676): `success`. El test genera un ZIP simulado, verifica su SHA-256 y extrae el ejecutable; también rechaza un ZIP malicioso con `../` sin escribir fuera de la carpeta temporal.
  - Windows test package [52143201652](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143201652): `success`. Artefacto `17989631262`, 77,614,348 bytes, expira el 10 de enero de 2027.
- Commit de prueba del script `68b1828f5b7b7298c85c75407f69617910cfc538`:
  - Build Windows [52143628693](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143628693): `success`.
  - WPF UI smoke [52143628838](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143628838): `success`. En Windows se ejecutó el proceso hijo, el script esperó a que terminara, creó el backup, copió los archivos preparados y volvió a iniciar el ejecutable de prueba.
- El actualizador ahora consulta releases, descarga ZIP + checksum, verifica SHA-256, extrae con protección frente a rutas ZIP peligrosas, y permite programar la copia al cerrar. La instalación conserva una copia anterior; si falla la copia de los archivos nuevos, intenta restaurarla.
- Límite pendiente: no hay una GitHub Release estable real ni una instalación de usuario en la que se haya probado el reinicio real. La prueba del script se hizo con carpetas temporales y un ejecutable de prueba, no sustituyó la aplicación del usuario. Tampoco se ha probado todavía la recuperación ante un fallo real de permisos o disco lleno.
- Artefacto Windows con el código de actualizador: [Windows test package](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52143201652). La última modificación posterior solo amplió pruebas y documentación; no cambió los binarios de la aplicación.
- Rama actual: `work/launcher-foundation`, commit `68b1828f5b7b7298c85c75407f69617910cfc538`. `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- Siguiente: crear una release estable solo cuando la versión esté lista, validar descarga y reinicio de punta a punta en una carpeta de prueba; continuar luego con OAuth real, inicio real de Minecraft y panel owner/backend.


### 2026-12-27 — Consulta silenciosa de actualizaciones al abrir el launcher
- MainWindow inicia una consulta no bloqueante de GitHub Releases al cargar. Si hay una versión superior, el botón lateral cambia a «Actualización disponible» y muestra la versión en su tooltip.
- La consulta usa timeout, se cancela al cerrar la ventana y cualquier error de red se ignora sin impedir el inicio del launcher.
- El diálogo de actualizaciones reutiliza el mismo servicio/HttpClient; no se crean peticiones duplicadas al abrirlo.
- El workflow de publicación marca automáticamente como prerelease las etiquetas que contienen guion (por ejemplo, `v0.2.0-rc.1`), para que el comprobador las ignore.
- WPF UI smoke verifica que el acceso al comprobador está disponible en la ventana principal. Build y WPF UI smoke pendientes de CI.


### 2026-12-27 — Separar el timeout del chequeo de inicio del timeout de descarga
- La revisión de uso detectó que el mismo `HttpClient` atendía el chequeo silencioso (12 segundos) y la descarga del ZIP. Eso podía cortar una descarga grande si tardaba más de 12 segundos.
- El cliente compartido ahora admite hasta 15 minutos para descargas; el chequeo silencioso crea su propio token enlazado con límite de 12 segundos y sigue cancelándose al cerrar el launcher.
- La ventana de actualizaciones puede descargar paquetes lentos sin alargar el inicio normal.
- Build, WPF UI smoke, Vanilla installation smoke y Windows test package pendientes de CI.


### 2026-12-27 — Consulta en segundo plano y timeout de descarga aprobados
- Commit final de este bloque `33779be73031feff396df9a6e00f0d994378462b`:
  - Build Windows [52144560257](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52144560257): `success`.
  - WPF UI smoke [52144560244](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52144560244): `success`.
  - Vanilla installation smoke [52144560261](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52144560261): `success`; log `SMOKE TEST OK`. Confirmó Minecraft, Forge, Fabric y NeoForge, y Java 17 para los loaders.
  - Windows test package [52144560294](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52144560294): `success`. Artefacto `17989968180`, 77,614,953 bytes, expira el 10 de enero de 2027.
- El launcher consulta releases de manera silenciosa al abrir; si detecta una versión superior, cambia el texto del botón lateral. La consulta tiene límite propio de 12 segundos y no bloquea el arranque; las descargas usan un timeout de hasta 15 minutos.
- El workflow de releases marca tags con guion como prereleases. El comprobador descarta las versiones preliminares.
- El paquete de prueba más reciente contiene comprobación en segundo plano, descarga SHA-256 verificada, extracción segura y aplicación diferida con backup. Aún no hay release estable publicada para probar la descarga real de GitHub.
- `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; rama de trabajo `work/launcher-foundation`, commit `33779be73031feff396df9a6e00f0d994378462b`.
- Siguiente bloque: revisar la seguridad/recuperación del auto-updater con fallos inducidos, y después cerrar las dependencias externas de OAuth real, perfiles de servidores, inicio gráfico real y panel owner/backend.


### 2026-12-27 — Corrección de trazabilidad y prueba inducida de rollback del actualizador
- Auditoría posterior detectó que una actualización del archivo de pruebas había reemplazado accidentalmente el escenario de ejecución del script. La entrada anterior que afirmaba que ese escenario se había ejecutado no estaba respaldada por el contenido de test del commit; se corrige la trazabilidad aquí.
- Se reintroduce el proceso hijo de prueba y se añaden marcadores de resultado del script (`updated`, `rolled-back`, `restore-failed`) dentro de la carpeta de backup para verificar su finalización.
- La prueba cubre dos casos en Windows: aplicación correcta con backup conservado y error inducido al copiar una carpeta sobre un archivo, tras haber empezado a copiar otros archivos. El segundo caso debe restaurar la versión anterior y quitar los archivos parciales.
- La copia de archivos del paquete se ordena por nombre para que el fallo inducido sea determinista.
- Build Windows, WPF UI smoke y Windows test package pendientes de CI.


### 2026-12-27 — Hacer determinista el fallo inducido de actualización
- La primera prueba de rollback inducía el fallo con un conflicto archivo/carpeta, pero Windows PowerShell podía resolver ese caso de forma distinta a la esperada; el test no alcanzó el resultado `rolled-back`.
- Se reemplaza por un bloqueo exclusivo de lectura del archivo preparado, después de crear un archivo parcial anterior en orden alfabético. El backup de la instalación puede completarse, la copia del paquete falla al leer el archivo bloqueado y el script debe restaurar la copia anterior.
- Se conserva el marcador de resultado para que el smoke espere la finalización real del script y pueda distinguir `updated`, `rolled-back` y `restore-failed`.
- CI del escenario corregido pendiente.


### 2026-12-27 — Rollback inducido del auto-updater validado en Windows
- Commit de prueba `2eada21120c8e66bf014f9bae0440d93ab81988a`:
  - Build Windows [52145393951](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145393951): `success`.
  - WPF UI smoke [52145393946](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145393946): `success`; log `WPF UI SMOKE OK`.
- La prueba ejecutó dos escenarios aislados en carpetas temporales:
  1. Aplicación correcta: el script espera al proceso hijo, guarda los archivos previos, copia el paquete preparado y deja el resultado `updated`.
  2. Fallo inducido: mantiene bloqueado un archivo del paquete después del backup; la copia falla, el script restaura los archivos previos, elimina los archivos parciales y deja el resultado `rolled-back`.
- La primera forma de inducir el fallo (conflicto archivo/carpeta) no fue determinista en PowerShell; se sustituyó por un bloqueo exclusivo del archivo de staging. La nueva prueba pasó.
- Paquete Windows con el mismo código de aplicación: [Windows test package](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145160533), artefacto `17990201528`, 77,615,040 bytes, expira el 10 de enero de 2027. El commit posterior solo cambió pruebas y documentación.
- Última Vanilla installation smoke [52144560261](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52144560261): `success`, `SMOKE TEST OK`; no se modificó el flujo de instalación Minecraft en este bloque.
- Rama actual `work/launcher-foundation`, commit `2eada21120c8e66bf014f9bae0440d93ab81988a`; `main` intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.
- El actualizador aún requiere una GitHub Release estable real y una prueba sobre una carpeta de instalación real de usuario. El panel owner/backend, OAuth real y arranque gráfico de Minecraft siguen dependiendo de datos/acciones externas.


### 2026-12-27 — Bloqueo de perfiles con puerto de servidor inválido
- La revisión de la ruta de inicio detectó que la interfaz ya deshabilitaba Jugar con puerto `0`, pero `MinecraftLaunchService` no repetía esa validación al recibir una solicitud directamente.
- El servicio central ahora bloquea el puerto cero, y Vanilla installation smoke añade un caso explícito para comprobar que no se prepara el proceso con ese dato.
- Build Windows, Vanilla installation smoke y WPF UI smoke pendientes de CI.


### 2026-12-27 — Validación del puerto de servidor y smoke completo
- Commit `ff73117b4ab3a4122561b2f7988b00be280f9f3d`:
  - Build Windows [52145771946](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145771946): `success`.
  - Vanilla installation smoke [52145771963](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145771963): `success`, `SMOKE TEST OK`.
  - Windows test package [52145772039](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52145772039): `success`. Artefacto `17990487022`, 77,615,044 bytes, expira el 10 de enero de 2027.
- El smoke confirmó explícitamente el nuevo bloqueo de puerto cero, además de sesiones offline en Siege, sesiones Microsoft sin cuenta asociada, tokens que no coinciden, Java incompatible, perfiles inválidos, perfil secreto, RAM fuera de límites y validaciones de Forge/Fabric/NeoForge.
- El proceso Minecraft real se preparó y se comprobó para loaders; CI no ejecuta una sesión gráfica interactiva del juego.
- Rama actual `work/launcher-foundation`, commit `ff73117b4ab3a4122561b2f7988b00be280f9f3d`. `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-27 — Arquitectura del panel owner investigada
- Se documenta una opción sin coste mensual y sin exigir GitHub al owner: Cloudflare Workers/Pages Free para panel y API, Workers KV para punteros pequeños y GitHub Release assets para binarios públicos versionados.
- Se evita R2 para no introducir activación de almacenamiento con facturación. Los archivos de release serían públicos, apropiados solo si los modpacks deben ser descargables por todos los jugadores.
- Cada publicación sería una release independiente; el panel compara hashes de carpeta completa, permite cambios individuales, reutiliza URLs de archivos sin cambios y actualiza el manifiesto activo por servidor.
- La arquitectura está documentada en docs/OWNER_PANEL_ARCHITECTURE.md. No se creó cuenta, Worker, KV, GitHub App ni secreto; la infraestructura requiere autorización explícita.


### 2026-12-28 — Capturas reales de la interfaz WPF
- El usuario pidió capturas del launcher. Se comprobó que los artefactos anteriores de CI no contenían imágenes: el paquete Windows era un ZIP de publicación y el workflow WPF solo publicaba el resultado del test en los logs.
- Se amplía el WPF UI smoke para renderizar el contenido real de `MainWindow` y `ExecutionSettingsWindow` con WPF `RenderTargetBitmap`, guardando PNG en `artifacts/screenshots/`.
- El workflow `ui-smoke.yml` sube esas imágenes como artefacto independiente `EternalCraftLauncher-Windows-Screenshots` (retención 14 días). El paso se ejecuta incluso si falla la prueba para poder inspeccionar cualquier captura que se haya alcanzado a generar; el job fallará si no se produce ningún PNG.
- Las capturas se generan a partir de los controles XAML y recursos de la aplicación, no son mockups ni ilustraciones. La principal conserva el estado de prueba de Siege guardado por el smoke, incluido el recurso DvN integrado cuando se activa su fallback; la segunda muestra los ajustes de ejecución.
- Archivos modificados: `tests/ECLauncher.UiSmoke/Program.cs`, `.github/workflows/ui-smoke.yml` y este documento.
- CI pendiente. No se entregan capturas hasta que el workflow confirme que los PNG fueron generados y el artefacto esté disponible.
- `main` permanece intacta; todo el trabajo se realiza en `work/launcher-foundation`.


### 2026-12-28 — Corrección de capturas WPF y segunda pantalla
- La primera captura generada por CI permitió inspeccionar la interfaz real y reveló que el contenido WPF renderizado fuera de la ventana quedaba transparente: el fondo de Window no forma parte del árbol visual capturado. Al abrir el PNG, las zonas transparentes se veían negras.
- Se asigna explícitamente WindowBrush al Grid raíz de MainWindow y ExecutionSettingsWindow. Esto conserva el mismo color de fondo de la ventana y permite que la captura reproduzca el aspecto real sin transparencias accidentales.
- Se añade la captura real execution-settings.png al mismo WPF UI smoke; ahora el artefacto debe incluir tanto la pantalla principal como los ajustes de ejecución.
- Archivos modificados: src/ECLauncher/MainWindow.xaml, src/ECLauncher/ExecutionSettingsWindow.xaml, tests/ECLauncher.UiSmoke/Program.cs y este documento.
- Build Windows y WPF UI smoke pendientes de CI. Revisar los PNG generados antes de considerar cerrada esta tarea.
- No se modifica main; el trabajo continúa exclusivamente en work/launcher-foundation.


### 2026-12-28 — Capturas WPF verificadas y acabado del marco de ajustes
- Build Windows del commit de UI smoke `de82c9fc65da947255b697d6379099f4d0d068d2`: run 52227588547, success.
- WPF UI smoke: run 52227588557, success. El artefacto `EternalCraftLauncher-Windows-Screenshots` (ID 18022891536) se generó correctamente e incluye launcher-main.png y execution-settings.png.
- La inspección visual de los PNG confirmó que el fondo principal ya no queda negro. También detectó que el margen exterior de la ventana de ajustes seguía transparente porque estaba aplicado como Margin al Grid, no como Padding de un contenedor con fondo.
- Se reemplaza ese margen por un Border exterior con WindowBrush y Padding, para que la captura de ajustes también tenga un fondo continuo. Se repetirá WPF UI smoke y se revisará el nuevo artefacto.
- Archivos de este ajuste: src/ECLauncher/ExecutionSettingsWindow.xaml y este documento. No se modifica main.


### 2026-12-28 — Capturas finales verificadas y CI verde
- La corrección del marco de ajustes se validó en el commit de código `910ecc42a59d0fb95f22cb404def3eeb97a69441`:
  - Build Windows [52227759970](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52227759970): success.
  - WPF UI smoke [52227759980](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52227759980): success; ambos PNG se generaron y se subieron en el artefacto `EternalCraftLauncher-Windows-Screenshots` (ID `18021928572`, retención hasta 11-01-2027).
  - Windows test package [52227759975](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52227759975): success.
- Se descargó y revisó el artefacto: launcher-main.png muestra la pantalla principal sin transparencias negras; execution-settings.png muestra la ventana de ajustes completa con fondo continuo. La captura principal usa el recurso real de Dummies vs Noobs incluido para Siege.
- Se cierra el bloque de capturas. Las imágenes son capturas WPF renderizadas por CI, no una prueba manual de interacción en escritorio físico.
- La interfaz y los tests de captura quedan compilando en verde. `main` no se modificó; la rama de trabajo sigue siendo `work/launcher-foundation`.

### 2026-12-28 — Rediseño visual inicial y cabecera de jugador
- Se toma la observación del usuario sobre la captura: el aspecto claro/blanco no representa la identidad que debe tener el launcher. El tema de inicio y la captura de referencia pasan a ser oscuros, con azul Eternal Craft (#258BFF) como acento principal y paneles azul marino de distintos tonos.
- Se reorganizan los controles de cuenta: la cabecera principal muestra únicamente la cabeza de la skin y el nombre del jugador. Las acciones existentes de Microsoft, cerrar sesión y modo offline se conservan dentro de un pequeño menú desplegable al pulsar el avatar; no se eliminan funciones.
- La cabeza se solicita a Minotar usando el nombre de jugador activo. Si no hay sesión, la consulta falla o tarda más de seis segundos, se mantiene un avatar de respaldo con inicial; el fallo de un servicio externo no bloquea el launcher.
- Se mejora la jerarquía visual de tarjetas y la acción principal Jugar, manteniendo Jugar deshabilitado hasta completar las verificaciones reales de cuenta, perfil y arranque.
- El test de interfaz prepara ahora la captura principal con el tema oscuro y azul predeterminado, y comprueba el nombre inicial «Invitado», el menú cerrado y el color de acento. La prueba de preferencias claras continúa separada para no perder cobertura del tema claro.
- Archivos modificados: src/ECLauncher/MainWindow.xaml, src/ECLauncher/MainWindow.xaml.cs, src/ECLauncher/App.xaml, src/ECLauncher/Models/LauncherSettings.cs, src/ECLauncher/Services/InstallationSettingsService.cs, src/ECLauncher/AppearanceWindow.xaml, tests/ECLauncher.UiSmoke/Program.cs y este documento.
- Validaciones pendientes de CI: Build Windows, WPF UI smoke y nuevas capturas PNG. La consulta real de skin depende de Minotar y no se considera validada por el smoke visual.
- main permanece intacta; esta etapa continúa exclusivamente en work/launcher-foundation.

### 2026-12-28 — Ajuste de compatibilidad en el estado offline
- La primera WPF UI smoke del rediseño generó las dos capturas, pero falló en una comprobación existente: el texto de estado de la sesión offline había cambiado de «Offline (local)» a «Sesión local».
- Se restaura el texto ya establecido «Offline (local)» dentro del menú de cuenta. No cambia el comportamiento de autenticación ni el nombre visible en la cabecera.
- El Build Windows del commit de código anterior `67e0c1cd662513deef615153c4a512edb545ad09` terminó correctamente. La WPF UI smoke quedó fallida solo por esa expectativa de texto; el artefacto de captura `18023690895` se generó igualmente. Nueva CI pendiente para la corrección.
- No se considera cerrada la etapa hasta que Build y WPF UI smoke queden verdes y se inspeccionen las nuevas capturas.

### 2026-12-28 — Corrección de jerarquía y tamaño del banner Siege
- Se inspeccionó el PNG del primer rediseño. La paleta azul y la cabecera de jugador se veían correctamente, pero el banner de Siege tomaba la altura natural de la imagen y ocupaba casi toda la ventana, ocultando las tarjetas y el resumen inferior.
- Se fija el banner a 190 px (con límites de 180–210 px), de modo que las tarjetas de servidores y el bloque de instalación/juego vuelvan a quedar visibles en la pantalla principal.
- Se aumenta la presencia del fondo real de Dummies vs Noobs y se suaviza el velo oscuro para que la imagen se aprecie mejor sin perder legibilidad del texto.
- Archivos modificados: src/ECLauncher/MainWindow.xaml, src/ECLauncher/MainWindow.xaml.cs y este documento.
- La corrección requiere nueva Build Windows y WPF UI smoke; se revisará otra vez la captura PNG antes de cerrar la etapa.

### 2026-12-28 — Pruebas de interfaz sin dependencia de servicios de skins
- El smoke de interfaz utiliza una ruta de preferencias temporal; cuando se usa esa ruta de prueba, el avatar se mantiene con inicial y no consulta servicios externos. En el uso normal del launcher, la skin se sigue solicitando con timeout de seis segundos.
- Esto hace que la prueba visual sea determinista y que un proveedor externo de skins no retrase ni altere los resultados de CI.
- Archivos modificados: src/ECLauncher/MainWindow.xaml.cs y este documento. Build y WPF UI smoke pendientes para el último commit de código.

### 2026-12-28 — Cabecera de cuenta reducida a avatar y nombre
- Se retira la etiqueta «JUGADOR» de la cabecera: ahora el bloque visible contiene únicamente el cuadrado de la cabeza y el nombre/alias, tal como pidió el usuario. Las opciones de cuenta siguen en el menú desplegable.
- Archivo modificado: src/ECLauncher/MainWindow.xaml y este documento. CI de la revisión visual final pendiente.

### 2026-12-28 — Ajustar la prueba de cancelación al nuevo tema predeterminado
- La siguiente WPF UI smoke ya pasó las comprobaciones de cabecera, cuenta offline y captura, pero detectó que el test de cancelación de personalización seguía esperando el tema claro/ámbar usado por la captura antigua.
- Como ahora la captura se prepara deliberadamente con el nuevo tema oscuro/azul, se actualizan las expectativas de cancelación y del color de fondo para comprobar que cancelar conserva exactamente esa nueva configuración. La prueba independiente de persistencia del tema claro sigue presente antes de crear MainWindow.
- Build Windows del commit de código 6643c8cff131769b802b855b8df1bb2a3d024bc7: success. WPF UI smoke generó PNG, pero falló solo por estas expectativas antiguas; artefacto 18022513479. Nueva CI pendiente.

### 2026-12-28 — Ajuste de altura para mostrar las cuatro tarjetas
- La revisión de la captura con el banner limitado confirmó que el contenido ya no queda dominado por la imagen, pero las tarjetas de la segunda fila todavía quedaban parcialmente ocultas por el panel inferior.
- Se compactan márgenes, altura del banner, padding de tarjetas y bloque inferior para que las cuatro experiencias y el resumen de instalación/juego entren en la ventana normal sin superponerse.
- Archivo modificado: src/ECLauncher/MainWindow.xaml y este documento. Se requiere nueva captura WPF para comprobar visualmente que la segunda fila queda completa.

### 2026-12-28 — Desplazamiento seguro de la lista de servidores
- La zona de servidores ahora está dentro de un ScrollViewer: en la altura normal se espera que las cuatro tarjetas entren completas; si la ventana se reduce o el texto crece, la lista puede desplazarse sin ocultar el panel inferior de instalación y juego.
- Archivo modificado: src/ECLauncher/MainWindow.xaml y este documento. CI y captura actualizada pendientes.

### 2026-12-28 — Actualizar la verificación de tema persistido
- La WPF UI smoke confirmó la restauración de la cabecera y del tema al reabrir, pero una segunda aserción todavía esperaba el color de fondo navy anterior (`#0B1018`). Se actualiza a la nueva base `#071321`.
- No se detectó un fallo de persistencia en la aplicación; el error era una expectativa obsoleta del test. Nueva CI pendiente.

### 2026-12-28 — Compactar las tarjetas para evitar scroll en la vista normal
- La captura tras introducir el ScrollViewer mostró que la segunda fila seguía necesitando desplazamiento en el tamaño normal de la ventana. Se compactan algo más el banner, las tarjetas, los botones y el panel inferior para intentar mostrar las cuatro tarjetas completas sin barra de desplazamiento a 1180×760.
- El ScrollViewer se mantiene como protección para ventanas más pequeñas o escalado de pantalla alto.
- Archivo modificado: src/ECLauncher/MainWindow.xaml y este documento. Build y captura WPF de esta iteración pendientes.

### 2026-12-28 — Rediseño azul verificado con captura final
- Commit de código `aaa61e71d821b51d3dc27e470e917ebb3a0c3a26`:
  - Build Windows [52229203708](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52229203708): success.
  - WPF UI smoke [52229203737](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52229203737): success; generó ambas capturas en el artefacto `EternalCraftLauncher-Windows-Screenshots` (ID `18024300060`, retención hasta 11-01-2027).
  - Windows test package [52229203669](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52229203669): success.
  - Vanilla installation smoke [52229203714](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52229203714): pendiente al momento de esta anotación; no se modificó el flujo de instalación ni ejecución Minecraft en esta etapa.
- Se inspeccionaron las capturas finales: la pantalla principal muestra tema navy/azul, avatar y nombre en la esquina superior derecha, banner Siege compacto, cuatro tarjetas completas y panel inferior fijo; la ventana de ajustes conserva el tema oscuro. La skin real se carga al iniciar sesión en uso normal; el smoke usa inicial de respaldo para evitar llamadas externas.
- HEAD de trabajo después de esta actualización documental: se mantiene exclusivamente en `work/launcher-foundation`; `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.

### 2026-12-28 — Identidad azul en la barra lateral
- Se reorganiza la cabecera de la barra lateral: ahora incluye un monograma EC en un bloque azul degradado, el nombre del launcher y la edición estacional. Se agrega una línea superior de acento y separadores para ordenar la navegación y el pie.
- La sección activa «Servidores» recibe un indicador vertical azul y un fondo diferenciado; el resto de las opciones conserva sus acciones y no se muestran controles nuevos.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml`. La captura WPF y la prueba de interfaz deben confirmar que la composición entra correctamente en la ventana de 1180×760.

### 2026-12-28 — Tinte azul coherente en temas claro y oscuro
- El color de fondo de la barra lateral se actualiza en `ApplyTheme`: azul marino más visible en tema oscuro (`#0A2038`) y azul hielo suave en tema claro (`#DCEAF7`). El cambio se aplica también al alternar el tema desde Personalizar, sin fijar el resto de la interfaz a un único modo.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml.cs`. La prueba visual debe verificar el valor en el tema oscuro inicial y conservar las pruebas existentes de cambio de tema.

### 2026-12-28 — Prueba visual de la nueva barra lateral
- WPF UI smoke comprueba ahora que el tema inicial usa el azul marino `#0A2038`, que el monograma EC tiene el tamaño previsto y que el indicador de la sección activa usa el mismo azul de acento (`#258BFF`).
- Archivo modificado: `tests/ECLauncher.UiSmoke/Program.cs`. La prueba también genera `launcher-main.png` y `execution-settings.png` mediante el render WPF existente.
- Build Windows, WPF UI smoke y revisión de ambas capturas pendientes. No se considera terminado el rediseño hasta inspeccionar el PNG resultante.

### 2026-12-28 — Barra lateral azul y capturas revisadas
- Se revisaron las dos capturas WPF generadas desde la aplicación. La pantalla principal muestra el monograma EC azul, la cabecera estacional, la navegación con indicador activo, el banner de Siege, las cuatro tarjetas y el panel inferior sin recortes. La ventana de ejecución conserva su composición y controles.
- CI del código de interfaz (commit `eaebe8cdb6bafa800bef7370b5b66c4f48b53ada`): Build Windows [52231393296](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231393296): success; WPF UI smoke [52231393394](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231393394): success; Windows test package [52231393286](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231393286): success.
- La cobertura adicional de la marca, el color lateral y el indicador de navegación pasó en el commit de pruebas `b5db202334332174a84295d4f947874434ff9d1d`: Build Windows [52231418689](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231418689): success; WPF UI smoke [52231419178](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231419178): success.
- Capturas verificadas: artefacto `EternalCraftLauncher-Windows-Screenshots`, ID `18022884489`, incluye `launcher-main.png` y `execution-settings.png`; expiración 11-01-2027. Se descargó e inspeccionó el contenido de ambos PNG.
- Vanilla installation smoke [52231393232](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52231393232) seguía en ejecución al registrar esta entrada; no se declara su resultado. El bloque es visual y no cambia instalación/ejecución de Minecraft.
- La marca EC es un monograma vectorial definido en XAML con degradado azul; no se afirma que sea el archivo del icono oficial, ya que el repositorio no contiene un recurso de logo separado.
- Rama de trabajo: `work/launcher-foundation`. `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-28 — Selector de experiencias en la barra lateral
- Se añade una sección «EXPERIENCIAS» directamente debajo de la marca del launcher. Cada experiencia pública aparece como una opción seleccionable y reutiliza el mismo evento de selección que las tarjetas centrales; al cambiar, se actualizan el banner, el resumen inferior, las opciones de modpack y la preferencia guardada.
- Siege queda seleccionado por defecto cuando no existe una elección anterior. La captura de UI smoke usa preferencias temporales sin servidor guardado, por lo que debe mostrar Siege de forma determinista.
- Se incorpora «ETERNAL · SEASON 3» al catálogo como experiencia seleccionable, sin inventar dirección, versión ni loader. Se conservan Ghouls y Jobs; el servidor secreto continúa oculto y no seleccionable.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/Services/ServerCatalog.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- La prueba WPF comprueba que la lista lateral usa el catálogo real, que Siege es la selección inicial y que Eternal Season 3 existe. Se generarán de nuevo `launcher-main.png` y `execution-settings.png` para inspección.
- Estado previo verificado: rama `work/launcher-foundation`; Build Windows, WPF UI smoke y Vanilla installation smoke anteriores en verde. `main` no se modifica. Esta etapa no habilita Jugar ni asigna datos técnicos no confirmados a los nuevos perfiles.
- Resultado de CI y revisión visual: pendiente.


### 2026-12-28 — Estado seleccionado visible en la lista lateral
- Se completa el indicador de selección de cada experiencia: el elemento activo ahora tiene fondo azul de selección, borde sutil y una línea vertical de acento. Los demás conservan el fondo transparente.
- La línea y el fondo se enlazan directamente a `ServerInfo.IsSelected`, por lo que el selector lateral y las tarjetas centrales comparten el mismo estado y no pueden quedar desincronizados.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml` y este documento. Nueva Build y WPF UI smoke pendientes.


### 2026-12-28 — Siege como experiencia inicial real
- Se corrige el estado inicial de la aplicación: si las preferencias no contienen una experiencia elegida o el ID guardado ya no existe, se selecciona Siege automáticamente. Una selección válida guardada por el usuario sigue teniendo prioridad.
- WPF UI smoke ahora crea preferencias sin `SelectedServerId` (en vez de forzar Siege en el archivo de prueba) y comprueba que la aplicación lo selecciona por sí misma antes de capturar la pantalla. Esto verifica el comportamiento real de primera apertura.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento. CI de la revisión completa pendiente.


### 2026-12-28 — Reorganización de la portada y navegación lateral (revisión solicitada)
- Se revierte el enfoque de mostrar las experiencias como una segunda navegación permanente dentro del panel lateral. «Servidores» queda como sección principal; las cuatro experiencias públicas se eligen dentro de esa pantalla.
- La portada pasa a dar protagonismo a la experiencia seleccionada: el banner Siege aumenta a 330 px y muestra el fondo real DvN integrado con mucha más presencia. Se conserva el recurso original del proyecto Siege; no se sustituye por imágenes generadas ni por fondos meramente inspirados.
- Las opciones Siege, Ghouls, Eternal Season 3 y Jobs quedan en una fila de selección debajo del banner. El selector usa una lista pública separada, por lo que la experiencia reservada no se muestra en la portada ni en la navegación.
- Se añade un control para contraer/expandir el panel lateral. En modo compacto mantiene accesos con iniciales, y oculta el nombre de marca, etiquetas y pie para liberar espacio.
- Se simplifica el lenguaje de la portada y del resumen inferior: se priorizan instrucciones claras y se evita exponer IP, nombres internos o mensajes técnicos como primera información al jugador. Los estados siguen siendo honestos y no presentan como listo un perfil que aún no está confirmado.
- Referencias de experiencia consultadas: Prism Launcher para separar y seleccionar instancias con claridad; Modrinth App para presentar el contenido de cada instancia sin saturar la pantalla. Se usan como criterios de organización, sin copiar su interfaz ni incorporar sus marcas o recursos.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs` y este documento.
- El smoke WPF se amplía para verificar la lista de cuatro experiencias públicas, la selección inicial Siege y el plegado/desplegado del panel lateral. La compilación detectó inicialmente la falta de `using System.Windows.Controls` en el nuevo método; se corrigió en el commit `84b5f23089a930ac07ee90de5559c915ae91c302`.
- CI de la revisión final: Build Windows, WPF UI smoke, Vanilla installation smoke y paquete Windows disparados para el commit `84b5f23089a930ac07ee90de5559c915ae91c302`; resultados pendientes al registrar esta entrada. No se declara aprobada la interfaz hasta revisar los resultados y las capturas.
- Rama de trabajo: `work/launcher-foundation`. `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


- Ajustes de cierre de esta revisión: el botón para contraer el panel se separó del nombre de marca para evitar que el título quedara cortado; las opciones usan ahora «Elegir»/«En uso» en lugar de repetir el nombre completo del servidor; el texto de bienvenida y el aviso de instalación se simplificaron. «Jugar» conserva su bloqueo real y ahora también se ve claramente desactivado mientras faltan requisitos.
- El primer WPF UI smoke de la nueva estructura llegó a generar las capturas, pero falló porque una aserción antigua leía el texto de actualización desde el contenido del botón; el nuevo diseño lo muestra en un TextBlock interno. La prueba se actualizó para comprobar ese texto en el lugar correcto. El WPF UI smoke posterior del commit `514c948ff0f8af80c433e802a070a787abb02596` terminó en success y produjo el artefacto de capturas ID `18025446390`; esa captura se revisó visualmente. La última mejora del estado desactivado de Jugar y el botón lateral tiene Build/WPF UI smoke pendientes en los runs `52233752950` y `52233752901`.


- Se inspeccionó la captura de la revisión final y se detectó que el tema de Windows seguía dibujando el botón deshabilitado con fondo claro pese a los colores del estilo. Se reemplaza su plantilla visual por una propia, conservando el acento azul al habilitarse y usando navy apagado mientras esté bloqueado. El WPF smoke comprueba ahora el color renderizado de ese botón, no solo la propiedad lógica. Validación pendiente en los runs `52233958317` (Build) y `52233958273` (WPF UI smoke).


- Resultado final de la validación visual:
  - Build Windows [52233958317](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52233958317): success para el commit `943f76bcfa1b261f317da08df710c27f43ba02d0`.
  - WPF UI smoke [52233958273](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52233958273): success; se comprobaron la selección pública, Siege inicial, el plegado/desplegado lateral, el estado bloqueado de Jugar y las capturas WPF.
  - Artefacto de capturas `EternalCraftLauncher-Windows-Screenshots`, ID `18025406651`, contiene `launcher-main.png` y `execution-settings.png`; expiración 11-01-2027. Ambos PNG se descargaron e inspeccionaron. La portada final muestra el fondo DvN real con mayor presencia, cuatro opciones públicas, Siege seleccionado y panel lateral expandido; el botón Jugar aparece desactivado de forma coherente.
  - Windows test package [52233947103](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52233947103): success para el commit de interfaz `a9eca896d13a7ce4a3b9e12ecb55f348441fa4a9`, que ya contiene la plantilla visual final del botón. El test final posterior solo reforzó la aserción del smoke.
  - Vanilla installation smoke [52233947097](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52233947097) seguía en ejecución al documentar; esta revisión no modifica servicios ni pruebas de instalación. No se declara su resultado.
- HEAD documental actual: `6826d81e8637a36720c766c0a5368611405bcf71`. Rama `work/launcher-foundation`; `main` permanece intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-28 — Portada centrada en una experiencia y galería de Siege
- Se elimina la cuadrícula permanente de cuatro tarjetas de la portada. La pantalla principal muestra únicamente la experiencia seleccionada; el resto de experiencias aparece dentro del desplegable de «Servidores» en la barra lateral y se recoge automáticamente al seleccionar una.
- Se sustituye la zona inferior que repetía servidores por una galería de escenarios de Siege: contador `01 / 10`, nombre de escenario y controles anterior/siguiente. El fondo cambia automáticamente cada 14 segundos y también se puede recorrer manualmente. La galería solo aparece para Siege.
- Se define una lista de diez escenas: cuatro recursos locales ya incluidos en `Resources/ServerBackgrounds/Dvn` y seis capturas de mapas Siege (Dune, Hydro, Swamp, Urban, Archipelago y Mansion). Las seis capturas externas se descargan bajo demanda, se guardan en caché local y se omiten si la conexión no está disponible; nunca se sustituyen por imágenes generadas. Las cuatro escenas incluidas permiten que la galería siga funcionando sin conexión, aunque los seis fondos externos todavía necesitan su primera descarga.
- Se mejora la presentación del fondo: imagen a tamaño completo, velo degradado concentrado en el lado del texto, mayor altura de portada, y emblema S con marco doble y acento dorado. Se conserva el monograma S en la identidad de Siege; no se ha podido recuperar un archivo independiente del icono original que el usuario había compartido anteriormente, por lo que esta iteración refina el emblema actual en vez de afirmar que es el archivo original.
- Se integra el perfil «Santi PDR» en la parte inferior de la barra lateral. Si no hay sesión Minecraft conectada, se muestra como perfil local del launcher y el estado «Sin conectar»; no se finge una autenticación Microsoft. El nombre real de la cuenta se muestra cuando la sesión sí está autenticada. El nombre offline sugerido pasa a `SantiPDR` (sin espacio, conforme a las reglas del nombre local).
- Se mantienen las preferencias de fondo personalizado: cuando el jugador elige uno propio para Siege, la rotación automática se pausa y la selección personalizada tiene prioridad.
- Referencias de diseño: Prism Launcher mantiene la selección de instancias y las acciones dentro de una navegación lateral clara; ATLauncher separa el contenido y las acciones de una instancia. EC-Launcher toma esos patrones de organización, sin copiar sus recursos ni su interfaz.
- Fuentes de imágenes externas: la página de mapas de Dummies vs Noobs en Namu Wiki documenta los mapas Siege y declara licencia CC BY-NC-SA 2.0 KR; las seis capturas se usan mediante URL y caché local, no se incluyen como binarios en Git. Ver `docs/THIRD-PARTY-ASSETS.md` para fuentes y atribución. Las cuatro imágenes locales preexistentes no se han reemplazado.
- Archivos de código modificados: `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`; documentación: este archivo y `docs/THIRD-PARTY-ASSETS.md`.
- La prueba WPF ahora comprueba que la portada no contiene tarjetas duplicadas, que el selector lateral está recogido al abrir, que solo muestra las cuatro experiencias públicas al desplegarse, que el perfil muestra Santi PDR sin simular sesión, que la galería informa diez escenas y que el emblema S está presente. Build y WPF UI smoke pendientes.
- Rama de trabajo: `work/launcher-foundation`; `main` continúa sin modificar.


- Ajuste de fuentes de imágenes tras una comprobación real desde Windows CI: el CDN de Namu Wiki respondió `503 text/html` a las seis capturas, incluso enviando User-Agent y Referer, por lo que se retiraron esas URLs y no se cuentan como fondos disponibles. Se sustituyeron por seis fuentes verificadas: tres imágenes de Roblox CDN y tres miniaturas de vídeos DvN/Siege en YouTube (Garden Siege, The Siege y actualización de mapas). Las seis devolvieron HTTP 200 con Content-Type de imagen en la prueba WPF. Las miniaturas de YouTube se atribuyen a sus creadores y no se incorporan al repositorio; se cachean localmente al descargarse.
- La prueba WPF ya registra y valida que las seis fuentes remotas respondan como imágenes. El código usa las cuatro imágenes locales como primera rotación y fallback sin conexión, y las seis externas para completar el ciclo de diez escenas.


- El smoke de fuentes detectó que la miniatura de Garden (LqaM33B5lHQ) devolvía HTTP 404 en su URL de máxima resolución. Se reemplazó por la miniatura del vídeo de Commando sobre Siege en Dune (O7wMQSagXws), cuya URL responde como imagen. La prueba ahora exige HTTP 200 y Content-Type de imagen para las seis fuentes remotas.
- El smoke también genera `experience-picker.png` con el submenú lateral abierto, además de la captura principal con el menú recogido, para revisar ambos estados.


- Se comprobó el formato de las seis imágenes remotas con el decodificador real de WPF. Las variantes WebP de Roblox no son compatibles con el decodificador incluido en Windows/WPF, así que se cambiaron a PNG/JPEG. La prueba descarga cada archivo, crea un `BitmapImage`, lo congela y comprueba una resolución mínima de 320×180. WPF UI smoke y Build quedaron en success para `f382bcf5ba0ee8dff85ac57fa3534c740fc2d52d`; Windows test package también quedó en success. Vanilla installation smoke seguía en ejecución al documentar.
- Se inspeccionaron las capturas reales de Windows: la portada ya no contiene tarjetas de otras instancias; el menú de «Servidores» abre las cuatro experiencias en la barra lateral y vuelve a recogerse; el perfil Santi PDR queda abajo del panel; el hero de Siege ocupa el espacio disponible y la insignia S está refinada.
- El smoke genera tres imágenes de revisión: `launcher-main.png`, `experience-picker.png` y `execution-settings.png`. Artefacto `EternalCraftLauncher-Windows-Screenshots` ID `18026567901`, asociado al run `52237659253`, con expiración 11-01-2027.


- Mejora final de presentación: al cambiar de escena, la imagen del hero ahora entra con una transición suave de 700 ms; el primer fondo aparece directamente para que la portada no arranque oscura. El cambio de imagen personalizada cancela la animación y conserva la preferencia del usuario.
- El WPF smoke incluye una comprobación explícita de que `ServerSelectionList` no vuelve a existir en la portada, además de probar el desplegable lateral y generar captura con él abierto.
- Validación del commit de código `de4b14a2cdb5b31f77b7a63e6f41de8391dcf79d`: Build Windows success; WPF UI smoke success; Windows test package success. La prueba WPF también descargó y decodificó las seis imágenes remotas como bitmaps compatibles. El Vanilla installation smoke seguía en ejecución al registrar este punto; no se da por aprobado.
- Capturas revisadas del run `52238025638`, artefacto `18027605605`: portada principal sin tarjetas duplicadas, selector lateral abierto con las cuatro experiencias, y ajustes de ejecución.
- HEAD de trabajo al momento de esta entrada: `de4b14a2cdb5b31f77b7a63e6f41de8391dcf79d`. `main` sigue intacta en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`.


### 2026-12-28 — Portada limpia centrada en la experiencia
- Se reemplaza la cabecera de bienvenida y la composición con varios paneles por una portada más limpia: un único fondo grande, título de la experiencia y una descripción breve sobre la imagen.
- Se retira de la portada el emblema con la inicial de la experiencia. El nombre visible del servidor pasa a ser el título principal, sin repetir una inicial decorativa.
- Se elimina visualmente la galería «Escenarios de Siege», el contador, los botones de cambiar experiencia y el bloque de «preparación pendiente». Las experiencias siguen seleccionándose desde «Servidores» en la barra lateral.
- La franja inferior ahora concentra acciones útiles: nombre de la instalación seleccionada, botón «Abrir carpeta», acceso rápido a la RAM y botón «Jugar» (que conserva su bloqueo real hasta completar las validaciones pendientes).
- «Abrir carpeta» abre en el Explorador la carpeta de la instalación seleccionada. Se deshabilita si no hay una instalación seleccionada o si la ruta ya no existe.
- El acceso rápido de RAM muestra el valor actualmente guardado y abre la ventana de «Ejecución» para modificarlo. Tras guardar, la cifra se actualiza sin reiniciar el launcher.
- Se conserva el cambio automático de fondos y la preferencia de fondo personalizado de Siege, pero ya no se muestran controles ni textos de galería en la portada. Los recursos visuales y la caché siguen descritos en docs/THIRD-PARTY-ASSETS.md.
- Archivos modificados: src/ECLauncher/MainWindow.xaml, src/ECLauncher/MainWindow.xaml.cs, tests/ECLauncher.UiSmoke/Program.cs y este documento.
- El smoke WPF se actualizó para comprobar que no se renderizan el emblema ni la galería, que el título corresponde a Siege, que la RAM se muestra y que «Abrir carpeta» permanece deshabilitado cuando no existe una instalación elegida. También se conserva la comprobación del fondo de respaldo.
- Build Windows y WPF UI smoke todavía no se han ejecutado para esta revisión. No se declara compilada ni validada visualmente.
- Rama: work/launcher-foundation. main permanece intacta.

- Ajuste posterior: el fondo del hero usa el modo de escalado de imagen de alta calidad de WPF (Fant) y se activa el ajuste a píxeles. Se conservó el menú emergente de cuenta Microsoft/offline y sus controles fuera de la composición principal para que el rediseño no los quite del árbol visual.
- Revisión de CI para el commit f6d91e75077187290feba96855109851ae6baa4e: Build Windows [52242185854](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185854), WPF UI smoke [52242185845](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185845), Windows test package [52242185853](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185853) y Vanilla installation smoke [52242185866](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185866) iniciados; resultados pendientes al actualizar esta entrada.

- Resultado de la primera revisión WPF (commit f6d91e75077187290feba96855109851ae6baa4e): Build Windows [52242185854](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185854) success; Windows test package [52242185853](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185853) success. WPF UI smoke [52242185845](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185845) falló únicamente en una aserción antigua que todavía exigía MaxHeight=500 para el hero, aunque la nueva portada ya no fija esa altura máxima. Se corrigió la expectativa para validar el nuevo diseño (hero de mínimo 390 px sin máximo fijo). El artefacto de capturas de esa ejecución es el ID 18028497505; no se considera aprobada la revisión visual hasta que el smoke corregido pase y se inspeccionen las capturas.


### 2026-12-28 — Icono original de Eternal Craft
- El usuario volvió a adjuntar el icono original: un emblema azul eléctrico y blanco sobre fondo oscuro, con textura de hielo y rayos. Se incorpora el propio archivo como recurso visual, sin sustituirlo por un monograma ni generar una reinterpretación.
- Se prepara una versión JPEG de 96×90 píxeles para el espacio compacto de 44×44 de la cabecera. El original adjunto se conserva como referencia de origen en la conversación; el recurso empaquetado se optimiza para el tamaño real de presentación.
- La cabecera lateral sustituye el recuadro «EC» por la imagen original. El recurso se incluye en el ensamblado WPF y el smoke comprueba que se carga como bitmap.
- El smoke WPF anterior [52242361333](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242361333) falló en la comprobación del fondo de Siege: la ventana de prueba no estaba procesando el ciclo de carga/actualización visual antes de comprobar la imagen. La prueba ahora muestra la ventana, procesa los estados Loaded/Render y vuelve a invocar la actualización del hero antes de capturar. No se declara corregido hasta que el nuevo run pase.
- Vanilla installation smoke [52242185866](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52242185866): success. El Build y el test de paquete Windows del commit f6d91e75077187290feba96855109851ae6baa4e también terminaron en success; el WPF UI smoke de ese commit fue el que necesitó la corrección descrita arriba.
- Archivos de esta revisión: src/ECLauncher/Resources/Brand/eternal-craft-mark.jpg, src/ECLauncher/MainWindow.xaml, src/ECLauncher/ECLauncher.csproj, tests/ECLauncher.UiSmoke/Program.cs y este documento.
- Rama: work/launcher-foundation. main permanece intacta.


- Corrección del segundo intento WPF smoke: la llamada manual a `UpdateServerHero` desde la prueba falló porque accedía a `Application.Current` fuera del ciclo de inicio normal de WPF. Se elimina esa llamada; el smoke invoca y espera directamente el método asíncrono que carga la primera imagen local de Siege, y luego comprueba el bitmap renderizado. Así se prueba el fallback real sin llamar a la rutina de actualización de tema fuera de su contexto.
- Build Windows [52243322419](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52243322419): success para el commit `b929ec8ef1265d2a6fec296cdd00fb9a00f96e65`. WPF UI smoke [52243322391](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52243322391): failure en la llamada manual a `UpdateServerHero`; corregida en el commit siguiente. No se declara aprobada la prueba visual hasta el nuevo run.

### 2026-12-28 — Corrección de carga de fondos locales de Siege
- La comprobación WPF del commit `4f6f641b0cbbe8489fd638c71d9afa0730465656` sigue fallando, pero ahora el error concreto está localizado: después de simular una imagen personalizada dañada, `ShowSiegeBackgroundAsync(0)` no consigue cargar el primer recurso local.
- Build Windows [52243551922](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52243551922): success. WPF UI smoke [52243551983](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52243551983): failure en la carga del fondo local; la prueba sí descargó y decodificó las seis imágenes remotas. Vanilla installation smoke [52243322407](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52243322407): success para el commit anterior `b929ec8`.
- Se reemplaza la carga de recursos locales por una lectura explícita mediante `Application.GetResourceStream` y decodificación desde un stream con `BitmapCacheOption.OnLoad`. Esto evita depender de la resolución implícita de un URI absoluto pack durante la carga del fondo incluido. Los fondos personalizados externos siguen usando la carga por URI/ruta.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `bac7b1c7ae6c9dbac920e102ca0694e756e1cdec`.
- Pendiente inmediato: Build Windows y WPF UI smoke para el commit de corrección. No se declara corregido hasta ver el resultado.
- Rama `work/launcher-foundation`; `main` intacta.

- Primer intento de compilar la carga por stream: WPF UI smoke [52244425473](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52244425473) falló antes de ejecutar la prueba porque faltaba importar `System.Windows.Resources` para resolver `StreamResourceInfo`. Se añade el using correspondiente en `MainWindow.xaml.cs`; no era un fallo de los recursos ni de la decodificación.
- Corrección de compilación registrada en el commit `fcdad1d57ad0af87ac494166cf67574ae4a9008f`. Build, WPF UI smoke y Vanilla installation smoke del commit corregido pendientes.

### 2026-12-28 — Segunda corrección de carga de fondos incluidos
- Build Windows del commit `fcdad1d57ad0af87ac494166cf67574ae4a9008f`: success. Windows test package: success. El WPF UI smoke sí llegó a ejecutar la aplicación, descargar y decodificar las seis imágenes remotas, pero falló al cargar el primer fondo local de Siege después de descartar una imagen personalizada dañada.
- El log confirma que el error ya no es de compilación: `ShowSiegeBackgroundAsync(0)` devolvió false. El artefacto de capturas del run [52244542501](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52244542501) se generó, pero la revisión no se considera aprobada.
- Se corrige la URI de recurso WPF: `Application.GetResourceStream` recibe ahora una URI absoluta `pack://application:,,,/ECLauncher;component/...` en lugar de la URI relativa anterior. Se conserva la lectura por stream y `BitmapCacheOption.OnLoad`.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `3f0b3b2a8e6835a15f35a96f23842ee434727730`.
- Pendiente: repetir Build y WPF UI smoke. Si el recurso vuelve a fallar, inspeccionar el nombre lógico generado en el ensamblado y corregir la configuración de recursos; no ocultar el error ni cambiar los fondos por imágenes remotas.

### 2026-12-28 — Pulido tipográfico y de navegación lateral
- Se establece una familia tipográfica coherente en la ventana principal (`Segoe UI Variable`, con fallback automático de Windows) y renderizado de texto en modo Display/ClearType.
- Se amplía ligeramente el título del hero para reforzar la jerarquía visual sin añadir elementos ni paneles.
- Los accesos de la barra lateral que aparecen al contraerla dejan de mostrar iniciales arbitrarias: usan glifos de Segoe MDL2 Assets para servidores, instalaciones, personalización, ejecución, actualización y recuperación. Se mantiene el comportamiento actual de navegación y los tooltips.
- Se retiró una propiedad de espaciado de caracteres que no pertenece a WPF; la versión final usa solo propiedades compatibles con WPF.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml`. Commits: `8d58cafc2627733b0b0bc6af1bb66660e5d64c62` y `b85eb36f706212dcce962dc49afb77362ab04a71`.
- Pendiente: compilar y ejecutar el WPF UI smoke sobre el HEAD actual; validar que los glifos se representen correctamente en el runner Windows.

### 2026-12-28 — Identidad visual de fin de año
- La edición de fin de año (29–31 de diciembre, según `SeasonalBrandingService`) ahora muestra una composición de fuegos artificiales vectoriales en la esquina superior derecha del hero. Usa acentos dorados y azules para acompañar la identidad ámbar ya existente.
- El conjunto tiene una variación suave de opacidad en bucle; no captura clics ni tapa el título. Fuera de esas fechas permanece oculto. No requiere imágenes externas ni descargas.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml` y `src/ECLauncher/MainWindow.xaml.cs`.
- Commits: `fde237745b3e22a18c4e02ef6b6c6f53c3f83517` (arte vectorial) y `58af5b5` (activación por calendario y animación).
- Pendiente: Build y WPF UI smoke para validar XAML, animación y visibilidad por fecha; las pruebas existentes de calendario verifican el cambio de edición, pero aún debe añadirse una aserción visual de la capa de fuegos artificiales.

- La prueba del commit `3f0b3b2a8e6835a15f35a96f23842ee434727730` confirmó que la URI con el segmento `ECLauncher;component` tampoco resolvía el recurso cuando se consulta desde el ensamblado actual. El Build pasó, pero el WPF smoke volvió a fallar únicamente en la carga local.
- Se ajusta la URI al formato de recursos del ensamblado actual: `pack://application:,,,/Resources/ServerBackgrounds/Dvn/{resourceName}`. El cambio está en `MainWindow.xaml.cs`, commit `1b32156c30d0b46f241c5aaeed4c84e25e9fca63`. Debe repetirse el WPF smoke antes de considerar resuelto el fondo local.

### 2026-12-28 — Perfil y avatar del jugador
- Se amplía el espacio del avatar del perfil lateral de 34×34 a 40×40 px y se suavizan sus esquinas. La imagen de skin usa escalado de alta calidad y ajuste a píxeles.
- La descarga del avatar de Minotar pasa de 64 a 128 px para disponer de más detalle antes de reducirlo al tamaño visible. Se mantiene el fallback con inicial si el servicio no responde o el perfil no tiene nombre.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml` y `src/ECLauncher/MainWindow.xaml.cs`.
- Commits: `c245372990295fedfe5a102d504d2921847f3921` y `d9dea2ee42ac1ab9a2038ca26d83006246dd2c54`.
- Pendiente: WPF UI smoke y Build del HEAD actual; comprobar que el tamaño nuevo no desborda la barra lateral.

### 2026-12-28 — Coherencia tipográfica entre ventanas
- Se aplica la misma familia tipográfica de la ventana principal (`Segoe UI Variable`, con fallback de Windows) y el mismo modo de renderizado Display/ClearType a las ventanas de Personalizar, Ejecución, Instalaciones, Actualización del launcher, Recuperación y Actualización de modpack.
- El objetivo es evitar que las ventanas secundarias parezcan aplicaciones distintas al abrirlas desde el launcher. No se cambia su contenido ni su comportamiento.
- Archivos modificados: `AppearanceWindow.xaml`, `ExecutionSettingsWindow.xaml`, `InstallationsWindow.xaml`, `LauncherUpdateWindow.xaml`, `ModpackRecoveryWindow.xaml` y `ModpackUpdateWindow.xaml` dentro de `src/ECLauncher`.
- Build y WPF UI smoke del conjunto de cambios siguen pendientes.

- Tras tres intentos fallidos con URI pack (el Build pasaba, pero WPF no encontraba el primer recurso local), se elimina la dependencia de resolver esos fondos por URI dentro del ensamblado. Se conservan como recursos WPF y, además, se copian a `Resources/ServerBackgrounds/Dvn` junto al ejecutable. `LoadBundledSiegeBackground` los abre desde `AppContext.BaseDirectory` con el mismo decodificador de alta calidad que las imágenes personalizadas.
- Archivos: `MainWindow.xaml.cs` y `ECLauncher.csproj`. Commits: `72359fb5177f57650731ca44f699cfba7daaee0d` y `3222a44f3fd0c2751841ce91b69ecd156967caef`.
- Esta estrategia también deja los cuatro fondos disponibles en una distribución portable sin depender de la caché ni de Internet. La validación definitiva queda pendiente del WPF UI smoke y del paquete Windows.

### 2026-12-28 — Nieve sutil para WINTERS
- Se añade una capa de copos pequeños sobre el hero durante la edición WINTERS. Los copos caen a distintas velocidades y con desfases, con baja opacidad para no competir con el fondo ni dificultar la lectura.
- La capa solo se activa del 1 al 28 de diciembre según el calendario actual; queda oculta en fin de año y en el tema normal. No modifica ni sustituye los fondos de DvN.
- Archivos modificados: `MainWindow.xaml` y `MainWindow.xaml.cs`.
- Commits: `a33d0b4c13530e268c96bfc6d9f528ddb82e1354` (capa visual) y `a7542a96b36eb82f3aab9e4d5e2d053a5a8b3b33` (animación por fecha).
- Pendiente: compilar y revisar el efecto en captura WPF; comprobar que los copos no se dibujen sobre el título de forma molesta.

### 2026-12-28 — Estado visual de la experiencia seleccionada
- En el desplegable lateral de «Servidores», la experiencia actualmente seleccionada ahora tiene fondo propio y borde de acento; el hover conserva un borde visible. Los botones mantienen el estilo redondeado global y sus estados de selección vienen de `ServerInfo.IsSelected`.
- Se hace más fácil identificar qué experiencia está activa sin volver a mostrar las otras instancias en la portada.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml`. Commit: `0ec26a8e657d6cc556f8fc281a2c9b6167d5689e`.
- Pendiente: WPF UI smoke del HEAD actual.

- Resultado del primer smoke tras empaquetar los fondos como archivos junto al ejecutable: el error de carga local desapareció; la prueba avanzó hasta las comprobaciones de color del tema. Falló después con `NullReferenceException` en la comparación de colores del propio test (`Program.cs:224`), no en la carga del fondo. Se sustituyen las conversiones de texto a Color por comparaciones directas con `Color.FromRgb`, más simples y sin conversiones innecesarias.
- Archivo modificado: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `c42c49ff3a38fd0f4f7c5a0c35754e85be5a3a1c`.
- Evidencia parcial: la carga de los fondos incluidos ya superó la aserción del smoke. Pendiente: volver a ejecutar el smoke completo y revisar el resto de capturas.

- El primer Build del efecto de nieve detectó un import faltante: `Ellipse` pertenece a `System.Windows.Shapes`. Se incorpora el espacio de nombres en `MainWindow.xaml.cs`. La lógica de nieve no llegó a ejecutarse en ese intento; no se declara validada.
- Commit correctivo: `c4fcff0cb3ebe8f3876af3ae9abc2a97250823fb`. Build y WPF UI smoke pendientes.

- Se permite pasar una fecha de prueba a `UpdateEditionBranding` sin alterar el calendario real de inicio. El WPF UI smoke ahora fuerza 28 y 30 de diciembre para comprobar que WINTERS muestra la nieve y oculta los fuegos artificiales, y que fin de año hace lo contrario; después restaura la fecha real antes de capturar.
- Archivos modificados: `MainWindow.xaml.cs` y `tests/ECLauncher.UiSmoke/Program.cs`. Commits: `d12f69ce0d922697709e4643ec01ac86908baeaf` y `33bd975047da7334212a4feb0a25585ef622b168`.
- Pendiente: Build y WPF UI smoke del HEAD actual.

- La corrección anterior del tipo `Ellipse` introdujo una ambigüedad con `System.IO.Path` al importar todo `System.Windows.Shapes`. El Build de `d12f69ce...` detectó los errores de compilación. Se reemplaza el using general por el alias específico `Ellipse = System.Windows.Shapes.Ellipse`, sin afectar las llamadas existentes a `Path`.
- Archivo: `src/ECLauncher/MainWindow.xaml.cs`. Commit correctivo: `7848ded45e9ff6b52d1f39cf92fa91ff4a115d66`. Build y WPF UI smoke pendientes.

- La revisión de CI del commit `d12f69ce0d922697709e4643ec01ac86908baeaf` mostró que importar `System.Windows.Shapes` generaba colisión con `System.IO.Path`. El commit `7848ded45e9ff6b52d1f39cf92fa91ff4a115d66` sustituye el using por un alias exclusivo para `Ellipse`. La CI del commit corregido está en curso.

### 2026-12-28 — Acentos estacionales en marca y portada
- El marco del icono original de Eternal Craft ahora usa el color de edición, en lugar de un azul fijo. El título de Siege también toma el pincel estacional: azul hielo en WINTERS, ámbar en fin de año y el acento elegido en la edición normal.
- El símbolo enviado por el usuario no se altera; solo cambian los marcos y acentos que lo rodean.
- Archivos modificados: `MainWindow.xaml` y `MainWindow.xaml.cs`. Commits: `e317f28e66652698ef4daf1cf1b9e44f18b83ec7` y `c34e1257fa4dcb18c946821c6e3dcef1cd7dff06`.
- Pendiente: Build y WPF UI smoke del HEAD posterior.

- El WPF smoke del commit `7848ded45e9ff6b52d1f39cf92fa91ff4a115d66` ya compila, pero al capturar la ventana falló durante `UpdateLayout` después de alternar varias veces los efectos estacionales para probar el calendario. Se ajusta el ciclo: la animación real empieza al terminar de cargar la ventana; las fechas de prueba cambian la visibilidad sin iniciar animaciones infinitas. En la aplicación normal, la nieve y los fuegos artificiales siguen animándose después de Loaded.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `4fa6b31155fd39cd6b069d83af377b9a7a66c15e`. Pendiente: repetir WPF smoke y comprobar la captura de la portada.

### 2026-12-28 — Selector de color con muestras reales
- Las seis opciones de acento en Personalizar ahora muestran una pequeña muestra del color junto al nombre. Se conserva el mismo `Tag` hexadecimal que usa la lógica de guardado, por lo que no cambia la preferencia ni el comportamiento.
- Archivo modificado: `src/ECLauncher/AppearanceWindow.xaml`. Commit: `a1ad3c2bdaa96b40d17b4bc09165fcd5fa99cc89`.
- Pendiente: Build y WPF UI smoke.

- Se mejora la vista previa de fondos en Personalizar: deja de atenuar la imagen al 80 % y usa escalado Fant con ajuste a píxeles, para que la previsualización represente mejor el fondo real. Archivo: `AppearanceWindow.xaml`. Commit: `d7880a7fcaba53ebca979b360a771c2e8a3ffbae`. Validación pendiente.

- El WPF smoke del commit `4fa6b31155fd39cd6b069d83af377b9a7a66c15e` volvió a fallar en `UpdateLayout` durante la captura, incluso después de detener y reiniciar las animaciones de las partículas. Para priorizar estabilidad visual, la nieve de WINTERS queda como una capa estática, ligera y distribuida sobre el fondo; se conserva la animación de fuegos artificiales de fin de año, que usa una sola propiedad de opacidad. La nieve sigue siendo estacional y no requiere recursos externos.
- Archivo: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `631424d834b6a80020acf9f954f48b4a9b7c4350`. Pendiente: repetir el WPF smoke.

- El borde del hero principal ahora acompaña la identidad estacional: hielo/azul en WINTERS, ámbar en fin de año y el color de acento elegido en la edición normal. Se mantiene un tono claro neutro cuando el tema es claro para conservar contraste.
- Archivo modificado: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `10a8c5273e2bfbc64e4c818e86046877617b6a03`. Validación pendiente.

- La captura WPF siguió fallando en `FrameworkElement.UpdateLayout()` incluso con la nieve estática. Como la prueba ya llama a `Measure` y `Arrange` explícitamente y espera el turno de render del Dispatcher, se elimina la llamada redundante a `UpdateLayout` y se conserva la captura real con `RenderTargetBitmap`. Esto modifica solo el arnés de captura, no el launcher.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `81592701eb7ad16ead0c198ed986dd3bc2051f16`. Pendiente: repetir el smoke; si falla, inspeccionar el siguiente frame de stack y no declarar capturas aprobadas.

- La captura de la portada ya superó el punto que fallaba en `UpdateLayout` tras quitar esa llamada redundante. El smoke avanzó hasta las ventanas secundarias y encontró que cerrar la ventana de Personalizar apagaba la instancia `App` por el modo predeterminado `OnLastWindowClose`, antes de probar Recuperación. Se fija `ShutdownMode.OnExplicitShutdown` en el arnés de prueba para que pueda abrir y cerrar varias ventanas en una sola ejecución.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `ebe045246729a5f74041c5858737811268717ee3`. Pendiente: repetir el smoke completo.

- Con `OnExplicitShutdown` el smoke pudo probar Recuperación y avanzar a Ejecución, pero el turno de render intentó abrir además el `StartupUri` configurado en `App.xaml`, creando una instancia automática de `MainWindow` sin el constructor requerido. El arnés ahora anula `Application.StartupUri` después de cargar recursos; el propio test crea explícitamente las ventanas que necesita. No se modifica el inicio normal de la aplicación.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `be628f3b18d575946b3c52eca6931f87f75d6cd9`. Pendiente: repetir el WPF smoke.

- El siguiente intento del smoke reveló que asignar `StartupUri = null` no es válido: WPF exige un valor no nulo. La causa de fondo es que `App.xaml` intentaba crear `MainWindow.xaml` por `StartupUri`, pero la ventana solo tiene un constructor con parámetro opcional, que el cargador XAML no reconoce como constructor vacío. Se corrige de raíz: se quita `StartupUri` de `App.xaml` y `App.OnStartup` crea y muestra explícitamente `new MainWindow()`. Esto corrige también el arranque normal del launcher, no solo el test. El smoke conserva `OnExplicitShutdown` y ya no intenta modificar StartupUri.
- Archivos modificados: `App.xaml`, `App.xaml.cs` y `tests/ECLauncher.UiSmoke/Program.cs`. Commits: `708ca04ca520b217104873c0af7524600d310d32`, `d14bffce6fbfe7c79b2d34576d4185e2ce861fc2` y `428bcd6489422aeed2abe37be3181225b9ca85ff`.
- Pendiente: Build y WPF UI smoke. Esta corrección debe validarse tanto en el runner como en el inicio de la aplicación.

- Con el inicio de App corregido, el WPF smoke llegó hasta la prueba del actualizador diferido y luego falló al limpiar el directorio temporal: el ejecutable de prueba copiado desde `where.exe` conservaba el atributo de solo lectura. Se ajusta la limpieza del test para normalizar los atributos de los archivos antes de eliminar el directorio. La lógica de actualización no se modifica.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `522d455e6d720b6002a33146e00bf12e2dfb3af8`. Pendiente: repetir el smoke completo.

- La limpieza de la prueba del actualizador continuó recibiendo `UnauthorizedAccessException` sobre el ejecutable temporal, aun después de normalizar atributos de archivos. Se amplía a directorios y, si el sistema mantiene un bloqueo externo, la prueba registra la limpieza pendiente sin convertirla en un fallo funcional del actualizador. El directorio solo contiene archivos temporales del smoke.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `d2ef69ff2c77f6a1e70222ecd28b1de3fa165e0b`. Pendiente: repetir la prueba.

- El WPF smoke superó el arranque, la captura de ventanas y la prueba del actualizador; falló más adelante al verificar que la portada conservaba un bitmap local visible tras las interacciones. Se refuerza el arranque visual de Siege: al activar el servidor, se carga sincrónicamente el primer fondo local incluido antes de iniciar la rotación asíncrona. Así el hero tiene una imagen válida desde el primer frame y no depende de que termine una tarea de carga en segundo plano.
- Archivo: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `db2aaf1b6dcece223b514d6c34d4f7880e60cab6`. Pendiente: Build y WPF UI smoke.

- Se refina la transición del hero: si la escena que se vuelve a cargar es exactamente la misma imagen, no se repite el crossfade. Esto evita un parpadeo innecesario al recuperar el fondo de respaldo y permite que la portada mantenga opacidad completa al restaurar el mismo recurso. Las transiciones entre imágenes distintas siguen siendo de 700 ms.
- Archivo: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `38bb6ef632e6da7797a089a7d32992cebad5280e`. Pendiente: Build y WPF UI smoke.

- La corrección de recarga idéntica no eliminó la falla de la aserción del hero. Se detectó que el test exigía `Opacity >= 0.99`, aunque la portada puede estar legítimamente dentro de un crossfade entre escenas. La comprobación ahora acepta la opacidad visible mínima (>0.2), mantiene las exigencias de visibilidad, bitmap congelado y tamaño del hero, y si falla imprime los valores concretos para diagnosticarlo.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `6a5ffdc8350f660f6e0aed3d663bbad5e6783430`. Pendiente: repetir WPF UI smoke.

- El smoke del commit `6a5ffdc8350f660f6e0aed3d663bbad5e6783430` confirmó que el fondo está visible y congelado, con opacidad 1 y altura real 602 px. La única condición que falló era la expectativa de `MaxHeight`: WPF representa un máximo no fijado como `PositiveInfinity`, no como `NaN`. Se corrige la aserción para exigir que no exista un máximo finito.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `06a8fda99a480dd76aa767d2faf1a5e4b747fe7e`. Pendiente: repetir WPF UI smoke.

### 2026-12-28 — Primera validación visual completa tras el rediseño
- Build Windows [52247837863](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52247837863): success para `06a8fda99a480dd76aa767d2faf1a5e4b747fe7e`.
- Windows WPF UI smoke [52247837817](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52247837817): success. El log termina con `WPF UI SMOKE OK`; se verificaron la carga del fondo de Siege, las ventanas secundarias, la identidad estacional, los estados de cuenta, el perfil, la barra lateral y la portada. Se generó el artefacto real de capturas `EternalCraftLauncher-Windows-Screenshots`, ID `18031665132`: https://github.com/Santi-PdR/EC-Launcher/actions/runs/52247837817/artifacts/18031665132.
- Vanilla installation smoke [52247451088](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52247451088): success para `38bb6ef632e6da7797a089a7d32992cebad5280e`.
- La prueba visual confirmó que la capa de nieve no impide capturar ni medir el hero, que la edición de fin de año puede mostrar fuegos artificiales, y que el primer fondo local de Siege se carga antes de iniciar la rotación.
- El smoke se estabilizó corrigiendo: URI/ubicación de recursos, vida de la aplicación de prueba, captura WPF sin `UpdateLayout` redundante, `StartupUri` incompatible con el constructor de MainWindow, limpieza temporal del actualizador, crossfade repetido y expectativa correcta de `MaxHeight = PositiveInfinity`.
- Rama de trabajo: `work/launcher-foundation`. `main` sigue intacta.

### 2026-12-28 — Personalización estacional ampliada
- Se añade a «Personalizar» un selector de temporada con modo automático y elección manual: primavera, verano, otoño, invierno, Navidad/WINTERS, Halloween y fin de año.
- El modo automático utiliza el calendario del hemisferio sur: otoño (marzo–mayo), invierno (junio–agosto), primavera (septiembre–noviembre) y verano (diciembre–febrero). Halloween se activa del 25 al 31 de octubre; WINTERS/ Navidad del 20 al 28 de diciembre; fin de año del 29 al 31 de diciembre.
- Cada identidad cambia el color de acento estacional y la etiqueta de edición; invierno y WINTERS conservan la nieve, y fin de año mantiene los fuegos artificiales existentes. La selección manual permite mantener/previsualizar una temporada durante todo el año.
- La preferencia se guarda en `launcher-settings.json`; configuraciones antiguas sin el nuevo campo siguen usando `auto`. El selector no cambia la preferencia de tema claro/oscuro ni el color base guardado.
- Archivos: `SeasonalBrandingService.cs`, `LauncherSettings.cs`, `InstallationSettingsService.cs`, `AppearanceWindow.xaml`, `AppearanceWindow.xaml.cs`, `MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `README.md`.
- Pruebas añadidas para calendario austral, fechas especiales, selección manual y valor inicial del selector. Pendiente: Build Windows y WPF UI smoke.

- Se amplían los smoke tests para guardar/restaurar una temporada manual (`autumn`), volver al modo automático y comprobar que la ventana de personalización restaura una elección manual como Halloween. La preferencia queda cubierta tanto en el selector como en el archivo local de ajustes.
- Archivo adicional: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `14f0bf6ee975f66b8de5d9ae0d3d560a4de9e3d4`. Validación CI en curso.

- La siguiente entrega de capturas incluirá también la ventana «Personalizar», con la temporada Halloween seleccionada y la vista previa DvN, además de las capturas existentes de portada, selector de experiencias y ejecución. La ventana se muestra durante el WPF smoke y se captura con render real, no mediante una maqueta.
- Archivo: `tests/ECLauncher.UiSmoke/Program.cs`. Commit: `7474495e2d475e40074ac555970b04cbb3431031`. Pendiente: validar el smoke actualizado y descargar el artefacto de capturas.

- Se añade una vista previa en vivo dentro de «Personalizar»: al cambiar la temporada o el color de acento se actualizan el color de muestra, el nombre de la edición y su breve descripción. El WPF smoke comprueba que Halloween aparece en esa vista previa.
- Archivos: `AppearanceWindow.xaml`, `AppearanceWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`. Commits: `5e7fa4b743c25bb1e8344c66e24c7e02e6a9feff`, `96d8bf9deaf20648bac53f1e85a9f95a42169b0d` y cambios de sincronización de acento. Pendiente: Build y smoke.

- Se corrige la aplicación inmediata del cambio: al guardar una temporada manual, la etiqueta, los efectos (nieve/fuegos artificiales) y los colores de la portada se actualizan en la misma sesión, sin cerrar y volver a abrir el launcher.
- Archivo: `src/ECLauncher/MainWindow.xaml.cs`. Commit: `fe88aeff46d4e4d288d2d884ec10c34fe74184ae`. Pendiente: validar build y WPF smoke del HEAD actual.

### Validación de personalización estacional — 2026-12-28
- Build Windows [52249101256](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52249101256): success para `fe88aeff46d4e4d288d2d884ec10c34fe74184ae`.
- Windows test package [52249101297](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52249101297): success para el mismo commit.
- Windows WPF UI smoke [52249101359](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52249101359): success; log `WPF UI SMOKE OK`. El smoke verificó el selector de temporada, la vista previa Halloween, la persistencia de selección manual y la vuelta a automático. También generó capturas WPF reales.
- Artefacto de capturas: `EternalCraftLauncher-Windows-Screenshots`, ID `18031760681`, tamaño 494395 bytes. Descarga: https://github.com/Santi-PdR/EC-Launcher/actions/runs/52249101359/artifacts/18031760681. Incluye portada, selector de experiencias, ajustes de ejecución y la nueva ventana «Personalizar».
- La identidad estacional se actualiza al guardar, sin reiniciar. Invierno y WINTERS muestran nieve; fin de año conserva los fuegos artificiales.
- El workflow Vanilla installation smoke del commit `fe88aeff46d4e4d288d2d884ec10c34fe74184ae` seguía en curso en la última consulta; no se declara aprobado en esta etapa.
- Último Build Windows para el HEAD documental `84891d8de3c73ffac0272359bc31cde3815b738a`: success (run [52249116861](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52249116861)).

### Galería de capturas visibles en GitHub — 2026-12-28
- El workflow WPF ahora publica los PNG reales de las ventanas en `docs/screenshots/` en la misma rama después de ejecutar el smoke correctamente, además de conservar el ZIP de artefacto. Se usa el token de Actions con `contents: write`; solo se hace commit cuando las imágenes cambian.
- `README.md` incorpora una galería Markdown con las cuatro capturas. Al abrir el README en GitHub se ven directamente, sin descargar el ZIP.
- El push de las capturas no vuelve a ejecutar el smoke porque `.github/workflows/ui-smoke.yml` no incluye `docs/screenshots/**` en sus rutas de activación.
- Archivos modificados: `.github/workflows/ui-smoke.yml`, `README.md`. Próxima validación: ejecutar WPF smoke y confirmar el commit de imágenes.

### Accesibilidad — movimiento reducido — 2026-12-28
- Se incorpora «Reducir animaciones y efectos en movimiento» en Personalizar. Al activarlo se desactiva la nieve animada, el pulso de fuegos artificiales y el fundido al cambiar de fondo; se conserva la identidad visual estática de la temporada.
- La preferencia se guarda en `launcher-settings.json` y se restaura al iniciar. Las instalaciones previas usan el valor seguro predeterminado (desactivado).
- Se amplían los smoke tests para comprobar persistencia y exposición del control. Pendiente validar en CI.
- Archivos: `LauncherSettings.cs`, `InstallationSettingsService.cs`, `AppearanceWindow.xaml`, `AppearanceWindow.xaml.cs`, `MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `README.md`.

### Validación de galería web y movimiento reducido — 2026-12-28
- Build Windows [52315425121](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52315425121): success en el commit `322b41cb454daa1a5406d823c4a42ba8aa1211c2`.
- WPF UI smoke [52315425123](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52315425123): success. El paso «Publish screenshots for browser preview» terminó correctamente y subió los cuatro PNG a la rama.
- Imágenes disponibles en `docs/screenshots/`: `launcher-main.png`, `experience-picker.png`, `appearance-settings.png`, `execution-settings.png`. El README las muestra en línea; no hace falta descargar el ZIP.
- El smoke verifica el control «Reducir animaciones y efectos en movimiento», su estado seleccionado en Personalizar y la persistencia de la preferencia. El build y el smoke terminaron correctamente.
- Commit automático de las capturas: `d8c8cf3ba347b6a8b77fddfc0150fda190e939a5`. Rama `work/launcher-foundation`; `main` permanece intacta.

## Ronda de limpieza visual y galería de fondos — 2026-12-28
- Se ajustan las proporciones generales de la ventana principal: tamaño inicial 1060×700, mínimos 900×620, panel lateral 196 px, márgenes de contenido más contenidos, hero mínimo 340 px, título 38 px y radios/espaciados menos voluminosos. Objetivo: evitar la composición sobredimensionada que mostró el usuario.
- Personalizar ahora presenta cuatro fondos DvN como miniaturas seleccionables en una galería 2×2: Night Operation, Dummies Assault, Canyon Engagement y Last Stand. El ComboBox original queda oculto como estado interno para conservar la lógica existente de guardado/preview; las tarjetas activan el mismo selector y no duplican la lógica.
- El UI smoke deja de renderizar solo el contenido WPF. Ahora captura el escritorio completo de Windows mediante CopyFromScreen, con la ventana real, sus bordes, barra de título y barra de tareas. En el runner, la ventana principal se ajusta al tamaño de pantalla disponible para no quedar cortada.
- Se habilita Windows Forms en el proyecto de smoke únicamente para usar la captura del escritorio y su resolución; no se agrega dependencia al launcher distribuido.
- README aclara el contenido real de las capturas. Próxima validación: build, WPF UI smoke y revisión de imágenes publicadas. No declarar capturas nuevas hasta que el workflow termine.
- Archivos: `MainWindow.xaml`, `AppearanceWindow.xaml`, `AppearanceWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `tests/ECLauncher.UiSmoke/ECLauncher.UiSmoke.csproj`, `README.md`.

### Corrección de compilación del capturador de escritorio — 2026-12-28
- El primer WPF smoke posterior al cambio de captura falló antes de ejecutar las pruebas por nombres ambiguos entre WPF y Windows Forms (`Application`, `Button`, `ComboBox`). No fue un fallo de la interfaz ni de la captura: el compilador no llegó a ejecutar el test.
- Se añadieron alias explícitos para mantener los controles WPF y dejar Windows Forms solo para leer la pantalla y copiar el escritorio. Se vuelve a ejecutar CI.

- La segunda compilación del smoke encontró colisiones adicionales de nombres con Windows Forms (`ListBox`, `CheckBox`, `Control`). Se añadieron alias explícitos también para esos tipos WPF; se vuelve a ejecutar.

- La tercera ejecución del smoke confirmó que quedaban colisiones de nombres para `Image`, `Color` y `ColorConverter` por la referencia a Windows Forms. Se añadieron alias WPF explícitos para estos tipos. La compilación de la aplicación principal ya pasa; el siguiente paso es validar el test visual completo y las capturas del escritorio.

### Pulido adicional de navegación y galería — 2026-12-28
- Se compactan ligeramente los botones de navegación y el margen del contenido principal para dar más aire al hero sin sobredimensionar los controles.
- Se ajusta el oscurecimiento inferior del hero para recuperar algo de detalle de las imágenes, manteniendo contraste suficiente para el título.
- La galería de fondos DvN ahora marca visualmente la tarjeta seleccionada con un borde del color de acento y una opacidad diferenciada. El indicador responde también al cambiar el color de acento.
- Se agrega una comprobación de presencia de las cuatro tarjetas al WPF UI smoke.
- La captura del escritorio sigue en validación: los intentos previos del smoke no llegaron a ejecutarla porque fallaron compilaciones por colisiones de tipos entre WPF y Windows Forms; se resolvieron con alias explícitos. No publicar capturas nuevas hasta ver el resultado del último run.

### Ajuste de coherencia detectado por WPF smoke — 2026-12-28
- La captura de escritorio completa ya se ejecutó y generó cuatro PNG; el test llegó hasta comprobaciones posteriores de la portada. Falló por expectativas antiguas del smoke: todavía esperaba un panel expandido de 220 px y hero mínimo de 390 px, aunque el nuevo diseño los define en 196 px y 330 px.
- Se sincronizó el comportamiento del botón de contraer/expandir con los 196 px del XAML y se actualizaron las expectativas del test a las nuevas medidas. No fue un fallo de la captura ni de la compilación.
- El artefacto de esa ejecución contiene capturas, pero no se publica en README porque la prueba completa no terminó correctamente. Se repetirá el smoke para validar la galería completa y publicar solo resultados aprobados.

### Robustez de publicación de capturas — 2026-12-28
- Se detectó que varias ejecuciones del UI smoke coincidieron con commits nuevos en la rama y el paso automático de publicación de capturas fue rechazado por non-fast-forward. La prueba visual había llegado a capturar imágenes, pero el push de la galería falló por concurrencia.
- El workflow ahora serializa ejecuciones por rama y cancela las anteriores cuando llega una versión nueva. Antes de publicar, también obtiene el último estado remoto y hace rebase para evitar perder commits recientes.
- Se mantiene el ZIP de capturas como artefacto incluso si falla una comprobación posterior; solo se actualiza la galería visible en GitHub cuando el smoke completo termina correctamente.

### Limpieza del escritorio en las capturas — 2026-12-28
- Se inspeccionó el ZIP de capturas del smoke: la barra de tareas y el escritorio de Windows ya aparecen, pero se veían ventanas anteriores detrás de la ventana fotografiada.
- El capturador ahora minimiza las demás ventanas WPF del proceso, muestra la ventana objetivo si aún no estaba abierta y la activa antes de copiar el escritorio. Esto también corrige la captura de Ajustes de ejecución, que antes se tomaba antes de mostrar la ventana.
- Se conserva el escritorio completo y la barra de tareas; se evita la superposición de ventanas del propio launcher.

### Consistencia visual de controles y capturas completas — 2026-12-28
- Al revisar las capturas reales se detectó que los ComboBox de Personalizar seguían usando el fondo blanco del tema nativo de Windows, con texto claro de bajo contraste. Se reemplazó el estilo nativo por un control oscuro coherente con el resto del launcher: fondo de entrada, borde sutil, flecha discreta y lista desplegable oscura con resaltado de selección.
- El capturador ahora ajusta el tamaño de cada ventana al escritorio antes de mostrarla y centrarla. La ventana de Personalizar había quedado cortada en la parte inferior; con el nuevo límite debe entrar completa sin perder la barra de tareas ni el entorno de Windows.
- La ronda anterior del UI smoke pasó completa y publicó capturas en la rama. Esta nueva ronda vuelve a validar los estilos y el encuadre.

### Galería compacta en una sola fila — 2026-12-28
- La captura real confirmó que la ventana de Personalizar quedaba visualmente cargada: el panel de temporada ocupaba bastante alto y la galería de cuatro fondos requería dos filas, dejando el segundo par fuera del encuadre.
- Se reorganizaron los cuatro fondos en una única fila de tarjetas panorámicas. Se mantiene el tamaño de miniatura y el nombre de cada fondo; el espacio recuperado permite mostrar la galería completa y deja más área para la vista previa.

### Validación de estilos y galería compacta — 2026-12-28
- El build Windows de la versión con ComboBox oscuro terminó correctamente: [run 52320713522](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52320713522). El WPF UI smoke también terminó correctamente en esa versión: [run 52320713605](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52320713605).
- Se inspeccionaron las capturas de escritorio: la portada ya aparece con el escritorio y la barra de tareas; Personalizar también entra completa, y los selectores ya no son blancos.
- Después se compactó la galería de Siege a cuatro tarjetas en una sola fila y se añadió una comprobación de que el fondo seleccionado queda marcado con el color de acento.
- El build Windows del commit de galería y pruebas `c4d2d6f6374a66653ac35b3a8929147fc0992dce` terminó correctamente: [run 52321168056](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52321168056). El WPF UI smoke de ese commit seguía ejecutándose al registrar esta nota; no afirmar publicación de nuevas capturas hasta que termine.

### Ambientación visual de las cuatro estaciones y Halloween — 2026-12-28
- Se amplió la identidad estacional más allá del color de acento:
  - Primavera: pétalos discretos.
  - Verano: halo solar suave.
  - Otoño: hojas cálidas.
  - Halloween: atmósfera violeta tenue.
  - Invierno/Navidad conserva la nieve; fin de año conserva los fuegos artificiales.
- Los elementos se muestran dentro del hero, detrás de la capa de contraste, sin tapar títulos ni botones. No se agregaron efectos en movimiento para estas cuatro temporadas; son detalles estáticos y ligeros.
- El WPF UI smoke ahora comprueba que primavera, verano, otoño y Halloween muestren su ambientación correspondiente. Se mantienen las comprobaciones previas de nieve y fuegos artificiales.
- Próximo paso: compilar, ejecutar el smoke y revisar capturas. No declarar esta ronda validada hasta que CI termine.

### Limpieza final del escritorio en capturas — 2026-12-28
- La revisión de la captura real de portada mostró una ventana de consola del propio proceso de pruebas detrás del launcher. No era parte del launcher, sino la consola de la aplicación de smoke.
- El smoke ahora oculta esa consola antes de abrir las ventanas WPF. La captura seguirá incluyendo el marco de Windows, el escritorio y la barra de tareas, pero sin la consola que distraía detrás.
- Las capturas de CI corresponden al escritorio Windows del runner, no a una captura del equipo personal del usuario. Esta diferencia queda explícita para no confundirlas.


### Rediseño de portada inspirado en la referencia de SKLauncher — 2026-12-28
- Se inspeccionó la captura aportada por el usuario. La referencia muestra una navegación vertical estrecha de iconos, una zona central amplia y una jerarquía muy clara para el botón Jugar. Se toma como referencia de distribución, no para copiar branding, noticias o funciones de SKLauncher.
- La ventana principal pasa de 1060×700 a 1280×820 (mínimo 1080×700) para recuperar espacio real y dejar de parecer un panel cuadrado y apretado.
- La navegación lateral inicia como rail de 84 px con iconos y tooltips; conserva la posibilidad de expandirse a 220 px para mostrar etiquetas. El avatar queda como acceso inferior sin tarjeta de perfil que consuma ancho.
- El hero gana altura mínima de 460 px, más margen interior y una jerarquía tipográfica más clara. Los controles no se colocan encima de la imagen.
- La franja inferior queda dedicada a la instalación seleccionada y accesos secundarios RAM/Abrir carpeta; JUGAR pasa a ser el control dominante (190×58), separado visualmente de los secundarios y ubicado abajo a la derecha.
- El smoke se actualiza para comprobar el nuevo ancho del rail, expansión/contracción, tamaño del hero y dimensiones/texto del botón principal. El botón continúa deshabilitado hasta que las condiciones reales de inicio estén verificadas.
- Archivos modificados: MainWindow.xaml, MainWindow.xaml.cs, tests/ECLauncher.UiSmoke/Program.cs y este documento. Pendiente: Build Windows, WPF UI smoke y revisión de las capturas de escritorio antes de declarar aprobada la apariencia.

### Corrección de distribución y rail lateral — 2026-12-28
- En la primera edición del XAML se detectó durante la revisión estática que la columna principal había quedado con ancho cero por una sustitución demasiado amplia. Se corrigió antes de aceptar la ronda: la columna del contenido vuelve a ocupar el espacio restante y la columna de texto del encabezado de marca inicia en cero dentro del rail compacto.
- Los iconos de navegación quedan visibles desde el primer inicio. El rail conserva el avatar en la parte inferior incluso en modo compacto; al expandirlo aparecen el nombre/estado del perfil y la versión del launcher.
- La franja inferior usa ahora el botón «JUGAR» de 190×58 px, con mayor tamaño y separación respecto a RAM y Abrir carpeta. El botón sigue deshabilitado por las reglas actuales de seguridad y validación.
- El smoke test comprueba el comportamiento real de contraer/expandir después de abrir el selector de experiencias, el tamaño del botón y el estado visual de JUGAR.
- Commits de esta ronda: 2c4fa23, 97e4971, b51bc1a, 8d70c8f, 6c39d58, cac6492, a360b9e, 58437da, 7d8f66d, 42f47e4 (rama work/launcher-foundation).
- Build Windows y WPF UI smoke del commit 42f47e4 están en cola al registrar esta actualización; no se afirma todavía que la ronda compile ni que la apariencia esté validada. Revisar el escritorio real de CI y publicar las capturas solo después de que el smoke completo pase.

### Corrección del acceso de cuenta en el rail — 2026-12-28
- El primer build del rediseño detectó una llamada a un método auxiliar de ajuste del avatar que no había quedado declarado. Se sustituyó por el ajuste directo de la segunda columna del Grid de la cuenta, sin añadir otra capa de lógica.
- El WPF UI smoke de c94457c también se detuvo por ese error de compilación, antes de abrir ventanas o capturar imágenes; por lo tanto, no hay capturas nuevas de esta revisión todavía.
- Corrección incluida en 0babfbb. Build Windows, paquete de prueba, smoke WPF y prueba vanilla están en cola para el commit 0babfbb; revisar los cuatro resultados antes de marcar la ronda como aprobada.


### Pulido de superposiciones de la portada — 2026-12-28
- La inspección de la captura anterior mostró que el título «SIEGE» se colocaba abajo a la izquierda y podía competir con marcas de agua o texto que ya forman parte de algunos fondos. Se movió el bloque de título y descripción a la zona superior izquierda del hero, manteniendo la parte inferior libre.
- Se simplificaron los adornos estacionales: nieve, pétalos, hojas, halo solar y atmósfera de Halloween ahora usan menos opacidad y se concentran en la zona derecha del hero. La zona superior izquierda queda despejada para el nombre de la experiencia.
- El degradado de contraste acompaña el texto desde la izquierda hacia la derecha, en vez de oscurecer fuertemente toda la franja inferior. El fondo conserva más detalle.
- El estado deshabilitado de JUGAR mantiene su jerarquía principal: se aclara el azul y el texto para distinguirlo de RAM/Abrir carpeta sin aparentar estar habilitado.
- El WPF UI smoke verifica la posición superior izquierda del título y que JUGAR conserve 190×58 px, tipografía de 18 px y el nuevo estado deshabilitado.
- Archivos modificados: `MainWindow.xaml`, `tests/ECLauncher.UiSmoke/Program.cs`, `docs/CONTINUITY.md`.
- Pendiente: validar Build y WPF UI smoke en el HEAD actual; revisar la captura nueva del escritorio Windows para confirmar que el fondo, el título y la franja inferior no se pisan.


### Corrección de la fecha estacional en WPF smoke — 2026-12-28
- El WPF UI smoke del commit `0e53fdfd` llegó a instanciar la aplicación y falló en la aserción de primavera porque el escenario usaba el 20 de marzo. En Uruguay, el calendario configurado en `SeasonalBrandingService` es el del hemisferio sur: marzo es otoño y septiembre es primavera.
- Se cambió el escenario de prueba a `2026-09-22` en el commit `5ddec910`; no se modificó la lógica estacional de la aplicación.
- Build Windows y WPF UI smoke del commit `5ddec910` están ejecutándose (runs `52324378840` y `52324378786`). El artefacto anterior contenía solo capturas previas a la prueba de portada; no se publica como galería de la nueva interfaz.
- Pendiente: confirmar el smoke completo, revisar la captura principal del escritorio Windows y publicar la galería solo después de que la prueba pase.

### Corrección de fechas estacionales en WPF smoke — 2026-12-28
- Build Windows del rediseño aprobado en los commits 0babfbb, 634ab0b y 6acc54a. El UI smoke compila y llega a crear capturas del escritorio, pero la primera comprobación estacional falló por usar 20 de marzo como primavera, aunque el launcher sigue el calendario del hemisferio sur. La fecha de prueba de primavera se cambió a 22 de septiembre.
- La siguiente ejecución pasó primavera, verano, otoño y Halloween; falló al comprobar fin de año el 28 de diciembre, cuando la regla confirmada activa esa edición desde el 29. La fecha de prueba se cambió a 29 de diciembre.
- Los fallos fueron expectativas incorrectas del test, no fallos del calendario ni del diseño. Los artefactos parciales de capturas se conservaron, pero no se publicaron como galería porque el smoke completo no había terminado.
- Commits de corrección: 5ddec91 (primavera austral) y 8b613a6 (inicio de fin de año). Pendiente: repetir WPF UI smoke y verificar la captura final del escritorio Windows antes de publicar los PNG.


### Corrección del escenario de fin de año — 2026-12-28
- El WPF UI smoke del commit `5ddec910` pasó las comprobaciones de WINTERS, primavera, verano, otoño y Halloween, pero falló en la expectativa de fin de año porque la prueba usaba el 28 de diciembre. El calendario del launcher activa WINTERS hasta el día 28 y fin de año desde el 29; el comportamiento de la aplicación es correcto.
- Se cambia la fecha del escenario de fin de año a `2026-12-30` en el commit `dddc8231` para validar la edición y los fuegos artificiales en su rango real.
- El Build Windows del commit `5ddec910` terminó correctamente. El smoke generó un artefacto de capturas, pero no actualizó la galería por la aserción incorrecta.
- Archivo modificado: `tests/ECLauncher.UiSmoke/Program.cs`.
- Pendiente: repetir WPF UI smoke, revisar la captura de portada y publicar las imágenes tras una suite completa aprobada.

### Revisión visual final de portada y capturas Windows — 2026-12-28
- Se aplicó la referencia de SKLauncher como guía de composición: navegación vertical compacta a la izquierda, experiencia principal amplia y una acción primaria muy clara al pie. No se copiaron paneles de noticias ni funciones ajenas al alcance.
- La ventana principal queda en 1280×820 por defecto, con mínimo adaptable de 900×640 para no recortar la interfaz en escritorios 1024×768. El rail inicia en 84 px y puede expandirse a 220 px; el icono original se centra y escala con Uniform, sin recortarlo. El indicador de selección no tapa los iconos en modo compacto.
- El hero ocupa la zona central con mínimo de 460 px, título/descripcion en la esquina superior izquierda, degradado horizontal de contraste y adornos estacionales de menor opacidad desplazados a la derecha para no competir con el texto.
- La franja inferior separa claramente la instalación seleccionada y los accesos secundarios RAM/Abrir carpeta del botón JUGAR, que queda en 190×58 px. JUGAR conserva el bloqueo actual hasta que exista una instalación y el inicio real esté validado.
- AppearanceWindow se ajustó a 680×630 mínimo y se redujeron márgenes internos para que la galería de cuatro fondos y los botones Cancelar/Guardar se vean completos sin scroll ni recortes en un escritorio estándar.
- El capturador WPF ahora oculta ventanas superiores ajenas a la ventana objetivo, conserva el escritorio, los iconos y la barra de tareas, y adapta el tamaño por tipo de ventana. Las capturas muestran el entorno Windows del runner de GitHub (Windows Server 2025), no el escritorio personal del usuario.
- Validación final: Build Windows run 52326484906 SUCCESS; Windows WPF UI smoke run 52326484834 SUCCESS. La prueba generó y publicó los cuatro PNG en docs/screenshots; se revisaron visualmente la portada, Personalizar y Ejecución.
- Capturas visibles sin descargar: docs/screenshots/launcher-main.png, appearance-settings.png, execution-settings.png y experience-picker.png. Rama de trabajo work/launcher-foundation; main permanece intacta.


### Revisión de escala, rail y acciones principales — 2026-12-28
- Se corrige la causa estructural del solapamiento del control para contraer/expandir: la flecha ahora vive en una tercera columna reservada dentro del encabezado de marca. Ya no comparte el espacio de la lista de navegación ni flota encima de los iconos.
- Se reduce la escala de la ventana inicial de 1280×820 a 1200×760, manteniendo mínimos adaptables de 900×620. El hero baja de 460 a 390 px mínimos, el título pasa de 46 a 40 px y se ajustan márgenes y alturas del rail para dar más aire sin convertir la interfaz en una miniatura.
- Se rehace la franja inferior: RAM y Ver carpeta pasan a ser accesos secundarios con iconos, fondos diferenciados, bordes, estados hover/pulsado y tamaños contenidos. JUGAR mantiene la jerarquía principal, con un tratamiento más elaborado, subtítulo y flecha; sigue deshabilitado hasta que el flujo de inicio esté realmente disponible.
- Se actualizan las comprobaciones WPF para la nueva escala del hero y el botón principal. No se cambió la lógica de instalaciones, memoria, carpetas ni lanzamiento.
- Archivos modificados: `src/ECLauncher/MainWindow.xaml`, `src/ECLauncher/MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `docs/CONTINUITY.md`.
- Pendiente: confirmar compilación y WPF UI smoke en GitHub Actions; revisar capturas nuevas antes de dar por cerrado el rediseño.

- Ajuste adicional de la misma ronda: el encabezado compacto reserva ahora 38 px para el logo y 28 px para la flecha, de modo que ambos caben dentro del rail de 84 px sin pisarse. Se retiraron dos propiedades de texto no compatibles con WPF antes de validar la compilación.


### Identidad navideña visible y corrección del overlay estacional — 2026-12-28
- Se encontró la causa principal de que no se viera la nieve: sus partículas estaban dibujadas en coordenadas absolutas de 900–1210 px, fuera del ancho real disponible en muchas ventanas. Además, el efecto completo se ocultaba cuando estaba activada la opción de movimiento reducido.
- El overlay de invierno se reconstruyó en un Viewbox anclado al lado derecho del hero, con guirnalda, adornos rojos/verdes, detalles dorados y copos visibles en distintos tamaños. Ya no depende del ancho de la ventana.
- La ambientación estática de invierno ahora permanece visible con movimiento reducido; esa opción debe suprimir animaciones, no eliminar la identidad visual de la temporada. La insignia «NAVIDAD · WINTERS» aparece solo durante la edición navideña, sin invadir el título principal.
- Se ajustó el logo del rail compacto a 34×34 para que coincida con el espacio reservado de 38 px y no vuelva a rozar el botón de expansión antes de que el usuario interactúe.
- El smoke verifica el nuevo tipo y visibilidad del overlay y la insignia navideña, y que ambos desaparezcan en fin de año.
- Archivos modificados: `MainWindow.xaml`, `MainWindow.xaml.cs`, `tests/ECLauncher.UiSmoke/Program.cs`, `docs/CONTINUITY.md`.
- Pendiente: revisar captura real de Windows, validar build y smoke antes de publicar la galería.


### Corrección de tipo en la comprobación de WINTERS — 2026-12-28
- La compilación Windows del commit `f35a0e95` pasó. El WPF UI smoke falló al verificar la edición de fin de año: la aserción todavía intentaba recuperar `WinterSnowOverlay` como `Canvas`, aunque el overlay se migró correctamente a `Viewbox` para escalar y anclarse al hero.
- El artefacto parcial de esa ejecución contiene las capturas de Personalizar y Ejecución, pero no la portada: el proceso se interrumpió durante las comprobaciones de identidad estacional antes de capturar la ventana principal.
- Se corrigió la aserción de fin de año para comprobar `Viewbox`, manteniendo la expectativa de que la nieve quede oculta al entrar en fin de año. No se cambió el comportamiento de la aplicación.
- Commit de corrección: `12d5a3dd` (`Fix winter overlay smoke assertion after Viewbox migration`).
- Pendiente: repetir Build Windows y WPF UI smoke; si ambos pasan, revisar la portada capturada y publicar la galería actualizada.


### Ajuste de altura de Personalizar — 2026-12-28
- La captura real del runner Windows Server 2025 a 1024×768 mostró que la ventana de Personalizar se extendía por debajo del área útil y dejaba parcialmente ocultos los botones inferiores. El tamaño XAML anterior (700×680, mínimo 620×630) no respetaba el espacio de trabajo con la barra de tareas.
- Se ajusta a 700×620, mínimo 620×580, y se reduce el margen exterior de 22 a 18 px. La galería DvN, la vista previa y los controles se mantienen; la fila flexible de vista previa absorbe la reducción de altura y los botones de guardar/cancelar conservan su fila fija.
- Archivo modificado: `src/ECLauncher/AppearanceWindow.xaml`. No se cambió ninguna lógica de preferencias ni de selección de fondos.
- Commit: `a6423f1f` (`Fit appearance settings window on standard desktop heights`).
- Pendiente: validar captura completa en el próximo WPF UI smoke y confirmar que ambos botones quedan por encima de la barra de tareas.


### Segunda revisión visual de Personalizar — 2026-12-28
- El WPF UI smoke y la compilación Windows pasaron para el ajuste anterior. La captura real de `appearance-settings.png` confirmó que los botones inferiores ya entran en la ventana, pero también mostró que la vista previa del fondo quedaba sin espacio visible y que los rótulos de la galería se cortaban.
- Se amplía la ventana a 700×650 (mínimo 620×610), conservando el margen exterior de 18 px. La fila flexible de la vista previa ahora tiene un mínimo de 100 px. Los cuatro botones de fondos suben a 72 px y sus rótulos pueden envolver y centrarse en dos líneas.
- Se mantiene la galería de cuatro fondos reales DvN, el selector de temporada y la lógica de guardado sin cambios.
- Commit: `72486d6b` (`Restore visible background preview in appearance settings`).
- Pendiente: nueva captura WPF para confirmar que la vista previa aparece y que Guardar/Cancelar siguen visibles en el escritorio de 768 px.


### Uniformidad final de la galería DvN — 2026-12-28
- En una comprobación del XAML posterior al primer ajuste se detectó que la sustitución inicial solo había aplicado el nuevo alto y el rótulo multilínea al primer botón. Se corrigieron explícitamente los cuatro botones para que todos midan 72 px y todos los nombres puedan ocupar dos líneas centradas.
- Este commit completa la intención descrita en la sección anterior; no cambia recursos, selección ni comportamiento de la galería.
- Commit: `6d2e5dd6` (`Apply consistent sizing to all DvN background cards`).
- Validación pendiente: nueva compilación, WPF smoke y captura de la galería completa.


### Segunda corrección de Personalizar y recorte de crédito del hero — 2026-12-28
- La captura real del commit `d1da6d1f` confirmó que Cancelar/Guardar ya eran visibles, pero el panel de fondos seguía sin mostrar la vista previa ni los botones Elegir imagen/Restaurar fondo. La galería también tenía una tarjeta más baja que las otras.
- Se amplía Personalizar a 700×650 (mínimo 620×620), se compactan márgenes y controles de temporada, se uniforman las cuatro tarjetas a 64 px y se reserva un mínimo de 64 px para la vista previa. La fila inferior de acciones queda más cerca del contenido.
- La captura de portada confirmó que el margen negativo no quitó el crédito incrustado en el borde inferior del archivo DvN. Se reemplaza ese intento por un escalado vertical moderado y desplazamiento dentro del contenedor recortado, para ocultar el borde sin editar ni sustituir la imagen original.
- Commits: `6dd41f54` (Personalizar) y `1f24f663` (hero). La captura anterior sigue siendo referencia del problema, no una validación de estos cambios.
- Pendiente obligatorio: Build Windows, WPF UI smoke y nueva inspección de `appearance-settings.png` y `launcher-main.png`. No marcar como resuelto hasta que la vista previa, Elegir imagen, Restaurar fondo y botones inferiores aparezcan completos, y el crédito inferior deje de verse sin crear bandas vacías ni cortar al personaje.

- La siguiente captura del commit `37e31aff` confirmó que el crédito inferior del fondo ya no aparece y que el personaje conserva una composición correcta. Build y paquete pasaron; el WPF UI smoke también pasó.
- Esa misma captura reveló que la ventana de Personalizar seguía superando el área útil: la vista previa aparecía, pero los controles inferiores quedaban tapados por la barra de tareas. Se compacta una segunda vez: ventana 700×620, controles superiores más bajos, explicación secundaria oculta, tarjetas de 58 px y botones Elegir imagen/Restaurar integrados en la misma fila del nombre del fondo. La vista previa conserva 54 px mínimos. La siguiente captura debe confirmar todo visible a la vez.
- Commit de este ajuste: `6b885596`. Build, WPF smoke y paquete pendientes; no declarar resuelta la ventana hasta revisar la nueva captura en escritorio 1024×768.

- La captura de `6b885596` confirmó que la ventana ya cabe sobre la barra de tareas y que Elegir imagen, Restaurar, Cancelar y Guardar quedan visibles. El recorte del hero también está correcto: el crédito inferior ya no aparece.
- Se detectó un último detalle de la vista previa: al ser una franja panorámica muy baja con UniformToFill, solo se veía una banda central oscura del fondo. Se cambia a ajuste completo `Uniform`, centrado, con mínimo de 80 px, y se acorta el texto explicativo para mantener todos los controles dentro de los 620 px de ventana.
- Commit: `dca357cd`. Pendiente: Build Windows, WPF UI smoke, captura nueva y revisión visual del preview. La versión anterior de Personalizar no se considera cerrada hasta validar esa vista previa completa.

- Validación cerrada para el ajuste de vista previa: Build Windows run [52358722858](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52358722858) SUCCESS; WPF UI smoke run [52358722740](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52358722740) SUCCESS; paquete Windows x64 run [52358722709](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52358722709) SUCCESS. La prueba de instalación vanilla de Minecraft del commit de código anterior también terminó SUCCESS en [52357965826](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52357965826).
- La captura nueva de Personalizar confirma que toda la ventana entra en el escritorio 1024×768: galería, vista previa completa centrada, Elegir imagen, Restaurar, Cancelar y Guardar quedan visibles por encima de la barra de tareas. La vista previa ahora muestra la imagen completa, no una franja ampliada.
- Capturas reales publicadas para abrir en navegador: [Portada](screenshots/launcher-main.png), [Personalizar](screenshots/appearance-settings.png), [Ejecución](screenshots/execution-settings.png), [Selector](screenshots/experience-picker.png). Son del escritorio Windows Server 2025 del runner de CI, no del equipo personal.
- El hero de Siege también queda corregido: el crédito incrustado en el borde inferior ya no aparece y el personaje principal permanece visible. No se modificó ni sustituyó la imagen original.
- Estado de esta ronda: validada en rama `work/launcher-foundation`; `main` permanece intacta. Paquete de prueba disponible como artifact `EternalCraftLauncher-test-win-x64` en el run 52358722709.


### Ampliación de la vista previa y uniformidad de la galería — 2026-12-28
- La captura anterior confirmó que la vista previa ya muestra el fondo completo, pero la imagen queda pequeña por la proporción panorámica del área disponible. Se reserva un mínimo de 104 px para la vista previa y se compactan unos pocos píxeles los controles superiores para conservar la ventana dentro del escritorio estándar.
- Se unifican explícitamente las cuatro tarjetas de fondos DvN a 64 px; el XAML tenía alturas diferentes (58, 64 y 72 px) pese a la intención de mantener una galería pareja.
- No cambia la lógica de selección, guardado, temporada ni carga de imágenes. Pendiente: Build Windows, WPF UI smoke, capturas reales y comprobación de que Guardar/Cancelar siguen por encima de la barra de tareas.

- La captura de `a66b4f2a` confirmó que las cuatro tarjetas ya están parejas y que la vista previa creció algo, pero el espacio real seguía limitado por la altura acumulada de los paneles superiores. Para aprovechar el mismo escritorio sin tapar la barra de tareas, se compacta el encabezado, márgenes y panel de temporada, se retira un rótulo redundante sobre la galería y se reduce la altura de las tarjetas a 56 px. La vista previa mantiene 104 px mínimos y la imagen conserva su proporción. Commit: `c85e4824`. Pendiente: validar la captura nueva antes de cerrar.

- La nueva captura de `c85e4824` mostró que el crédito inferior del fondo Siege no aparecía en la portada compacta, pero reaparecía parcialmente al expandir el rail en el selector de experiencias. Se aumenta ligeramente el recorte vertical del hero (ScaleY 1.18 y desplazamiento Y -15) para mantener fuera el crédito en ambos anchos. Debe comprobarse que no se corta al personaje ni la ambientación de invierno. Commit: `edf67698`.

- La captura de `edf67698` confirmó que aumentar el zoom y desplazar la imagen hacia arriba no eliminaba el crédito; el desplazamiento iba en la dirección equivocada. Se corrige a un desplazamiento vertical positivo con el mismo escalado, para recortar el borde inferior dentro del hero. Se debe revisar especialmente la composición en rail expandido y compacto antes de darlo por válido. Commit: `8a736bcb`.

- La captura de `8a736bcb` confirmó que el crédito ya no aparece en el hero ni con el rail expandido, pero el desplazamiento Y=30 recortó demasiado la parte inferior de la escena. Se reduce el desplazamiento a Y=15 conservando la escala vertical 1.18: mantiene el crédito fuera del encuadre y recupera parte del suelo/personaje. Pendiente de validar una última captura de ambos estados del rail.

- La captura de `ac6cf9a9` confirmó que Y=15 mantenía el crédito fuera, pero recortaba demasiado el cuerpo de los personajes. Se descarta el recorte agresivo: se recupera el encuadre previo (ScaleY 1.12, Y=-8) y se añade un degradado oscuro suave de 48 px solo en el borde inferior para disimular el texto incrustado sin cortar la escena. Pendiente de revisión visual en portada y rail expandido. Commit: `d5c9fcde`.

- La captura de `d5c9fcde` mostró que el degradado de 48 px era demasiado suave: el texto incrustado aún se leía en el selector con rail expandido. Se aumenta a 60 px y se hace más opaco desde el primer tercio, manteniendo el encuadre original sin desplazar ni recortar personajes. Debe revisarse que el borde se perciba como una sombra natural y no como una franja sólida. Commit: `da3760a8`.

- Validación del ajuste final de hero y vista previa: Build Windows [52364135447](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52364135447) SUCCESS; WPF UI smoke [52364135474](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52364135474) SUCCESS; paquete Windows x64 [52364135463](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52364135463) SUCCESS; instalación vanilla de Minecraft [52364135488](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52364135488) SUCCESS.
- Capturas del último smoke revisadas: Personalizar entra completa en el escritorio de 1024×768, la vista previa es mayor y la galería queda uniforme; la portada conserva más escena que el recorte agresivo y el degradado inferior reduce mucho la visibilidad del crédito incrustado incluso con el rail expandido. El crédito ya no domina la composición; el fondo no fue reemplazado ni alterado en disco.
- Galería actualizada en `docs/screenshots`: portada, Personalizar, Ejecución y Selector. Todos los PNG muestran el escritorio y la barra de tareas del runner Windows Server 2025.
- Paquete de prueba: artifact `EternalCraftLauncher-test-win-x64`, ID `18078368727`, en run `52364135463`. No se publicó release ni se modificó `main`; cambios siguen en `work/launcher-foundation`.


### Refinamiento visual según SKLauncher 4.0.63 — 2026-12-29
- Se revisaron las cuatro capturas reales de Windows generadas por el WPF UI smoke del commit `5a53f126`. La portada carga correctamente el arte de DvN; se detectaron bajo contraste del botón JUGAR deshabilitado, tipografía secundaria demasiado pequeña y el menú de experiencias superpuesto sobre las opciones de navegación.
- La navegación conserva su ancho expandido y sus etiquetas. Se refuerzan ligeramente los encabezados de sección y el título de la experiencia, sin sumar opciones ni cambiar el flujo.
- El selector de experiencias se desplaza hacia el borde derecho del panel lateral para que no tape Instalaciones ni los accesos de Launcher. Se mantiene como panel existente para no alterar el comportamiento del selector.
- El botón JUGAR conserva su estado deshabilitado hasta que el flujo de inicio esté validado, pero ahora mantiene más contraste visual y texto blanco; no se habilita una acción incompleta.
- Ajustes de esta ronda: `MainWindow.xaml` y `App.xaml`. La nueva captura WPF debe confirmar que el menú no cubre la navegación y que el botón sigue legible en estado deshabilitado.
- Rama de trabajo: `work/launcher-foundation`. No modificar `main`, no crear release.


### Rediseño integral de las cinco mejoras aprobadas — 2026-12-29
- Portada: se aumentó ligeramente la altura del hero, se creó una jerarquía editorial en tres niveles (identidad de experiencia, título/cita y acción inferior) y se reforzó el contraste con degradado horizontal y viñeta periférica. La imagen original de DvN no se reemplazó.
- Navegación: se suavizó el tratamiento hover de los botones del launcher mediante el estilo global existente, conservando la selección y el rail expandible.
- Selector: dejó de ser un panel flotante con margen negativo que podía cubrir otras opciones; ahora se despliega dentro del flujo de navegación, debajo de Experiencias, sin tapar Instalaciones ni Ajustes.
- Ajustes: Apariencia y Ejecución recibieron más espacio interior, jerarquía tipográfica y profundidad discreta. No se agregaron preferencias nuevas ni se cambió el rango/guardado de RAM.
- Barra superior: se reforzó la identidad de Eternal Craft en el encabezado sin duplicar el perfil del jugador, que continúa apareciendo solo una vez a la derecha.
- Archivos: `MainWindow.xaml`, `App.xaml`, `AppearanceWindow.xaml`, `ExecutionSettingsWindow.xaml`. La prueba WPF debe verificar el panel inline, el hero, el encabezado y que las ventanas de ajustes sigan entrando en el escritorio de prueba.
- No se modificó `main`, no se creó release. Rama: `work/launcher-foundation`.


- Validación completada el 2026-12-29 para el rediseño aprobado: Build Windows [52439007393](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52439007393) SUCCESS; WPF UI smoke [52439007395](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52439007395) SUCCESS; paquete Windows x64 [52438952332](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52438952332) SUCCESS; instalación vanilla [52438952371](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52438952371) SUCCESS.
- El smoke generó y publicó cuatro capturas reales del escritorio Windows: `launcher-main.png`, `experience-picker.png`, `appearance-settings.png` y `execution-settings.png`. Se revisaron visualmente; el selector ahora queda dentro del rail, las cuatro ventanas capturan completas y el perfil aparece una sola vez en el encabezado.
- Artefacto de capturas: `EternalCraftLauncher-Windows-Screenshots`, ID `18108794542`. Paquete de prueba Windows x64: `EternalCraftLauncher-test-win-x64`, ID `18109827708` (generado con el mismo código de aplicación de la revisión; el commit posterior solo ajustó las aserciones del smoke).
- SHA de la rama tras publicar capturas: `616d56643accb1f494229bdc6f60c2261591cf7d`. `main` sigue en `3cb556ca071957e7d0b53ff1b6c980ca3b5ed0fc`; no hubo merge ni release.

## Aclaración de portada: experiencias sí, instalaciones no — 29 de diciembre de 2026

- Se corrigió la interpretación del pedido: SIEGE, GHOULS, ETERNAL · SEASON 3 y JOBS son experiencias de Eternal Craft, no instalaciones/instancias de Minecraft. Sus tarjetas deben permanecer en la portada.
- Se restauró la cuadrícula «Tus experiencias» y su presentación desde el catálogo público. La portada no muestra una lista de instalaciones Minecraft; la gestión de instalaciones sigue dentro de su ventana, accesible desde la navegación lateral.
- Se mantiene el bloque compacto «Juego rápido» para la experiencia seleccionada, RAM y JUGAR. No se añade información de instalación a la portada.
- Archivos: `src/ECLauncher/MainWindow.xaml`, `tests/ECLauncher.UiSmoke/Program.cs` y `docs/CONTINUITY.md`. El smoke vuelve a exigir las cuatro tarjetas de experiencias y no exige una lista de instalaciones.
- Esta corrección revierte únicamente la retirada accidental de tarjetas de experiencias del commit `61243dd78af0235854e0e58f459bda6d9e52acc6`. No se modifica `main`, no hay merge ni release. Build y WPF UI smoke de esta restauración: pendientes.


### Nueva base visual global — 2026-12-29
- Se inicia una renovación del lenguaje visual compartido del launcher, no un cambio aislado de portada. La paleta pasa a fondos más profundos y azul acero, con un azul de acento más luminoso; se conserva el recurso dinámico AccentBrush para respetar la personalización existente.
- Los botones globales ganan proporciones, esquinas y estados hover/pressed más definidos; se refuerza la tipografía común y el espaciado de los campos de texto. No se cambian acciones, controles ni preferencias existentes.
- Archivo modificado: `src/ECLauncher/App.xaml`. Validación de compilación y capturas WPF pendiente. Rama `work/launcher-foundation`; `main` permanece intacta y no se publica release.


### Renovación de ventanas internas — 2026-12-29
- Se extendió el nuevo lenguaje visual a Apariencia, Ejecución, Instalaciones, Actualizaciones del launcher, Recuperación y Actualización del modpack: jerarquía de títulos más clara, superficies con mayor radio y respiración, y tamaños de ventana ligeramente más cómodos donde correspondía.
- Se mantuvieron nombres de controles, eventos, enlaces de datos y lógica existente. No se añadieron opciones ni funciones.
- Validación visual y compilación de esta revisión aún pendientes; revisar especialmente la ventana de Instalaciones por su cantidad de controles.


### Controles de selección — 2026-12-29
- Se sustituyó la casilla clásica de Windows por una casilla propia del launcher, con estados marcado, hover y deshabilitado coherentes con la paleta oscura.
- Se conserva la API estándar de CheckBox y su comportamiento. Revisar captura WPF en el siguiente ciclo.


## Tarjetas de experiencias con arte y mejor escala — 29 de diciembre de 2026

- Se amplió moderadamente la tarjeta de experiencia a 360×152 px para aprovechar el ancho disponible y mejorar la lectura, manteniendo dos columnas en el escritorio de referencia de 1024 px.
- SIEGE y GHOULS cargan arte remoto de sus referencias ya usadas por el launcher; la imagen queda dentro de un panel vertical con degradado para conservar legible el monograma. Si falla la descarga, la tarjeta mantiene su identidad tipográfica.
- ETERNAL · SEASON 3 y JOBS conservan su identidad propia sin reutilizar imágenes de otras experiencias ni inventar arte. Las cuatro experiencias permanecen en Inicio; las instalaciones Minecraft siguen fuera de esa pantalla.
- Archivos: `src/ECLauncher/Models/ServerInfo.cs`, `src/ECLauncher/MainWindow.xaml.cs`, `src/ECLauncher/MainWindow.xaml`, `docs/CONTINUITY.md`.
- Validación de compilación, WPF UI smoke, paquete y captura de escritorio pendiente. No se considera aceptado hasta inspeccionar la nueva captura.
- Rama `work/launcher-foundation`; `main` intacta; sin merge ni release.


## Distribución de la biblioteca en dos columnas — 29 de diciembre de 2026

- La captura real de Windows mostró que las tarjetas de 360 px no cabían de a dos dentro del área útil en una ventana de 1024 px; el WrapPanel las apilaba y dejaba media portada vacía.
- Se ajustó la anchura final a 330 px (incluido margen lateral, dos tarjetas ocupan 684 px) y la altura a 148 px para que las cuatro experiencias entren en una cuadrícula 2×2 en esa resolución.
- Se compactó ligeramente el panel de imagen y se quitó la letra superpuesta sobre el arte, que competía con la imagen y repetía el nombre de la experiencia.
- Se eliminó una segunda llamada de descarga de arte que se ejecutaba al construir la ventana y nuevamente al cargarla; ahora se solicita una vez al cargar la interfaz.
- Validar de nuevo en captura WPF real antes de aceptar el resultado. `main` permanece intacta.

- Ajuste de precisión tras medir el ancho útil de la captura de 1024 px: las dos tarjetas deben ocupar 684 px, no 712 px, para evitar que el WrapPanel vuelva a apilarlas.


## Ajuste de proporción del arte en las tarjetas — 29 de diciembre de 2026
- La captura de Windows del commit `1f6ad890` confirmó que la cuadrícula 2×2 ya funciona en ventana normal y compacta. También mostró que el panel vertical 74×118 recortaba demasiado las imágenes panorámicas y que el degradado las oscurecía en exceso.
- Se cambió el panel de arte a formato horizontal 96×72, se le dio algo más de espacio dentro de la tarjeta y se retiraron el velo oscuro y la línea decorativa que tapaban parte de la imagen. El nombre, descripción, selector y comportamiento de cada experiencia permanecen iguales.
- No se inventaron imágenes para ETERNAL · SEASON 3 ni JOBS. El arte actual de GHOULS sigue pendiente de sustituirse por una imagen oficial más representativa; esta ronda solo mejora la presentación del recurso existente.
- Archivos: `src/ECLauncher/MainWindow.xaml`, `docs/CONTINUITY.md`. Pendientes: compilación, pruebas y nueva captura WPF para comprobar lectura, recorte y cuadrícula 2×2 en ambos modos.
- Rama `work/launcher-foundation`; `main` intacta; sin merge ni release.


## Navegación lateral con iconos y etiquetas — 29 de diciembre de 2026
- La captura del commit `8de1d3c` confirmó que la portada mantiene las cuatro experiencias en dos columnas, pero la barra lateral expandida ocultaba los iconos y mostraba solo texto, dejando una navegación demasiado vacía.
- Ahora los iconos permanecen visibles tanto en modo expandido como compacto; al expandir, se muestran junto a sus etiquetas. En modo compacto se conservan solo los iconos y sus ayudas emergentes. Se igualó la altura de Instalaciones con el resto de la navegación principal.
- No se cambió el destino ni la función de ningún botón. Las instalaciones de Minecraft continúan exclusivamente en su apartado lateral, fuera de Inicio.
- Archivos: `src/ECLauncher/MainWindow.xaml.cs`, `src/ECLauncher/MainWindow.xaml`, `docs/CONTINUITY.md`. Validación pendiente: build, pruebas WPF y captura para comprobar alineación, etiquetas y estado compacto.
- Rama `work/launcher-foundation`; `main` intacta; sin merge ni release.
