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
        if (_sesion!.conexionActiva == 0)
        {
            int result = _sesion.iniciaConexion();
            if (result == 0)
                throw new Exception($"Error al iniciar conexión SDK: {_sesion.UltimoMsjError}");
        }
        return "Conexión iniciada correctamente";
    }

    public string FirmarUsuario()
    {
        VerificarComDisponible();
        if (_sesion!.conexionActiva == 1 && _sesion.ingresoUsuario == 0)
        {
            int result = _sesion.firmaUsuario();
            if (result == 0)
                throw new Exception($"Error al firmar usuario: {_sesion.UltimoMsjError}");
        }
        return "Usuario firmado correctamente";
    }

    public List<string> ObtenerEmpresas()
    {
        return new List<string> { "ctLa_Casa_Azul_SA_de_CV" };
    }

    public string AbrirEmpresa(string nombreEmpresa)
    {
        VerificarComDisponible();
        if (_sesion!.conexionActiva == 0)
            throw new Exception("No hay conexión activa. Inicie conexión primero.");

        int result = _sesion.abreEmpresa(nombreEmpresa);
        if (result == 0)
            throw new Exception($"Error al abrir empresa: {_sesion.UltimoMsjError}");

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
