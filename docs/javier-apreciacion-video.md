Veo que es muy técnico. Lo he tratado de ver tres veces, usando subtítulos, con pausas y todo, y no lo he podido entender. Supongo que no soy el público objetivo de este video.

Puedo ir desglosando según esto:

Qué vas a ver
00:00 El problema
00:23 Objetivo y método
00:50 El defecto (demo en vivo)
01:42 Generar la capa de datos
02:22 Prueba de regeneración
02:51 Extraer la regla
04:04 Probar con tests
04:54 Cierre

## De qué entendí y qué no entendí

00:00 a 00:23 El problema

Lo que entendí: Había una app que se migró de VB6 a .NET por una herramienta comercial (y no se da el nombre de la herramienta). Todo funciona, pero una operación de escritura dejó de funcionar (asumo que es operación de escritura, porque el subtítulo dice solo “una escritura”). 

Lo que no entendí: Al final (00:23) dicen los subtítulos: “Este es el paso que viene después de la traducción” <--- eso lo sigo sin entender, por eso creo que debe ser muy técnico: ¿Cuál paso? ¿Qué traducción? ¿Es nomenclatura de .NET?

Comentario: No entendí el problema. Es decir, entiendo que se menciona que una operación de escritura falló aún cuando todo compilaba y funcionaba. Pero como se expresa de manera “general” me pierdo. 

Sugerencia: Creo que más adelante se muestra una pantalla donde se actualiza un inventario, que a pesar de que dice que salió “exitoso”, el stock no se actualizó. Creo que este era el problema: Los stocks no se estaban actualizando correctamente, pese a que el proceso de migración de código no arrojó errores.

00:23 a 00:50 Objetivo y método

Lo que entendí: El objetivo es "mover una regla de negocio a .NET 10, con pruebas, sin reescribir la aplicación y sin tocas la base de datos”. Luego se mencionan 4 pasos (asumo que para lograr el objetivo): Generar la capa de datos desde el esquema, mapear las reglas, extraer una regla, probarla. 

Lo que no entendí: 00:43 los subtítulos dicen: “En cuatro puntos de control, decide una persona. Todo lo demás es evidencia". Creo que aquí me falta contexto. No me quedó claro si esos 4 puntos de control se refieren a los cuatro pasos para lograr el objetivo y por que se establece que hay una persona tomando una decisión, luego termina con una frase que no me hace sentido en lo anterior que se estaba diciendo. 

Comentarios: Me confundo cuando trato de entender el “objetivo. Si el objetivo es “mover una regla a .NET 10” ¿Para qué? ¿Qué relación tiene con el problema?

Sugerencias: Enfocar el objetivo hacia explicar por qué “extraer la regla” soluciona el problema. Luego, como método, explicar el cómo se hará esta solución, que ya está explicado con los 4 pasos. Si lo que no entendí, técnicamente se entiende, entonces no hay problema.

00:50 a 01:42 El defecto (demo en vivo)

Lo que entendí: Esta demo la entendí la tercera vez que la vi y pausando, en parte por mi limitación del idioma. El demo pasó más rápido que mi capacidad de ver la interfaz y leer los subtítulos. Aquí es donde se ve que falla la actualización del stock en el inventario del producto “Ikura”. También entendí cuando se muestra el código donde aparece el SQL con el error. 

Lo que no entendí: Lo primero que me costó entender fue que en 00:54 aparece de golpe “Ikura, noventa y cuatro unidades en stock”. Y yo todavía estaba tratando de ver y entender de qué era la interfaz, entonces al escuchar y leer “Ikura" me distraje, porque pensé que era una palabra en inglés totalmente desconocida (por eso me fui a mirar directamente el subtítulo". Luego cuando se agrega la cantidad de 6, al principio no sabía que se estaba “agregando” porque la interfaz decía cantidad, unidades, precio, precio unitario. Y llegó muy rápido el mensaje “La pantalla dice: datos modificados con éxito" y me puse a mirar por todos lados, dónde decía eso, tratando de seguir al video. Después (01:09) dice “Filtro el producto de nuevo, sin cerrar el formulario) y esa acción de “filtrar el producto de nuevo” no se aprecia, entonces me perdí en qué se estaba haciendo. 

Comentarios: Creo que la demo tiene movimientos a "saltos" mientras se muestra la interfaz que cuesta seguir dónde se esta haciendo un cambio o donde se está mostrando información relevante, esto se intensifica cuando activo los subtítulos. 

Sugerencias: Creo que esta parte que "muestra" el problema, es muy valioso y debería ir en la sección “El problema" y se muestre claramente cuando se carga nuevamente el producto luego de agregar 6 en cantidad, porque al no verse un "cambio" como que parece lógico que siga apareciendo la “Existence" en 94.

01:42 a 02:22 Generar la capa de datos

Lo que entendí: Entendí que se usa Studio para generar clases a partir del esquema de base de datos. 

Lo que no entendí: Al principio, se habla de “Studio” por lo que me costo entender si era Visual Studio Code u otra herramienta “Studio”, asumí que era “EntitySpace Studio" porque era algo que ya había escuchado antes. Luego, en 01:51, el subtítulo dice: “A la izquierda dos carpetas: Generated, de la herramienta, y Custom, nuestra”, pero en el video no hay una “izquierda" de algo, más bien veo "arriba" y "abajo” donde veo grupos de archivos. Luego se despliga el contenido de una pestaña “Projects”, también con carpetas “Custom” y “Generated" una arriba y la otra abajo, pero se anuncian en la voz, al revés: primero "Generated" y luego “Custom”. 

