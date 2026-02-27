namespace Creature
{
    public partial class Form1 : Form
    {
        public enum Razza { 
            Drago, 
            Elfo, 
            Troll, 
            Fata 
        }

        struct Creatura
        {
            public string nome;
            public Razza razza;
            public int magia;

            public Creatura(string n, Razza r, int m)
            {
                nome = n;
                razza = r;
                magia = m;
            }

            public override string ToString()
            {
                return $"{nome} | ({razza}) | Magia: {magia}";
            }
        }

        List<Creatura> listaCreature = new List<Creatura>();

        public Form1()
        {
            InitializeComponent();
            comboRazza.DataSource = Enum.GetValues(typeof(Razza));
            for (int m = 1; m <= 10; m++) comboMagia.Items.Add(m);
            comboMagia.SelectedIndex = 0;
        }

        private void Aggiorna()
        {
            listBoxCreature.Items.Clear();
            foreach (Creatura c in listaCreature)
            {
                listBoxCreature.Items.Add(c);
            }
        }

        private void btnEvoca_Click(object sender, EventArgs e)
        {
            string n = txtNome.Text;
            if (!string.IsNullOrEmpty(n) && comboMagia.SelectedItem != null)
            {
                Razza r = (Razza)comboRazza.SelectedItem;
                int m = (int)comboMagia.SelectedItem;

                Creatura nuova = new Creatura(n, r, m);
                listaCreature.Add(nuova);

                txtNome.Clear();
                Aggiorna();
            }
            else MessageBox.Show("Controlla Nome e Magia!");
        }

        private void btnScaccia_Click(object sender, EventArgs e)
        {
            if (listBoxCreature.SelectedItem != null)
            {
                Creatura selezionata = (Creatura)listBoxCreature.SelectedItem;
                string nomeDaCercare = selezionata.nome;

                for (int i = 0; i < listaCreature.Count; i++)
                {
                    if (listaCreature[i].nome == nomeDaCercare)
                    {
                        listaCreature.RemoveAt(i);
                        break;
                    }
                }

                Aggiorna();
                MessageBox.Show($"La creatura '{nomeDaCercare}' è stata scacciata!");
            }
            else
            {
                MessageBox.Show("Seleziona una creatura dalla lista");
            }
        }

        private void btnMediaMagia_Click(object sender, EventArgs e)
        {
            if (listaCreature.Count == 0) return;
            double somma = 0;
            foreach (var c in listaCreature) somma += c.magia;
            MessageBox.Show($"Media Magia: {somma / listaCreature.Count}");
        }

        private void btnCreatureDeboli_Click(object sender, EventArgs e)
        {
            int contatore = 0;
            foreach (var c in listaCreature) if (c.magia < 5)
                {
                    contatore++;
                }
            MessageBox.Show($"Creature deboli trovate: {contatore}");
        }

        private void btnFiltraRazza_Click(object sender, EventArgs e)
        {
            if (comboRazza.SelectedItem == null) return;
            Razza selezionata = (Razza)comboRazza.SelectedItem;
            string elenco = $"Creature di tipo {selezionata}:\n";
            foreach (var c in listaCreature)
            {
                if (c.razza == selezionata)
                {
                    elenco += c.ToString() + "\n";
                }            
                }
            MessageBox.Show(elenco);
        }

        private void btnCreaturaPotente_Click(object sender, EventArgs e)
        {
            if (listaCreature.Count == 0) 
                    return;
            Creatura potente = listaCreature[0];
            foreach (var c in listaCreature)
            {
                if (c.magia > potente.magia) 
                    potente = c;
            }
            MessageBox.Show($"La creatura più potente è: {potente.nome} con {potente.magia} magia");
        }
    }
}