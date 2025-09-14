using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Restaurante
{
    class Pedido
    {
        private int _id;
        private string _cliente;
        private Item[] _itens = new Item[10];

        //Construtores

        public Pedido()
        {
            Id = 0;
            Cliente = "";
        }

        public Pedido(int id, string cliente)
        {
            Id = id;
            Cliente = cliente;
        }

        //Getters e Setters

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Cliente
        {
            get { return _cliente; }
            set { _cliente = value; }
        }

        public Item[] Itens
        {
            get { return _itens; }
            set { _itens = value; }
        }

        //Metodos Publicos

        public bool adicionarItem(Item item)
        {
            bool adicionado = false;

            for(int i = 0; i < 10; i++)
            {
                if(_itens[i] == null && adicionado == false)
                {

                    _itens[i] = item;
                    adicionado = true;
                    break;

                } 

            }

            return adicionado;

        }

        public bool removerItem(Item item)
        {
            bool removido = false;

            for(int i = 0; i < 10; i++)
            {
                if(_itens[i] == item && removido == false)
                {

                    _itens[i] = null;
                    removido = true;
                    break;

                }

            }

            return removido;

        }

        public double calcularTotal()
        {
            double total = 0;

            for(int i = 0; i < 10; i++)
            {
                if(_itens[i] != null)
                {

                    total += _itens[i].Preco;

                }

            }

            return total;

        }

        public string dadosDoPedido()
        {
            string saida;
            string jntItens = "";

            for(int i = 0; i < 10; i++)
            {
                if (_itens[i] != null)
                {
                    jntItens += _itens[i].Descricao + " ";
                }

            }
                
            saida = $"id: {Id}, Cliente: {Cliente}, Itens: {jntItens}, total: {calcularTotal()}";

            return saida;
        }

    }
}
