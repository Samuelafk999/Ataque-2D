using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // =========================================================
    // DIBUJOS: arrastra aquí tus imágenes desde Assets.
    // =========================================================

    [Header("Dibujos del juego")]
    public Sprite spriteFondo;       // Fondo de batalla.
    public Sprite spriteMax;         // Dibujo de Max.
    public Sprite spriteEnemigo;     // Dibujo del enemigo.

    [Header("Dibujos de ataques")]
    public Texture2D iconoAtaqueNormal;
    public Texture2D iconoMagia;
    public Texture2D iconoCritico;
    public Texture2D iconoAsustar;

    [Header("Dibujos de estados")]
    public Texture2D iconoDefensaBaja;
    public Texture2D iconoQuemadura;
    public Texture2D iconoSangrado;

    // =========================================================
    // ESTADÍSTICAS
    // =========================================================

    int vidaJugador = 100;
    int vidaEnemigo = 100;

    int magiaJugador = 100;
    int magiaEnemigo = 100;

    int pociones = 3;
    int pocionesMagia = 3;

    int costoMagia = 20;

    // Probabilidad de crítico: 10%.
    float tasaCritica = 0.10f;

    // Probabilidad de Asustar: 45%.
    float probabilidadAsustar = 0.45f;

    // Probabilidad de quemadura o sangrado con magia: 25%.
    float probabilidadEstadoMagia = 0.25f;

    // Defensa normal de Max.
    float defensaJugador = 100f;

    // =========================================================
    // ESTADOS DE MAX
    // =========================================================

    bool quemaduraJugador = false;
    int turnosQuemaduraJugador = 0;

    bool sangradoJugador = false;
    int turnosSangradoJugador = 0;

    bool defensaReducida = false;
    int turnosAsustar = 0;

    // =========================================================
    // ESTADOS DEL ENEMIGO
    // =========================================================

    bool quemaduraEnemigo = false;
    int turnosQuemaduraEnemigo = 0;

    bool sangradoEnemigo = false;
    int turnosSangradoEnemigo = 0;

    // =========================================================
    // CONTROL DEL JUEGO
    // =========================================================

    bool turnoJugador = true;
    bool terminoCombate = false;
    bool bolsaAbierta = false;

    // Evita que los estados resten daño varias veces
    // durante el mismo turno de Max.
    bool estadosProcesadosEnTurnoJugador = false;

    string mensaje = "¡Un enemigo apareció!";

    // =========================================================
    // TEXTO E ICONO DEL ATAQUE VISIBLE
    // =========================================================

    string golpeVisual = "";
    Color colorGolpe = Color.white;
    Texture2D iconoGolpeVisual;

    float tiempoGolpe = 0f;
    bool golpeEnJugador = false;

    SpriteRenderer renderizadorMax;
    SpriteRenderer renderizadorEnemigo;

    GUIStyle texto;
    GUIStyle boton;

    // =========================================================
    // INICIO
    // =========================================================

    void Start()
    {
        CrearFondo();

        renderizadorMax = CrearPersonajeEnPantalla(
            "Jugador",
            0.133f,
            0.50f,
            Color.blue,
            spriteMax
        );

        renderizadorEnemigo = CrearPersonajeEnPantalla(
            "Enemigo",
            0.434f,
            0.283f,
            Color.red,
            spriteEnemigo
        );
    }

    void Update()
    {
        if (tiempoGolpe > 0)
        {
            tiempoGolpe -= Time.deltaTime;
        }
    }

    // =========================================================
    // CREA EL FONDO
    // =========================================================

    void CrearFondo()
    {
        if (spriteFondo == null)
        {
            return;
        }

        GameObject fondo = new GameObject("Fondo");

        SpriteRenderer renderizadorFondo =
            fondo.AddComponent<SpriteRenderer>();

        renderizadorFondo.sprite = spriteFondo;
        renderizadorFondo.sortingOrder = -10;

        fondo.transform.position = new Vector3(0, 0, 0);

        float altoCamara = Camera.main.orthographicSize * 2f;
        float anchoCamara = altoCamara * Camera.main.aspect;

        Vector2 tamanoSprite = spriteFondo.bounds.size;

        fondo.transform.localScale = new Vector3(
            anchoCamara / tamanoSprite.x,
            altoCamara / tamanoSprite.y,
            1
        );
    }

    // =========================================================
    // CREA A MAX Y AL ENEMIGO
    // =========================================================

    SpriteRenderer CrearPersonajeEnPantalla(
        string nombre,
        float x,
        float y,
        Color color,
        Sprite spritePersonaje
    )
    {
        Vector3 posicion = Camera.main.ViewportToWorldPoint(
            new Vector3(x, 1f - y, 10f)
        );

        posicion.z = 0;

        return CrearPersonaje(
            nombre,
            posicion,
            color,
            spritePersonaje
        );
    }

    SpriteRenderer CrearPersonaje(
        string nombre,
        Vector3 posicion,
        Color color,
        Sprite spritePersonaje
    )
    {
        GameObject personaje = new GameObject(nombre);

        personaje.transform.position = posicion;
        personaje.transform.localScale = new Vector3(2.5f, 2.5f, 1);

        SpriteRenderer renderizador =
            personaje.AddComponent<SpriteRenderer>();

        // Si no has puesto dibujo, aparece un cubo de color.
        if (spritePersonaje == null)
        {
            renderizador.sprite = CrearSpriteCuadrado();
            renderizador.color = color;
        }
        else
        {
            renderizador.sprite = spritePersonaje;
            renderizador.color = Color.white;
        }

        return renderizador;
    }

    Sprite CrearSpriteCuadrado()
    {
        Texture2D textura = new Texture2D(1, 1);

        textura.SetPixel(0, 0, Color.white);
        textura.Apply();

        return Sprite.Create(
            textura,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1
        );
    }

    // =========================================================
    // MUESTRA EL TEXTO E ICONO DE ATAQUE
    // =========================================================

    void MostrarGolpe(
        string textoGolpe,
        Color color,
        bool enJugador,
        Texture2D icono
    )
    {
        golpeVisual = textoGolpe;
        colorGolpe = color;
        golpeEnJugador = enJugador;
        iconoGolpeVisual = icono;

        tiempoGolpe = 1f;
    }

    // =========================================================
    // INTERFAZ
    // =========================================================

    void OnGUI()
    {
        CrearEstilos();

        DibujarPanelMax();
        DibujarEstadosMax();
        DibujarGolpeVisual();
        DibujarDialogo();

        if (!terminoCombate)
        {
            DibujarBotones();
        }
    }

    // Panel con nombre, vida y magia de Max.
    void DibujarPanelMax()
    {
        GUI.Box(new Rect(
            Screen.width * 0.03f,
            Screen.height * 0.20f,
            Screen.width * 0.22f,
            125
        ), "");

        GUI.Label(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.21f,
            200,
            25
        ), "MAX", texto);

        GUI.Label(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.24f,
            100,
            20
        ), "Vida", texto);

        DibujarBarra(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.27f,
            Screen.width * 0.18f,
            18
        ), vidaJugador, Color.green);

        GUI.Label(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.29f,
            160,
            20
        ), vidaJugador + " / 100 HP", texto);

        GUI.Label(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.32f,
            100,
            20
        ), "Magia", texto);

        DibujarBarra(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.35f,
            Screen.width * 0.18f,
            18
        ), magiaJugador, Color.blue);

        GUI.Label(new Rect(
            Screen.width * 0.04f,
            Screen.height * 0.37f,
            160,
            20
        ), magiaJugador + " / 100 MP", texto);
    }

    // Cuadro como inventario que muestra fuego, sangrado y Asustar.
    void DibujarEstadosMax()
    {
        if (!quemaduraJugador &&
            !sangradoJugador &&
            !defensaReducida)
        {
            return;
        }

        // Cuadro de estados abajo a la izquierda.
        float xEstados = Screen.width * 0.02f;
        float yEstados = Screen.height * 0.69f;
        float anchoEstados = Screen.width * 0.32f;
        float altoEstados = 130f;

        GUI.Box(new Rect(
            xEstados,
            yEstados,
            anchoEstados,
            altoEstados
        ), "");

        GUIStyle tituloEstado = new GUIStyle(texto);
        tituloEstado.fontSize = 13;

        GUI.Label(new Rect(
            xEstados + 10,
            yEstados + 8,
            anchoEstados - 20,
            22
        ), "ESTADOS DE MAX", tituloEstado);

        float yActual = yEstados + 35;

        // QUEMADURA
        if (quemaduraJugador)
        {
            if (iconoQuemadura != null)
            {
                GUI.DrawTexture(new Rect(
                    xEstados + 10,
                    yActual,
                    22,
                    22
                ), iconoQuemadura);
            }

            GUIStyle estiloFuego = new GUIStyle(GUI.skin.label);
            estiloFuego.fontSize = 11;
            estiloFuego.normal.textColor = new Color(1f, 0.4f, 0f);

            GUI.Label(new Rect(
                xEstados + 38,
                yActual,
                anchoEstados - 45,
                22
            ), "QUEMADURA: " +
               turnosQuemaduraJugador, estiloFuego);

            yActual += 26;
        }

        // SANGRADO
        if (sangradoJugador)
        {
            if (iconoSangrado != null)
            {
                GUI.DrawTexture(new Rect(
                    xEstados + 10,
                    yActual,
                    22,
                    22
                ), iconoSangrado);
            }

            GUIStyle estiloSangrado = new GUIStyle(GUI.skin.label);
            estiloSangrado.fontSize = 11;
            estiloSangrado.normal.textColor = Color.red;

            GUI.Label(new Rect(
                xEstados + 38,
                yActual,
                anchoEstados - 45,
                22
            ), "SANGRADO: " +
            turnosSangradoJugador, estiloSangrado);

            yActual += 26;
        }

        // ASUSTAR / DEFENSA BAJA
        if (defensaReducida)
        {
            if (iconoDefensaBaja != null)
            {
                GUI.DrawTexture(new Rect(
                    xEstados + 10,
                    yActual,
                    22,
                    22
                ), iconoDefensaBaja);
            }

            GUIStyle estiloDefensa = new GUIStyle(GUI.skin.label);
            estiloDefensa.fontSize = 11;
            estiloDefensa.normal.textColor = Color.yellow;

            GUI.Label(new Rect(
                xEstados + 38,
                yActual,
                anchoEstados - 45,
                22
            ), "DEFENSA -10%: " +
               turnosAsustar, estiloDefensa);
        }
    }

    void DibujarGolpeVisual()
    {
        if (tiempoGolpe <= 0)
        {
            return;
        }

        GUIStyle estiloGolpe = new GUIStyle(GUI.skin.label);

        estiloGolpe.fontSize = 24;
        estiloGolpe.fontStyle = FontStyle.Bold;
        estiloGolpe.normal.textColor = colorGolpe;
        estiloGolpe.alignment = TextAnchor.MiddleCenter;

        float xGolpe;
        float yGolpe;

        if (golpeEnJugador)
        {
            xGolpe = Screen.width * 0.05f;
            yGolpe = Screen.height * 0.48f;
        }
        else
        {
            xGolpe = Screen.width * 0.32f;
            yGolpe = Screen.height * 0.28f;
        }

        if (iconoGolpeVisual != null)
        {
            GUI.DrawTexture(new Rect(
                xGolpe,
                yGolpe,
                50,
                50
            ), iconoGolpeVisual);
        }

        GUI.Label(new Rect(
            xGolpe + 55,
            yGolpe,
            250,
            50
        ), golpeVisual, estiloGolpe);
    }

    void DibujarDialogo()
    {
        float anchoDialogo = Screen.width * 0.55f;
        float xDialogo = (Screen.width - anchoDialogo) / 2f;
        float yDialogo = Screen.height * 0.76f;

        GUI.Box(new Rect(
            xDialogo,
            yDialogo,
            anchoDialogo,
            105
        ), "");

        GUI.Label(new Rect(
            xDialogo + 20,
            yDialogo + 20,
            anchoDialogo - 40,
            65
        ), mensaje, texto);
    }
    // =========================================================
    // BOTONES E INVENTARIO
    // =========================================================

    void DibujarBotones()
    {
        float xBotones = Screen.width * 0.748f;
        float yBotones = Screen.height * 0.42f;
        float anchoBoton = Screen.width * 0.20f;
        float altoBoton = 45f;

        GUI.enabled = turnoJugador;

        // Ataque normal hace 10.
        if (GUI.Button(new Rect(
            xBotones,
            yBotones,
            anchoBoton,
            altoBoton
        ), "ATAQUE\n10 de daño", boton))
        {
            Atacar(10, "Max atacó al enemigo.");
        }

        // Magia hace 15 y consume 20 MP.
        if (GUI.Button(new Rect(
            xBotones,
            yBotones + 52,
            anchoBoton,
            altoBoton
        ), "KILL / MAGIA\n15 daño - 20 MP", boton))
        {
            LanzarMagiaJugador();
        }

        if (GUI.Button(new Rect(
            xBotones,
            yBotones + 104,
            anchoBoton,
            altoBoton
        ), "BOLSA", boton))
        {
            bolsaAbierta = !bolsaAbierta;
        }

        if (bolsaAbierta)
        {
            DibujarInventario();
        }

        GUI.enabled = true;
    }

    void DibujarInventario()
    {
        float xInventario = Screen.width * 0.48f;
        float yInventario = Screen.height * 0.34f;
        float anchoInventario = Screen.width * 0.26f;
        float altoInventario = Screen.height * 0.48f;

        GUI.Box(new Rect(
            xInventario,
            yInventario,
            anchoInventario,
            altoInventario
        ), "");

        GUI.Label(new Rect(
            xInventario + 15,
            yInventario + 15,
            anchoInventario - 30,
            30
        ), "INVENTARIO", texto);

        if (GUI.Button(new Rect(
            xInventario + 15,
            yInventario + 55,
            anchoInventario - 30,
            60
        ), "CURAR VIDA +25\nPociones: " + pociones, boton))
        {
            Curar();
        }

        if (GUI.Button(new Rect(
            xInventario + 15,
            yInventario + 125,
            anchoInventario - 30,
            60
        ), "RECUPERAR MAGIA +40\nPociones: " + pocionesMagia, boton))
        {
            RecuperarMagia();
        }

        if (GUI.Button(new Rect(
            xInventario + 15,
            yInventario + 195,
            anchoInventario - 30,
            40
        ), "CERRAR", boton))
        {
            bolsaAbierta = false;
        }
    }

    // =========================================================
    // EFECTOS DE QUEMADURA Y SANGRADO
    // =========================================================

    // Aplica fuego o sangrado al enemigo cuando Max usa magia.
    string AplicarEstadosAlEnemigo()
    {
        string resultado = "";

        if (Random.value < probabilidadEstadoMagia)
        {
            quemaduraEnemigo = true;
            turnosQuemaduraEnemigo = 3;

            resultado += " Quemadura: 3 turnos.";
        }

        if (Random.value < probabilidadEstadoMagia)
        {
            sangradoEnemigo = true;
            turnosSangradoEnemigo = 3;

            resultado += " Sangrado: 3 turnos.";
        }

        return resultado;
    }

    // Aplica fuego o sangrado a Max cuando enemigo usa magia.
    string AplicarEstadosAMax()
    {
        string resultado = "";

        if (Random.value < probabilidadEstadoMagia)
        {
            quemaduraJugador = true;
            turnosQuemaduraJugador = 3;

            resultado += " Max tiene quemadura: 3 turnos.";
        }

        if (Random.value < probabilidadEstadoMagia)
        {
            sangradoJugador = true;
            turnosSangradoJugador = 3;

            resultado += " Max tiene sangrado: 3 turnos.";
        }

        return resultado;
    }

    // Daño de fuego y sangrado del enemigo.
    void ProcesarEstadosEnemigo()
    {
        int danoTotal = 0;
        string textoEstados = "";

        if (quemaduraEnemigo)
        {
            danoTotal += 2;
            turnosQuemaduraEnemigo--;

            textoEstados += " El enemigo recibe 2 por quemadura.";

            if (turnosQuemaduraEnemigo <= 0)
            {
                quemaduraEnemigo = false;
                textoEstados += " La quemadura se quitó.";
            }
        }

        if (sangradoEnemigo)
        {
            danoTotal += 3;
            turnosSangradoEnemigo--;

            textoEstados += " El enemigo recibe 3 por sangrado.";

            if (turnosSangradoEnemigo <= 0)
            {
                sangradoEnemigo = false;
                textoEstados += " El sangrado se quitó.";
            }
        }

        if (danoTotal > 0)
        {
            vidaEnemigo -= danoTotal;

            mensaje = textoEstados;

            MostrarGolpe(
                "ESTADO - " + danoTotal,
                new Color(1f, 0.4f, 0f),
                false,
                iconoQuemadura
            );
        }
    }

    // Daño de fuego y sangrado de Max.
    void ProcesarEstadosMax()
    {
        int danoTotal = 0;
        string textoEstados = "";

        if (quemaduraJugador)
        {
            danoTotal += 2;
            turnosQuemaduraJugador--;

            textoEstados += " Max recibe 2 por quemadura.";

            if (turnosQuemaduraJugador <= 0)
            {
                quemaduraJugador = false;
                textoEstados += " La quemadura se quitó.";
            }
        }

        if (sangradoJugador)
        {
            danoTotal += 3;
            turnosSangradoJugador--;

            textoEstados += " Max recibe 3 por sangrado.";

            if (turnosSangradoJugador <= 0)
            {
                sangradoJugador = false;
                textoEstados += " El sangrado se quitó.";
            }
        }

        if (danoTotal > 0)
        {
            vidaJugador -= danoTotal;

            mensaje = textoEstados;

            MostrarGolpe(
                "ESTADO - " + danoTotal,
                new Color(1f, 0.4f, 0f),
                true,
                iconoQuemadura
            );

            if (vidaJugador <= 0)
            {
                vidaJugador = 0;
                Finalizar("Max ha perdido el combate.");
            }
        }
    }

    // Procesa fuego y sangrado una vez por turno de Max.
    bool PrepararAccionMax()
    {
        if (!turnoJugador || terminoCombate)
        {
            return false;
        }

        if (!estadosProcesadosEnTurnoJugador)
        {
            ProcesarEstadosMax();

            estadosProcesadosEnTurnoJugador = true;
        }

        if (vidaJugador <= 0 || terminoCombate)
        {
            return false;
        }

        return true;
    }

    // =========================================================
    // ATAQUE DE MAX
    // =========================================================

    void Atacar(int dano, string accion, bool esMagia = false)
    {
        if (!PrepararAccionMax())
        {
            return;
        }

        EjecutarAtaqueMax(dano, accion, esMagia);
    }

    void EjecutarAtaqueMax(int dano, string accion, bool esMagia)
    {
        bool esCritico = Random.value < tasaCritica;

        if (esCritico)
        {
            dano *= 2;

            mensaje = accion +
                " ¡GOLPE CRÍTICO! Hiciste " + dano + " de daño.";

            MostrarGolpe(
                "CRÍTICO - " + dano,
                Color.yellow,
                false,
                iconoCritico
            );
        }
        else if (esMagia)
        {
            mensaje = accion + " Hiciste " + dano + " de daño.";

            MostrarGolpe(
                "MAGIA - " + dano,
                new Color(0.2f, 0.7f, 1f),
                false,
                iconoMagia
            );
        }
        else
        {
            mensaje = accion + " Hiciste " + dano + " de daño.";

            MostrarGolpe(
                "GOLPE - " + dano,
                Color.red,
                false,
                iconoAtaqueNormal
            );
        }

        vidaEnemigo -= dano;

        // La magia tiene probabilidad de quemadura y sangrado.
        if (esMagia && vidaEnemigo > 0)
        {
            mensaje += AplicarEstadosAlEnemigo();
        }

        if (vidaEnemigo <= 0)
        {
            vidaEnemigo = 0;
            Finalizar("¡Max ganó el combate!");
            return;
        }

        StartCoroutine(TurnoEnemigo());
    }

    // =========================================================
    // MAGIA DE MAX
    // =========================================================

    void LanzarMagiaJugador()
    {
        if (!PrepararAccionMax())
        {
            return;
        }

        if (magiaJugador < costoMagia)
        {
            mensaje = "Magia insuficiente para lanzar el ataque mágico.";
            return;
        }

        magiaJugador -= costoMagia;

        // Magia hace 15 de daño.
        EjecutarAtaqueMax(15, "Max lanzó magia.", true);
    }

    // =========================================================
    // POCIONES
    // =========================================================

    void Curar()
    {
        if (!PrepararAccionMax())
        {
            return;
        }

        if (pociones <= 0)
        {
            mensaje = "No tienes más pociones de vida.";
            return;
        }

        if (vidaJugador >= 100)
        {
            mensaje = "La vida de Max ya está completa.";
            return;
        }

        pociones--;

        vidaJugador = Mathf.Min(100, vidaJugador + 25);

        mensaje = "Max recuperó 25 de vida.";

        bolsaAbierta = false;

        StartCoroutine(TurnoEnemigo());
    }

    void RecuperarMagia()
    {
        if (!PrepararAccionMax())
        {
            return;
        }

        if (pocionesMagia <= 0)
        {
            mensaje = "No tienes más pociones de magia.";
            return;
        }

        if (magiaJugador >= 100)
        {
            mensaje = "La magia de Max ya está completa.";
            return;
        }

        pocionesMagia--;

        magiaJugador = Mathf.Min(100, magiaJugador + 40);

        mensaje = "Max recuperó 40 de magia.";

        bolsaAbierta = false;

        StartCoroutine(TurnoEnemigo());
    }

    // =========================================================
    // TURNO DEL ENEMIGO
    // =========================================================

    IEnumerator TurnoEnemigo()
    {
        turnoJugador = false;

        yield return new WaitForSeconds(1.5f);

        // Primero se aplican estados de fuego y sangrado.
        ProcesarEstadosEnemigo();

        if (vidaEnemigo <= 0)
        {
            vidaEnemigo = 0;
            Finalizar("¡Max ganó el combate!");
            yield break;
        }

        yield return new WaitForSeconds(0.7f);

        // El enemigo puede usar Asustar una vez.
        bool enemigoAsusta =
            !defensaReducida &&
            Random.value < probabilidadAsustar;

        if (enemigoAsusta)
        {
            yield return StartCoroutine(AnimacionAsustar());

            defensaJugador = 90f;
            defensaReducida = true;
            turnosAsustar = 3;

            mensaje =
                "¡El enemigo asustó a Max! Defensa de Max: -10%.";

            MostrarGolpe(
                "ASUSTAR\nDEF -10%",
                Color.yellow,
                true,
                iconoAsustar
            );

            turnoJugador = true;
            estadosProcesadosEnTurnoJugador = false;

            yield break;
        }

        // El enemigo usa magia con 35% de probabilidad.
        bool enemigoUsaMagia =
            magiaEnemigo >= costoMagia &&
            Random.value < 0.35f;

        int dano;

        if (enemigoUsaMagia)
        {
            magiaEnemigo -= costoMagia;
            dano = 15;

            mensaje = "El enemigo lanzó magia.";

            // Magia del enemigo puede quemar o hacer sangrar.
            mensaje += AplicarEstadosAMax();
        }
        else
        {
            dano = 10;
            mensaje = "El enemigo atacó.";
        }

        bool esCritico = Random.value < tasaCritica;

        if (esCritico)
        {
            // Ataque 10 pasa a 20.
            // Magia 15 pasa a 30.
            dano *= 2;

            mensaje += " ¡GOLPE CRÍTICO!";
        }

        // Con defensa reducida recibe 10% más daño.
        if (defensaReducida)
        {
            dano = Mathf.CeilToInt(dano * 1.10f);
        }

        if (esCritico)
        {
            MostrarGolpe(
                "CRÍTICO - " + dano,
                Color.yellow,
                true,
                iconoCritico
            );
        }
        else if (enemigoUsaMagia)
        {
            MostrarGolpe(
                "MAGIA - " + dano,
                new Color(0.2f, 0.7f, 1f),
                true,
                iconoMagia
            );
        }
        else
        {
            MostrarGolpe(
                "GOLPE - " + dano,
                Color.red,
                true,
                iconoAtaqueNormal
            );
        }

        vidaJugador -= dano;

        mensaje += " Max perdió " + dano + " de vida.";

        // Después de tres ataques enemigos, Asustar termina.
        ActualizarAsustar();

        if (vidaJugador <= 0)
        {
            vidaJugador = 0;
            Finalizar("Max ha perdido el combate.");
        }
        else
        {
            turnoJugador = true;

            // El próximo clic de Max procesa fuego y sangrado.
            estadosProcesadosEnTurnoJugador = false;
        }
    }

    // =========================================================
    // DEBUFF ASUSTAR
    // =========================================================

    void ActualizarAsustar()
    {
        if (!defensaReducida)
        {
            return;
        }

        turnosAsustar--;

        if (turnosAsustar <= 0)
        {
            defensaReducida = false;
            defensaJugador = 100f;

            mensaje += " El asustar se quitó.";
        }
    }

    // =========================================================
    // ANIMACIÓN DE ASUSTAR
    // =========================================================

    IEnumerator AnimacionAsustar()
    {
        if (renderizadorMax == null ||
            renderizadorEnemigo == null)
        {
            yield break;
        }

        Transform maxTransform = renderizadorMax.transform;
        Transform enemigoTransform = renderizadorEnemigo.transform;

        Vector3 posicionOriginalMax = maxTransform.position;
        Vector3 escalaOriginalEnemigo =
            enemigoTransform.localScale;

        float tiempo = 0f;
        float duracion = 0.6f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            // El enemigo crece y se encoge.
            float crecer =
                1f + Mathf.Sin(tiempo * 20f) * 0.18f;

            enemigoTransform.localScale =
                escalaOriginalEnemigo * crecer;

            // Max tiembla por el miedo.
            float temblor =
                Mathf.Sin(tiempo * 35f) * 0.10f;

            maxTransform.position =
                posicionOriginalMax +
                new Vector3(temblor, 0, 0);

            yield return null;
        }

        maxTransform.position = posicionOriginalMax;
        enemigoTransform.localScale =
            escalaOriginalEnemigo;
    }

    // =========================================================
    // FINAL DEL COMBATE
    // =========================================================

    void Finalizar(string resultado)
    {
        terminoCombate = true;
        turnoJugador = false;
        mensaje = resultado;
    }

    // =========================================================
    // BARRAS DE VIDA Y MAGIA
    // =========================================================

    void DibujarBarra(Rect zona, int cantidad, Color color)
    {
        GUI.Box(zona, "");

        GUI.color = color;

        GUI.Box(new Rect(
            zona.x + 3,
            zona.y + 3,
            (zona.width - 6) * cantidad / 100f,
            zona.height - 6
        ), "");

        GUI.color = Color.white;
    }

    // =========================================================
    // ESTILOS DE LA INTERFAZ
    // =========================================================

    void CrearEstilos()
    {
        texto = new GUIStyle(GUI.skin.label);
        texto.fontSize = 16;
        texto.normal.textColor = Color.white;

        boton = new GUIStyle(GUI.skin.button);
        boton.fontSize = 14;
        boton.alignment = TextAnchor.MiddleCenter;
    }
}