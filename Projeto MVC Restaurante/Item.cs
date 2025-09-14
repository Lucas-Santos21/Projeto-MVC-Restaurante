using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_MVC_Restaurante
{
    class Item
    {
        private int _id;
        private string _descricao;
        private double _preco;

        //Construtores

        public Item()
        {
            Id = 0;
            Descricao = "";
            Preco = 0;
        }

        public Item(int id, string descricao, double preco)
        {
            Id = id;
            Descricao = descricao;
            Preco = preco;
        }

        //Getters e Setters

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public double Preco
        {
            get { return _preco; }
            set { _preco = value; }
        }
    }
}
