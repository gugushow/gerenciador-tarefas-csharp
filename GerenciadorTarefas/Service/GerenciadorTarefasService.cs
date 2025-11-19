using GerenciadorTarefas.Data;
using GerenciadorTarefas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorTarefas.Service
{
    public class GerenciadorTarefasService
    {
        private readonly RepositorioTarefas _repositorio;

        public GerenciadorTarefasService()
        {
            _repositorio = new RepositorioTarefas();
        }


        public void AdicionarTarefa(string titulo, string descricao, Prioridade prioridade)
        {
            Tarefa tarefa = new Tarefa()
            {
                Titulo = titulo,
                Descricao = descricao,
                Concluida = false,
                DataCriacao = DateTime.Now,
                Prioridade = prioridade,
            };

            _repositorio.AdicionarTarefa(tarefa);
        }

        public List<Tarefa> ObterTodasTarefas()
        {
            return _repositorio.ObterTodasTarefas();
        }

        public List<Tarefa> ObterTarefasPendentes()
        {
            var todasTarefas = _repositorio.ObterTodasTarefas();

            var pendentes = todasTarefas.Where(x => x.Concluida == false).ToList();

            return pendentes;
        }

        public bool MarcarTarefaComoConcluida(int id)
        {
            bool resultado = _repositorio.MarcarComoConcluida(id);
            return resultado;
        }

        public bool ExcluirTarefa(int id)
        {
            bool resultado = _repositorio.ExcluirTarefa(id);
            return resultado;
        }

        public bool EditarTarefa(int id, string novoTitulo, string novaDescricao, Prioridade novaPrioridade)
        {
            var tarefaOriginal = _repositorio.ObterTarefaPorId(id);

            if (tarefaOriginal != null)
            {
                tarefaOriginal.Titulo = novoTitulo;
                tarefaOriginal.Descricao = novaDescricao;
                tarefaOriginal.Prioridade = novaPrioridade;

                return true;
            }
            return false;
        }
    }
}