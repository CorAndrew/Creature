namespace Creature
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtNome = new TextBox();
            label1 = new Label();
            comboRazza = new ComboBox();
            comboMagia = new ComboBox();
            listBoxCreature = new ListBox();
            btnEvoca = new Button();
            btnScaccia = new Button();
            btnFiltraRazza = new Button();
            btnCreatureDeboli = new Button();
            btnMediaMagia = new Button();
            btnCreaturePotente = new Button();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtNome
            // 
            txtNome.Location = new Point(132, 44);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(194, 23);
            txtNome.TabIndex = 1;
            // 
            // label1
            // 
            label1.Location = new Point(27, 44);
            label1.Name = "label1";
            label1.Size = new Size(99, 43);
            label1.TabIndex = 2;
            label1.Text = "Inserisci il nome della creatura";
            // 
            // comboRazza
            // 
            comboRazza.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRazza.FormattingEnabled = true;
            comboRazza.Location = new Point(332, 44);
            comboRazza.Name = "comboRazza";
            comboRazza.Size = new Size(121, 23);
            comboRazza.TabIndex = 3;
            // 
            // comboMagia
            // 
            comboMagia.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMagia.FormattingEnabled = true;
            comboMagia.Location = new Point(459, 44);
            comboMagia.Name = "comboMagia";
            comboMagia.Size = new Size(121, 23);
            comboMagia.TabIndex = 4;
            // 
            // listBoxCreature
            // 
            listBoxCreature.FormattingEnabled = true;
            listBoxCreature.Location = new Point(586, 44);
            listBoxCreature.Name = "listBoxCreature";
            listBoxCreature.Size = new Size(202, 94);
            listBoxCreature.TabIndex = 5;
            // 
            // btnEvoca
            // 
            btnEvoca.Location = new Point(300, 82);
            btnEvoca.Name = "btnEvoca";
            btnEvoca.Size = new Size(123, 43);
            btnEvoca.TabIndex = 6;
            btnEvoca.Text = "Evoca";
            btnEvoca.UseVisualStyleBackColor = true;
            btnEvoca.Click += btnEvoca_Click;
            // 
            // btnScaccia
            // 
            btnScaccia.Location = new Point(300, 131);
            btnScaccia.Name = "btnScaccia";
            btnScaccia.Size = new Size(123, 43);
            btnScaccia.TabIndex = 7;
            btnScaccia.Text = "Scaccia";
            btnScaccia.UseVisualStyleBackColor = true;
            btnScaccia.Click += btnScaccia_Click;
            // 
            // btnFiltraRazza
            // 
            btnFiltraRazza.Location = new Point(300, 278);
            btnFiltraRazza.Name = "btnFiltraRazza";
            btnFiltraRazza.Size = new Size(123, 43);
            btnFiltraRazza.TabIndex = 8;
            btnFiltraRazza.Text = "Filtra per razza";
            btnFiltraRazza.UseVisualStyleBackColor = true;
            btnFiltraRazza.Click += btnFiltraRazza_Click;
            // 
            // btnCreatureDeboli
            // 
            btnCreatureDeboli.Location = new Point(300, 229);
            btnCreatureDeboli.Name = "btnCreatureDeboli";
            btnCreatureDeboli.Size = new Size(123, 43);
            btnCreatureDeboli.TabIndex = 9;
            btnCreatureDeboli.Text = "Creature deboli";
            btnCreatureDeboli.UseVisualStyleBackColor = true;
            btnCreatureDeboli.Click += btnCreatureDeboli_Click;
            // 
            // btnMediaMagia
            // 
            btnMediaMagia.Location = new Point(300, 180);
            btnMediaMagia.Name = "btnMediaMagia";
            btnMediaMagia.Size = new Size(123, 43);
            btnMediaMagia.TabIndex = 10;
            btnMediaMagia.Text = "Media magia";
            btnMediaMagia.UseVisualStyleBackColor = true;
            btnMediaMagia.Click += btnMediaMagia_Click;
            // 
            // btnCreaturePotente
            // 
            btnCreaturePotente.Location = new Point(300, 327);
            btnCreaturePotente.Name = "btnCreaturePotente";
            btnCreaturePotente.Size = new Size(123, 43);
            btnCreaturePotente.TabIndex = 11;
            btnCreaturePotente.Text = "Creatura potente";
            btnCreaturePotente.UseVisualStyleBackColor = true;
            btnCreaturePotente.Click += btnCreaturaPotente_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreaturePotente);
            Controls.Add(btnMediaMagia);
            Controls.Add(btnCreatureDeboli);
            Controls.Add(btnFiltraRazza);
            Controls.Add(btnScaccia);
            Controls.Add(btnEvoca);
            Controls.Add(listBoxCreature);
            Controls.Add(comboMagia);
            Controls.Add(comboRazza);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtNome;
        private Label label1;
        private ComboBox comboRazza;
        private ComboBox comboMagia;
        private ListBox listBoxCreature;
        private Button btnEvoca;
        private Button btnScaccia;
        private Button btnFiltraRazza;
        private Button btnCreatureDeboli;
        private Button btnMediaMagia;
        private Button btnCreaturePotente;
    }
}
