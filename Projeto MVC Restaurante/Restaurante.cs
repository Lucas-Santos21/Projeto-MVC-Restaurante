using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Restaurante
{
    class Restaurante
    {
        private int _proxPedido;
        private Pedido[] _pedidos = new Pedido[50];

        //construtor

        public Restaurante()
        {
            ProxPedido = 1;
        }

        //Getters e Setters

        public int ProxPedido
        {
            get { return _proxPedido; }
            set { _proxPedido = value; }
        }

        public Pedido[] Pedidos
        {
            get { return _pedidos; }
            set { _pedidos = value; }
        }

        //Metodos Publicos

        public bool novoPedido(Pedido pedido)
        {
            bool criado = false;

            for(int i = 0; i < 50; i++)
            {
                if(_pedidos[i] == null)
                {

                    pedido.Id = ProxPedido;
                    Pedidos[i] = pedido;
                    ProxPedido++;
                    criado = true;
                    break;

                }

            }

            return criado;

        }

        public Pedido buscarPedido(Pedido pedido)
        {
            Pedido retorno = null;

            for(int i = 0; i < 50; i++)
            {
                if(_pedidos[i] != null && _pedidos[i].Id == pedido.Id)
                {

                    retorno = _pedidos[i];
                    break;

                }

            }

            return retorno;

        }

        public bool cancelarPedido(Pedido pedido)
        {
            bool cancelado = false;

            for (int i = 0; i < 50; i++)
            {
                if (_pedidos[i] != null && _pedidos[i].Id == pedido.Id)
                {

                    _pedidos[i] = null;
                    cancelado = true;
                    break;

                }

            }

            return cancelado    ;

        }

    }
}
