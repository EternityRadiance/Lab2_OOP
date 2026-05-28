namespace Lab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabWeapons = new System.Windows.Forms.TabPage();
            this.dgvWeapons = new System.Windows.Forms.DataGridView();
            this.panelWeapons = new System.Windows.Forms.FlowLayoutPanel();
            this.txtWeaponName = new System.Windows.Forms.TextBox();
            this.txtWeaponType = new System.Windows.Forms.TextBox();
            this.nudWeaponDamage = new System.Windows.Forms.NumericUpDown();
            this.nudWeaponPrice = new System.Windows.Forms.NumericUpDown();
            this.btnWeaponAdd = new System.Windows.Forms.Button();
            this.btnWeaponUpdate = new System.Windows.Forms.Button();
            this.btnWeaponDelete = new System.Windows.Forms.Button();
            this.btnRefreshWeapon = new System.Windows.Forms.Button();
            this.btnEquipWeapon = new System.Windows.Forms.Button();
            this.btnBuyWeapon = new System.Windows.Forms.Button();
            this.btnSellWeapon = new System.Windows.Forms.Button();
            
            this.tabArmors = new System.Windows.Forms.TabPage();
            this.dgvArmors = new System.Windows.Forms.DataGridView();
            this.panelArmors = new System.Windows.Forms.FlowLayoutPanel();
            this.txtArmorName = new System.Windows.Forms.TextBox();
            this.txtArmorType = new System.Windows.Forms.TextBox();
            this.nudArmorProtection = new System.Windows.Forms.NumericUpDown();
            this.nudArmorPrice = new System.Windows.Forms.NumericUpDown();
            this.btnArmorAdd = new System.Windows.Forms.Button();
            this.btnArmorUpdate = new System.Windows.Forms.Button();
            this.btnArmorDelete = new System.Windows.Forms.Button();
            this.btnRefreshArmor = new System.Windows.Forms.Button();
            this.btnEquipArmor = new System.Windows.Forms.Button();
            this.btnBuyArmor = new System.Windows.Forms.Button();
            this.btnSellArmor = new System.Windows.Forms.Button();
            
            this.tabRifles = new System.Windows.Forms.TabPage();
            this.dgvRifles = new System.Windows.Forms.DataGridView();
            this.panelRifles = new System.Windows.Forms.FlowLayoutPanel();
            this.txtRifleName = new System.Windows.Forms.TextBox();
            this.txtRifleType = new System.Windows.Forms.TextBox();
            this.nudRifleMaxAmmo = new System.Windows.Forms.NumericUpDown();
            this.nudRiflePrice = new System.Windows.Forms.NumericUpDown();
            this.btnRifleAdd = new System.Windows.Forms.Button();
            this.btnRifleUpdate = new System.Windows.Forms.Button();
            this.btnRifleDelete = new System.Windows.Forms.Button();
            this.btnRefreshRifle = new System.Windows.Forms.Button();
            this.btnRifleShoot = new System.Windows.Forms.Button();
            this.btnRifleReload = new System.Windows.Forms.Button();
            this.btnEquipRifle = new System.Windows.Forms.Button();
            this.btnBuyRifle = new System.Windows.Forms.Button();
            this.btnSellRifle = new System.Windows.Forms.Button();
            
            this.tabMagics = new System.Windows.Forms.TabPage();
            this.splitContainerMagics = new System.Windows.Forms.SplitContainer();
            this.dgvMagics = new System.Windows.Forms.DataGridView();
            this.dgvSpells = new System.Windows.Forms.DataGridView();
            this.panelMagics = new System.Windows.Forms.FlowLayoutPanel();
            this.txtMagicName = new System.Windows.Forms.TextBox();
            this.nudMagicMana = new System.Windows.Forms.NumericUpDown();
            this.nudMagicPrice = new System.Windows.Forms.NumericUpDown();
            this.txtSpellName = new System.Windows.Forms.TextBox();
            this.btnMagicAdd = new System.Windows.Forms.Button();
            this.btnMagicUpdate = new System.Windows.Forms.Button();
            this.btnMagicDelete = new System.Windows.Forms.Button();
            this.btnRefreshMagic = new System.Windows.Forms.Button();
            this.btnLearnSpell = new System.Windows.Forms.Button();
            this.btnDeleteSpell = new System.Windows.Forms.Button();
            this.btnCastSpell = new System.Windows.Forms.Button();
            this.btnEquipMagic = new System.Windows.Forms.Button();
            this.btnBuyMagic = new System.Windows.Forms.Button();
            this.btnSellMagic = new System.Windows.Forms.Button();
            
            this.tabControl.SuspendLayout();
            this.tabWeapons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeapons)).BeginInit();
            this.panelWeapons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeaponDamage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeaponPrice)).BeginInit();
            this.tabArmors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArmors)).BeginInit();
            this.panelArmors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudArmorProtection)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudArmorPrice)).BeginInit();
            this.tabRifles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRifles)).BeginInit();
            this.panelRifles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRifleMaxAmmo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRiflePrice)).BeginInit();
            this.tabMagics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMagics)).BeginInit();
            this.splitContainerMagics.Panel1.SuspendLayout();
            this.splitContainerMagics.Panel2.SuspendLayout();
            this.splitContainerMagics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMagics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpells)).BeginInit();
            this.panelMagics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMagicMana)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMagicPrice)).BeginInit();
            this.SuspendLayout();
            
            // tabControl
            this.tabControl.Controls.Add(this.tabWeapons);
            this.tabControl.Controls.Add(this.tabArmors);
            this.tabControl.Controls.Add(this.tabRifles);
            this.tabControl.Controls.Add(this.tabMagics);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 800);
            this.tabControl.TabIndex = 0;
            
            // tabWeapons
            this.tabWeapons.Controls.Add(this.dgvWeapons);
            this.tabWeapons.Controls.Add(this.panelWeapons);
            this.tabWeapons.Location = new System.Drawing.Point(4, 24);
            this.tabWeapons.Name = "tabWeapons";
            this.tabWeapons.Padding = new System.Windows.Forms.Padding(3);
            this.tabWeapons.Size = new System.Drawing.Size(1192, 772);
            this.tabWeapons.TabIndex = 0;
            this.tabWeapons.Text = "Оружие";
            this.tabWeapons.UseVisualStyleBackColor = true;
            
            // dgvWeapons
            this.dgvWeapons.AllowUserToAddRows = false;
            this.dgvWeapons.AllowUserToDeleteRows = false;
            this.dgvWeapons.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWeapons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWeapons.Location = new System.Drawing.Point(3, 3);
            this.dgvWeapons.MultiSelect = false;
            this.dgvWeapons.Name = "dgvWeapons";
            this.dgvWeapons.ReadOnly = true;
            this.dgvWeapons.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWeapons.Size = new System.Drawing.Size(1186, 730);
            this.dgvWeapons.TabIndex = 0;
            
            // panelWeapons
            this.panelWeapons.AutoSize = true;
            this.panelWeapons.Controls.Add(this.txtWeaponName);
            this.panelWeapons.Controls.Add(this.txtWeaponType);
            this.panelWeapons.Controls.Add(this.nudWeaponDamage);
            this.panelWeapons.Controls.Add(this.nudWeaponPrice);
            this.panelWeapons.Controls.Add(this.btnWeaponAdd);
            this.panelWeapons.Controls.Add(this.btnWeaponUpdate);
            this.panelWeapons.Controls.Add(this.btnWeaponDelete);
            this.panelWeapons.Controls.Add(this.btnRefreshWeapon);
            this.panelWeapons.Controls.Add(this.btnEquipWeapon);
            this.panelWeapons.Controls.Add(this.btnBuyWeapon);
            this.panelWeapons.Controls.Add(this.btnSellWeapon);
            this.panelWeapons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelWeapons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelWeapons.Location = new System.Drawing.Point(3, 733);
            this.panelWeapons.Name = "panelWeapons";
            this.panelWeapons.Padding = new System.Windows.Forms.Padding(5);
            this.panelWeapons.Size = new System.Drawing.Size(1186, 36);
            this.panelWeapons.TabIndex = 1;
            this.panelWeapons.WrapContents = true;
            
            // txtWeaponName
            this.txtWeaponName.Location = new System.Drawing.Point(8, 8);
            this.txtWeaponName.Name = "txtWeaponName";
            this.txtWeaponName.PlaceholderText = "Название";
            this.txtWeaponName.Size = new System.Drawing.Size(120, 23);
            this.txtWeaponName.TabIndex = 0;
            
            // txtWeaponType
            this.txtWeaponType.Location = new System.Drawing.Point(134, 8);
            this.txtWeaponType.Name = "txtWeaponType";
            this.txtWeaponType.PlaceholderText = "Тип";
            this.txtWeaponType.Size = new System.Drawing.Size(100, 23);
            this.txtWeaponType.TabIndex = 1;
            
            // nudWeaponDamage
            this.nudWeaponDamage.Location = new System.Drawing.Point(240, 8);
            this.nudWeaponDamage.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudWeaponDamage.Name = "nudWeaponDamage";
            this.nudWeaponDamage.Size = new System.Drawing.Size(80, 23);
            this.nudWeaponDamage.TabIndex = 2;
            
            // nudWeaponPrice
            this.nudWeaponPrice.Location = new System.Drawing.Point(326, 8);
            this.nudWeaponPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudWeaponPrice.Name = "nudWeaponPrice";
            this.nudWeaponPrice.Size = new System.Drawing.Size(80, 23);
            this.nudWeaponPrice.TabIndex = 3;
            
            // Buttons for Weapons
            this.btnWeaponAdd.Location = new System.Drawing.Point(412, 8);
            this.btnWeaponAdd.Name = "btnWeaponAdd";
            this.btnWeaponAdd.Size = new System.Drawing.Size(75, 23);
            this.btnWeaponAdd.TabIndex = 4;
            this.btnWeaponAdd.Text = "Добавить";
            this.btnWeaponAdd.UseVisualStyleBackColor = true;
            
            this.btnWeaponUpdate.Location = new System.Drawing.Point(493, 8);
            this.btnWeaponUpdate.Name = "btnWeaponUpdate";
            this.btnWeaponUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnWeaponUpdate.TabIndex = 5;
            this.btnWeaponUpdate.Text = "Изменить";
            this.btnWeaponUpdate.UseVisualStyleBackColor = true;
            
            this.btnWeaponDelete.Location = new System.Drawing.Point(574, 8);
            this.btnWeaponDelete.Name = "btnWeaponDelete";
            this.btnWeaponDelete.Size = new System.Drawing.Size(75, 23);
            this.btnWeaponDelete.TabIndex = 6;
            this.btnWeaponDelete.Text = "Удалить";
            this.btnWeaponDelete.UseVisualStyleBackColor = true;
            
            this.btnRefreshWeapon.Location = new System.Drawing.Point(655, 8);
            this.btnRefreshWeapon.Name = "btnRefreshWeapon";
            this.btnRefreshWeapon.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshWeapon.TabIndex = 7;
            this.btnRefreshWeapon.Text = "Обновить";
            this.btnRefreshWeapon.UseVisualStyleBackColor = true;
            
            this.btnEquipWeapon.Location = new System.Drawing.Point(736, 8);
            this.btnEquipWeapon.Name = "btnEquipWeapon";
            this.btnEquipWeapon.Size = new System.Drawing.Size(85, 23);
            this.btnEquipWeapon.TabIndex = 8;
            this.btnEquipWeapon.Text = "Экипировать";
            this.btnEquipWeapon.UseVisualStyleBackColor = true;
            
            this.btnBuyWeapon.Location = new System.Drawing.Point(827, 8);
            this.btnBuyWeapon.Name = "btnBuyWeapon";
            this.btnBuyWeapon.Size = new System.Drawing.Size(75, 23);
            this.btnBuyWeapon.TabIndex = 9;
            this.btnBuyWeapon.Text = "Купить";
            this.btnBuyWeapon.UseVisualStyleBackColor = true;
            
            this.btnSellWeapon.Location = new System.Drawing.Point(908, 8);
            this.btnSellWeapon.Name = "btnSellWeapon";
            this.btnSellWeapon.Size = new System.Drawing.Size(75, 23);
            this.btnSellWeapon.TabIndex = 10;
            this.btnSellWeapon.Text = "Продать";
            this.btnSellWeapon.UseVisualStyleBackColor = true;
            
            // tabArmors
            this.tabArmors.Controls.Add(this.dgvArmors);
            this.tabArmors.Controls.Add(this.panelArmors);
            this.tabArmors.Location = new System.Drawing.Point(4, 24);
            this.tabArmors.Name = "tabArmors";
            this.tabArmors.Padding = new System.Windows.Forms.Padding(3);
            this.tabArmors.Size = new System.Drawing.Size(1192, 772);
            this.tabArmors.TabIndex = 1;
            this.tabArmors.Text = "Броня";
            this.tabArmors.UseVisualStyleBackColor = true;
            
            // dgvArmors
            this.dgvArmors.AllowUserToAddRows = false;
            this.dgvArmors.AllowUserToDeleteRows = false;
            this.dgvArmors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArmors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvArmors.Location = new System.Drawing.Point(3, 3);
            this.dgvArmors.MultiSelect = false;
            this.dgvArmors.Name = "dgvArmors";
            this.dgvArmors.ReadOnly = true;
            this.dgvArmors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArmors.Size = new System.Drawing.Size(1186, 730);
            this.dgvArmors.TabIndex = 0;
            
            // panelArmors
            this.panelArmors.AutoSize = true;
            this.panelArmors.Controls.Add(this.txtArmorName);
            this.panelArmors.Controls.Add(this.txtArmorType);
            this.panelArmors.Controls.Add(this.nudArmorProtection);
            this.panelArmors.Controls.Add(this.nudArmorPrice);
            this.panelArmors.Controls.Add(this.btnArmorAdd);
            this.panelArmors.Controls.Add(this.btnArmorUpdate);
            this.panelArmors.Controls.Add(this.btnArmorDelete);
            this.panelArmors.Controls.Add(this.btnRefreshArmor);
            this.panelArmors.Controls.Add(this.btnEquipArmor);
            this.panelArmors.Controls.Add(this.btnBuyArmor);
            this.panelArmors.Controls.Add(this.btnSellArmor);
            this.panelArmors.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelArmors.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelArmors.Location = new System.Drawing.Point(3, 733);
            this.panelArmors.Name = "panelArmors";
            this.panelArmors.Padding = new System.Windows.Forms.Padding(5);
            this.panelArmors.Size = new System.Drawing.Size(1186, 36);
            this.panelArmors.TabIndex = 1;
            this.panelArmors.WrapContents = true;
            
            // Armor controls
            this.txtArmorName.Location = new System.Drawing.Point(8, 8);
            this.txtArmorName.Name = "txtArmorName";
            this.txtArmorName.PlaceholderText = "Название";
            this.txtArmorName.Size = new System.Drawing.Size(120, 23);
            this.txtArmorName.TabIndex = 0;
            
            this.txtArmorType.Location = new System.Drawing.Point(134, 8);
            this.txtArmorType.Name = "txtArmorType";
            this.txtArmorType.PlaceholderText = "Тип";
            this.txtArmorType.Size = new System.Drawing.Size(100, 23);
            this.txtArmorType.TabIndex = 1;
            
            this.nudArmorProtection.Location = new System.Drawing.Point(240, 8);
            this.nudArmorProtection.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudArmorProtection.Name = "nudArmorProtection";
            this.nudArmorProtection.Size = new System.Drawing.Size(80, 23);
            this.nudArmorProtection.TabIndex = 2;
            
            this.nudArmorPrice.Location = new System.Drawing.Point(326, 8);
            this.nudArmorPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudArmorPrice.Name = "nudArmorPrice";
            this.nudArmorPrice.Size = new System.Drawing.Size(80, 23);
            this.nudArmorPrice.TabIndex = 3;
            
            this.btnArmorAdd.Location = new System.Drawing.Point(412, 8);
            this.btnArmorAdd.Name = "btnArmorAdd";
            this.btnArmorAdd.Size = new System.Drawing.Size(75, 23);
            this.btnArmorAdd.TabIndex = 4;
            this.btnArmorAdd.Text = "Добавить";
            this.btnArmorAdd.UseVisualStyleBackColor = true;
            
            this.btnArmorUpdate.Location = new System.Drawing.Point(493, 8);
            this.btnArmorUpdate.Name = "btnArmorUpdate";
            this.btnArmorUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnArmorUpdate.TabIndex = 5;
            this.btnArmorUpdate.Text = "Изменить";
            this.btnArmorUpdate.UseVisualStyleBackColor = true;
            
            this.btnArmorDelete.Location = new System.Drawing.Point(574, 8);
            this.btnArmorDelete.Name = "btnArmorDelete";
            this.btnArmorDelete.Size = new System.Drawing.Size(75, 23);
            this.btnArmorDelete.TabIndex = 6;
            this.btnArmorDelete.Text = "Удалить";
            this.btnArmorDelete.UseVisualStyleBackColor = true;
            
            this.btnRefreshArmor.Location = new System.Drawing.Point(655, 8);
            this.btnRefreshArmor.Name = "btnRefreshArmor";
            this.btnRefreshArmor.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshArmor.TabIndex = 7;
            this.btnRefreshArmor.Text = "Обновить";
            this.btnRefreshArmor.UseVisualStyleBackColor = true;
            
            this.btnEquipArmor.Location = new System.Drawing.Point(736, 8);
            this.btnEquipArmor.Name = "btnEquipArmor";
            this.btnEquipArmor.Size = new System.Drawing.Size(85, 23);
            this.btnEquipArmor.TabIndex = 8;
            this.btnEquipArmor.Text = "Экипировать";
            this.btnEquipArmor.UseVisualStyleBackColor = true;
            
            this.btnBuyArmor.Location = new System.Drawing.Point(827, 8);
            this.btnBuyArmor.Name = "btnBuyArmor";
            this.btnBuyArmor.Size = new System.Drawing.Size(75, 23);
            this.btnBuyArmor.TabIndex = 9;
            this.btnBuyArmor.Text = "Купить";
            this.btnBuyArmor.UseVisualStyleBackColor = true;
            
            this.btnSellArmor.Location = new System.Drawing.Point(908, 8);
            this.btnSellArmor.Name = "btnSellArmor";
            this.btnSellArmor.Size = new System.Drawing.Size(75, 23);
            this.btnSellArmor.TabIndex = 10;
            this.btnSellArmor.Text = "Продать";
            this.btnSellArmor.UseVisualStyleBackColor = true;
            
            // tabRifles
            this.tabRifles.Controls.Add(this.dgvRifles);
            this.tabRifles.Controls.Add(this.panelRifles);
            this.tabRifles.Location = new System.Drawing.Point(4, 24);
            this.tabRifles.Name = "tabRifles";
            this.tabRifles.Padding = new System.Windows.Forms.Padding(3);
            this.tabRifles.Size = new System.Drawing.Size(1192, 772);
            this.tabRifles.TabIndex = 2;
            this.tabRifles.Text = "Винтовки";
            this.tabRifles.UseVisualStyleBackColor = true;
            
            // dgvRifles
            this.dgvRifles.AllowUserToAddRows = false;
            this.dgvRifles.AllowUserToDeleteRows = false;
            this.dgvRifles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRifles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRifles.Location = new System.Drawing.Point(3, 3);
            this.dgvRifles.MultiSelect = false;
            this.dgvRifles.Name = "dgvRifles";
            this.dgvRifles.ReadOnly = true;
            this.dgvRifles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRifles.Size = new System.Drawing.Size(1186, 730);
            this.dgvRifles.TabIndex = 0;
            
            // panelRifles
            this.panelRifles.AutoSize = true;
            this.panelRifles.Controls.Add(this.txtRifleName);
            this.panelRifles.Controls.Add(this.txtRifleType);
            this.panelRifles.Controls.Add(this.nudRifleMaxAmmo);
            this.panelRifles.Controls.Add(this.nudRiflePrice);
            this.panelRifles.Controls.Add(this.btnRifleAdd);
            this.panelRifles.Controls.Add(this.btnRifleUpdate);
            this.panelRifles.Controls.Add(this.btnRifleDelete);
            this.panelRifles.Controls.Add(this.btnRefreshRifle);
            this.panelRifles.Controls.Add(this.btnRifleShoot);
            this.panelRifles.Controls.Add(this.btnRifleReload);
            this.panelRifles.Controls.Add(this.btnEquipRifle);
            this.panelRifles.Controls.Add(this.btnBuyRifle);
            this.panelRifles.Controls.Add(this.btnSellRifle);
            this.panelRifles.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRifles.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelRifles.Location = new System.Drawing.Point(3, 733);
            this.panelRifles.Name = "panelRifles";
            this.panelRifles.Padding = new System.Windows.Forms.Padding(5);
            this.panelRifles.Size = new System.Drawing.Size(1186, 36);
            this.panelRifles.TabIndex = 1;
            this.panelRifles.WrapContents = true;
            
            // Rifle controls
            this.txtRifleName.Location = new System.Drawing.Point(8, 8);
            this.txtRifleName.Name = "txtRifleName";
            this.txtRifleName.PlaceholderText = "Название";
            this.txtRifleName.Size = new System.Drawing.Size(120, 23);
            this.txtRifleName.TabIndex = 0;
            
            this.txtRifleType.Location = new System.Drawing.Point(134, 8);
            this.txtRifleType.Name = "txtRifleType";
            this.txtRifleType.PlaceholderText = "Тип";
            this.txtRifleType.Size = new System.Drawing.Size(100, 23);
            this.txtRifleType.TabIndex = 1;
            
            this.nudRifleMaxAmmo.Location = new System.Drawing.Point(240, 8);
            this.nudRifleMaxAmmo.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudRifleMaxAmmo.Name = "nudRifleMaxAmmo";
            this.nudRifleMaxAmmo.Size = new System.Drawing.Size(80, 23);
            this.nudRifleMaxAmmo.TabIndex = 2;
            
            this.nudRiflePrice.Location = new System.Drawing.Point(326, 8);
            this.nudRiflePrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudRiflePrice.Name = "nudRiflePrice";
            this.nudRiflePrice.Size = new System.Drawing.Size(80, 23);
            this.nudRiflePrice.TabIndex = 3;
            
            this.btnRifleAdd.Location = new System.Drawing.Point(412, 8);
            this.btnRifleAdd.Name = "btnRifleAdd";
            this.btnRifleAdd.Size = new System.Drawing.Size(75, 23);
            this.btnRifleAdd.TabIndex = 4;
            this.btnRifleAdd.Text = "Добавить";
            this.btnRifleAdd.UseVisualStyleBackColor = true;
            
            this.btnRifleUpdate.Location = new System.Drawing.Point(493, 8);
            this.btnRifleUpdate.Name = "btnRifleUpdate";
            this.btnRifleUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnRifleUpdate.TabIndex = 5;
            this.btnRifleUpdate.Text = "Изменить";
            this.btnRifleUpdate.UseVisualStyleBackColor = true;
            
            this.btnRifleDelete.Location = new System.Drawing.Point(574, 8);
            this.btnRifleDelete.Name = "btnRifleDelete";
            this.btnRifleDelete.Size = new System.Drawing.Size(75, 23);
            this.btnRifleDelete.TabIndex = 6;
            this.btnRifleDelete.Text = "Удалить";
            this.btnRifleDelete.UseVisualStyleBackColor = true;
            
            this.btnRefreshRifle.Location = new System.Drawing.Point(655, 8);
            this.btnRefreshRifle.Name = "btnRefreshRifle";
            this.btnRefreshRifle.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshRifle.TabIndex = 7;
            this.btnRefreshRifle.Text = "Обновить";
            this.btnRefreshRifle.UseVisualStyleBackColor = true;
            
            this.btnRifleShoot.Location = new System.Drawing.Point(736, 8);
            this.btnRifleShoot.Name = "btnRifleShoot";
            this.btnRifleShoot.Size = new System.Drawing.Size(75, 23);
            this.btnRifleShoot.TabIndex = 8;
            this.btnRifleShoot.Text = "Выстрел";
            this.btnRifleShoot.UseVisualStyleBackColor = true;
            
            this.btnRifleReload.Location = new System.Drawing.Point(817, 8);
            this.btnRifleReload.Name = "btnRifleReload";
            this.btnRifleReload.Size = new System.Drawing.Size(90, 23);
            this.btnRifleReload.TabIndex = 9;
            this.btnRifleReload.Text = "Перезарядить";
            this.btnRifleReload.UseVisualStyleBackColor = true;
            
            this.btnEquipRifle.Location = new System.Drawing.Point(913, 8);
            this.btnEquipRifle.Name = "btnEquipRifle";
            this.btnEquipRifle.Size = new System.Drawing.Size(85, 23);
            this.btnEquipRifle.TabIndex = 10;
            this.btnEquipRifle.Text = "Экипировать";
            this.btnEquipRifle.UseVisualStyleBackColor = true;
            
            this.btnBuyRifle.Location = new System.Drawing.Point(1004, 8);
            this.btnBuyRifle.Name = "btnBuyRifle";
            this.btnBuyRifle.Size = new System.Drawing.Size(75, 23);
            this.btnBuyRifle.TabIndex = 11;
            this.btnBuyRifle.Text = "Купить";
            this.btnBuyRifle.UseVisualStyleBackColor = true;
            
            this.btnSellRifle.Location = new System.Drawing.Point(1085, 8);
            this.btnSellRifle.Name = "btnSellRifle";
            this.btnSellRifle.Size = new System.Drawing.Size(75, 23);
            this.btnSellRifle.TabIndex = 12;
            this.btnSellRifle.Text = "Продать";
            this.btnSellRifle.UseVisualStyleBackColor = true;
            
            // tabMagics
            this.tabMagics.Controls.Add(this.splitContainerMagics);
            this.tabMagics.Controls.Add(this.panelMagics);
            this.tabMagics.Location = new System.Drawing.Point(4, 24);
            this.tabMagics.Name = "tabMagics";
            this.tabMagics.Padding = new System.Windows.Forms.Padding(3);
            this.tabMagics.Size = new System.Drawing.Size(1192, 772);
            this.tabMagics.TabIndex = 3;
            this.tabMagics.Text = "Магия";
            this.tabMagics.UseVisualStyleBackColor = true;
            
            // splitContainerMagics
            this.splitContainerMagics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMagics.Location = new System.Drawing.Point(3, 3);
            this.splitContainerMagics.Name = "splitContainerMagics";
            this.splitContainerMagics.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainerMagics.Size = new System.Drawing.Size(1186, 730);
            this.splitContainerMagics.SplitterDistance = 400;
            this.splitContainerMagics.TabIndex = 0;
            
            // splitContainerMagics.Panel1
            this.splitContainerMagics.Panel1.Controls.Add(this.dgvMagics);
            
            // splitContainerMagics.Panel2
            this.splitContainerMagics.Panel2.Controls.Add(this.dgvSpells);
            
            // dgvMagics
            this.dgvMagics.AllowUserToAddRows = false;
            this.dgvMagics.AllowUserToDeleteRows = false;
            this.dgvMagics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMagics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMagics.Location = new System.Drawing.Point(0, 0);
            this.dgvMagics.MultiSelect = false;
            this.dgvMagics.Name = "dgvMagics";
            this.dgvMagics.ReadOnly = true;
            this.dgvMagics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMagics.Size = new System.Drawing.Size(1186, 400);
            this.dgvMagics.TabIndex = 0;
            
            // dgvSpells
            this.dgvSpells.AllowUserToAddRows = false;
            this.dgvSpells.AllowUserToDeleteRows = false;
            this.dgvSpells.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpells.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSpells.Location = new System.Drawing.Point(0, 0);
            this.dgvSpells.MultiSelect = false;
            this.dgvSpells.Name = "dgvSpells";
            this.dgvSpells.ReadOnly = true;
            this.dgvSpells.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpells.Size = new System.Drawing.Size(1186, 326);
            this.dgvSpells.TabIndex = 0;
            
            // panelMagics
            this.panelMagics.AutoSize = true;
            this.panelMagics.Controls.Add(this.txtMagicName);
            this.panelMagics.Controls.Add(this.nudMagicMana);
            this.panelMagics.Controls.Add(this.nudMagicPrice);
            this.panelMagics.Controls.Add(this.txtSpellName);
            this.panelMagics.Controls.Add(this.btnMagicAdd);
            this.panelMagics.Controls.Add(this.btnMagicUpdate);
            this.panelMagics.Controls.Add(this.btnMagicDelete);
            this.panelMagics.Controls.Add(this.btnRefreshMagic);
            this.panelMagics.Controls.Add(this.btnLearnSpell);
            this.panelMagics.Controls.Add(this.btnDeleteSpell);
            this.panelMagics.Controls.Add(this.btnCastSpell);
            this.panelMagics.Controls.Add(this.btnEquipMagic);
            this.panelMagics.Controls.Add(this.btnBuyMagic);
            this.panelMagics.Controls.Add(this.btnSellMagic);
            this.panelMagics.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelMagics.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.panelMagics.Location = new System.Drawing.Point(3, 733);
            this.panelMagics.Name = "panelMagics";
            this.panelMagics.Padding = new System.Windows.Forms.Padding(5);
            this.panelMagics.Size = new System.Drawing.Size(1186, 36);
            this.panelMagics.TabIndex = 1;
            this.panelMagics.WrapContents = true;
            
            // Magic controls
            this.txtMagicName.Location = new System.Drawing.Point(8, 8);
            this.txtMagicName.Name = "txtMagicName";
            this.txtMagicName.PlaceholderText = "Название";
            this.txtMagicName.Size = new System.Drawing.Size(120, 23);
            this.txtMagicName.TabIndex = 0;
            
            this.nudMagicMana.Location = new System.Drawing.Point(134, 8);
            this.nudMagicMana.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudMagicMana.Name = "nudMagicMana";
            this.nudMagicMana.Size = new System.Drawing.Size(80, 23);
            this.nudMagicMana.TabIndex = 1;
            
            this.nudMagicPrice.Location = new System.Drawing.Point(220, 8);
            this.nudMagicPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudMagicPrice.Name = "nudMagicPrice";
            this.nudMagicPrice.Size = new System.Drawing.Size(80, 23);
            this.nudMagicPrice.TabIndex = 2;
            
            this.txtSpellName.Location = new System.Drawing.Point(306, 8);
            this.txtSpellName.Name = "txtSpellName";
            this.txtSpellName.PlaceholderText = "Название заклинания";
            this.txtSpellName.Size = new System.Drawing.Size(150, 23);
            this.txtSpellName.TabIndex = 3;
            
            this.btnMagicAdd.Location = new System.Drawing.Point(462, 8);
            this.btnMagicAdd.Name = "btnMagicAdd";
            this.btnMagicAdd.Size = new System.Drawing.Size(75, 23);
            this.btnMagicAdd.TabIndex = 4;
            this.btnMagicAdd.Text = "Добавить";
            this.btnMagicAdd.UseVisualStyleBackColor = true;
            
            this.btnMagicUpdate.Location = new System.Drawing.Point(543, 8);
            this.btnMagicUpdate.Name = "btnMagicUpdate";
            this.btnMagicUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnMagicUpdate.TabIndex = 5;
            this.btnMagicUpdate.Text = "Изменить";
            this.btnMagicUpdate.UseVisualStyleBackColor = true;
            
            this.btnMagicDelete.Location = new System.Drawing.Point(624, 8);
            this.btnMagicDelete.Name = "btnMagicDelete";
            this.btnMagicDelete.Size = new System.Drawing.Size(75, 23);
            this.btnMagicDelete.TabIndex = 6;
            this.btnMagicDelete.Text = "Удалить";
            this.btnMagicDelete.UseVisualStyleBackColor = true;
            
            this.btnRefreshMagic.Location = new System.Drawing.Point(705, 8);
            this.btnRefreshMagic.Name = "btnRefreshMagic";
            this.btnRefreshMagic.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshMagic.TabIndex = 7;
            this.btnRefreshMagic.Text = "Обновить";
            this.btnRefreshMagic.UseVisualStyleBackColor = true;
            
            this.btnLearnSpell.Location = new System.Drawing.Point(786, 8);
            this.btnLearnSpell.Name = "btnLearnSpell";
            this.btnLearnSpell.Size = new System.Drawing.Size(120, 23);
            this.btnLearnSpell.TabIndex = 8;
            this.btnLearnSpell.Text = "Изучить заклинание";
            this.btnLearnSpell.UseVisualStyleBackColor = true;
            
            this.btnDeleteSpell.Location = new System.Drawing.Point(912, 8);
            this.btnDeleteSpell.Name = "btnDeleteSpell";
            this.btnDeleteSpell.Size = new System.Drawing.Size(120, 23);
            this.btnDeleteSpell.TabIndex = 9;
            this.btnDeleteSpell.Text = "Удалить заклинание";
            this.btnDeleteSpell.UseVisualStyleBackColor = true;
            
            this.btnCastSpell.Location = new System.Drawing.Point(1038, 8);
            this.btnCastSpell.Name = "btnCastSpell";
            this.btnCastSpell.Size = new System.Drawing.Size(120, 23);
            this.btnCastSpell.TabIndex = 10;
            this.btnCastSpell.Text = "Применить заклинание";
            this.btnCastSpell.UseVisualStyleBackColor = true;
            
            this.btnEquipMagic.Location = new System.Drawing.Point(1164, 8);
            this.btnEquipMagic.Name = "btnEquipMagic";
            this.btnEquipMagic.Size = new System.Drawing.Size(85, 23);
            this.btnEquipMagic.TabIndex = 11;
            this.btnEquipMagic.Text = "Экипировать";
            this.btnEquipMagic.UseVisualStyleBackColor = true;
            
            this.btnBuyMagic.Location = new System.Drawing.Point(1255, 8);
            this.btnBuyMagic.Name = "btnBuyMagic";
            this.btnBuyMagic.Size = new System.Drawing.Size(75, 23);
            this.btnBuyMagic.TabIndex = 12;
            this.btnBuyMagic.Text = "Купить";
            this.btnBuyMagic.UseVisualStyleBackColor = true;
            
            this.btnSellMagic.Location = new System.Drawing.Point(1336, 8);
            this.btnSellMagic.Name = "btnSellMagic";
            this.btnSellMagic.Size = new System.Drawing.Size(75, 23);
            this.btnSellMagic.TabIndex = 13;
            this.btnSellMagic.Text = "Продать";
            this.btnSellMagic.UseVisualStyleBackColor = true;
            
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.tabControl);
            this.Name = "Form1";
            this.Text = "Управление снаряжением - Лабораторная работа №2";
            this.tabControl.ResumeLayout(false);
            this.tabWeapons.ResumeLayout(false);
            this.tabWeapons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeapons)).EndInit();
            this.panelWeapons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudWeaponDamage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeaponPrice)).EndInit();
            this.tabArmors.ResumeLayout(false);
            this.tabArmors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArmors)).EndInit();
            this.panelArmors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudArmorProtection)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudArmorPrice)).EndInit();
            this.tabRifles.ResumeLayout(false);
            this.tabRifles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRifles)).EndInit();
            this.panelRifles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudRifleMaxAmmo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRiflePrice)).EndInit();
            this.tabMagics.ResumeLayout(false);
            this.tabMagics.PerformLayout();
            this.splitContainerMagics.Panel1.ResumeLayout(false);
            this.splitContainerMagics.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMagics)).EndInit();
            this.splitContainerMagics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMagics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpells)).EndInit();
            this.panelMagics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudMagicMana)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMagicPrice)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabWeapons;
        private System.Windows.Forms.TabPage tabArmors;
        private System.Windows.Forms.TabPage tabRifles;
        private System.Windows.Forms.TabPage tabMagics;
        
        private System.Windows.Forms.DataGridView dgvWeapons;
        private System.Windows.Forms.DataGridView dgvArmors;
        private System.Windows.Forms.DataGridView dgvRifles;
        private System.Windows.Forms.DataGridView dgvMagics;
        private System.Windows.Forms.DataGridView dgvSpells;
        
        private System.Windows.Forms.FlowLayoutPanel panelWeapons;
        private System.Windows.Forms.FlowLayoutPanel panelArmors;
        private System.Windows.Forms.FlowLayoutPanel panelRifles;
        private System.Windows.Forms.FlowLayoutPanel panelMagics;
        
        private System.Windows.Forms.TextBox txtWeaponName;
        private System.Windows.Forms.TextBox txtWeaponType;
        private System.Windows.Forms.NumericUpDown nudWeaponDamage;
        private System.Windows.Forms.NumericUpDown nudWeaponPrice;
        private System.Windows.Forms.Button btnWeaponAdd;
        private System.Windows.Forms.Button btnWeaponUpdate;
        private System.Windows.Forms.Button btnWeaponDelete;
        private System.Windows.Forms.Button btnRefreshWeapon;
        private System.Windows.Forms.Button btnEquipWeapon;
        private System.Windows.Forms.Button btnBuyWeapon;
        private System.Windows.Forms.Button btnSellWeapon;
        
        private System.Windows.Forms.TextBox txtArmorName;
        private System.Windows.Forms.TextBox txtArmorType;
        private System.Windows.Forms.NumericUpDown nudArmorProtection;
        private System.Windows.Forms.NumericUpDown nudArmorPrice;
        private System.Windows.Forms.Button btnArmorAdd;
        private System.Windows.Forms.Button btnArmorUpdate;
        private System.Windows.Forms.Button btnArmorDelete;
        private System.Windows.Forms.Button btnRefreshArmor;
        private System.Windows.Forms.Button btnEquipArmor;
        private System.Windows.Forms.Button btnBuyArmor;
        private System.Windows.Forms.Button btnSellArmor;
        
        private System.Windows.Forms.TextBox txtRifleName;
        private System.Windows.Forms.TextBox txtRifleType;
        private System.Windows.Forms.NumericUpDown nudRifleMaxAmmo;
        private System.Windows.Forms.NumericUpDown nudRiflePrice;
        private System.Windows.Forms.Button btnRifleAdd;
        private System.Windows.Forms.Button btnRifleUpdate;
        private System.Windows.Forms.Button btnRifleDelete;
        private System.Windows.Forms.Button btnRefreshRifle;
        private System.Windows.Forms.Button btnRifleShoot;
        private System.Windows.Forms.Button btnRifleReload;
        private System.Windows.Forms.Button btnEquipRifle;
        private System.Windows.Forms.Button btnBuyRifle;
        private System.Windows.Forms.Button btnSellRifle;
        
        private System.Windows.Forms.SplitContainer splitContainerMagics;
        private System.Windows.Forms.TextBox txtMagicName;
        private System.Windows.Forms.TextBox txtSpellName;
        private System.Windows.Forms.NumericUpDown nudMagicMana;
        private System.Windows.Forms.NumericUpDown nudMagicPrice;
        private System.Windows.Forms.Button btnMagicAdd;
        private System.Windows.Forms.Button btnMagicUpdate;
        private System.Windows.Forms.Button btnMagicDelete;
        private System.Windows.Forms.Button btnRefreshMagic;
        private System.Windows.Forms.Button btnLearnSpell;
        private System.Windows.Forms.Button btnDeleteSpell;
        private System.Windows.Forms.Button btnCastSpell;
        private System.Windows.Forms.Button btnEquipMagic;
        private System.Windows.Forms.Button btnBuyMagic;
        private System.Windows.Forms.Button btnSellMagic;
    }
}