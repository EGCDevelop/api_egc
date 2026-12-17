using System.Data;
using Microsoft.Data.SqlClient;
using api_egc.Models;
using System.Globalization;

namespace api_egc.Utils
{
    public static class MemberUtils
    {
        public static List<MemberDTO> EXEC_SP_GET_INTEGRANTE_LIKE(string connectionString, int year, string like,
            long squadId, long schoolId, int isNew, int memberState)
        {
            List<MemberDTO> list = [];

            using (SqlConnection conn = new(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new("SP_GET_INTEGRANTE_LIKE", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = year;
                    cmd.Parameters.Add("@Like", SqlDbType.NVarChar).Value = like;
                    cmd.Parameters.Add("@IdEscuadra", SqlDbType.BigInt).Value = squadId;
                    cmd.Parameters.Add("@IdEstablecimiento", SqlDbType.BigInt).Value = schoolId;
                    cmd.Parameters.Add("@EsNuevo", SqlDbType.Int).Value = isNew;
                    cmd.Parameters.Add("@EstadoIntegrante", SqlDbType.Int).Value = memberState;

                    using SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        MemberDTO member = new() {
                            INTIdIntegrante = Utils.GetValue<long>(reader, "INTIdIntegrante"),
                            INTNombres = Utils.GetValue<string>(reader, "INTNombres"),
                            INTApellidos = Utils.GetValue<string>(reader, "INTApellidos"),
                            INTEdad = 1,
                            INTTelefono = Utils.GetValueNull<string>(reader, "INTTelefono"),
                            INTESTIdEstablecimiento = Utils.GetValue<long>(reader, "INTESTIdEstablecimiento"),
                            ESTNombreEstablecimiento = Utils.GetValue<string>(reader, "ESTNombreEstablecimiento"),
                            INTEstablecimientoNombre = Utils.GetValueNull<string>(reader, "INTEstablecimientoNombre"),
                            INTCARIdCarrera = Utils.GetValue<long>(reader, "INTCARIdCarrera"),
                            CARNombreCarrera = Utils.GetValue<string>(reader, "CARNombreCarrera"),
                            INTCarreraNombre = Utils.GetValueNull<string>(reader, "INTCarreraNombre"),
                            INTGRAIdGrado = Utils.GetValue<long>(reader, "INTGRAIdGrado"),
                            GRANombreGrado = Utils.GetValue<string>(reader, "GRANombreGrado"),
                            INTGradoNombre = Utils.GetValueNull<string>(reader, "INTGradoNombre"),
                            INTSeccion = Utils.GetValue<string>(reader, "INTSeccion"),
                            INTESCIdEscuadra = Utils.GetValue<long>(reader, "INTESCIdEscuadra"),
                            ESCNombre = Utils.GetValue<string>(reader, "ESCNombre"),
                            INTEsNuevo = Utils.GetValue<int>(reader, "INTEsNuevo"),
                            INTNombreEncargado = Utils.GetValueNull<string>(reader, "INTNombreEncargado"),
                            INTTelefonoEncargado = Utils.GetValueNull<string>(reader, "INTTelefonoEncargado"),
                            INTEstadoIntegrante = Utils.GetValue<int>(reader, "INTEstadoIntegrante"),
                            INTPUIdPuesto = Utils.GetValue<long>(reader, "INTPUIdPuesto"),
                            PUNombre = Utils.GetValue<string>(reader, "PUNombre"),
                            INTUsuario = Utils.GetValueNull<string>(reader, "INTUsuario"),
                            ComplicacionMedica = Utils.GetValueNull<byte>(reader, "INTComplicacionMedica"),
                            DescripcionComplicacionMedica = Utils.GetValueNull<string>(reader, "INTDescripcionComplicacionMedica"),
                            PerteneceALinea = Utils.GetValue<byte>(reader, "PerteneceALinea"),
                            TipoLinea = Utils.GetValueNull<byte>(reader, "TipoLinea"),
                            EncargadoLinea = Utils.GetValueNull<byte>(reader, "EncargadoLinea"),
                            Categoria = Utils.GetValue<int>(reader, "Categoria")
                        };

                        list.Add(member);
                    }
                }
            }
            return list;
        }

