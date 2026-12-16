# Arena multijugador

## Versiones configuradas

- Unity: 6000.6.4f1
- Netcode for GameObjects: 2.14.0
- Unity Transport: 2.6.0
- Multiplayer Play Mode: 2.0.2
- TextMeshPro: 3.2.0-pre.15
- Sistema de entrada: Input System 1.20.0

## Abrir y ejecutar

1. Abre el proyecto con Unity Hub.
2. Abre `Assets/Scenes/Arena.unity`.
3. Espera a que Unity termine de resolver los paquetes.
4. Comprueba que exista `Assets/Resources/Prefabs/JugadorRed.prefab`. Si no existe, detén Play y ejecuta **Tools > Configuracion > Crear Prefab Jugador**.
5. Pulsa Play.
6. Usa el boton Host en una instancia.
7. Usa el boton Client en la segunda instancia.
8. Para dos ventanas simultaneas, usa Multiplayer Play Mode o ejecuta una compilacion de escritorio.

Direcciones de prueba:

- Host escucha en `0.0.0.0:7777`.
- En el mismo PC, deja `127.0.0.1` en el campo IP del Host del Client.
- En otra computadora de la misma red, escribe en el campo IP la IPv4 local del Host.
- Permite la aplicación en el Firewall de Windows para redes privadas y habilita UDP por el puerto `7777`.
- Para jugar por Internet entre redes diferentes, configura Unity Relay o un servidor accesible; `127.0.0.1` no sirve para conectar equipos remotos.

## Controles

- W, A, S, D o flechas: mover el jugador local.
- Acércate a un diamante para recogerlo; desaparecerá y el marcador superior mostrará los puntos del jugador.
- Después de recoger los seis diamantes, pulsa **Guardar resultado**. La puntuación guardada se consulta en Firebase Console > Firestore Database > `resultados`; las cuentas están en Authentication > Users.

## Firebase

Importa los `.unitypackage` oficiales de FirebaseAuth y FirebaseFirestore en el proyecto. Despues activa los simbolos de compilacion `FIREBASE_AUTH` y `FIREBASE_FIRESTORE` en los perfiles de plataforma. Sin los SDK oficiales, la aplicacion mantiene visible el estado de Firebase no importado y permite seguir probando Netcode.

Publica `firestore.rules` en Firebase Console con las reglas de seguridad incluidas.

Para crear una cuenta, habilita **Authentication > Sign-in method > Email/Password** en Firebase Console. En el juego, escribe correo y contraseña (minimo 6 caracteres), espera a que el estado muestre `Firebase listo` y pulsa **Crear cuenta**. El resultado de la operacion aparece en el estado de la interfaz; si falla, revisa tambien la Console de Unity.

Las cuentas se consultan en **Firebase Console > Authentication > Users**. Los documentos de puntuacion son independientes: se crean en **Firestore Database > resultados** al recoger los seis diamantes y pulsar **Guardar**. Para jugar en solitario e iniciar los diamantes, crea la cuenta y pulsa **Host**.
