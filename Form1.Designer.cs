namespace Lab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer

        private void InitializeComponent()
        {
            tabControl = new TabControl();

            tabWeapons = new TabPage("Оружие");
            tabArmors  = new TabPage("Броня");
            tabRifles  = new TabPage("Винтовки");
            tabMagics  = new TabPage("Магия");

            dgvWeapons = CreateGrid(new[] { "Id", "Название", "Тип", "Урон", "Цена", "Кол-во" });
            dgvArmors  = CreateGrid(new[] { "Id", "Название", "Тип", "Защита", "Цена", "Кол-во" });
            dgvRifles  = CreateGrid(new[] { "Id", "Название", "Тип", "Макс. патроны", "Патроны", "Цена", "Кол-во" });
            dgvMagics  = CreateGrid(new[] { "Id", "Название", "Стоимость маны", "Цена", "Кол-во" });

            dgvWeapons.SelectionChanged += dgvWeapons_SelectionChanged;
            dgvArmors.SelectionChanged  += dgvArmors_SelectionChanged;
            dgvRifles.SelectionChanged  += dgvRifles_SelectionChanged;
            dgvMagics.SelectionChanged  += dgvMagics_SelectionChanged;

            // ── Поля ввода: Weapons ───────────────────────────────────────────────
            txtWeaponName   = new TextBox { PlaceholderText = "Название" };
            txtWeaponType   = new TextBox { PlaceholderText = "Тип" };
            nudWeaponDamage = new NumericUpDown { Maximum = 9999, Width = 80 };
            nudWeaponPrice  = new NumericUpDown { Maximum = 99999, Width = 80 };

            btnWeaponAdd    = MakeButton("Добавить",     btnWeaponAdd_Click);
            btnWeaponUpdate = MakeButton("Изменить",     btnWeaponUpdate_Click);
            btnWeaponDelete = MakeButton("Удалить",      btnWeaponDelete_Click);
            btnEquipWeapon  = MakeButton("Экипировать",  btnEquip_Click);
            btnBuyWeapon    = MakeButton("Купить",        btnBuy_Click);
            btnSellWeapon   = MakeButton("Продать",       btnSell_Click);
            btnRefreshWeapon = MakeButton("Обновить",    btnRefresh_Click);

            // ── Поля ввода: Armors ────────────────────────────────────────────────
            txtArmorName       = new TextBox { PlaceholderText = "Название" };
            txtArmorType       = new TextBox { PlaceholderText = "Тип" };
            nudArmorProtection = new NumericUpDown { Maximum = 9999, Width = 80 };
            nudArmorPrice      = new NumericUpDown { Maximum = 99999, Width = 80 };

            btnArmorAdd    = MakeButton("Добавить",    btnArmorAdd_Click);
            btnArmorUpdate = MakeButton("Изменить",    btnArmorUpdate_Click);
            btnArmorDelete = MakeButton("Удалить",     btnArmorDelete_Click);
            btnEquipArmor  = MakeButton("Экипировать", btnEquip_Click);
            btnBuyArmor    = MakeButton("Купить",       btnBuy_Click);
            btnSellArmor   = MakeButton("Продать",      btnSell_Click);
            btnRefreshArmor = MakeButton("Обновить",   btnRefresh_Click);

            // ── Поля ввода: Rifles ────────────────────────────────────────────────
            txtRifleName    = new TextBox { PlaceholderText = "Название" };
            txtRifleType    = new TextBox { PlaceholderText = "Тип" };
            nudRifleMaxAmmo = new NumericUpDown { Maximum = 9999, Width = 80 };
            nudRiflePrice   = new NumericUpDown { Maximum = 99999, Width = 80 };

            btnRifleAdd    = MakeButton("Добавить",      btnRifleAdd_Click);
            btnRifleUpdate = MakeButton("Изменить",      btnRifleUpdate_Click);
            btnRifleDelete = MakeButton("Удалить",       btnRifleDelete_Click);
            btnRifleShoot  = MakeButton("Выстрел",       btnRifleShoot_Click);
            btnRifleReload = MakeButton("Перезарядить",  btnRifleReload_Click);
            btnEquipRifle  = MakeButton("Экипировать",   btnEquip_Click);
            btnBuyRifle    = MakeButton("Купить",         btnBuy_Click);
            btnSellRifle   = MakeButton("Продать",        btnSell_Click);
            btnRefreshRifle = MakeButton("Обновить",    btnRefresh_Click);

            // ── Поля ввода: Magics ────────────────────────────────────────────────
            txtMagicName  = new TextBox { PlaceholderText = "Название" };
            txtSpellName  = new TextBox { PlaceholderText = "Заклинание" };
            nudMagicMana  = new NumericUpDown { Maximum = 9999, Width = 80 };
            nudMagicPrice = new NumericUpDown { Maximum = 99999, Width = 80 };

            btnMagicAdd    = MakeButton("Добавить",           btnMagicAdd_Click);
            btnMagicUpdate = MakeButton("Изменить",           btnMagicUpdate_Click);
            btnMagicDelete = MakeButton("Удалить",            btnMagicDelete_Click);
            btnLearnSpell  = MakeButton("Изучить заклинание", btnLearnSpell_Click);
            btnDeleteSpell = MakeButton("Удалить заклинание", btnDeleteSpell_Click);
            btnCastSpell   = MakeButton("Применить заклинание", btnCastSpell_Click);
            btnEquipMagic  = MakeButton("Экипировать",        btnEquip_Click);
            btnBuyMagic    = MakeButton("Купить",              btnBuy_Click);
            btnSellMagic   = MakeButton("Продать",             btnSell_Click);
            btnRefreshMagic = MakeButton("Обновить",          btnRefresh_Click);

            // ── Компоновка вкладок ────────────────────────────────────────────────
            tabWeapons.Controls.Add(dgvWeapons);
            tabWeapons.Controls.Add(BuildPanel(
                new Label { Text = "Название:", AutoSize = true }, txtWeaponName,
                new Label { Text = "Тип:", AutoSize = true }, txtWeaponType,
                new Label { Text = "Урон:", AutoSize = true }, nudWeaponDamage,
                new Label { Text = "Цена:", AutoSize = true }, nudWeaponPrice,
                btnWeaponAdd, btnWeaponUpdate, btnWeaponDelete, btnRefreshWeapon, btnEquipWeapon, btnBuyWeapon, btnSellWeapon));

            tabArmors.Controls.Add(dgvArmors);
            tabArmors.Controls.Add(BuildPanel(
                new Label { Text = "Название:", AutoSize = true }, txtArmorName,
                new Label { Text = "Тип:", AutoSize = true }, txtArmorType,
                new Label { Text = "Защита:", AutoSize = true }, nudArmorProtection,
                new Label { Text = "Цена:", AutoSize = true }, nudArmorPrice,
                btnArmorAdd, btnArmorUpdate, btnArmorDelete, btnRefreshArmor, btnEquipArmor, btnBuyArmor, btnSellArmor));

            tabRifles.Controls.Add(dgvRifles);
            tabRifles.Controls.Add(BuildPanel(
                new Label { Text = "Название:", AutoSize = true }, txtRifleName,
                new Label { Text = "Тип:", AutoSize = true }, txtRifleType,
                new Label { Text = "Патроны:", AutoSize = true }, nudRifleMaxAmmo,
                new Label { Text = "Цена:", AutoSize = true }, nudRiflePrice,
                btnRifleAdd, btnRifleUpdate, btnRifleDelete, btnRefreshRifle, btnRifleShoot, btnRifleReload,
                btnEquipRifle, btnBuyRifle, btnSellRifle));

            // ── Компоновка вкладки Magics
            dgvSpells = CreateGrid(new[] { "Id", "Заклинание" });
            dgvSpells.SelectionChanged += dgvSpells_SelectionChanged;

            var splitMagic = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 480
            };
            splitMagic.Panel1.Controls.Add(dgvMagics);
            splitMagic.Panel2.Controls.Add(dgvSpells);
            splitMagic.Panel2.Controls.Add(new Label
            {
                Text = "Заклинания выбранного оружия",
                Dock = DockStyle.Top,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font(Font, System.Drawing.FontStyle.Bold)
            });

            tabMagics.Controls.Add(splitMagic);
            tabMagics.Controls.Add(BuildPanel(
                new Label { Text = "Название:", AutoSize = true }, txtMagicName,
                new Label { Text = "Мана:", AutoSize = true }, nudMagicMana,
                new Label { Text = "Цена:", AutoSize = true }, nudMagicPrice,
                btnMagicAdd, btnMagicUpdate, btnMagicDelete, btnRefreshMagic,
                new Label { Text = "  |  Заклинание:", AutoSize = true }, txtSpellName,
                btnLearnSpell, btnDeleteSpell, btnCastSpell,
                btnEquipMagic, btnBuyMagic, btnSellMagic));

            tabControl.Controls.AddRange(new TabPage[] { tabWeapons, tabArmors, tabRifles, tabMagics });
            tabControl.Dock = DockStyle.Fill;

            this.Text = "Снаряжение";
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(tabControl);
        }

        private static Button MakeButton(string text, EventHandler handler)
        {
            var btn = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(6, 4, 6, 4),
                Margin = new Padding(3)
            };
            btn.Click += handler;
            return btn;
        }

        private static FlowLayoutPanel BuildPanel(params Control[] controls)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(5),
                WrapContents = true
            };
            panel.Controls.AddRange(controls);
            return panel;
        }

        private static DataGridView CreateGrid(string[] columns)
        {
            var dgv = new DataGridView
            {
                ReadOnly = true,
                Dock = DockStyle.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            foreach (var col in columns)
                dgv.Columns.Add(col, col);
            dgv.Columns[0].Visible = false;
            return dgv;
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabWeapons, tabArmors, tabRifles, tabMagics;

        private DataGridView dgvWeapons, dgvArmors, dgvRifles, dgvMagics;

        private TextBox txtWeaponName, txtWeaponType;
        private NumericUpDown nudWeaponDamage, nudWeaponPrice;
        private Button btnWeaponAdd, btnWeaponUpdate, btnWeaponDelete, btnEquipWeapon, btnBuyWeapon, btnSellWeapon, btnRefreshWeapon;

        private TextBox txtArmorName, txtArmorType;
        private NumericUpDown nudArmorProtection, nudArmorPrice;
        private Button btnArmorAdd, btnArmorUpdate, btnArmorDelete, btnEquipArmor, btnBuyArmor, btnSellArmor, btnRefreshArmor;

        private TextBox txtRifleName, txtRifleType;
        private NumericUpDown nudRifleMaxAmmo, nudRiflePrice;
        private Button btnRifleAdd, btnRifleUpdate, btnRifleDelete, btnRifleShoot, btnRifleReload, btnEquipRifle, btnBuyRifle, btnSellRifle, btnRefreshRifle;

        private TextBox txtMagicName, txtSpellName;
        private NumericUpDown nudMagicMana, nudMagicPrice;
        private Button btnMagicAdd, btnMagicUpdate, btnMagicDelete, btnCastSpell, btnLearnSpell, btnDeleteSpell, btnEquipMagic, btnBuyMagic, btnSellMagic, btnRefreshMagic;
        private DataGridView dgvSpells;
    }
}
