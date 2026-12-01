using System;
using System.Collections.Generic;

namespace LP1
{
    public class ClsGestorAmbitos
    {
        private string ambitoActual = "";

        private readonly Dictionary<string, Dictionary<string, string>>
            ambitos = new Dictionary<string, Dictionary<string, string>>(
                StringComparer.OrdinalIgnoreCase);

        public void EntrarAmbito(string nombre)
        {
            if (!ambitos.ContainsKey(nombre))
            {
                ambitos.Add(nombre,
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase));
            }

            ambitoActual = nombre;
        }

        public void SalirAmbito()
        {
            ambitoActual = "";
        }

        public string RegistrarVariable(string nombre)
        {
            ValidarAmbito();

            var variables = ambitos[ambitoActual];

            if (variables.ContainsKey(nombre))
            {
                throw new InvalidOperationException(
                    "Variable duplicada: " + nombre);
            }

            string nombreInterno =
                "LP1_" + ambitoActual.Length + "_" +
                ambitoActual + "_" + nombre;

            variables.Add(nombre, nombreInterno);

            return nombreInterno;
        }

        public string ResolverVariable(string nombre)
        {
            ValidarAmbito();

            string nombreInterno;

            if (ambitos[ambitoActual].TryGetValue(
                nombre, out nombreInterno))
            {
                return nombreInterno;
            }

            throw new InvalidOperationException(
                "Variable no declarada en " +
                ambitoActual + ": " + nombre);
        }

        private void ValidarAmbito()
        {
            if (string.IsNullOrEmpty(ambitoActual))
            {
                throw new InvalidOperationException(
                    "No existe un ambito activo");
            }
        }

        public void Limpiar()
        {
            ambitos.Clear();
            ambitoActual = "";
        }
    }
}