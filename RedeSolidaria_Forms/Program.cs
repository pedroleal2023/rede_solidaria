using System;
using System.Windows.Forms;
using RedeSolidaria_Forms.view;
using std;

namespace RedeSolidaria_Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Sincronização dos Repositories com o banco de dados MariaDB
        RepoMercado.Sincronizar();
        RepoBeneficiario.Sincronizar();
        RepoCesta.Sincronizar();
        RepoEntrega.Sincronizar();
        RepoPontuacao.Sincronizar();
        RepoMovimentacao.Sincronizar();

        // Inicializa a aplicação direto no Menu Principal gráfico
        Application.Run(new MenuPrincipal());
    }    
}