Comentarios: Creo que a tu público objetivo si le hará mucho sentido, porque trabajan de forma más frecuente con esta herramienta así que saben de qué les estás hablando. 

Sugerencias: Mantener la consistencia de la explicación con la ubicación de la información en pantalla

02:22 a 02:51 Prueba de regeneración

Lo que entendí: Entendí que al generarse las clases, sólo cambió el texto donde aparece la fecha y que por lo tanto, no hay cambios en las clases relacionadas con el esquema al usar EntitySpace. 

Lo que no entendí: En 02:38 el subtítulo dice: “Y esto no es confianza", que me distrajo mucho, porque estaba “creyendo" que había confianza en que EntitySpace no estaba cambiando las clases, así que esta “rotura" de confianza me confundió. En 02:40, aparece el subtitulo: “Una foto de hash de la capa custom, tomada antes de generar”, tampoco entendí esto. 

Comentarios: No logré entender qué tenía que ver esta verificación con "probar la generación". 

Sugerencias: Si el objetivo de esta sección del video es mostrar que EntitySpaces no toca "la base de datos”, tal vez el nombre “Esquema regenerado con Entityspaces Studio” podría ser más adecuado.

02:51 a 04:04 Extraer la regla

Lo que entendí: Nada

Lo que no entendí: Todo

Observaciones: Creo que mi expectativa era entender dónde estaba la regla en el código anterior, cómo se extrajo esta regla y dónde quedó, entonces lo que leía en los subtítulos no me cuadraba con lo que veía en pantalla, por ejemplo en 03:01 el subtítulo dice “precio y cantidad no pueden ser negativos”, pero en la pantalla veo las líneas 17 y 18 que hablan de la transformación a "decimal" de CurrentQuantity y "CurrentPrice", luego en 03:06 dice “Esas reglas viven junto a los datos que protegen”, lo que me llevó a interpretar que era una regla existente que aún no era extraída, pero luego agrega “no en el formulario, no dentro de un SQL” confundiéndome más. 

Sugerencias: Mostrar con más detalle cómo el código anterior a la extracción funcionaba o tenía las reglas, en este caso, ser claros respecto a qué se entiende por regla para diferenciar del uso de métodos, por ejemplo, en la clase parcial Stocks, hay 2 datos manejándose (precio y cantidad) con 8 métodos manipulando esos datos, entonces, alguien podría interpretar que “validar que el precio no sea negativo" es una regla, “validar que la cantidad no sea negativa" sea otra regla, y que validar que ocurran ambas es una tercera regla.

04:04 a 04:54 Probar con tests

Lo que entendí: Que se ejecutan 21 test y todos pasan OK. Luego se explica cómo se implemetan los test y su impacto en la base de datos. 

Lo que no entedí: Nada

Observaciones: Creo que las pruebas son importantes para validar que el cambio no genera errores, pero confirma un posible positivo falso: Al principio se menciona que en la primera migración, todo funcionaba y compilaba. Tal como ahora, aparentemente. 21 pruebas para una app de ventas, parecen pocas. 

Sugerencias: Tal vez es bueno mostrar, como parte del problema, que existían los tests de prueba y que al correrlos, estos también arrojaban OK, o si fallaba aquel que evidenciaba el error de escritura del cambio en el stock. Luego, si la batería de pruebas no cambió, entonces mostrar que al correr las "mismas" pruebas, estas no fallaron aún con los cambios del código que extrajo la regla o, en el caso de que antes fallaban ahora no, siempre y cuando dentro de las pruebas existía esa prueba que validaba que el cambio de stock ocurría.

04:54 a 05:27 Cierre

Lo que entendí: Todo

Lo que no entendí: Nada

Observaciones: Es una buena conclusión para el objetivo planteado. El llamado a la acción es un poco confuso, porque en la pantalla aparece “Let’s talk”, seguido de las tareas que tú harías. Los subtítulos dicen: “Si tienes una aplicación legacy con las reglas dentro de los formularios, este es el punto de partida” y se ofrecen links “abajo". 

Sugerencias: Aquí es crucial el llamado a la acción y para quién. Utilizando frase como: “Pruébalo con tu código y coméntame tus resultados” (si deseas que un dev lo pruebe y te de feedback), “Contáctame para validar la factibilidad de tu proyecto” (si deseas que tu servicio escale a todo un proyecto) o “Contrata mis servicios para migrar tu sistema legacy” (Si quieres filtrar por aquellos que pagarían por tus servicios). Pero este llamado a la acción debe ser explícito, no implícito ni que lo tenga que deducir: hablado o visible en pantalla, si está en la descripción del video, se pierde. 

No los invites a que vean más, como tu repositorio, entityspaces, etc., porque se van a distraer o le das espacio para postergar su decisión. Este material es valioso porque creo que muestra una solución aplicada; es un producto y servicio a la venta. Salvo que tu objetivo sea que vean más para validarte como programador.