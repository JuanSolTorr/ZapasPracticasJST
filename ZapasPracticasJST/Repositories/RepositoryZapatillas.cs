using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Data;
using System.Diagnostics.Metrics;
using ZapasPracticasJST.Data;
using ZapasPracticasJST.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;

namespace ZapasPracticasJST.Repositories
{
    #region STORE PROCEDURES
//    ALTER PROCEDURE SP_IMAGENES_ZAPATILLAS
//    (@IDPRODUCTO INT, @POSICION INT, @REGISTROS INT OUT)
//AS
//    SELECT @REGISTROS = COUNT(*)
//    FROM IMAGENESZAPASPRACTICA
//    WHERE IDPRODUCTO = @IDPRODUCTO;

//    SELECT IDIMAGEN, IDPRODUCTO, IMAGEN FROM
//        (SELECT CAST(
//            ROW_NUMBER() OVER(ORDER BY IDIMAGEN) AS INT) 
//            AS POSICION,
//            IDIMAGEN, IDPRODUCTO, IMAGEN
//        FROM IMAGENESZAPASPRACTICA
//        WHERE IDPRODUCTO = @IDPRODUCTO) AS QUERY
//    WHERE QUERY.POSICION = @POSICION
//GO
    #endregion

    public class RepositoryZapatillas
    {
        private ZapatillasContext context;
        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<Zapatilla> FindZapatillaAsync(int idzapatilla)
        {
            var consulta = from datos in this.context.Zapatillas
                           where datos.IdProducto == idzapatilla
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        public async Task<ModelZapatillaImagen> GetImagenFromZapatillaAsync(int idproducto, int posicion)
        {
            string sql = "EXEC SP_IMAGENES_ZAPATILLAS @IDPRODUCTO, @POSICION, @REGISTROS OUT";

            SqlParameter pamIdProd = new SqlParameter("@IDPRODUCTO", idproducto);
            SqlParameter pamPosicion = new SqlParameter("@POSICION", posicion);
            SqlParameter pamRegistro = new SqlParameter("@REGISTROS", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var consulta = this.context.Imagenes.FromSqlRaw(sql, pamIdProd, pamPosicion, pamRegistro);

            Zapatilla zapatilla = await this.FindZapatillaAsync(idproducto);
            List<ImagenZapatilla> imagenZapatillaList = await consulta.ToListAsync();
            ImagenZapatilla imagenZapatilla = imagenZapatillaList.FirstOrDefault();

            int registros = pamRegistro.Value == DBNull.Value ? 0 : (int)pamRegistro.Value;

            return new ModelZapatillaImagen
            {
                Zapatilla = zapatilla,
                ImagenZapatilla = imagenZapatilla,
                Registros = registros
            };
        }
    }
}
