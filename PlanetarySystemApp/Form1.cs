using Newtonsoft.Json.Linq;
using PlanetarySystemApp.Controllers;
using PlanetarySystemApp.Models;
using PlanetarySystemApp.Services;
using PlanetarySystemApp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;



namespace PlanetarySystemApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
            CarregarPlanetasCombo();
        }

        private PlanetaController _controller = new PlanetaController();

        // Método para carregar os planetas no ComboBox
        private void CarregarPlanetasCombo()
        {
            cmbBox.DataSource = null;

            // Dicionário para mapear os nomes dos planetas em português para os IDs usados na API do Sistema Solar
            var planetas = new Dictionary<string, string>
             {
                { "Mercúrio", "mercury" },
                { "Vênus", "venus" },
                { "Terra", "earth" },
                { "Marte", "mars" },
                { "Júpiter", "jupiter" },
                { "Saturno", "saturn" },
                { "Urano", "uranus" },
                { "Netuno", "neptune" }
            };

            cmbBox.DataSource = new BindingSource(planetas, null);
            cmbBox.DisplayMember = "Key";
            cmbBox.ValueMember = "Value";
        }
       

        // Evento para exibir os detalhes do planeta selecionado no ComboBox
        private async void cmbPlanetas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBox.SelectedValue == null)
                return;

            string planetaNome = ((KeyValuePair<string, string>)cmbBox.SelectedItem).Value;

            // Busca os detalhes do planeta usando a API do Sistema Solar
            SolarSystemService solarService = new SolarSystemService();
            JObject dados = await solarService.BuscarPlanetaAsync(planetaNome);


            txtNome.Text = dados["englishName"]?.ToString();

            // Verifica se o planeta tem luas e atualiza os controles correspondentes
            var luas = dados["moons"];
            chkTemLuas.Checked = luas != null;
            numLuas.Value = luas != null ? luas.Count() : 0;


            txtElementos.Text = "Dados não disponíveis";

            // Exibe os detalhes do planeta na TextBox
            txtDescricao.Text =
                $"Tipo: {dados["bodyType"]}\n" +
                $"Gravidade: {dados["gravity"]} m/s²\n" +
                $"Densidade: {dados["density"]} g/cm³\n" +
                $"Raio: {dados["meanRadius"]} km\n" +
                $"Temperatura: {dados["avgTemp"]} K\n";

            // Busca a imagem do planeta usando a API do Unsplash
            UnsplashService imgService = new UnsplashService();

            string urlImagem = await imgService.BuscarImagemAsync(txtNome.Text);

            if (!string.IsNullOrEmpty(urlImagem))
            {
                urlImagemAtual = urlImagem;
                picPlaneta.Load(urlImagemAtual);
            }

            // Exibe os dados do planeta no DataGridView
            dgvPlanetas.DataSource = new List<object>
            {
                new {
                        Nome = txtNome.Text,
                        TemLuas = chkTemLuas.Checked,
                        QtdLuas = numLuas.Value,
                        Descricao = txtDescricao.Text
                    }
            };
        }

        // Evento para salvar um novo planeta no Banco de Dados
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Planeta planeta = new Planeta
            {
                Nome = txtNome.Text,
                TemLuas = chkTemLuas.Checked,
                QuantidadeLuas = (int)numLuas.Value,
                Elementos = txtElementos.Text,
                Descricao = txtDescricao.Text,
                UrlImagem = urlImagemAtual
            };

            _controller.InserirPlaneta(planeta);
            MessageBox.Show("Planeta salvo com sucesso!");

            CarregarPlanetasCombo();
        }

        // Evento para atualizar um planeta selecionado no DataGridView
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Atualizdou");

            if (dgvPlanetas.CurrentRow == null)
            {
                MessageBox.Show("Clique em Listar e selecione um planeta salvo no banco.");
                return;
            }

            int id = Convert.ToInt32(dgvPlanetas.CurrentRow.Cells["Id"].Value);

            Planeta planetaAtualizado = new Planeta
            {
                Id = id,
                Nome = txtNome.Text,
                TemLuas = chkTemLuas.Checked,
                QuantidadeLuas = (int)numLuas.Value,
                Elementos = txtElementos.Text,
                Descricao = txtDescricao.Text
            };

            _controller.AtualizarPlaneta(planetaAtualizado);
            MessageBox.Show("Planeta atualizado com sucesso!");

            dgvPlanetas.DataSource = null;
            dgvPlanetas.DataSource = _controller.ListarPlanetas(); // Atualiza o DataGridView

        }

        // Evento para excluir um planeta selecionado no DataGridView
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvPlanetas.CurrentRow == null || !dgvPlanetas.Columns.Contains("Id"))
            {
                MessageBox.Show("Clique em Listar e selecione um planeta salvo no banco.");
                return;
            }
            // Obtém o ID do planeta selecionado no DataGridView
            int id = Convert.ToInt32(dgvPlanetas.CurrentRow.Cells["Id"].Value);

            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir este planeta?", "Confirmação", MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                _controller.ExcluirPlaneta(id);
                MessageBox.Show("Planeta excluído com sucesso!");
                dgvPlanetas.DataSource = _controller.ListarPlanetas(); // Atualiza o DataGridView
            }
        }

        // Evento para listar os planetas no DataGridView
        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvPlanetas.DataSource = _controller.ListarPlanetas();
        }

        // Evento para buscar a imagem do planeta usando a API do Unsplash
        private async void btnAtualizarImagem_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Selecione um planeta primeiro.");
                return;
            }

            UnsplashService imgService = new UnsplashService();
            string urlImagem = await imgService.BuscarImagemAsync(txtNome.Text + " planet space");

            if (!string.IsNullOrEmpty(urlImagem))
            {
                picPlaneta.Load(urlImagem);
                MessageBox.Show("Imagem atualizada com sucesso!");
            }
            else
            {
                MessageBox.Show("Não foi possível encontrar uma imagem para este planeta.");
            }

        }

        // Método para buscar os elementos químicos predominantes de um planeta com base no nome
        private string BuscarElementoPorPlaneta(string nome)
        {
            switch (nome)
            {
                case "Mercury":
                    return "Oxigênio (O₂), Sódio (Na), Hidrogênio (H), Hélio (He), Potássio (K), traços de Cálcio (Ca) e Magnésio (Mg)";

                case "Venus":
                    return "Atmosfera composta principalmente por Dióxido de Carbono (CO₂ ~96,5%), Nitrogênio (N₂ ~3,5%), com nuvens de Ácido Sulfúrico (H₂SO₄), além de traços de Argônio (Ar), Vapor d’Água (H₂O) e Monóxido de Carbono (CO)";

                case "Earth":
                    return "Atmosfera rica em Nitrogênio (N₂ ~78%), Oxigênio (O₂ ~21%), Argônio (Ar), Dióxido de Carbono (CO₂), Vapor d’Água (H₂O), além de núcleo composto principalmente por Ferro (Fe) e Níquel (Ni)";

                case "Mars":
                    return "Atmosfera composta majoritariamente por Dióxido de Carbono (CO₂ ~95%), Nitrogênio (N₂), Argônio (Ar), Oxigênio (O₂) e Monóxido de Carbono (CO); solo rico em Óxido de Ferro (Fe₂O₃)";

                case "Jupiter":
                    return "Composição gasosa dominada por Hidrogênio (H₂ ~90%) e Hélio (He ~10%), além de Metano (CH₄), Amônia (NH₃), Vapor d’Água (H₂O) e traços de Enxofre (S)";

                case "Saturn":
                    return "Atmosfera composta principalmente por Hidrogênio (H₂) e Hélio (He), contendo Metano (CH₄), Amônia (NH₃), Vapor d’Água (H₂O) e hidrocarbonetos complexos";

                case "Uranus":
                    return "Gigante de gelo composto por Hidrogênio (H₂), Hélio (He) e grande concentração de Metano (CH₄), responsável pela coloração azulada, além de Amônia (NH₃) e água congelada";

                case "Neptune":
                    return "Atmosfera rica em Hidrogênio (H₂), Hélio (He) e Metano (CH₄), contendo Amônia (NH₃), água congelada e compostos voláteis sob alta pressão";

                default:
                    return "Dados não disponíveis";
            }
        }


        private void txtElementos_TextChanged(object sender, EventArgs e)
        {
            txtElementos.Text = BuscarElementoPorPlaneta(txtNome.Text);
        }

        // Evento para preencher os campos de detalhes do planeta ao clicar em uma linha do DataGridView
        private void dgvPlanetas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPlanetas.Rows[e.RowIndex];

            txtNome.Text = row.Cells["Nome"].Value?.ToString();
            chkTemLuas.Checked = Convert.ToBoolean(row.Cells["TemLuas"].Value);
            numLuas.Value = Convert.ToDecimal(row.Cells["QuantidadeLuas"].Value);
            txtElementos.Text = row.Cells["Elementos"].Value?.ToString();
            txtDescricao.Text = row.Cells["Descricao"].Value?.ToString();

            string url = row.Cells["UrlImagem"].Value?.ToString();

            if (!string.IsNullOrEmpty(url))
            {
                picPlaneta.Load(url);
                urlImagemAtual = url;
            }
            else
            {
                picPlaneta.Image = null;
                urlImagemAtual = "";
            }

        }

        private string urlImagemAtual = "";

        private async void btnCarregarApod_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Carregando a imagem do dia da NASA...");

                NasaService nasaService = new NasaService();
                NasaApod apod = await nasaService.BuscarApodAsync();

                if (apod == null)
                {
                    MessageBox.Show("Não foi possível obter os dados da NASA.");
                    return;
                }

                txtApodDescricao.Text =
                    $"Titulo: {apod.title}\r\n\r\n" +
                    $"Data: {apod.date}\r\n\r\n" +
                    apod.explanation;

                if (apod.media_type == "image")
                {
                    picApod.Load(apod.url);
                }
                else
                {
                    MessageBox.Show("O conteúdo do dia da NASA não é uma imagem.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar a imagem do dia da NASA: {ex.Message}");
            }
        }
    }
}
