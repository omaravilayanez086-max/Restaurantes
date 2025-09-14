using DL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BL
{
    public class Restaurante : IRestaurante
    {
        public readonly RestauranteContext _context;

        public Restaurante(RestauranteContext context)
        {
            _context = context;
        }

        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = _context.Restaurantes
                    .FromSqlRaw("SELECT * FROM Restaurante") 
                    .ToList();

                result.Objects = new List<object>();

                foreach (var item in query)
                {
                    ML.Restaurante restaurante = new ML.Restaurante
                    {
                        IdRestaurante = item.IdRestaurante,
                        Nombre = item.Nombre,
                        Slogan = item.Slogan,
                        Imagen = item.Imagen,
                        Descripcion = item.Descripcion
                    };
                    result.Objects.Add(restaurante);
                }

                result.Correct = result.Objects.Count > 0;
                if (!result.Correct)
                    result.ErrorMessage = "No hay registros.";
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        public ML.Result Add(ML.Restaurante restaurante)
        {
            ML.Result result = new ML.Result();
            try
            {
                var nombreParam = new SqlParameter("@Nombre", restaurante.Nombre);
                var sloganParam = new SqlParameter("@Slogan", restaurante.Slogan);
                var imagenParam = new SqlParameter("@Imagen", SqlDbType.VarBinary)
                {
                    Value = (object)restaurante.Imagen ?? DBNull.Value
                };
                var descripcionParam = new SqlParameter("@Descripcion", restaurante.Descripcion);

                int rowsAffected = _context.Database.ExecuteSqlRaw(
                    "EXEC RestauranteAdd @Nombre, @Slogan, @Imagen, @Descripcion",
                    nombreParam, sloganParam, imagenParam, descripcionParam);

                result.Correct = rowsAffected > 0;
                if (!result.Correct) result.ErrorMessage = "No se pudo agregar.";
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }

        public ML.Result Update(ML.Restaurante restaurante)
        {
            ML.Result result = new ML.Result();
            try
            {
                var idParam = new SqlParameter("@IdRestaurante", restaurante.IdRestaurante);
                var nombreParam = new SqlParameter("@Nombre", restaurante.Nombre);
                var sloganParam = new SqlParameter("@Slogan", restaurante.Slogan);
                var imagenParam = new SqlParameter("@Imagen", SqlDbType.VarBinary)
                {
                    Value = (object)restaurante.Imagen ?? DBNull.Value
                };
                var descripcionParam = new SqlParameter("@Descripcion", restaurante.Descripcion);

                int rowsAffected = _context.Database.ExecuteSqlRaw(
                    "EXEC RestauranteUpdate @IdRestaurante, @Nombre, @Slogan, @Imagen, @Descripcion",
                    idParam, nombreParam, sloganParam, imagenParam, descripcionParam);

                result.Correct = rowsAffected > 0;
                if (!result.Correct) result.ErrorMessage = "No se pudo actualizar.";
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }

        public ML.Result GetById(int idRestaurante)
        {
            ML.Result result = new ML.Result();
            try
            {
                var idParam = new SqlParameter("@IdRestaurante", idRestaurante);

                var query = _context.Restaurantes
                    .FromSqlRaw("SELECT * FROM Restaurante WHERE IdRestaurante = @IdRestaurante", idParam)
                    .AsEnumerable()
                    .SingleOrDefault();

                if (query != null)
                {
                    result.Object = new ML.Restaurante
                    {
                        IdRestaurante = query.IdRestaurante,
                        Nombre = query.Nombre,
                        Slogan = query.Slogan,
                        Imagen = query.Imagen,
                        Descripcion = query.Descripcion
                    };
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontró el restaurante.";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        public ML.Result Delete(int idRestaurante)
        {
            ML.Result result = new ML.Result();
            try
            {
                var affected = _context.Restaurantes
                    .Where(r => r.IdRestaurante == idRestaurante)
                    .ToList();

                if (affected.Count > 0)
                {
                    _context.Restaurantes.RemoveRange(affected);
                    int rowsAffected = _context.SaveChanges();

                    result.Correct = rowsAffected > 0;
                    if (!result.Correct)
                        result.ErrorMessage = "No se pudo eliminar.";
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Restaurante no encontrado.";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
    }
}
