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
        /// Ao clicar o código irá visualizar os dados
        /// </summary>
        /// <param name="sender">Botão de btnObterDados</param>
        /// <param name="e">o Evento de click</param>
        private void btnObterDados_Click(object sender, EventArgs e)
        {
            //Vamos voltar nessa linha
            //Nomeou o dialogo de leitura
            leitura.Title = "Selecione o arquivo que contem os dados";
            //Verificar se deu tudo certo ao clicar em OK, após selecionar o dado
            //Se ao obter o caminho deu certo, continua, caso contrário, encerra
            if (leitura.ShowDialog() != DialogResult.OK) return;
            //Obtendo o caminhodo arquivo
            caminho = leitura.FileName;
            //Tenta executar o trecho do codigo
            try
            {
                //Ao digitar o comando , lembra-se de clicar na lampada com x
                //Depois de clicar na lampada, clique em "using System.IO;"
                //A criação de variavel com o var, precisa da atribuição na sequencia
                //O file ira fazer a leitura dos dados dentro do arquivo que passei o caminho
                var textoLido = File.ReadAllText(caminho);
                //Extrair texto
                string[] linhas = textoLido.ToString().Split('\n');
                //For (int i = 0; i < linhas.length;i++) lboDados.Items.Add(linhas[i]);
                foreach (string linha in linhas) lViewDados.Items.Add(linha);


            }
            //Caso aconteça qualquer erro no try, vou pegar esse erro
            catch (Exception erro)
            {
                //Qualquer erro que aparecer, vou visualizar
                MessageBox.Show(erro.Message);

            }
        }
    }
}
