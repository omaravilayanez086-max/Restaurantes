using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IRestaurante
    {
        ML.Result GetAll();
        ML.Result Add(ML.Restaurante restaurante);
        ML.Result Update(ML.Restaurante restaurante);
        ML.Result GetById(int idRestaurante);
        ML.Result Delete(int idRestaurante);


    }
}
