using System;
using System.Drawing;
using System.Windows.Forms;

namespace RedeSolidaria_Forms.view;

public class MenuBeneficiario : Form
{
    private readonly Label LabelTitulo;
    private readonly Button BtnCadastrar;
    private readonly Button BtnSolicitarCesta;
    private readonly Button BtnConfirmar;
    private readonly Button BtnVoltar;

    public MenuBeneficiario()
    {
        Size = new Size(500, 420);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 248, 250); 
        Text = "Painel do Beneficiário";

        LabelTitulo = new Label
        {
            Text = "Painel do Beneficiário",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(50, 30),
            Size = new Size(400, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(39, 174, 96) // Verde saúde
        };

        BtnCadastrar      = CriarBotao("[1] - Realizar Meu Cadastro", 100, Color.FromArgb(41, 128, 185));
        BtnSolicitarCesta = CriarBotao("[2] - Solicitar Cesta Básica", 160, Color.FromArgb(39, 174, 96));
        BtnConfirmar      = CriarBotao("[3] - Confirmar que Recebi", 220, Color.FromArgb(52, 152, 219)); // Azul claro
        BtnVoltar         = CriarBotao("[4] - Voltar ao Menu Anterior", 290, Color.FromArgb(149, 165, 166));

        BtnCadastrar.Click += (s, e) => MessageBox.Show("Tela de Cadastro de Beneficiário abrirá aqui.");
        BtnSolicitarCesta.Click += (s, e) => MessageBox.Show("Tela para Escolher Cestas abrirá aqui.");
        BtnConfirmar.Click += (s, e) => MessageBox.Show("Tela de Confirmação de Entrega abrirá aqui.");
        BtnVoltar.Click += (s, e) => this.Close(); 

        Controls.Add(LabelTitulo);
        Controls.Add(BtnCadastrar);
        Controls.Add(BtnSolicitarCesta);
        Controls.Add(BtnConfirmar);
        Controls.Add(BtnVoltar);
    }

    private Button CriarBotao(string texto, int posY, Color corFundo)
    {
        return new Button
        {
            Text = texto,
            Location = new Point(80, posY),
            Size = new Size(340, 45),
            BackColor = corFundo,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 } 
        };
    }
}