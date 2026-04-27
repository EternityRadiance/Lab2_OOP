namespace Lab2
{
    public partial class Form1 : Form
    {
        private int selectedWeaponId = -1;
        private int selectedArmorId  = -1;
        private int selectedRifleId  = -1;
        private int selectedMagicId  = -1;
        private int selectedSpellId  = -1;

        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            LoadAllTabs();
        }

        // ─── Вспомогательные методы ──────────────────────────────────────────────

        private static bool IsEmpty(string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value)) return false;
            MessageBox.Show($"Поле \"{fieldName}\" не может быть пустым.");
            return true;
        }

        private static bool WarnDuplicate(bool exists, string name, string message = "")
        {
            if (!exists) return false;
            MessageBox.Show(string.IsNullOrEmpty(message)
                ? $"Предмет с названием \"{name}\" уже существует."
                : message);
            return true;
        }

        private static int GetSelectedId(DataGridView dgv)
        {
            if (dgv.CurrentRow == null) return -1;
            var val = dgv.CurrentRow.Cells[0].Value;
            return val == null ? -1 : Convert.ToInt32(val);
        }

        private static bool RequireSelection(DataGridView dgv, string hint = "Сначала выберите запись.")
        {
            if (GetSelectedId(dgv) >= 0) return false;
            MessageBox.Show(hint);
            return true;
        }

        private static string GetTableName(int tabIndex) => tabIndex switch
        {
            0 => "Weapons", 1 => "Armors", 2 => "Rifles", _ => "Magics"
        };

        // Индекс колонки Quantity: Weapons=5, Armors=5, Rifles=6, Magics=4
        private static int GetQtyColIndex(int tabIndex) => tabIndex == 2 ? 6 : (tabIndex == 3 ? 4 : 5);

        private DataGridView GetCurrentDgv() => tabControl.SelectedIndex switch
        {
            0 => dgvWeapons, 1 => dgvArmors, 2 => dgvRifles, _ => dgvMagics
        };

        private void RefreshCellInGrid(DataGridView dgv, int id, int colIndex, object value)
        {
            foreach (DataGridViewRow row in dgv.Rows)
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                {
                    row.Cells[colIndex].Value = value;
                    break;
                }
        }

        // ─── Очистка полей ────────────────────────────────────────────────────

        private void ClearWeaponFields()
        {
            selectedWeaponId = -1;
            txtWeaponName.Clear(); txtWeaponType.Clear();
            nudWeaponDamage.Value = 0; nudWeaponPrice.Value = 0;
        }

        private void ClearArmorFields()
        {
            selectedArmorId = -1;
            txtArmorName.Clear(); txtArmorType.Clear();
            nudArmorProtection.Value = 0; nudArmorPrice.Value = 0;
        }

        private void ClearRifleFields()
        {
            selectedRifleId = -1;
            txtRifleName.Clear(); txtRifleType.Clear();
            nudRifleMaxAmmo.Value = 0; nudRiflePrice.Value = 0;
        }

        private void ClearMagicFields()
        {
            selectedMagicId = -1;
            selectedSpellId = -1;
            txtMagicName.Clear(); txtSpellName.Clear();
            nudMagicMana.Value = 0; nudMagicPrice.Value = 0;
        }

        // ─── Загрузка данных ─────────────────────────────────────────────────────

        private void LoadAllTabs() { LoadWeapons(); LoadArmors(); LoadRifles(); LoadMagics(); }

        private void LoadWeapons()
        {
            dgvWeapons.SelectionChanged -= dgvWeapons_SelectionChanged;
            dgvWeapons.Rows.Clear();
            foreach (var w in DatabaseHelper.GetWeapons())
                dgvWeapons.Rows.Add(w.Id, w.Name, w.Type, w.Damage, w.Price, w.Quantity);
            dgvWeapons.SelectionChanged += dgvWeapons_SelectionChanged;
        }

        private void LoadArmors()
        {
            dgvArmors.SelectionChanged -= dgvArmors_SelectionChanged;
            dgvArmors.Rows.Clear();
            foreach (var a in DatabaseHelper.GetArmors())
                dgvArmors.Rows.Add(a.Id, a.Name, a.Type, a.Protection, a.Price, a.Quantity);
            dgvArmors.SelectionChanged += dgvArmors_SelectionChanged;
        }

        private void LoadRifles()
        {
            dgvRifles.SelectionChanged -= dgvRifles_SelectionChanged;
            dgvRifles.Rows.Clear();
            foreach (var r in DatabaseHelper.GetRifles())
                dgvRifles.Rows.Add(r.Id, r.Name, r.Type, r.MaxAmmo, r.Ammo, r.Price, r.Quantity);
            dgvRifles.SelectionChanged += dgvRifles_SelectionChanged;
        }

        private void LoadMagics()
        {
            dgvMagics.SelectionChanged -= dgvMagics_SelectionChanged;
            dgvMagics.Rows.Clear();
            foreach (var m in DatabaseHelper.GetMagics())
                dgvMagics.Rows.Add(m.Id, m.Name, m.ManaCost, m.Price, m.Quantity);
            dgvMagics.SelectionChanged += dgvMagics_SelectionChanged;
        }

        private void LoadSpells()
        {
            dgvSpells.Rows.Clear();
            int magicId = GetSelectedId(dgvMagics);
            if (magicId < 0) return;
            foreach (var s in DatabaseHelper.GetSpells(magicId))
                dgvSpells.Rows.Add(s.Id, s.SpellName);
        }

        // ─── Выбор строки ────────────────────────────────────────────────────────

        private void dgvWeapons_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWeapons.CurrentRow == null) return;
            selectedWeaponId = Convert.ToInt32(dgvWeapons.CurrentRow.Cells[0].Value);
        }

        private void dgvArmors_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvArmors.CurrentRow == null) return;
            selectedArmorId = Convert.ToInt32(dgvArmors.CurrentRow.Cells[0].Value);
        }

        private void dgvRifles_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvRifles.CurrentRow == null) return;
            selectedRifleId = Convert.ToInt32(dgvRifles.CurrentRow.Cells[0].Value);
        }

        private void dgvMagics_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMagics.CurrentRow == null) return;
            selectedMagicId = Convert.ToInt32(dgvMagics.CurrentRow.Cells[0].Value);
            LoadSpells();
        }

        private void dgvSpells_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSpells.CurrentRow == null) return;
            selectedSpellId = Convert.ToInt32(dgvSpells.CurrentRow.Cells[0].Value);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllTabs();
            LoadSpells();
        }

        // ─── CRUD: Weapons ───────────────────────────────────────────────────────

        private void btnWeaponAdd_Click(object sender, EventArgs e)
        {
            string name = txtWeaponName.Text.Trim();
            string type = txtWeaponType.Text.Trim();
            int damage  = (int)nudWeaponDamage.Value;
            int price   = (int)nudWeaponPrice.Value;

            Weapon w;
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type) && damage == 0)
                w = new Weapon();
            else if (!string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type))
            {
                if (WarnDuplicate(DatabaseHelper.WeaponExists(name), name)) return;
                w = new Weapon(name, damage);
            }
            else
            {
                if (IsEmpty(name, "Название")) return;
                if (IsEmpty(type, "Тип")) return;
                if (WarnDuplicate(DatabaseHelper.WeaponExists(name), name)) return;
                w = new Weapon(name, type, damage);
            }
            w.setPrice(price);
            DatabaseHelper.AddWeapon(w);
            LoadWeapons();
        }

        private void btnWeaponUpdate_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvWeapons)) return;
            int id = GetSelectedId(dgvWeapons);
            string name = txtWeaponName.Text.Trim();
            if (IsEmpty(name, "Название")) return;
            if (IsEmpty(txtWeaponType.Text.Trim(), "Тип")) return;
            if (WarnDuplicate(DatabaseHelper.WeaponExists(name, id), name)) return;
            int qty = DatabaseHelper.GetQuantity("Weapons", id);
            var w = new Weapon(name, txtWeaponType.Text.Trim(), (int)nudWeaponDamage.Value);
            w.setPrice((int)nudWeaponPrice.Value);
            DatabaseHelper.UpdateWeapon(id, w, qty);
            LoadWeapons();
        }

        private void btnWeaponDelete_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvWeapons)) return;
            DatabaseHelper.DeleteWeapon(GetSelectedId(dgvWeapons));
            ClearWeaponFields();
            LoadWeapons();
        }

        // ─── CRUD: Armors ────────────────────────────────────────────────────────

        private void btnArmorAdd_Click(object sender, EventArgs e)
        {
            string name = txtArmorName.Text.Trim();
            string type = txtArmorType.Text.Trim();
            int protection = (int)nudArmorProtection.Value;
            int price      = (int)nudArmorPrice.Value;

            Armor a;
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type) && protection == 0)
                a = new Armor();
            else if (string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(type))
                a = new Armor(type, protection);
            else
            {
                if (IsEmpty(name, "Название")) return;
                if (IsEmpty(type, "Тип")) return;
                if (WarnDuplicate(DatabaseHelper.ArmorExists(name), name)) return;
                a = new Armor(name, type, protection);
            }
            a.setPrice(price);
            DatabaseHelper.AddArmor(a);
            LoadArmors();
        }

        private void btnArmorUpdate_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvArmors)) return;
            int id = GetSelectedId(dgvArmors);
            string name = txtArmorName.Text.Trim();
            if (IsEmpty(name, "Название")) return;
            if (IsEmpty(txtArmorType.Text.Trim(), "Тип")) return;
            if (WarnDuplicate(DatabaseHelper.ArmorExists(name, id), name)) return;
            int qty = DatabaseHelper.GetQuantity("Armors", id);
            var a = new Armor(name, txtArmorType.Text.Trim(), (int)nudArmorProtection.Value);
            a.setPrice((int)nudArmorPrice.Value);
            DatabaseHelper.UpdateArmor(id, a, qty);
            LoadArmors();
        }

        private void btnArmorDelete_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvArmors)) return;
            DatabaseHelper.DeleteArmor(GetSelectedId(dgvArmors));
            ClearArmorFields();
            LoadArmors();
        }

        // ─── CRUD: Rifles ────────────────────────────────────────────────────────

        private void btnRifleAdd_Click(object sender, EventArgs e)
        {
            string name = txtRifleName.Text.Trim();
            string type = txtRifleType.Text.Trim();
            int maxAmmo = (int)nudRifleMaxAmmo.Value;
            int price   = (int)nudRiflePrice.Value;

            Rifles r;
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type) && maxAmmo == 0)
                r = new Rifles();
            else if (!string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type))
                r = new Rifles(name, maxAmmo);
            else
            {
                if (IsEmpty(name, "Название")) return;
                if (IsEmpty(type, "Тип")) return;
                if (WarnDuplicate(DatabaseHelper.RifleExists(name), name)) return;
                r = new Rifles(name, type, maxAmmo);
            }
            r.setPrice(price);
            DatabaseHelper.AddRifle(r);
            LoadRifles();
        }

        private void btnRifleUpdate_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;
            int id = GetSelectedId(dgvRifles);
            string name = txtRifleName.Text.Trim();
            if (IsEmpty(name, "Название")) return;
            if (IsEmpty(txtRifleType.Text.Trim(), "Тип")) return;
            if (WarnDuplicate(DatabaseHelper.RifleExists(name, id), name)) return;
            int qty = DatabaseHelper.GetQuantity("Rifles", id);
            var r = new Rifles(name, txtRifleType.Text.Trim(), (int)nudRifleMaxAmmo.Value);
            r.setPrice((int)nudRiflePrice.Value);
            DatabaseHelper.UpdateRifle(id, r, qty);
            LoadRifles();
        }

        private void btnRifleDelete_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;
            DatabaseHelper.DeleteRifle(GetSelectedId(dgvRifles));
            ClearRifleFields();
            LoadRifles();
        }

        // ─── CRUD: Magics ────────────────────────────────────────────────────────

        private void btnMagicAdd_Click(object sender, EventArgs e)
        {
            string name  = txtMagicName.Text.Trim();
            int manaCost = (int)nudMagicMana.Value;
            int price    = (int)nudMagicPrice.Value;

            Magic m;
            if (string.IsNullOrEmpty(name) && manaCost == 0)
                m = new Magic();
            else if (!string.IsNullOrEmpty(name) && manaCost == 0)
                m = new Magic(name);
            else
            {
                if (IsEmpty(name, "Название")) return;
                if (WarnDuplicate(DatabaseHelper.MagicExists(name), name)) return;
                m = new Magic(name, manaCost);
            }
            m.setPrice(price);
            DatabaseHelper.AddMagic(m);
            LoadMagics();
        }

        private void btnMagicUpdate_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics)) return;
            int id = GetSelectedId(dgvMagics);
            string name = txtMagicName.Text.Trim();
            if (IsEmpty(name, "Название")) return;
            if (WarnDuplicate(DatabaseHelper.MagicExists(name, id), name)) return;
            int qty = DatabaseHelper.GetQuantity("Magics", id);
            var m = new Magic(name, (int)nudMagicMana.Value);
            m.setPrice((int)nudMagicPrice.Value);
            DatabaseHelper.UpdateMagic(id, m, qty);
            LoadMagics();
        }

        private void btnMagicDelete_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics)) return;
            DatabaseHelper.DeleteMagic(GetSelectedId(dgvMagics));
            ClearMagicFields();
            LoadMagics();
            LoadSpells();
        }

        // ─── Заклинания ──────────────────────────────────────────────────────────

        private void btnLearnSpell_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics, "Сначала выберите магическое оружие.")) return;
            string spell = txtSpellName.Text.Trim();
            if (IsEmpty(spell, "Заклинание")) return;
            int magicId = GetSelectedId(dgvMagics);
            if (WarnDuplicate(DatabaseHelper.SpellExistsForMagic(magicId, spell), spell, $"Заклинание \"{spell}\" уже изучено для этого оружия.")) return;

            var m = new Magic(txtMagicName.Text, (int)nudMagicMana.Value);
            m.learnSpell(spell);
            DatabaseHelper.AddSpell(magicId, spell);
            LoadSpells();
        }

        private void btnDeleteSpell_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvSpells, "Выберите заклинание для удаления.")) return;
            DatabaseHelper.DeleteSpell(GetSelectedId(dgvSpells));
            selectedSpellId = -1;
            LoadSpells();
        }

        // ─── Методы классов ──────────────────────────────────────────────────────

        private void btnCastSpell_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics, "Сначала выберите магическое оружие.")) return;
            string spell = txtSpellName.Text.Trim();
            if (IsEmpty(spell, "Заклинание")) return;
            int magicId = GetSelectedId(dgvMagics);
            if (!DatabaseHelper.SpellExistsForMagic(magicId, spell))
            {
                MessageBox.Show($"Заклинание \"{spell}\" не изучено для этого оружия!");
                return;
            }
            var m = new Magic(txtMagicName.Text, (int)nudMagicMana.Value);
            m.learnSpell(spell);
            m.castSpell(spell);
            MessageBox.Show($"Заклинание \"{spell}\" применено! Стоимость маны: {m.getManaCost()}");
        }

        private void btnRifleShoot_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles, "Сначала выберите винтовку.")) return;
            int id = GetSelectedId(dgvRifles);
            var data = DatabaseHelper.GetRifles().FirstOrDefault(r => r.Id == id);
            if (data.Id == 0) return;

            var rifle = new Rifles(data.Name, data.Type, data.MaxAmmo);
            for (int i = 0; i < data.MaxAmmo - data.Ammo; i++)
                rifle.shoot();

            if (rifle.getAmmo() > 0)
            {
                rifle.shoot();
                DatabaseHelper.UpdateRifleAmmo(id, rifle.getAmmo());
                RefreshCellInGrid(dgvRifles, id, 4, rifle.getAmmo());
                MessageBox.Show($"{rifle.getName()}: выстрел. Осталось патронов: {rifle.getAmmo()}");
            }
            else
            {
                MessageBox.Show($"{rifle.getName()}: нет патронов. Перезарядите.");
            }
        }

        private void btnRifleReload_Click(object sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles, "Сначала выберите винтовку.")) return;
            int id = GetSelectedId(dgvRifles);
            var data = DatabaseHelper.GetRifles().FirstOrDefault(r => r.Id == id);
            if (data.Id == 0) return;

            var rifle = new Rifles(data.Name, data.Type, data.MaxAmmo);
            rifle.reload();
            DatabaseHelper.UpdateRifleAmmo(id, rifle.getAmmo());
            RefreshCellInGrid(dgvRifles, id, 4, rifle.getAmmo());
            MessageBox.Show($"{rifle.getName()} перезаряжено. Патроны: {rifle.getAmmo()}/{rifle.getMaxAmmo()}");
        }

        private void btnEquip_Click(object sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            string name = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";
            MessageBox.Show($"Экипирован \"{name}\"");
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            int id = GetSelectedId(dgv);
            string table = GetTableName(tabControl.SelectedIndex);
            string name  = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";
            int priceCol = tabControl.SelectedIndex == 2 ? 5 : 4;
            if (tabControl.SelectedIndex == 3) priceCol = 3;
            int price = Convert.ToInt32(dgv.CurrentRow!.Cells[priceCol].Value);

            DatabaseHelper.UpdateQuantity(table, id, 1);
            int newQty = DatabaseHelper.GetQuantity(table, id);
            RefreshCellInGrid(dgv, id, GetQtyColIndex(tabControl.SelectedIndex), newQty);
            MessageBox.Show($"Куплен \"{name}\" за {price}. Кол-во: {newQty}");
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            int id = GetSelectedId(dgv);
            string table = GetTableName(tabControl.SelectedIndex);
            string name  = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";

            int currentQty = DatabaseHelper.GetQuantity(table, id);
            if (currentQty <= 0) { MessageBox.Show("Нет предметов для продажи."); return; }

            int sellPrice = SellPriceDialog.Show(name);
            if (sellPrice < 0) return;

            DatabaseHelper.UpdateQuantity(table, id, -1);
            int newQty = DatabaseHelper.GetQuantity(table, id);
            RefreshCellInGrid(dgv, id, GetQtyColIndex(tabControl.SelectedIndex), newQty);
            MessageBox.Show($"Продан \"{name}\" за {sellPrice}. Осталось: {newQty}");
        }
    }
}
