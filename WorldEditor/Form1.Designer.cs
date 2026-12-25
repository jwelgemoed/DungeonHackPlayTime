namespace WorldEditor
{
    partial class WorldEditor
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WorldEditor));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("", 0);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("", 1);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("", 2);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem("", 3);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.imgListTerrain = new System.Windows.Forms.ImageList(this.components);
            this.pictBoxTerrainMap = new System.Windows.Forms.PictureBox();
            this.lstViewTerrainMaps = new System.Windows.Forms.ListView();
            this.btnGo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictBoxTerrainMap)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1748, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "Load File...";
            // 
            // imgListTerrain
            // 
            this.imgListTerrain.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imgListTerrain.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgListTerrain.ImageStream")));
            this.imgListTerrain.TransparentColor = System.Drawing.Color.Transparent;
            this.imgListTerrain.Images.SetKeyName(0, "1SAND2_COLOR.png");
            this.imgListTerrain.Images.SetKeyName(1, "1HCBRK2_COLOR.png");
            this.imgListTerrain.Images.SetKeyName(2, "HELL5_1_COLOR.PNG");
            this.imgListTerrain.Images.SetKeyName(3, "MWALL4_1_COLOR.PNG");
            // 
            // pictBoxTerrainMap
            // 
            this.pictBoxTerrainMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictBoxTerrainMap.Location = new System.Drawing.Point(40, 843);
            this.pictBoxTerrainMap.Name = "pictBoxTerrainMap";
            this.pictBoxTerrainMap.Size = new System.Drawing.Size(411, 268);
            this.pictBoxTerrainMap.TabIndex = 2;
            this.pictBoxTerrainMap.TabStop = false;
            // 
            // lstViewTerrainMaps
            // 
            this.lstViewTerrainMaps.HideSelection = false;
            this.lstViewTerrainMaps.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4});
            this.lstViewTerrainMaps.LargeImageList = this.imgListTerrain;
            this.lstViewTerrainMaps.Location = new System.Drawing.Point(40, 27);
            this.lstViewTerrainMaps.Name = "lstViewTerrainMaps";
            this.lstViewTerrainMaps.Size = new System.Drawing.Size(1634, 350);
            this.lstViewTerrainMaps.SmallImageList = this.imgListTerrain;
            this.lstViewTerrainMaps.StateImageList = this.imgListTerrain;
            this.lstViewTerrainMaps.TabIndex = 3;
            this.lstViewTerrainMaps.UseCompatibleStateImageBehavior = false;
            this.lstViewTerrainMaps.SelectedIndexChanged += new System.EventHandler(this.lstViewTerrainMaps_SelectedIndexChanged);
            // 
            // btnGo
            // 
            this.btnGo.Location = new System.Drawing.Point(653, 575);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(496, 339);
            this.btnGo.TabIndex = 4;
            this.btnGo.Text = "GO!";
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // WorldEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1748, 1144);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.lstViewTerrainMaps);
            this.Controls.Add(this.pictBoxTerrainMap);
            this.Controls.Add(this.menuStrip1);
            this.Name = "WorldEditor";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictBoxTerrainMap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ImageList imgListTerrain;
        private System.Windows.Forms.PictureBox pictBoxTerrainMap;
        private System.Windows.Forms.ListView lstViewTerrainMaps;
        private System.Windows.Forms.Button btnGo;
    }
}