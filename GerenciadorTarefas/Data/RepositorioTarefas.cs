using GerenciadorTarefas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GerenciadorTarefas.Data
{
    public class RepositorioTarefas
    {
        private List<Tarefa> _tarefas;
        private int _proximoId;
        private string _caminhoArquivo = @"D:\ProjetoGerenciador\Dados\tarefas.json";

        public RepositorioTarefas()
        {
            _tarefas = new List<Tarefa>();
            _proximoId = 1;
            CarregarArquivo();
        }

        public void SalvarArquivo()
        {
            string json = JsonSerializer.Serialize(_tarefas, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_caminhoArquivo, json);
        }

        public void CarregarArquivo()
        {
            if (File.Exists(_caminhoArquivo))
            {
                string json = File.ReadAllText(_caminhoArquivo);
                _tarefas = JsonSerializer.Deserialize<List<Tarefa>>(json) ?? new List<Tarefa>();
                _proximoId = _tarefas.Count > 0 ? _tarefas.Max(t => t.Id) + 1 : 1;
            }
        }

        public void AdicionarTarefa(Tarefa tarefa)
        {
            tarefa.Id = _proximoId;
            _proximoId++;
            _tarefas.Add(tarefa);
            SalvarArquivo();
        }

        public List<Tarefa> ObterTodasTarefas()
        {
            return _tarefas;
        }

        public Tarefa? ObterTarefaPorId(int id)
        {
            return _tarefas.FirstOrDefault(x => x.Id == id);
        }

        public bool MarcarComoConcluida(int id)
        {
            var tarefaId = ObterTarefaPorId(id);

            if (tarefaId != null && tarefaId.Concluida == false)
            {
                tarefaId.Concluida = true;
                SalvarArquivo();
                return true;
            }
            return false;

        }

        public bool ExcluirTarefa(int id)
        {
            var tarefaId = ObterTarefaPorId(id);

            if (tarefaId != null)
            {
                _tarefas.Remove(tarefaId);
                SalvarArquivo();
                return true;
            }
            return false;
        }

        public bool EditarTarefa(Tarefa tarefaAtualizada)
        { 
            var tarefaOriginal = ObterTarefaPorId(tarefaAtualizada.Id);

            if (tarefaOriginal != null)
            {
                tarefaOriginal.Titulo = tarefaAtualizada.Titulo;
                tarefaOriginal.Descricao = tarefaAtualizada.Descricao;
                tarefaOriginal.Prioridade = tarefaAtualizada.Prioridade;
                SalvarArquivo();
                return true;
            }
            return false;
        }
    }
}