using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

#if FIREBASE_AUTH && FIREBASE_FIRESTORE
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
#endif

public class ResultadosFirebase : MonoBehaviour
{
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
    private FirebaseAuth auth;
    private FirebaseFirestore firestore;
    public bool FirebaseDisponible { get; private set; }
#endif

    public string Mensaje { get; private set; } = "Firebase no inicializado";
    public bool SesionIniciada
    {
        get
        {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
            return auth != null && auth.CurrentUser != null;
#else
            return false;
#endif
        }
    }

    public async Task InicializarAsync()
    {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
        try
        {
            DependencyStatus estado = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (estado != DependencyStatus.Available)
            {
                Mensaje = "Dependencias Firebase no disponibles: " + estado;
                Debug.LogError(Mensaje);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            firestore = FirebaseFirestore.DefaultInstance;
            FirebaseDisponible = true;
            Mensaje = "Firebase listo";
        }
        catch (Exception error)
        {
            Mensaje = "Error al inicializar Firebase: " + error.Message;
            Debug.LogError(Mensaje);
        }
#else
        Mensaje = "Importa FirebaseAuth.unitypackage y FirebaseFirestore.unitypackage";
        await Task.CompletedTask;
#endif
    }

    public async Task<bool> IniciarSesionAsync(string correo, string contrasena)
    {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
        if (auth == null)
        {
            Mensaje = "Firebase no inicializado";
            return false;
        }

        try
        {
            await auth.SignInWithEmailAndPasswordAsync(correo, contrasena);
            Mensaje = "Sesion iniciada";
            return true;
        }
        catch (Exception error)
        {
            Mensaje = "Error al iniciar sesion: " + error.Message;
            Debug.LogError(Mensaje);
            return false;
        }
#else
        Mensaje = "SDK de Firebase no importado";
        await Task.CompletedTask;
        return false;
#endif
    }

    public async Task<bool> CrearCuentaAsync(string correo, string contrasena)
    {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
        if (auth == null)
        {
            Mensaje = "Firebase no inicializado";
            return false;
        }

        try
        {
            await auth.CreateUserWithEmailAndPasswordAsync(correo, contrasena);
            Mensaje = "Cuenta creada e inicio de sesion realizado";
            return true;
        }
        catch (Exception error)
        {
            Mensaje = "Error al crear cuenta: " + error.Message;
            Debug.LogError(Mensaje);
            return false;
        }
#else
        Mensaje = "SDK de Firebase no importado";
        await Task.CompletedTask;
        return false;
#endif
    }

    public async Task<bool> GuardarResultadoAsync(int puntos)
    {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
        if (!SesionIniciada)
        {
            Mensaje = "Debes iniciar sesion";
            return false;
        }

        try
        {
            string uid = auth.CurrentUser.UserId;
            Dictionary<string, object> datos = new Dictionary<string, object>
            {
                { "puntos", puntos },
                { "actualizadoEn", FieldValue.ServerTimestamp }
            };

            await firestore.Collection("resultados").Document(uid).SetAsync(datos);
            Mensaje = "Resultado guardado";
            return true;
        }
        catch (Exception error)
        {
            Mensaje = "Error al guardar: " + error.Message;
            Debug.LogError(Mensaje);
            return false;
        }
#else
        Mensaje = "SDK de Firebase no importado";
        await Task.CompletedTask;
        return false;
#endif
    }

    public async Task<int?> CargarResultadoAsync()
    {
#if FIREBASE_AUTH && FIREBASE_FIRESTORE
        if (!SesionIniciada)
        {
            Mensaje = "Debes iniciar sesion";
            return null;
        }

        try
        {
            string uid = auth.CurrentUser.UserId;
            DocumentSnapshot documento = await firestore.Collection("resultados")
                .Document(uid)
                .GetSnapshotAsync(Source.Server);

            if (!documento.Exists)
            {
                Mensaje = "No existe un resultado guardado";
                return null;
            }

            if (documento.TryGetValue("puntos", out long puntos))
            {
                Mensaje = "Resultado recuperado";
                return (int)puntos;
            }

            Mensaje = "El documento no contiene puntos";
            return null;
        }
        catch (Exception error)
        {
            Mensaje = "Error al cargar: " + error.Message;
            Debug.LogError(Mensaje);
            return null;
        }
#else
        Mensaje = "SDK de Firebase no importado";
        await Task.CompletedTask;
        return null;
#endif
    }
}
