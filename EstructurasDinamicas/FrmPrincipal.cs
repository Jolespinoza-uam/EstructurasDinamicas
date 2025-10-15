using EstructurasDinamicas.Formulario;

namespace EstructurasDinamicas
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnPilas_Click(object sender, EventArgs e)
        {
            new FrmPilas().Show();
        }
    }
}
