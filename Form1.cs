using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinformsPetLove
{
    public partial class Form1 : Form
    {
        private OpenFileDialog leitura = new OpenFileDialog();
        private SaveFileDialog salvamento = new SaveFileDialog();
        private string caminho;
        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Evento executado ao carregar o formulário
        /// Aqui configuramos o ListView
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            //Define o modo de visualização como tabela (colunas), ja q temn q usar listview
            lViewDados.View = View.Details;

            //Permite selecionar a linha inteira: quando o usuario clica, seleciona a linha toda, não só a primeira coluna.
            lViewDados.FullRowSelect = true;

            //Mostra linhas de grade
            lViewDados.GridLines = true;

            //Adiciona colunas no ListView  e os valores é as posições
            lViewDados.Columns.Add("Nome", 120);
            lViewDados.Columns.Add("Tipo", 100);
            lViewDados.Columns.Add("Raça", 150);
            lViewDados.Columns.Add("Idade", 80);
        }
         /// <summary>
         /// Evento do botão que quando utilizado lê o arquivo e exibe os dados
         /// </summary>
         /// <param name="sender"></param>
         /// <param name="e"></param>
        private void btnObterDados_Click(object sender, EventArgs e)
        {
            //Define o título da janela de seleção
            leitura.Title = "Selecione o arquivo que contem os dados";

            //Se o usuário cancelar, não faz nada
            if (leitura.ShowDialog() != DialogResult.OK) return;

            // Obtém o caminho do arquivo
            caminho = leitura.FileName;

            try
            {
                //Lê todo o conteúdo do arquivo
                var textoLido = File.ReadAllText(caminho);

                //Divide o texto em linhas igual ao outro exercicio em feito na aula
                string[] linhas = textoLido.Split('\n');

                //Limpa o ListView antes de adicionar novos dados
                lViewDados.Items.Clear();

                //Percorre as linhas de 4 em 4 (cada animal tem 4 linhas) mesmos passos do visualg apenas adaptando, não utilizei o foreach pq ele n era o melhor p usar
                //Pois ele pega uma linha por linha ou seja é melhor usando quanto sao elementos que sao juntos, ja usando o for é melhor pq nele da p controlar em 4 linhas mas se fosse usar foreach era melhor com listbox 
                for (int i = 0; i < linhas.Length; i += 4)
                {
                    // Verifica se existem pelo menos 4 linhas restantes
                    if (i + 3 >= linhas.Length) break;

                    // Remove espaços/quebras extras usando "Trim()"
                    //Adiciona as outras colunas no listveiw tipo matriz no visualg
                    //linhas[i] → pega a linha atual(Nome)
                    //linhas[i + 1] → próxima linha(Tipo)
                    //linhas[i + 2] → próxima(Raça)
                    //linhas[i + 3] → próxima(Idade
                    string nome = linhas[i].Trim();
                    string tipo = linhas[i + 1].Trim();
                    string raca = linhas[i + 2].Trim();
                    string idade = linhas[i + 3].Trim();

                    //Cria um item com a primeira coluna (Nome)
                    ListViewItem item = new ListViewItem(nome);

                    //Adiciona as outras colunas no listveiw
                    item.SubItems.Add(tipo);
                    item.SubItems.Add(raca);
                    item.SubItems.Add(idade);

                    //Adiciona o item no ListView
                    lViewDados.Items.Add(item);
                }
            }
            catch (Exception erro)
            {
                // Caso ocorra erro, exibe a mensagem
                MessageBox.Show(erro.Message);
            }
        }
    }
}