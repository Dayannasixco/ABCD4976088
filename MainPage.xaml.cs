namespace ABCD4976088
{
    public partial class MainPage : ContentPage
    {
        private readonly LocalDbService _dbService;
        private int _editResultadoId;

        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {

        }

        private async void InvertirBtn_Clicked(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los 4 Entries
            string A_text = EntryA.Text;
            string B_text = EntryB.Text;
            string C_text = EntryC.Text;
            string D_text = EntryD.Text;

            // 2. Verificar datos y convertir a Enteros (int)
            if (!int.TryParse(A_text, out int A) ||
                !int.TryParse(B_text, out int B) ||
                !int.TryParse(C_text, out int C) ||
                !int.TryParse(D_text, out int D))
            {
                LabelResultadoInverso.Text = "ERROR: Ingrese *números enteros* válidos en todos los campos.";
                return;
            }

            // 3. Construir la cadena en orden inverso: D, C, B, A
            string resultadoInverso = $"{D}, {C}, {B}, {A}";

            // 4. Mostrar el resultado en el Label
            LabelResultadoInverso.Text = resultadoInverso;

            // 5. Lógica de CRUD (Guardamos los 4 números en los nuevos campos)
            if (_editResultadoId == 0)
            {
                // Crea un nuevo registro
                await _dbService.Create(new Resultado
                {
                    DatoA = A, // Guarda el valor entero A
                    DatoB = B, // Guarda el valor entero B
                    DatoC = C, // Guarda el valor entero C
                    DatoD = D, // Guarda el valor entero D
                    Valores = resultadoInverso // Guarda la cadena "D, C, B, A"
                });
            }
            else
            {
                // Actualiza el registro existente
                await _dbService.Update(new Resultado
                {
                    Id = _editResultadoId,
                    DatoA = A,
                    DatoB = B,
                    DatoC = C,
                    DatoD = D,
                    Valores = resultadoInverso
                });
                _editResultadoId = 0;
            }

            // 6. Limpiar los campos de entrada
            EntryA.Text = string.Empty;
            EntryB.Text = string.Empty;
            EntryC.Text = string.Empty;
            EntryD.Text = string.Empty;
        }
    }
}
    
