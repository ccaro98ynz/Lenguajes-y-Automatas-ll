
using System;
using System.Text;

namespace LP1
{
    public class ClsInput8086
    {
        private int contador;

        public const string Buffer =
            "LP1_READ_BUFFER";

        public void EmitirDatos(StringBuilder sb)
        {
            sb.AppendLine(
                "    " + Buffer + " DB 255, 0, 255 DUP(0)");
        }

        public void EmitirLectura(
            StringBuilder sb,
            string destino,
            string tipo)
        {
            string prefijo = "LP1_READ_" + (++contador);

            switch (tipo)
            {
                case "str":
                    LeerCadena(sb, destino, prefijo);
                    break;

                case "int":
                case "dec":
                case "bool":
                    LeerNumero(sb, destino, tipo, prefijo);
                    break;

                default:
                    throw new NotSupportedException(
                        "INPUT no admite el tipo: " + tipo);
            }
        }

        private void LeerBuffer(StringBuilder sb)
        {
            sb.AppendLine(
                "    MOV BYTE PTR [" + Buffer + "+1], 0");

            sb.AppendLine("    LEA DX, " + Buffer);
            sb.AppendLine("    MOV AH, 0Ah");
            sb.AppendLine("    INT 21h");

            sb.AppendLine("    MOV DL, 13");
            sb.AppendLine("    MOV AH, 02h");
            sb.AppendLine("    INT 21h");

            sb.AppendLine("    MOV DL, 10");
            sb.AppendLine("    MOV AH, 02h");
            sb.AppendLine("    INT 21h");
        }

        private void LeerCadena(
            StringBuilder sb,
            string destino,
            string p)
        {
            LeerBuffer(sb);

            sb.AppendLine("    XOR CX, CX");
            sb.AppendLine("    MOV CL, [" + Buffer + "+1]");
            sb.AppendLine("    LEA SI, " + Buffer + "+2");
            sb.AppendLine("    LEA DI, " + destino);

            sb.AppendLine("    JCXZ " + p + "_FIN");

            sb.AppendLine(p + "_COPIAR:");
            sb.AppendLine("    MOV AL, [SI]");
            sb.AppendLine("    MOV [DI], AL");
            sb.AppendLine("    INC SI");
            sb.AppendLine("    INC DI");
            sb.AppendLine("    LOOP " + p + "_COPIAR");

            sb.AppendLine(p + "_FIN:");
            sb.AppendLine("    MOV BYTE PTR [DI], 0");
        }

        // Genera saltos condicionales compatibles con
        // el alcance limitado de los saltos del 8086.
        private void SaltarSi(
            StringBuilder sb,
            string inverso,
            string destino)
        {
            string continuar =
                "LP1_READ_CHECK_" + (++contador);

            sb.AppendLine("    " + inverso + " " + continuar);
            sb.AppendLine("    JMP " + destino);
            sb.AppendLine(continuar + ":");
        }