        public static List<MemberDTO> EXEC_SP_GET_INTEGRANTE_FOR_INSTRUCTOR(string connectionString, int year, string like,
            string? squadId, long? schoolId, int? isNew, int? memberState, int? career, int? positionId)
        {
            List<MemberDTO> list = [];

            using (SqlConnection conn = new(connectionString))
            {
                conn.Open();

                using SqlCommand cmd = new("SP_GET_INTEGRANTE_FOR_INSTRUCTOR", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = year;
                cmd.Parameters.Add("@Like", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(like) ? DBNull.Value : like;
                cmd.Parameters.Add("@IdEscuadra", SqlDbType.NVarChar, -1).Value = (object)squadId ?? DBNull.Value;
                cmd.Parameters.Add("@IdEstablecimiento", SqlDbType.BigInt).Value = schoolId;
                cmd.Parameters.Add("@EsNuevo", SqlDbType.Int).Value = isNew == 3 ? 0 : isNew == 0 ? 2 : isNew;
                cmd.Parameters.Add("@EstadoIntegrante", SqlDbType.Int).Value = memberState;
                cmd.Parameters.Add("@IdCarrera", SqlDbType.Int).Value = career;
                cmd.Parameters.Add("@PositionId", SqlDbType.Int).Value = positionId;

                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MemberDTO member = new()
                    {
                        INTIdIntegrante = Utils.GetValue<long>(reader, "INTIdIntegrante"),
                        INTNombres = Utils.GetValue<string>(reader, "INTNombres"),
                        INTApellidos = Utils.GetValue<string>(reader, "INTApellidos"),
                        INTEdad = Utils.GetValue<int>(reader, "INTEdad"),
                        INTTelefono = Utils.GetValueNull<string>(reader, "INTTelefono"),
                        INTESTIdEstablecimiento = Utils.GetValue<long>(reader, "INTESTIdEstablecimiento"),
                        ESTNombreEstablecimiento = Utils.GetValue<string>(reader, "ESTNombreEstablecimiento"),
                        INTEstablecimientoNombre = Utils.GetValueNull<string>(reader, "INTEstablecimientoNombre"),
                        INTCARIdCarrera = Utils.GetValue<long>(reader, "INTCARIdCarrera"),
                        CARNombreCarrera = Utils.GetValue<string>(reader, "CARNombreCarrera"),
                        INTCarreraNombre = Utils.GetValueNull<string>(reader, "INTCarreraNombre"),
                        INTGRAIdGrado = Utils.GetValue<long>(reader, "INTGRAIdGrado"),
                        GRANombreGrado = Utils.GetValue<string>(reader, "GRANombreGrado"),
                        INTGradoNombre = Utils.GetValueNull<string>(reader, "INTGradoNombre"),
                        INTSeccion = Utils.GetValue<string>(reader, "INTSeccion"),
                        INTESCIdEscuadra = Utils.GetValue<long>(reader, "INTESCIdEscuadra"),
                        ESCNombre = Utils.GetValue<string>(reader, "ESCNombre"),
                        INTEsNuevo = Utils.GetValue<int>(reader, "INTEsNuevo"),
                        INTNombreEncargado = Utils.GetValueNull<string>(reader, "INTNombreEncargado"),
                        INTTelefonoEncargado = Utils.GetValueNull<string>(reader, "INTTelefonoEncargado"),
                        INTEstadoIntegrante = Utils.GetValue<int>(reader, "INTEstadoIntegrante"),
                        INTPUIdPuesto = Utils.GetValue<long>(reader, "INTPUIdPuesto"),
                        PUNombre = Utils.GetValue<string>(reader, "PUNombre"),
                        INTUsuario = Utils.GetValue<string>(reader, "INTUsuario"),
                        ComplicacionMedica = Utils.GetValueNull<byte>(reader, "ComplicacionMedica"),
                        DescripcionComplicacionMedica = Utils.GetValueNull<string>(reader, "DescripcionComplicacionMedica"),
                        PerteneceALinea = Utils.GetValue<byte>(reader, "PerteneceALinea"),
                        TipoLinea = Utils.GetValueNull<byte>(reader, "TipoLinea"),
                        EncargadoLinea = Utils.GetValueNull<byte>(reader, "EncargadoLinea"),
                        Categoria = Utils.GetValueNull<int>(reader, "Categoria"),
                        FechaNacimiento = DateOnly.FromDateTime(Utils.GetValue<DateTime>(reader, "FechaNacimiento"))

                    };

                    list.Add(member);
                }
            }
            return list;
        }

        public static List<IntegranteFullDTO> EXEC_SP_GET_INTEGRANTE_FULL_DTO(string connectionString, long memberId,
            byte memberState = 1, long memberQuadId = 0, long memberEstablishmentId = 0, long memberCareerId = 0,
            long memberAcademicDegreeId = 0, long memberPositionId = 0, byte memberCategoryId = 0,
            byte memberMedicalCondition = 0)
        {
            List<IntegranteFullDTO> list = [];

            using (SqlConnection conn = new(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new("SP_GET_INTEGRANTE_FULL_DTO", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@memberId", SqlDbType.BigInt).Value = memberId;
                    cmd.Parameters.Add("@memberState", SqlDbType.TinyInt).Value = memberState;
                    cmd.Parameters.Add("@memberQuadId", SqlDbType.BigInt).Value = memberQuadId;
                    cmd.Parameters.Add("@memberEstablishmentId", SqlDbType.BigInt).Value = memberEstablishmentId;
                    cmd.Parameters.Add("@memberCareerId", SqlDbType.BigInt).Value = memberCareerId;
                    cmd.Parameters.Add("@memberAcademicDegreeId", SqlDbType.BigInt).Value = memberAcademicDegreeId;
                    cmd.Parameters.Add("@memberPositionId", SqlDbType.BigInt).Value = memberPositionId;
                    cmd.Parameters.Add("@memberCategoryId", SqlDbType.TinyInt).Value = memberCategoryId;
                    cmd.Parameters.Add("@memberMedicalCondition", SqlDbType.TinyInt).Value = memberMedicalCondition;

                    using SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        IntegranteFullDTO member = new()
                        {
                            IdIntegrante = Utils.GetValue<long>(reader, "IdIntegrante"),
                            Nombres = Utils.GetValue<string>(reader, "Nombres"),
                            Apellidos = Utils.GetValue<string>(reader, "Apellidos"),
                            Edad = Utils.GetValue<int>(reader, "Edad"),
                            Telefono = Utils.GetValue<string>(reader, "Telefono"),
                            IdEstablecimiento = Utils.GetValue<long>(reader, "IdEstablecimiento"),
                            NombreEstablecimiento = Utils.GetValue<string>(reader, "NombreEstablecimiento"),
                            OtroEstablecimientoNombre = Utils.GetValueNull<string>(reader, "OtroEstablecimientoNombre"),
                            IdCarrera = Utils.GetValue<long>(reader, "IdCarrera"),
                            NombreCarrera = Utils.GetValue<string>(reader, "NombreCarrera"),
                            OtroCarreraNombre = Utils.GetValueNull<string>(reader, "OtroCarreraNombre"),
                            IdGrado = Utils.GetValue<long>(reader, "IdGrado"),
                            NombreGrado = Utils.GetValue<string>(reader, "NombreGrado"),
                            OtroGradoNombre = Utils.GetValueNull<string>(reader, "OtroGradoNombre"),
                            Seccion = Utils.GetValue<string>(reader, "Seccion"),
                            IdEscuadra = Utils.GetValue<long>(reader, "IdEscuadra"),
                            NombreEscuadra = Utils.GetValue<string>(reader, "NombreEscuadra"),
                            EsNuevo = Utils.GetValue<byte>(reader, "EsNuevo"),
                            NombreEncargado = Utils.GetValue<string>(reader, "NombreEncargado"),
                            TelefonoEncargado = Utils.GetValue<string>(reader, "TelefonoEncargado"),
                            IdPuesto = Utils.GetValue<long>(reader, "IdPuesto"),
                            NombrePuesto = Utils.GetValue<string>(reader, "NombrePuesto"),
                            Usuario = Utils.GetValueNull<string>(reader, "Usuario"),
                            ComplicacionMedica = Utils.GetValue<byte>(reader, "ComplicacionMedica"),
                            DescripcionComplicacionMedica = Utils.GetValueNull<string>(reader, "DescripcionComplicacionMedica"),
                            PerteneceALinea = Utils.GetValue<byte>(reader, "PerteneceALinea"),
                            IdCategoria = Utils.GetValue<byte>(reader, "IdCategoria"),
                            NombreCategoria = Utils.GetValue<string>(reader, "NombreCategoria"),
                        };

                        list.Add(member);
                    }
                }
            }
            return list;
        }

        public static void EXEC_SP_UPDATE_MEMBER(string connectionString, long id, string firstName, string lastName, string cellPhone,
            long squadId, long positionId, long isActive, long isAncient, long establecimientoId, string anotherEstablishment,
            long courseId, string courseName, long degreeId, string section, string fatherName, string fatherCell,
            int age, string username, string password, byte complicacionMedica,
            int perteneceALinea, int tipoLinea, int encargadoLinea, int categoryId, string? descripcionComplicacionMedica,
            string? dateBirth)
        {
            DateTime birthDate = DateTime.ParseExact(dateBirth!, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_UPDATE_MEMBER", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@INTIdIntegrante", SqlDbType.BigInt).Value = id;
            cmd.Parameters.Add("@INTNombres", SqlDbType.NVarChar).Value = firstName;
            cmd.Parameters.Add("@INTApellidos", SqlDbType.NVarChar).Value = lastName;
            cmd.Parameters.Add("@dateBirth", SqlDbType.Date).Value = birthDate;
            cmd.Parameters.Add("@Age", SqlDbType.Int).Value = age;
            cmd.Parameters.Add("@INTTelefono", SqlDbType.VarChar).Value = cellPhone;
            cmd.Parameters.Add("@INTESCIdEscuadra", SqlDbType.BigInt).Value = squadId;
            cmd.Parameters.Add("@INTPUIdPuesto", SqlDbType.BigInt).Value = positionId;
            cmd.Parameters.Add("@INTEstadoIntegrante", SqlDbType.Bit).Value = isActive;
            cmd.Parameters.Add("@INTEsNuevo", SqlDbType.Bit).Value = isAncient;

            cmd.Parameters.Add("@INTESTIdEstablecimiento", SqlDbType.BigInt).Value = establecimientoId;
            cmd.Parameters.Add("@INTEstablecimientoNombre", SqlDbType.NVarChar).Value = anotherEstablishment;

            cmd.Parameters.Add("@INTCARIdCarrera", SqlDbType.BigInt).Value = courseId;
            cmd.Parameters.Add("@INTCarreraNombre", SqlDbType.NVarChar).Value = courseName;
            cmd.Parameters.Add("@INTGRAIdGrado", SqlDbType.BigInt).Value = degreeId;
            cmd.Parameters.Add("@INTSeccion", SqlDbType.NVarChar).Value = section;
            cmd.Parameters.Add("@INTNombreEncargado", SqlDbType.NVarChar).Value = fatherName;
            cmd.Parameters.Add("@INTTelefonoEncargado", SqlDbType.VarChar).Value = fatherCell;
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = String.IsNullOrEmpty(username) ? DBNull.Value : username;
            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 500).Value = String.IsNullOrEmpty(password) ? DBNull.Value : password;
            cmd.Parameters.Add("@complicacionMedica", SqlDbType.TinyInt).Value = complicacionMedica;
            cmd.Parameters.Add("@descripcionComplicacionMedica", SqlDbType.NVarChar, 1000).Value = (object?)descripcionComplicacionMedica ?? DBNull.Value;

            cmd.Parameters.Add("@perteneceALinea", SqlDbType.Int).Value = perteneceALinea;
            cmd.Parameters.Add("@tipoLinea", SqlDbType.Int).Value = perteneceALinea == 2 ? DBNull.Value : tipoLinea;
            cmd.Parameters.Add("@encargadoLinea", SqlDbType.Int).Value = perteneceALinea == 2 ? DBNull.Value : encargadoLinea;
            cmd.Parameters.Add("@categoryId", SqlDbType.TinyInt).Value = categoryId;

            // Ejecutar el procedimiento
            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_INSERT_MEMBER(string connectionString, string firstName, string lastName, int years,
            string cellPhone, long establecimientoId, byte complicacionMedica, string? anotherEstablishment, long courseId, string? courseName,
            long degreeId, string? degreeName, string section, long squadId, long positionId,
            bool isAncient, int categoryId, string? fatherName, string? fatherCell, bool isActive, string? username,
            string? descripcionComplicacionMedica, string? dateBirth)
        {

            DateTime birthDate = DateTime.ParseExact(dateBirth!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_INSERT_MEMBER", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@INTNombres", SqlDbType.NVarChar).Value = firstName;
            cmd.Parameters.Add("@INTApellidos", SqlDbType.NVarChar).Value = lastName;
            cmd.Parameters.Add("@INTEdad", SqlDbType.Int).Value = years;
            cmd.Parameters.Add("@dateBirth", SqlDbType.Date).Value = birthDate;

            cmd.Parameters.Add("@INTTelefono", SqlDbType.VarChar).Value = cellPhone;
            cmd.Parameters.Add("@INTESTIdEstablecimiento", SqlDbType.BigInt).Value = establecimientoId;
            cmd.Parameters.Add("@INTEstablecimientoNombre", SqlDbType.NVarChar).Value = (object?)anotherEstablishment ?? DBNull.Value;

            cmd.Parameters.Add("@INTCARIdCarrera", SqlDbType.BigInt).Value = courseId;
            cmd.Parameters.Add("@INTCarreraNombre", SqlDbType.NVarChar).Value = (object?)courseName ?? DBNull.Value;

            cmd.Parameters.Add("@INTGRAIdGrado", SqlDbType.BigInt).Value = degreeId;
            cmd.Parameters.Add("@INTGradoNombre", SqlDbType.NVarChar).Value = (object?)degreeName ?? DBNull.Value;

            cmd.Parameters.Add("@INTSeccion", SqlDbType.VarChar).Value = section;
            cmd.Parameters.Add("@INTESCIdEscuadra", SqlDbType.BigInt).Value = squadId;
            cmd.Parameters.Add("@INTEsNuevo", SqlDbType.Bit).Value = isAncient;

            cmd.Parameters.Add("@INTNombreEncargado", SqlDbType.NVarChar).Value = (object?)fatherName ?? DBNull.Value;
            cmd.Parameters.Add("@INTTelefonoEncargado", SqlDbType.VarChar).Value = (object?)fatherCell ?? DBNull.Value;

            cmd.Parameters.Add("@INTEstadoIntegrante", SqlDbType.Bit).Value = isActive;
            cmd.Parameters.Add("@INTPUIdPuesto", SqlDbType.BigInt).Value = positionId;
            cmd.Parameters.Add("@INTUsuario", SqlDbType.VarChar).Value = (object?)username ?? DBNull.Value;
            cmd.Parameters.Add("@complicacionMedica", SqlDbType.TinyInt).Value = complicacionMedica;
            cmd.Parameters.Add("@descripcionComplicacionMedica", SqlDbType.NVarChar, 1000).Value = (object?)descripcionComplicacionMedica ?? DBNull.Value;
            cmd.Parameters.Add("@categoryId", SqlDbType.TinyInt).Value = categoryId;

            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_UPDATE_MEMBER_STATE(string connectionString, long memberId, int state, string comment)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_UPDATE_MEMBER_STATE", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@INTIdIntegrante", SqlDbType.BigInt).Value = memberId;
            cmd.Parameters.Add("@State", SqlDbType.Int).Value = state;
            cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 1000).Value = String.IsNullOrEmpty(comment) ? DBNull.Value : comment;


            cmd.ExecuteNonQuery();
        }

        public static void EXEC_SP_UPDATE_MEMBER_BIOMETRIC(string connectionString, long id,
            int biometricEnabled, string persistentToken)
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();

            using SqlCommand cmd = new("SP_UPDATE_MEMBER_BIOMETRIC", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@memeberId", SqlDbType.BigInt).Value = id;
            cmd.Parameters.Add("@biometricEnabled", SqlDbType.TinyInt).Value = biometricEnabled;
            cmd.Parameters.Add("@persistenToken", SqlDbType.NVarChar, -1).Value =
                    (biometricEnabled == 2 || string.IsNullOrEmpty(persistentToken))
                    ? DBNull.Value
                    : persistentToken;

            // Ejecutar el procedimiento
            cmd.ExecuteNonQuery();
        }
    }
}
