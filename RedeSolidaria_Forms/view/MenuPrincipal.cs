using System;
using System.Drawing;
using System.Windows.Forms;

namespace RedeSolidaria_Forms.view;

public class MenuPrincipal : Form
{
    private readonly Label LabelTitulo;
    private readonly Button BtnMercado;
    private readonly Button BtnBeneficiario;
    private readonly Button BtnAdmin;
    private readonly Button BtnSair;

    public MenuPrincipal()
    {
        Size = new Size(500, 420);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 248, 250); // Fundo claro harmônico
        Text = "Rede Solidária - Início";

        LabelTitulo = new Label
        {
            Text = "Rede Solidária\nConecta • Doa • Transforma",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(50, 20),
            Size = new Size(400, 60),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(34, 139, 34) // Verde Natureza
        };

        // Alinhamento exato com os submenus (Eixo X = 80, Largura = 340)
        BtnMercado      = CriarBotao("[1] - Sou um Mercado Parceiro!", 110, Color.FromArgb(41, 128, 185)); // Azul
        BtnBeneficiario = CriarBotao("[2] - Sou um Beneficiário!", 170, Color.FromArgb(39, 174, 96)); // Verde
        BtnAdmin        = CriarBotao("[3] - Administrativo / Relatórios", 230, Color.FromArgb(108, 122, 137)); // Cinza
        BtnSair         = CriarBotao("[4] - Encerrar o programa...", 300, Color.FromArgb(231, 76, 60)); // Vermelho Suave

        BtnMercado.Click += ClickMercado;
        BtnBeneficiario.Click += ClickBeneficiario;
        BtnAdmin.Click += ClickAdmin;
        BtnSair.Click += ClickSair;

        Controls.Add(LabelTitulo);
        Controls.Add(BtnMercado);
        Controls.Add(BtnBeneficiario);
        Controls.Add(BtnAdmin);
        Controls.Add(BtnSair);
    }

    private Button CriarBotao(string texto, int posY, Color corFundo)
    {
        return new Button
        {
            Text = texto,
            Location = new Point(80, posY),
            Size = new Size(340, 45), // Tamanho idêntico aos submenus
            BackColor = corFundo,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 } // Borda invisível para visual "Flat"
        };
    }

    private void ClickMercado(object? sender, EventArgs e)
    {
        new MenuMercado().ShowDialog(); 
    }

    private void ClickBeneficiario(object? sender, EventArgs e)
    {
        new MenuBeneficiario().ShowDialog();
    }

    private void ClickAdmin(object? sender, EventArgs e)
    {
        // Lógica da senha de administrador mantida e alinhada ao visual
        Form prompt = new Form()
        {
            Width = 300, Height = 180, FormBorderStyle = FormBorderStyle.FixedDialog, 
            Text = "Acesso Restrito", StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.FromArgb(245, 248, 250) // Mesma cor de fundo
        };
        Label textLabel = new Label() { Left = 30, Top = 20, Text = "Digite a senha do Admin:", Font = new Font("Segoe UI", 9) };
        TextBox textBox = new TextBox() { Left = 30, Top = 50, Width = 220, PasswordChar = '•' };
        
        Button confirmation = new Button() 
        { 
            Text = "Entrar", Left = 150, Top = 90, Width = 100, 
            BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 }
        };
        
        confirmation.Click += (s, ev) => { prompt.Close(); };
        prompt.Controls.Add(textBox); prompt.Controls.Add(confirmation); prompt.Controls.Add(textLabel);
        prompt.AcceptButton = confirmation; 
        
        prompt.ShowDialog();

        if (textBox.Text == "1111")
        {
            new MenuAdmin().ShowDialog();
        }
        else if (!string.IsNullOrEmpty(textBox.Text))
        {
            MessageBox.Show("Senha incorreta!", "Erro de Acesso", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClickSair(object? sender, EventArgs e)
    {
        Application.Exit(); 
    }
}