using System;
using System.Drawing;
using System.Windows.Forms;

namespace RedeSolidaria_Forms.view;

public class MenuAdmin : Form
{
    private readonly Label LabelTitulo;
    private readonly Button BtnListarMercados;
    private readonly Button BtnAlterarMercado;
    private readonly Button BtnDeletarMercado;
    private readonly Button BtnListarBeneficiarios;
    private readonly Button BtnConfirmarEntrega;
    private readonly Button BtnHistorico;
    private readonly Button BtnRanking;
    private readonly Button BtnVoltar;

    public MenuAdmin()
    {
        Size = new Size(500, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 248, 250); 
        Text = "Painel Administrativo";

        LabelTitulo = new Label
        {
            Text = "Painel Administrativo",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(50, 20),
            Size = new Size(400, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(44, 62, 80) // Azul marinho corporativo
        };

        // Todos os botões do admin num tom corporativo limpo
        Color corAdmin = Color.FromArgb(52, 73, 94);

        BtnListarMercados      = CriarBotao("[1] - Listar Mercados", 80, corAdmin);
        BtnAlterarMercado      = CriarBotao("[2] - Alterar Mercado", 130, corAdmin);
        BtnDeletarMercado      = CriarBotao("[3] - Deletar Mercado", 180, Color.FromArgb(192, 57, 43)); // Vermelho alerta
        BtnListarBeneficiarios = CriarBotao("[4] - Listar Beneficiários", 230, corAdmin);
        BtnConfirmarEntrega    = CriarBotao("[5] - Confirmar/Alterar Entrega", 280, corAdmin);
        BtnHistorico           = CriarBotao("[6] - Ver Histórico", 330, corAdmin);
        BtnRanking             = CriarBotao("[7] - Ranking de Solidariedade", 380, Color.FromArgb(243, 156, 18)); // Amarelo/Dourado
        
        BtnVoltar = CriarBotao("[8] - Voltar ao Menu Anterior", 450, Color.FromArgb(149, 165, 166));

        BtnListarMercados.Click += (s, e) => MessageBox.Show("Lista de Mercados.");
        BtnAlterarMercado.Click += (s, e) => MessageBox.Show("Alterar Mercado.");
        BtnDeletarMercado.Click += (s, e) => MessageBox.Show("Deletar Mercado.");
        BtnListarBeneficiarios.Click += (s, e) => MessageBox.Show("Lista de Beneficiários.");
        BtnConfirmarEntrega.Click += (s, e) => MessageBox.Show("Confirmar Entrega.");
        BtnHistorico.Click += (s, e) => MessageBox.Show("Histórico de Movimentações.");
        BtnRanking.Click += (s, e) => MessageBox.Show("Ranking de Solidariedade.");
        BtnVoltar.Click += (s, e) => this.Close();

        Controls.Add(LabelTitulo);
        Controls.Add(BtnListarMercados);
        Controls.Add(BtnAlterarMercado);
        Controls.Add(BtnDeletarMercado);
        Controls.Add(BtnListarBeneficiarios);
        Controls.Add(BtnConfirmarEntrega);
        Controls.Add(BtnHistorico);
        Controls.Add(BtnRanking);
        Controls.Add(BtnVoltar);
    }

    private Button CriarBotao(string texto, int posY, Color corFundo)
    {
        return new Button
        {
            Text = texto,
            Location = new Point(80, posY),
            Size = new Size(340, 40), // Um pouco menos alto para caber todos sem aperto
            BackColor = corFundo,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 }
        };
    }
}