namespace Vettica.Maas.App.BankCo.Constants.Enums
{
    public class ErrorEnum
    {
        public enum ErrorCode
        {
            BP20250 = 0, // No se econtraron registros

            BP20251 = 1, //Datos inválidos

            BP20252 = 2, //Faltan parámetros obligatorios

            BP20253 = 3, //Longitud inválida

            BP20254 = 4, // Alguno de los datos no coincide, intentalo nuevamente

            BP20255 = 5,

            BP20256 = 6, //Evento no autorizado

            BP20257 = 7, //El evento no pudo ser realizado, intente nuevamente

            BP20258 = 8, // El evento no pudo ser notificado exitosamente

            BP20259 = 9, //No es posible crear producto

            BP20260 = 10,

            BP20261 = 11, //Código de seguridad inválido

            BP20262 = 12,  //Supera número de intentos permitidos  

            BP20270 = 13, //Formato de fecha no válido                                      

            BP20271 = 14, // Valores de fechas noválidos

            BP20272 = 15 // Valores de fechas noválidos

        }

        public enum ErrorDescription
        {
            NoSeEncontraronRegistros = 0,

            DatosInvalidos = 1,

            FaltanParametrosObligatorios = 2,

            LongitudInvalida = 3,

            AlgunoDeLosDatosNoCoincideIntentaloNuevamente= 4,

            BP20255 = 5,

            EventoNoAutorizadoBP20256 = 6,

            ElEventoNoPudoSerRealizadoIntenteNuevamente= 7,

            ElEventoNoPudoSerNotificadoExitosamente = 8,

            NoEsPosibleCrearProducto = 9,

            BP20260 = 10,

            CodigoDeSeguridadInvalido = 11,

            SuperaNumeroDeIntentosPermitidos = 12,

            FormatoDeFechaNoValido = 13,

            ValoresDeFechasNoValidos = 14,

            NoAplicaSincronizacion = 15
        }

        public static List<T> GetEnumList<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>().ToList();
        }

        public static string GetEnumNameFromValue<T>(int value) where T : Enum
        {
            return Enum.GetName(typeof(T), value);
        }

        public static int GetEnumValueFromName<T>(string name) where T : Enum
        {
            return (int)Enum.Parse(typeof(T), name);
        }

        //List<ErrorCode> errorCodeList = GetEnumList<ErrorCode>();
        //string enumName = GetEnumNameFromValue<ErrorCode>(4);
        //int enumValue = GetEnumValueFromName<ErrorCode>("BP20255");

        //List<ErrorDescription> errorDescriptionList = GetEnumList<ErrorDescription>();
        //string descriptionEnumName = GetEnumNameFromValue<ErrorDescription>(4);
        //int descriptionEnumValue = GetEnumValueFromName<ErrorDescription>("BP20255");


    }
}
