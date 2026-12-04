// Tabla de traducción: { español, inglés }.
// Las partes que cambian (números, nombres...) se marcan con {0}, {1}, etc.
public static class Traducciones
{
    public static readonly string[][] Pares =
    {
        // ---------- Hub y menú principal ----------
        new[] { "Jugar", "Play" },
        new[] { "Opciones", "Options" },
        new[] { "Salir", "Quit" },
        new[] { "Volver", "Back" },
        new[] { "Volver al hub", "Back to the hub" },
        new[] { "Shards of Tales", "Shards of Tales" },

        // ---------- Opciones: títulos y botones ----------
        new[] { "OPCIONES", "OPTIONS" },
        new[] { "SONIDO", "SOUND" },
        new[] { "CONTROLES", "CONTROLS" },
        new[] { "GRÁFICOS", "GRAPHICS" },
        new[] { "JUEGO", "GAME" },
        new[] { "SENSIBILIDAD", "SENSITIVITY" },
        new[] { "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar el valor   ·   ESC: atrás",
                "W/S or arrows: choose   ·   A/D or left/right arrows: change the value   ·   ESC: back" },
        new[] { "IDIOMA: ESPAÑOL", "IDIOMA: ESPAÑOL" },
        new[] { "LANGUAGE: ENGLISH", "LANGUAGE: ENGLISH" },
        new[] { "RESTABLECER", "RESET" },

        // ---------- Opciones: textos de ayuda de abajo ----------
        new[] { "W/S o flechas: moverse   ·   Intro o clic: entrar   ·   ESC: cerrar",
                "W/S or arrows: move   ·   Enter or click: select   ·   ESC: close" },
        new[] { "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar volumen   ·   ESC: atrás",
                "W/S or arrows: choose   ·   A/D or left/right arrows: change volume   ·   ESC: back" },
        new[] { "Elige una casilla con Intro o clic y pulsa la tecla nueva   ·   Retroceso: quitar   ·   ESC: atrás",
                "Pick a slot with Enter or click, then press the new key   ·   Backspace: clear   ·   ESC: back" },
        new[] { "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar   ·   Intro: siguiente valor   ·   ESC: atrás",
                "W/S or arrows: choose   ·   A/D or left/right arrows: change   ·   Enter: next value   ·   ESC: back" },

        // ---------- Opciones: sonido ----------
        new[] { "GENERAL", "MASTER" },
        new[] { "MÚSICA", "MUSIC" },
        new[] { "EFECTOS", "EFFECTS" },

        // ---------- Opciones: controles ----------
        new[] { "MOVIMIENTO Y ACCIONES", "MOVEMENT AND ACTIONS" },
        new[] { "FLAUTA", "FLUTE" },
        new[] { "Izquierda", "Left" },
        new[] { "Derecha", "Right" },
        new[] { "Arriba (subir)", "Up (climb)" },
        new[] { "Abajo (bajar)", "Down (descend)" },
        new[] { "Saltar", "Jump" },
        new[] { "Interactuar", "Interact" },
        new[] { "Nota Do", "Note Do" },
        new[] { "Nota Re", "Note Re" },
        new[] { "Nota Mi", "Note Mi" },
        new[] { "Nota Fa", "Note Fa" },
        new[] { "Nota Sol", "Note Sol" },
        new[] { "Nota La", "Note La" },
        new[] { "Nota Si", "Note Si" },
        new[] { "Pulsa una tecla...", "Press a key..." },
        new[] { "Controles restablecidos.", "Controls reset." },
        new[] { "Esa tecla ya se usaba en \"{0}\". Se la hemos quitado.",
                "That key was already used for \"{0}\". We removed it from there." },
        new[] { "Atención: \"{0}\" se ha quedado sin tecla.",
                "Warning: \"{0}\" has no key assigned." },

        // ---------- Nombres de teclas ----------
        new[] { "Sin asignar", "Unassigned" },
        new[] { "Espacio", "Space" },
        new[] { "Intro", "Enter" },
        new[] { "Intro (num)", "Enter (numpad)" },
        new[] { "Retroceso", "Backspace" },
        new[] { "Suprimir", "Delete" },
        new[] { "Flecha izq.", "Left arrow" },
        new[] { "Flecha der.", "Right arrow" },
        new[] { "Flecha arriba", "Up arrow" },
        new[] { "Flecha abajo", "Down arrow" },
        new[] { "Mayús izq.", "Left Shift" },
        new[] { "Mayús der.", "Right Shift" },
        new[] { "Ctrl izq.", "Left Ctrl" },
        new[] { "Ctrl der.", "Right Ctrl" },
        new[] { "Alt izq.", "Left Alt" },
        new[] { "Alt der.", "Right Alt" },
        new[] { "Bloq Mayús", "Caps Lock" },
        new[] { "Num {0}", "Num {0}" },

        // ---------- Opciones: gráficos ----------
        new[] { "Pantalla completa", "Fullscreen" },
        new[] { "Resolución", "Resolution" },
        new[] { "Calidad gráfica", "Graphics quality" },
        new[] { "Sincronización vertical", "V-Sync" },
        new[] { "Límite de FPS", "FPS limit" },
        new[] { "Sí", "Yes" },
        new[] { "No", "No" },
        new[] { "Activada", "On" },
        new[] { "Desactivada", "Off" },
        new[] { "Sin límite", "Unlimited" },
        new[] { "«   {0}   »", "«   {0}   »" },
        new[] { "{0} FPS", "{0} FPS" },
        new[] { "{0} x {1}", "{0} x {1}" },

        // ---------- Pausa y salir ----------
        new[] { "PAUSA", "PAUSE" },
        new[] { "CONTINUAR", "CONTINUE" },
        new[] { "VOLVER AL MENÚ", "BACK TO MENU" },
        new[] { "SALIR DEL JUEGO", "QUIT GAME" },
        new[] { "SÍ", "YES" },
        new[] { "NO", "NO" },
        new[] { "¿Volver al menú?", "Back to the menu?" },
        new[] { "Se perderá el avance del minijuego en curso.",
                "The progress of the current minigame will be lost." },
        new[] { "¿Salir del juego?", "Quit the game?" },
        new[] { "¿SALIR DEL JUEGO?", "QUIT THE GAME?" },
        new[] { "Todavía no hay partida guardada: se perderá el avance.",
                "There is no saved game yet: your progress will be lost." },
        new[] { "W/S o flechas: moverse   ·   Intro o clic: aceptar   ·   ESC: continuar",
                "W/S or arrows: move   ·   Enter or click: accept   ·   ESC: continue" },
        new[] { "W/S o flechas: moverse   ·   Intro o clic: aceptar   ·   ESC: cancelar",
                "W/S or arrows: move   ·   Enter or click: accept   ·   ESC: cancel" },

        // ---------- Pantalla de derrota ----------
        new[] { "HAS PERDIDO", "YOU LOST" },
        new[] { "El flautista se marcha con todos los niños...",
                "The Piper leaves with all the children..." },
        new[] { "(Final malo)", "(Bad ending)" },
        new[] { "VOLVER A INTENTAR", "TRY AGAIN" }
    };
}
