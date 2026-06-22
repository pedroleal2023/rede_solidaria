using System;
using System.Drawing;
using System.Windows.Forms;

namespace RedeSolidaria_Forms.view;

public class MenuMercado : Form
{
    private readonly Label LabelTitulo;
    private readonly Button BtnCadastrarMercado;
    private readonly Button BtnCadastrarCesta;
    private readonly Button BtnListarCestas;
    private readonly Button BtnVoltar;

    public MenuMercado()
    {
        Size = new Size(500, 420);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 248, 250); // Fundo claro harmônico
        Text = "Painel do Mercado";

        LabelTitulo = new Label
        {
            Text = "Painel do Mercado Parceiro",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(50, 30),
            Size = new Size(400, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(41, 128, 185) // Azul do parceiro
        };

        // Centralizados: (500 - 340) / 2 = 80 no eixo X
        BtnCadastrarMercado = CriarBotao("[1] - Cadastrar Mercado", 100, Color.FromArgb(41, 128, 185)); 
        BtnCadastrarCesta   = CriarBotao("[2] - Cadastrar Nova Cesta", 160, Color.FromArgb(39, 174, 96)); // Verde destaque
        BtnListarCestas     = CriarBotao("[3] - Listar Cestas", 220, Color.FromArgb(108, 122, 137)); 
        BtnVoltar           = CriarBotao("[4] - Voltar ao Menu Anterior", 290, Color.FromArgb(149, 165, 166)); // Cinza neutro

        // CORREÇÃO AQUI: Trocamos a chamada da tela que não existe por um MessageBox simples
        BtnCadastrarMercado.Click += (s, e) => MessageBox.Show("Formulário de Cadastro de Mercado aqui.");
        
        BtnCadastrarCesta.Click += (s, e) => MessageBox.Show("Formulário de Cadastro de Cesta aqui.");
        BtnListarCestas.Click += (s, e) => MessageBox.Show("Lista de Cestas cadastradas aqui.");
        BtnVoltar.Click += (s, e) => this.Close(); 

        Controls.Add(LabelTitulo);
        Controls.Add(BtnCadastrarMercado);
        Controls.Add(BtnCadastrarCesta);
        Controls.Add(BtnListarCestas);
        Controls.Add(BtnVoltar);
    }

    private Button CriarBotao(string texto, int posY, Color corFundo)
    {
        return new Button
        {
            Text = texto,
            Location = new Point(80, posY),
            Size = new Size(340, 45), // Botões mais largos e imponentes
            BackColor = corFundo,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 } // Remove a borda feia do Windows
        };
    }
}