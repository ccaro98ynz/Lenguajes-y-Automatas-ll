using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace LP1
{
    public class ClsEjecutor8086
    {
        private readonly string rutaEmulador;

        public ClsEjecutor8086(
            string ruta = @"C:\emu8086\emu8086.exe")
        {
            rutaEmulador = ruta;
        }

        public Task EjecutarAsync(string codigoAsm)
        {
            if (string.IsNullOrWhiteSpace(codigoAsm))
                throw new ArgumentException(
                    "El codigo ensamblador esta vacio.");

            if (!File.Exists(rutaEmulador))
                throw new FileNotFoundException(
                    "No se encontro Emu8086.",
                    rutaEmulador);

            string carpeta = Path.Combine(
                Path.GetTempPath(), "LP1");

            Directory.CreateDirectory(carpeta);

            string archivo = Path.Combine(
                carpeta,
                "LP1_" + Guid.NewGuid().ToString("N") + ".asm");

            File.WriteAllText(
                archivo, codigoAsm, Encoding.ASCII);

            Process.Start(new ProcessStartInfo
            {
                FileName = rutaEmulador,
                Arguments = "\"" + archivo + "\"",
                WorkingDirectory =
                    Path.GetDirectoryName(rutaEmulador),
                UseShellExecute = true
            });

            return Task.CompletedTask;
        }
    }
}