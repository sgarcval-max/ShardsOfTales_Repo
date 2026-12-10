// Textos del juego: { español, inglés }.
// Las partes que cambian (números, nombres...) se marcan con {0}, {1}, etc.
// Importante: las frases con {} más específicas van ANTES que las más generales.
public static class TraduccionesJuego
{
    public static readonly string[][] Pares =
    {
        // ---------- Avisos de interacción ----------
        new[] { "Pulsa E para hablar", "Press E to talk" },
        new[] { "Pulsa E para ver la estantería", "Press E to see the bookshelf" },
        new[] { "Pulsa E para abrir el cofre", "Press E to open the chest" },
        new[] { "Pulsa E para abrir la puerta", "Press E to open the door" },
        new[] { "Pulsa E para salir", "Press E to leave" },
        new[] { "Pulsa E para ir al bosque", "Press E to go to the forest" },
        new[] { "Pulsa E para volver al pueblo", "Press E to go back to the village" },
        new[] { "Pulsa E para ir al río", "Press E to go to the river" },
        new[] { "Pulsa E para volver al castillo", "Press E to go back to the castle" },
        new[] { "Pulsa E para volver a la torre", "Press E to go back to the tower" },
        new[] { "Pulsa E para entrar al comedor", "Press E to enter the dining room" },
        new[] { "Pulsa E para entrar a la cocina", "Press E to enter the kitchen" },
        new[] { "Pulsa E para entrar a la sala de la rosa", "Press E to enter the rose room" },
        new[] { "Pulsa E para coger {0}", "Press E to take {0}" },
        new[] { "Pulsa E para dejar {0} en {1}", "Press E to put {0} in {1}" },

        // ---------- Mensajes de las puertas ----------
        new[] { "No puedes salir todavía", "You can't leave yet" },
        new[] { "Esta sala aún no está construida.", "This room isn't built yet." },
        new[] { "La puerta está cerrada. Falta la partitura.", "The door is locked. The sheet music is missing." },
        new[] { "Aún quedan ratones por capturar", "There are still mice to catch" },
        new[] { "Antes debes ayudar al niño sordo", "You must help the deaf boy first" },
        new[] { "Antes habla con Din Don", "Talk to Din Don first" },
        new[] { "Aún no puedes entrar. Habla primero con la Bestia.", "You can't enter yet. Talk to the Beast first." },

        // ---------- Objetos ----------
        new[] { "El cofre está cerrado. Necesitas una llave.", "The chest is locked. You need a key." },
        new[] { "Has conseguido la partitura", "You got the sheet music" },
        new[] { "Has cogido {0}. Ya puedes escribirle al niño sordo.", "You picked up {0}. Now you can write to the deaf boy." },
        new[] { "Has cogido {0}", "You picked up {0}" },
        new[] { "la llave", "the key" },
        new[] { "el papel", "the paper" },
        new[] { "el bolígrafo", "the pen" },

        // ---------- Flauta ----------
        new[] { "Nota: {0}", "Note: {0}" },

        // ---------- Ratones (pueblo) ----------
        new[] { "Ratones: {0}/{1}", "Mice: {0}/{1}" },
        new[] { "¡Melodía correcta!", "Correct melody!" },
        new[] { "¡Has capturado a todos los ratones!", "You caught all the mice!" },

        // ---------- Río ----------
        new[] { "¡La niña ha caído al agua! Vuelve a empezar.", "The girl fell into the water! Start again." },
        new[] { "¡La niña ha cruzado el río sana y salva!", "The girl crossed the river safe and sound!" },
        new[] { "Flauta: 1 Do · 2 Re · 3 Mi · 4 Fa · 5 Sol · 6 La · 7 Si", "Flute: 1 Do · 2 Re · 3 Mi · 4 Fa · 5 Sol · 6 La · 7 Si" },
        new[] { "Cuanto más alta está la piedra, más aguda es la nota", "The higher the stone, the higher the note" },

        // ---------- Tronco ----------
        new[] { "¡El niño ha perdido el equilibrio! Inténtalo de nuevo.", "The boy lost his balance! Try again." },
        new[] { "¡El niño ha cruzado el tronco! La cueva está justo delante.", "The boy crossed the log! The cave is right ahead." },
        new[] { "Mantén el marcador verde dentro de la zona azul: A / D", "Keep the green marker inside the blue zone: A / D" },

        // ---------- Duelo (cueva) ----------
        new[] { "¡Prepárate!", "Get ready!" },
        new[] { "Pulsa las teclas de abajo al ritmo.", "Press the keys below to the beat." },
        new[] { "¡Otra vez!", "Again!" },
        new[] { "¡Ya!", "Go!" },
        new[] { "FASE {0}: FÁCIL", "PHASE {0}: EASY" },
        new[] { "FASE {0}: NORMAL", "PHASE {0}: NORMAL" },
        new[] { "FASE {0}: DIFÍCIL", "PHASE {0}: HARD" },
        new[] { "¡Fase superada!", "Phase cleared!" },
        new[] { "Fase {0}/{1}   Aciertos: {2}   Fallos: {3}", "Phase {0}/{1}   Hits: {2}   Misses: {3}" },
        new[] { "Aciertos: {0}   Fallos: {1}", "Hits: {0}   Misses: {1}" },
        new[] { "¡Has ganado el duelo!", "You won the duel!" },
        new[] { "Los niños vuelven a sus casas, felices.", "The children go back home, happy." },
        new[] { "¡Has fallado!", "You missed!" },
        new[] { "El flautista se ríe de ti...", "The Piper laughs at you..." },

        // ---------- Libros de la estantería ----------
        new[] { "El flautista de Hamelín", "The Pied Piper of Hamelin" },
        new[] { "La Bella y la Bestia", "Beauty and the Beast" },
        new[] { "Elige un libro", "Choose a book" },
        new[] { "Sin completar", "Not completed" },
        new[] { "Final bueno conseguido", "Good ending achieved" },
        new[] { "Final malo conseguido", "Bad ending achieved" },
        new[] { "Haz clic en el libro para jugar · ESC para cerrar", "Click the book to play · ESC to close" },

        // ---------- Castillo ----------
        new[] { "¡Comedor y cocina listos!", "Dining room and kitchen done!" },
        new[] { "La Bestia quiere hablar contigo.", "The Beast wants to talk to you." },

        // ---------- Velas de Lumiere ----------
        new[] { "Vela {0} de {1}   ·   Aciertos: {2}/{3}   ·   Fallos: {4}/{5}   ·   ¡Última oportunidad!",
                "Candle {0} of {1}   ·   Hits: {2}/{3}   ·   Misses: {4}/{5}   ·   Last chance!" },
        new[] { "Vela {0} de {1}   ·   Aciertos: {2}/{3}   ·   Fallos: {4}/{5}",
                "Candle {0} of {1}   ·   Hits: {2}/{3}   ·   Misses: {4}/{5}" },
        new[] { "Las {0} velas ya están encendidas. ¡Gracias!", "All {0} candles are already lit. Thank you!" },
        new[] { "Pulsa ESPACIO (o haz clic) cuando el círculo que se encoge coincida con el círculo fijo.",
                "Press SPACE (or click) when the shrinking circle matches the fixed circle." },
        new[] { "¡Vela encendida!", "Candle lit!" },
        new[] { "Se han apagado todas las velas. ¡Última oportunidad!", "All the candles went out. Last chance!" },
        new[] { "Se ha apagado una vela. ¡Hay que volver a encenderla!", "A candle went out. Light it again!" },
        new[] { "¡Game over! Las velas se han apagado.", "Game over! The candles went out." },
        new[] { "Vuelve a intentarlo.", "Try again." },
        new[] { "¡Las {0} velas están encendidas!", "All {0} candles are lit!" },
        new[] { "El comedor luce de lo más romántico.", "The dining room looks wonderfully romantic." },

        // ---------- Cocina ----------
        new[] { "Espaguetis {0}     Tomate {1}     Albóndigas {2}     ·     Llevas: {3}",
                "Spaghetti {0}     Tomato {1}     Meatballs {2}     ·     Carrying: {3}" },
        new[] { "Habla con la señora Potts", "Talk to Mrs. Potts" },
        new[] { "Habla primero con la señora Potts", "Talk to Mrs. Potts first" },
        new[] { "Habla primero con la señora Potts.", "Talk to Mrs. Potts first." },
        new[] { "Ya llevas {0}. Déjalo antes en su sitio.", "You're already carrying {0}. Put it in its place first." },
        new[] { "Es {0}: aquí hay que dejar {1}", "That's {0}: {1} goes here" },
        new[] { "Eso no va ahí. ¡Prueba en otro sitio!", "That doesn't go there. Try somewhere else!" },
        new[] { "Cocinando...", "Cooking..." },
        new[] { "¡La cena de Bella y la Bestia está lista!", "Belle and the Beast's dinner is ready!" },
        new[] { "La señora Potts está encantada.", "Mrs. Potts is delighted." },
        new[] { "La cena ya está lista. ¡Gracias!", "Dinner is already ready. Thank you!" },
        new[] { "¡La cena está lista! Ya puedes volver al castillo", "Dinner is ready! You can go back to the castle now" },
        new[] { "Espaguetis", "Spaghetti" },
        new[] { "Tomate", "Tomato" },
        new[] { "Albóndigas", "Meatballs" },
        new[] { "nada", "nothing" },
        new[] { "los espaguetis", "the spaghetti" },
        new[] { "el tomate", "the tomato" },
        new[] { "las albóndigas", "the meatballs" },
        new[] { "la olla", "the pot" },
        new[] { "la sartén", "the pan" },
        new[] { "el cazo", "the saucepan" },
        new[] { "la despensa", "the pantry" },
        new[] { "la caja de carne", "the meat crate" },
        new[] { "la nevera", "the fridge" },

        // ---------- Sala de la rosa ----------
        new[] { "Moscas derrotadas: {0}/{1}     ·     Salud de la rosa: {2}/{3}",
                "Flies defeated: {0}/{1}     ·     Rose health: {2}/{3}" },
        new[] { "Pulsa la tecla que lleva cada mosca para derrotarla", "Press the key each fly carries to defeat it" },
        new[] { "antes de que toque la rosa.", "before it touches the rose." },
        new[] { "¡Otra vez! Protege la rosa.", "Again! Protect the rose." },
        new[] { "La rosa se ha marchitado...", "The rose has withered..." },
        new[] { "¡Inténtalo de nuevo!", "Try again!" },
        new[] { "La rosa se ha marchitado y el maleficio no se rompe...", "The rose has withered and the curse is not broken..." },
        new[] { "¡Has salvado la rosa!", "You saved the rose!" },
        new[] { "Bella y la Bestia hacen las paces y el maleficio se rompe.", "Belle and the Beast make peace and the curse is broken." },
        new[] { "La rosa está a salvo", "The rose is safe" },
        new[] { "La rosa luce preciosa. ¡Gracias por cuidarla!", "The rose looks beautiful. Thank you for taking care of it!" },
        new[] { "Fase {0}/{1}   ·   Moscas derrotadas: {2}/{3}   ·   Salud de la rosa: {4}/{5}",
                "Phase {0}/{1}   ·   Flies defeated: {2}/{3}   ·   Rose health: {4}/{5}" },

        // ---------- Diálogo: el flautista (torre) ----------
        new[] { "Ay... estoy enfermo y no puedo salir de la torre.", "Ah... I'm sick and I can't leave the tower." },
        new[] { "Toma mi flauta, la vas a necesitar.", "Take my flute, you're going to need it." },
        new[] { "Mi partitura está en el cofre del primer piso, pero está cerrado.", "My sheet music is in the chest on the first floor, but it's locked." },
        new[] { "Busca la llave en el segundo piso.", "Look for the key on the second floor." },
        new[] { "(Has recibido la flauta)", "(You received the flute)" },
        new[] { "Busca la llave en el segundo piso y abre el cofre del primer piso.", "Look for the key on the second floor and open the chest on the first floor." },
        new[] { "¡Has encontrado la llave! Ahora abre el cofre del primer piso.", "You found the key! Now open the chest on the first floor." },
        new[] { "Dentro está mi partitura. ¡La necesito para atrapar a las ratas!", "My sheet music is inside. I need it to catch the rats!" },
        new[] { "¡Mi partitura! Sabía que podrías conseguirla.", "My sheet music! I knew you could get it." },
        new[] { "Con la flauta y esta melodía, las ratas se quedarán quietas. Toca Do, Mi y Sol, seguidos.",
                "With the flute and this melody, the rats will freeze. Play Do, Mi and Sol, one after another." },
        new[] { "Sal por la puerta de la derecha y atrapa a las cinco ratas del pueblo.", "Go out the door on the right and catch the five rats in the village." },
        new[] { "¡Mucha suerte!", "Good luck!" },

        // ---------- Diálogo: el niño sordo ----------
        new[] { "(El niño te mira y mueve los labios, pero no oye nada de lo que le dices.)", "(The boy looks at you and moves his lips, but he can't hear anything you say.)" },
        new[] { "(No hay forma de hablar con él. Quizá escribiendo...)", "(There's no way to talk to him. Maybe by writing...)" },
        new[] { "(Necesitas papel y algo con que escribir. Tal vez en el pueblo.)", "(You need paper and something to write with. Maybe in the village.)" },
        new[] { "(Le entregas el papel y el bolígrafo.)", "(You hand him the paper and the pen.)" },
        new[] { "Niño: Gracias. Los demás niños siguieron el camino del bosque, hacia la montaña.", "Boy: Thank you. The other children followed the forest path, toward the mountain." },
        new[] { "(Ya sabes hacia dónde seguir.)", "(Now you know where to go.)" },
        new[] { "Niño: Sigue el camino hacia la montaña. ¡Suerte!", "Boy: Follow the path to the mountain. Good luck!" },

                // ---------- Diálogo: los habitantes del pueblo ----------
        new[] { "¡Malditos roedores! Se han comido media despensa.", "Cursed rodents! They've eaten half the pantry." },
        new[] { "Si alguien nos librara de ellos...", "If only someone would rid us of them..." },
        new[] { "Las ratas se han ido, ¡qué alivio!", "The rats are gone, what a relief!" },
        new[] { "Pero mi hijo no ha vuelto del bosque... Con su pierna mala, me preocupa mucho.", "But my son hasn't come back from the forest... With his bad leg, I'm very worried." },
        new[] { "Las ratas se cuelan por todas partes. ¡Ni los niños están seguros!", "The rats sneak in everywhere. Not even the children are safe!" },
        new[] { "El flautista de la torre sabe una melodía para espantarlas, pero está enfermo.", "The Piper in the tower knows a melody to scare them away, but he's ill." },
        new[] { "Gracias a ti ya no hay ratas en el pueblo.", "Thanks to you there are no more rats in the village." },
        new[] { "Mi niño salió al bosque con sus amigos y aún no ha vuelto. Si lo ves, dile que su madre lo espera.", "My boy went into the forest with his friends and hasn't come back yet. If you see him, tell him his mother is waiting." },
        new[] { "Estas ratas no me dejan trabajar. Y mi hermana pequeña les tiene mucho miedo.", "These rats won't let me work. And my little sister is terrified of them." },
        new[] { "Se acabaron las ratas. Gracias.", "No more rats. Thank you." },
        new[] { "Pero mi hermana no está. Ella no ve, y se habrá perdido por el bosque. ¡Encuéntrala, por favor!", "But my sister isn't here. She can't see, and she must have gotten lost in the forest. Please find her!" },
        new[] { "A ella le gusta sentarse junto al río y guiarse por el sonido de la música.", "She likes to sit by the river and follow the sound of music." },
        new[] { "¡Qué horror de ratas! Y mi niño no oye nada: no puede avisarme si pasa algo.", "What a horror, these rats! And my boy can't hear anything: he can't warn me if something happens." },
        new[] { "Las ratas ya no están, pero mi hijo no ha vuelto del bosque. Es sordo, ¡cuánto me preocupa!", "The rats are gone, but my son hasn't come back from the forest. He's deaf, I'm so worried!" },
        new[] { "¿Has visto a mi hijo? ¿Dices que no puede oírte?", "Have you seen my son? You say he can't hear you?" },
        new[] { "Claro, no oye. Para hablar con él hay que escribir. Toma esta hoja de papel, seguro que le sirve.", "Of course, he can't hear. To talk to him you have to write. Take this sheet of paper, it will surely help." },
        new[] { "(Has recibido el papel)", "(You received the paper)" },
        new[] { "Dale la hoja a mi niño y dile que lo quiero mucho.", "Give the paper to my boy and tell him I love him very much." },
        new[] { "Estas ratas me tienen harta. Y mi hijo no se entera de nada, porque no oye.", "I'm fed up with these rats. And my son doesn't notice anything, because he can't hear." },
        new[] { "Por fin sin ratas. ¿Has visto a mi hijo por el bosque? No oye, así que se asusta con facilidad.", "Finally, no rats. Have you seen my son in the forest? He can't hear, so he startles easily." },
        new[] { "¿Has hablado con mi hijo? ¿Y no podíais entenderos? Claro, es sordo.", "Did you talk to my son? And you couldn't understand each other? Of course, he's deaf." },
        new[] { "Él se comunica escribiendo. Toma este bolígrafo: con una hoja podréis hablar.", "He communicates by writing. Take this pen: with a sheet of paper you'll be able to talk." },
        new[] { "(Has recibido el bolígrafo)", "(You received the pen)" },
        new[] { "Con papel y bolígrafo os entenderéis. ¡Gracias por ayudarle!", "With paper and pen you'll understand each other. Thank you for helping him!" },
        new[] { "(Ya tienes el papel y el bolígrafo. ¡Vuelve con el niño sordo!)", "(You now have the paper and the pen. Go back to the deaf boy!)" },
        
                // ---------- Diálogo: los niños capturados (cueva) ----------
        new[] { "Niño: ¡Ayúdanos! El flautista nos hechizó con su melodía y no podemos movernos.", "Boy: Help us! The Piper bewitched us with his melody and we can't move." },
        new[] { "Niña: Tengo miedo... Quiero volver a casa con mi mamá.", "Girl: I'm scared... I want to go home to my mom." },
        new[] { "Niño: Tú puedes vencerlo. ¡Toca mejor que él!", "Boy: You can beat him. Play better than he does!" },
        
                // ---------- Diálogo: entrada de la cueva (el flautista) ----------
        new[] { "Flautista: ¡Silencio, niños! Alguien se acerca a mi cueva...", "Piper: Quiet, children! Someone is approaching my cave..." },
        new[] { "Flautista: Ja, ja, ja... Que venga. Nadie me quita mi música.", "Piper: Ha, ha, ha... Let them come. Nobody takes my music from me." },
        
        // ---------- Diálogo: el flautista (cueva) ----------
        new[] { "Vaya, vaya... Has llegado hasta mi cueva.", "Well, well... You've made it to my cave." },
        new[] { "Los niños ya me pertenecen. Mi melodía los ha hechizado.", "The children are mine now. My melody has bewitched them." },
        new[] { "Si quieres recuperarlos, tendrás que vencerme en un duelo de música.", "If you want them back, you'll have to beat me in a music duel." },
        new[] { "¡Prepara tu flauta! Pulsa las teclas al ritmo de mi melodía.", "Get your flute ready! Press the keys to the rhythm of my melody." },

        // ---------- Diálogo: Din Don ----------
        new[] { "¡Bienvenido al castillo de la Bestia! Soy Din Don, el reloj.", "Welcome to the Beast's castle! I'm Din Don, the clock." },
        new[] { "Tenemos un problema: Bella y la Bestia se han peleado, y así no se romperá el maleficio.", "We have a problem: Belle and the Beast have quarreled, and that way the curse will never be broken." },
        new[] { "Necesitamos tu ayuda. Ayuda a Lumiere en el comedor y a la señora Potts en la cocina.", "We need your help. Help Lumiere in the dining room and Mrs. Potts in the kitchen." },
        new[] { "Cuando termines, podrás afrontar el último desafío. ¡El orden no importa!", "When you're done, you'll be able to face the final challenge. The order doesn't matter!" },
        new[] { "Recuerda: ayuda a Lumiere en el comedor y a la señora Potts en la cocina.", "Remember: help Lumiere in the dining room and Mrs. Potts in the kitchen." },
        new[] { "¡Lo habéis conseguido! Lumiere y la señora Potts están encantados.", "You did it! Lumiere and Mrs. Potts are delighted." },
        new[] { "Ahora ve a hablar con la Bestia: te está esperando en el castillo.", "Now go talk to the Beast: he's waiting for you in the castle." },

        // ---------- Diálogo: Lumiere ----------
        new[] { "¡Bonsoir! Soy Lumiere, el candelabro de la Bestia.", "Bonsoir! I'm Lumiere, the Beast's candelabra." },
        new[] { "Esta noche quiero que el comedor tenga un ambiente de lo más romántico.", "Tonight I want the dining room to feel wonderfully romantic." },
        new[] { "¿Me ayudas a encender las 6 velas de mi candelabro? ¡Solo hace falta buen pulso!", "Will you help me light the 6 candles on my candelabra? All it takes is a steady hand!" },
        new[] { "¡Magnífico! Las seis velas brillan y el comedor luce de lo más romántico.", "Magnificent! All six candles are shining and the dining room looks wonderfully romantic." },
        new[] { "Merci beaucoup, mon ami. Ahora Bella y la Bestia podrán cenar a gusto.", "Merci beaucoup, mon ami. Now Belle and the Beast can have dinner in peace." },

        // ---------- Diálogo: la señora Potts ----------
        new[] { "¡Ay, querido! Soy la señora Potts, la cocinera del castillo.", "Oh, dear! I'm Mrs. Potts, the castle's cook." },
        new[] { "Esta noche Bella y la Bestia cenan juntos, ¡y se me ha desordenado toda la cocina!", "Tonight Belle and the Beast are having dinner together, and my whole kitchen is a mess!" },
        new[] { "Necesito tres ingredientes: espaguetis, tomate y albóndigas.", "I need three ingredients: spaghetti, tomato and meatballs." },
        new[] { "Los espaguetis van en la olla, las albóndigas en la sartén y el tomate en el cazo. ¡Solo puedes llevar uno cada vez!", "The spaghetti goes in the pot, the meatballs in the pan and the tomato in the saucepan. You can only carry one at a time!" },
        new[] { "¡Ay, querido! La cena huele de maravilla.", "Oh, dear! Dinner smells wonderful." },
        new[] { "Gracias a ti, Bella y la Bestia cenarán como se merecen.", "Thanks to you, Belle and the Beast will have the dinner they deserve." },

        // ---------- Diálogo: la Bestia ----------
        new[] { "Grrr... Ah, eres tú. Gracias por ayudar a Lumiere y a la señora Potts.", "Grrr... Ah, it's you. Thank you for helping Lumiere and Mrs. Potts." },
        new[] { "Esta noche hay un baile y estoy muy preocupado: temo que la rosa empeore.", "There's a ball tonight and I'm very worried: I fear the rose will get worse." },
        new[] { "Por favor, ve a la sala de la rosa y vigílala para que no se marchite.", "Please go to the rose room and watch over it so it doesn't wither." },
        new[] { "Vigila la rosa, por favor. ¡No dejes que se marchite!", "Watch over the rose, please. Don't let it wither!" },

        // ---------- Diálogo: la rosa ----------
        new[] { "Esta es la rosa encantada. Si se marchita, el maleficio de la Bestia será eterno.", "This is the enchanted rose. If it withers, the Beast's curse will last forever." },
        new[] { "¡Ay, vienen moscas! Pulsa la tecla que lleva cada una para derrotarla antes de que toque la rosa.", "Oh no, flies are coming! Press the key each one carries to defeat it before it touches the rose." }
    };
}
