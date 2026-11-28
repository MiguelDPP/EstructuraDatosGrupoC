namespace EstructuraDeDatos.Presentation
{
    partial class FrMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripMain = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            gestionDominioToolStripMenuItem = new ToolStripMenuItem();
            listaBasicaToolStripMenuItem = new ToolStripMenuItem();
            navegacionListasToolStripMenuItem = new ToolStripMenuItem();
            pilasToolStripMenuItem = new ToolStripMenuItem();
            pilaBasicaToolStripMenuItem = new ToolStripMenuItem();
            torreDeHanoiToolStripMenuItem = new ToolStripMenuItem();
            colasToolStripMenuItem = new ToolStripMenuItem();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.ImageScalingSize = new Size(20, 20);
            menuStripMain.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, gestionDominioToolStripMenuItem, pilasToolStripMenuItem, colasToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Padding = new Padding(7, 3, 0, 3);
            menuStripMain.Size = new Size(914, 30);
            menuStripMain.TabIndex = 0;
            menuStripMain.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // gestionDominioToolStripMenuItem
            // 
            gestionDominioToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listaBasicaToolStripMenuItem, navegacionListasToolStripMenuItem });
            gestionDominioToolStripMenuItem.Name = "gestionDominioToolStripMenuItem";
            gestionDominioToolStripMenuItem.Size = new Size(59, 24);
            gestionDominioToolStripMenuItem.Text = "Listas";
            // 
            // listaBasicaToolStripMenuItem
            // 
            listaBasicaToolStripMenuItem.Name = "listaBasicaToolStripMenuItem";
            listaBasicaToolStripMenuItem.Size = new Size(211, 26);
            listaBasicaToolStripMenuItem.Text = "Lista Basica";
            listaBasicaToolStripMenuItem.Click += listaBasicaToolStripMenuItem_Click;
            // 
            // navegacionListasToolStripMenuItem
            // 
            navegacionListasToolStripMenuItem.Name = "navegacionListasToolStripMenuItem";
            navegacionListasToolStripMenuItem.Size = new Size(211, 26);
            navegacionListasToolStripMenuItem.Text = "Navegacion Listas";
            navegacionListasToolStripMenuItem.Click += navegacionListasToolStripMenuItem_Click;
            // 
            // pilasToolStripMenuItem
            // 
            pilasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pilaBasicaToolStripMenuItem, torreDeHanoiToolStripMenuItem });
            pilasToolStripMenuItem.Name = "pilasToolStripMenuItem";
            pilasToolStripMenuItem.Size = new Size(53, 24);
            pilasToolStripMenuItem.Text = "Pilas";
            // 
            // pilaBasicaToolStripMenuItem
            // 
            pilaBasicaToolStripMenuItem.Name = "pilaBasicaToolStripMenuItem";
            pilaBasicaToolStripMenuItem.Size = new Size(191, 26);
            pilaBasicaToolStripMenuItem.Text = "Pila Basica";
            pilaBasicaToolStripMenuItem.Click += pilaBasicaToolStripMenuItem_Click;
            // 
            // torreDeHanoiToolStripMenuItem
            // 
            torreDeHanoiToolStripMenuItem.Name = "torreDeHanoiToolStripMenuItem";
            torreDeHanoiToolStripMenuItem.Size = new Size(191, 26);
            torreDeHanoiToolStripMenuItem.Text = "Torre de Hanoi";
            torreDeHanoiToolStripMenuItem.Click += torreDeHanoiToolStripMenuItem_Click;
            // 
            // colasToolStripMenuItem
            // 
            colasToolStripMenuItem.Name = "colasToolStripMenuItem";
            colasToolStripMenuItem.Size = new Size(59, 24);
            colasToolStripMenuItem.Text = "Colas";
            colasToolStripMenuItem.Click += colasToolStripMenuItem_Click;
            // 
            // FrMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(menuStripMain);
            IsMdiContainer = true;
            MainMenuStrip = menuStripMain;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrMain";
            Text = "FrMain";
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem gestionDominioToolStripMenuItem;
        private ToolStripMenuItem navegacionListasToolStripMenuItem;
        private ToolStripMenuItem pilasToolStripMenuItem;
        private ToolStripMenuItem colasToolStripMenuItem;
        private ToolStripMenuItem listaBasicaToolStripMenuItem;
        private ToolStripMenuItem pilaBasicaToolStripMenuItem;
        private ToolStripMenuItem torreDeHanoiToolStripMenuItem;
    }
}