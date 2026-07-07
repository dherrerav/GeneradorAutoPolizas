using System.Runtime.InteropServices;

public class SDK_Sesion
{
    private dynamic? _sesion;
    private bool _comDisponible;

    public bool ConexionActiva => _sesion?.conexionActiva == 1;
    public bool UsuarioIngresado => _sesion?.ingresoUsuario == 1;
    public string EmpresaAbierta { get; private set; } = string.Empty;

    public SDK_Sesion()
    {
        var progIds = new[]
        {
            "SDKCONTPAQNG.TSdkSesion",
            "SDKCONTPAQNGLib.TSdkSesion",
            "CONTPAQNG.TSdkSesion",
            "TSdkSesion"
        };

        foreach (var progId in progIds)
        {
            try
            {
                var type = Type.GetTypeFromProgID(progId);
                if (type != null)
                {
                    _sesion = Activator.CreateInstance(type);
                    _comDisponible = true;
                    Console.WriteLine($"[SDK_Sesion] COM creado con ProgID: {progId}");
                    return;
                }
            }
            catch (COMException) { }
            catch (InvalidCastException) { }
        }

        _comDisponible = false;
        Console.WriteLine("[SDK_Sesion] No se pudo crear instancia COM. Verifique que Contpaqi esté instalado.");
    }

    public string IniciarConexion()
    {
        VerificarComDisponible();
        int activa;
        try { activa = Convert.ToInt32(_sesion!.conexionActiva); } catch { activa = 0; }
        if (activa == 0)
            _sesion!.iniciaConexion();
        return "Conexión iniciada correctamente";
    }

    private bool _firmando = false;

    public string FirmarUsuario()
    {
        VerificarComDisponible();
        int activa, usuario;
        try { activa = Convert.ToInt32(_sesion!.conexionActiva); } catch { activa = 0; }
        try { usuario = Convert.ToInt32(_sesion!.ingresoUsuario); } catch { usuario = 0; }
        if (activa == 1 && usuario == 1)
            return "Usuario ya firmado";
        if (activa == 1 && usuario == 0)
        {
            if (_firmando)
                return "El inicio de sesión ya fue solicitado. Revise su escritorio de Windows.";
            _firmando = true;
            Task.Run(() =>
            {
                try { _sesion!.firmaUsuario(); }
                catch { }
                finally { _firmando = false; }
            });
        }
        return "Revise su escritorio de Windows — aparecerá un diálogo de inicio de sesión de Contpaqi. Acepte el diálogo y luego presione 'Verificar Estado'.";
    }

    public List<string> ObtenerEmpresas()
    {
        var empresas = new List<string>();
        try
        {
            var dir = @"C:\Compac\Empresas";
            if (System.IO.Directory.Exists(dir))
            {
                foreach (var sub in System.IO.Directory.GetDirectories(dir))
                {
                    var name = System.IO.Path.GetFileName(sub);
                    if (name.StartsWith("ct"))
                        empresas.Add(name);
                }
            }
        }
        catch { }
        return empresas;
    }

    public string AbrirEmpresa(string nombreEmpresa)
    {
        VerificarComDisponible();

        int result = _sesion!.abreEmpresa(nombreEmpresa);
        if (result == 0)
        {
            // If empresa is already open in GUI, the SDK might reject the call.
            // Just store the name and proceed.
            if (ConexionActiva)
            {
                EmpresaAbierta = nombreEmpresa;
                return $"Empresa '{nombreEmpresa}' (sesión compartida)";
            }
            throw new Exception($"Error al abrir empresa '{nombreEmpresa}'. Verifique que exista y tenga ejercicios.");
        }

        EmpresaAbierta = nombreEmpresa;
        return $"Empresa '{nombreEmpresa}' abierta correctamente";
    }

    public void CerrarEmpresa()
    {
        if (_sesion?.conexionActiva == 1)
        {
            _sesion.cierraEmpresa();
            EmpresaAbierta = string.Empty;
        }
    }

    public void FinalizarConexion()
    {
        if (_sesion?.conexionActiva == 1)
        {
            _sesion.finalizaConexion();
            EmpresaAbierta = string.Empty;
        }
    }

    public dynamic ObtenerSesion()
    {
        VerificarComDisponible();
        return _sesion!;
    }

    private void VerificarComDisponible()
    {
        if (!_comDisponible)
            throw new Exception("SDK CONTPAQi no disponible. Verifique que Contpaqi Contabilidad esté instalado en este equipo.");
    }
}