        private void LeerNumero(
            StringBuilder sb,
            string destino,
            string tipo,
            string p)
        {
            bool esDecimal = tipo == "dec";
            string error = p + "_ERROR";

            sb.AppendLine(p + "_INICIO:");

            LeerBuffer(sb);

            sb.AppendLine("    LEA SI, " + Buffer + "+2");
            sb.AppendLine("    XOR CX, CX");
            sb.AppendLine("    MOV CL, [" + Buffer + "+1]");

            // BX: magnitud acumulada.
            // DI: indicador de signo negativo.
            // BP: estado de la parte decimal.
            // AX y DX: registros auxiliares.

            sb.AppendLine("    XOR BX, BX");
            sb.AppendLine("    XOR DI, DI");
            sb.AppendLine("    XOR BP, BP");

            sb.AppendLine("    CMP CX, 0");
            SaltarSi(sb, "JNE", error);

            // Detectar signo.
            sb.AppendLine("    CMP BYTE PTR [SI], '-'");
            sb.AppendLine("    JNE " + p + "_POSITIVO");

            sb.AppendLine("    MOV DI, 1");
            sb.AppendLine("    INC SI");
            sb.AppendLine("    DEC CX");
            sb.AppendLine("    JMP " + p + "_VALIDAR");

            sb.AppendLine(p + "_POSITIVO:");
            sb.AppendLine("    CMP BYTE PTR [SI], '+'");
            sb.AppendLine("    JNE " + p + "_VALIDAR");
            sb.AppendLine("    INC SI");
            sb.AppendLine("    DEC CX");

            sb.AppendLine(p + "_VALIDAR:");
            sb.AppendLine("    CMP CX, 0");
            SaltarSi(sb, "JNE", error);

            // Exigir al menos un digito inicial.
            sb.AppendLine("    CMP BYTE PTR [SI], '0'");
            SaltarSi(sb, "JAE", error);
            sb.AppendLine("    CMP BYTE PTR [SI], '9'");
            SaltarSi(sb, "JBE", error);

            sb.AppendLine(p + "_CICLO:");

            sb.AppendLine("    XOR AX, AX");
            sb.AppendLine("    MOV AL, [SI]");

            if (esDecimal)
            {
                // BP = 0: parte entera.
                // BP = 1: punto detectado.
                // BP = 2: un decimal.
                // BP = 3: dos decimales.

                sb.AppendLine("    CMP AL, '.'");
                sb.AppendLine("    JNE " + p + "_DIGITO");

                sb.AppendLine("    CMP BP, 0");
                SaltarSi(sb, "JE", error);

                sb.AppendLine("    MOV BP, 1");
                sb.AppendLine("    JMP " + p + "_SIGUIENTE");
            }

            sb.AppendLine(p + "_DIGITO:");

            sb.AppendLine("    CMP AL, '0'");
            SaltarSi(sb, "JAE", error);

            sb.AppendLine("    CMP AL, '9'");
            SaltarSi(sb, "JBE", error);

            if (esDecimal)
            {
                sb.AppendLine("    CMP BP, 0");
                sb.AppendLine("    JE " + p + "_ACUMULAR");

                sb.AppendLine("    CMP BP, 3");
                SaltarSi(sb, "JB", error);

                sb.AppendLine("    INC BP");
            }

            sb.AppendLine(p + "_ACUMULAR:");

            sb.AppendLine("    SUB AL, '0'");
            sb.AppendLine("    PUSH AX");

            // acumulado = acumulado * 10 + digito

            sb.AppendLine("    MOV AX, BX");
            sb.AppendLine("    MOV DX, 10");
            sb.AppendLine("    MUL DX");
            sb.AppendLine("    MOV BX, AX");

            sb.AppendLine("    POP AX");

            sb.AppendLine("    CMP DX, 0");
            SaltarSi(sb, "JE", error);

            sb.AppendLine("    ADD BX, AX");
            SaltarSi(sb, "JNC", error);

            sb.AppendLine("    CMP BX, 8000h");
            SaltarSi(sb, "JBE", error);

            sb.AppendLine(p + "_SIGUIENTE:");
            sb.AppendLine("    INC SI");
            sb.AppendLine("    DEC CX");
            sb.AppendLine("    JZ " + p + "_ESCALA");
            sb.AppendLine("    JMP " + p + "_CICLO");

            sb.AppendLine(p + "_ESCALA:");

            if (esDecimal)
            {
                // Completar los dos lugares decimales.

                sb.AppendLine("    CMP BP, 1");
                SaltarSi(sb, "JNE", error);

                sb.AppendLine("    CMP BP, 3");
                sb.AppendLine("    JE " + p + "_SIGNO");

                sb.AppendLine("    MOV AX, BX");
                sb.AppendLine("    MOV DX, 10");

                sb.AppendLine("    CMP BP, 2");
                sb.AppendLine("    JE " + p + "_MULTIPLICAR");

                sb.AppendLine("    MOV DX, 100");

                sb.AppendLine(p + "_MULTIPLICAR:");
                sb.AppendLine("    MUL DX");

                sb.AppendLine("    CMP DX, 0");
                SaltarSi(sb, "JE", error);

                sb.AppendLine("    MOV BX, AX");
                sb.AppendLine("    CMP BX, 8000h");
                SaltarSi(sb, "JBE", error);
            }

            sb.AppendLine(p + "_SIGNO:");

            sb.AppendLine("    CMP DI, 0");
            sb.AppendLine("    JNE " + p + "_NEGATIVO");

            sb.AppendLine("    CMP BX, 7FFFh");
            SaltarSi(sb, "JBE", error);

            sb.AppendLine("    JMP " + p + "_GUARDAR");

            sb.AppendLine(p + "_NEGATIVO:");
            sb.AppendLine("    NEG BX");

            sb.AppendLine(p + "_GUARDAR:");

            if (tipo == "bool")
            {
                sb.AppendLine("    CMP BX, 1");
                SaltarSi(sb, "JBE", error);
            }

            sb.AppendLine("    MOV " + destino + ", BX");
            sb.AppendLine("    JMP " + p + "_FIN");

            // Entrada invalida: mostrar aviso y repetir.
            sb.AppendLine(error + ":");

            foreach (char caracter in "Valor invalido. Reintente:")
            {
                sb.AppendLine("    MOV DL, " + (int)caracter);
                sb.AppendLine("    MOV AH, 02h");
                sb.AppendLine("    INT 21h");
            }

            sb.AppendLine("    MOV DL, 13");
            sb.AppendLine("    MOV AH, 02h");
            sb.AppendLine("    INT 21h");

            sb.AppendLine("    MOV DL, 10");
            sb.AppendLine("    MOV AH, 02h");
            sb.AppendLine("    INT 21h");

            sb.AppendLine("    JMP " + p + "_INICIO");

            sb.AppendLine(p + "_FIN:");
        }
    }
}
