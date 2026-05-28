using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Form1 : Form
    {
        private int selectedWeaponId = -1;
        private int selectedArmorId = -1;
        private int selectedRifleId = -1;
        private int selectedMagicId = -1;
        private int selectedSpellId = -1;

        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
            SetupDataGridViews();
            LoadAllTabs();
            SubscribeEvents();
            
        }

        private void SetupDataGridViews()
        {
            // Setup Weapons DataGridView
            dgvWeapons.Columns.Clear();
            dgvWeapons.Columns.Add("Id", "Id");
            dgvWeapons.Columns.Add("Name", "Название");
            dgvWeapons.Columns.Add("Type", "Тип");
            dgvWeapons.Columns.Add("Damage", "Урон");
            dgvWeapons.Columns.Add("Price", "Цена");
            dgvWeapons.Columns.Add("Quantity", "Кол-во");
            dgvWeapons.Columns[0].Visible = false;
            
            // Setup Armors DataGridView
            dgvArmors.Columns.Clear();
            dgvArmors.Columns.Add("Id", "Id");
            dgvArmors.Columns.Add("Name", "Название");
            dgvArmors.Columns.Add("Type", "Тип");
            dgvArmors.Columns.Add("Protection", "Защита");
            dgvArmors.Columns.Add("Price", "Цена");
            dgvArmors.Columns.Add("Quantity", "Кол-во");
            dgvArmors.Columns[0].Visible = false;
            
            // Setup Rifles DataGridView
            dgvRifles.Columns.Clear();
            dgvRifles.Columns.Add("Id", "Id");
            dgvRifles.Columns.Add("Name", "Название");
            dgvRifles.Columns.Add("Type", "Тип");
            dgvRifles.Columns.Add("MaxAmmo", "Макс. патроны");
            dgvRifles.Columns.Add("Ammo", "Патроны");
            dgvRifles.Columns.Add("Price", "Цена");
            dgvRifles.Columns.Add("Quantity", "Кол-во");
            dgvRifles.Columns[0].Visible = false;
            
            // Setup Magics DataGridView
            dgvMagics.Columns.Clear();
            dgvMagics.Columns.Add("Id", "Id");
            dgvMagics.Columns.Add("Name", "Название");
            dgvMagics.Columns.Add("ManaCost", "Стоимость маны");
            dgvMagics.Columns.Add("Price", "Цена");
            dgvMagics.Columns.Add("Quantity", "Кол-во");
            dgvMagics.Columns[0].Visible = false;
            
            // Setup Spells DataGridView
            dgvSpells.Columns.Clear();
            dgvSpells.Columns.Add("Id", "Id");
            dgvSpells.Columns.Add("SpellName", "Заклинание");
            dgvSpells.Columns[0].Visible = false;
        }

        private void SubscribeEvents()
        {
            dgvWeapons.SelectionChanged += dgvWeapons_SelectionChanged;
            dgvArmors.SelectionChanged += dgvArmors_SelectionChanged;
            dgvRifles.SelectionChanged += dgvRifles_SelectionChanged;
            dgvMagics.SelectionChanged += dgvMagics_SelectionChanged;
            dgvSpells.SelectionChanged += dgvSpells_SelectionChanged;
            
            btnWeaponAdd.Click += btnWeaponAdd_Click;
            btnWeaponUpdate.Click += btnWeaponUpdate_Click;
            btnWeaponDelete.Click += btnWeaponDelete_Click;
            btnRefreshWeapon.Click += btnRefresh_Click;
            btnEquipWeapon.Click += btnEquip_Click;
            btnBuyWeapon.Click += btnBuy_Click;
            btnSellWeapon.Click += btnSell_Click;
            
            btnArmorAdd.Click += btnArmorAdd_Click;
            btnArmorUpdate.Click += btnArmorUpdate_Click;
            btnArmorDelete.Click += btnArmorDelete_Click;
            btnRefreshArmor.Click += btnRefresh_Click;
            btnEquipArmor.Click += btnEquip_Click;
            btnBuyArmor.Click += btnBuy_Click;
            btnSellArmor.Click += btnSell_Click;
            
            btnRifleAdd.Click += btnRifleAdd_Click;
            btnRifleUpdate.Click += btnRifleUpdate_Click;
            btnRifleDelete.Click += btnRifleDelete_Click;
            btnRefreshRifle.Click += btnRefresh_Click;
            btnRifleShoot.Click += btnRifleShoot_Click;
            btnRifleReload.Click += btnRifleReload_Click;
            btnEquipRifle.Click += btnEquip_Click;
            btnBuyRifle.Click += btnBuy_Click;
            btnSellRifle.Click += btnSell_Click;
            
            btnMagicAdd.Click += btnMagicAdd_Click;
            btnMagicUpdate.Click += btnMagicUpdate_Click;
            btnMagicDelete.Click += btnMagicDelete_Click;
            btnRefreshMagic.Click += btnRefresh_Click;
            btnLearnSpell.Click += btnLearnSpell_Click;
            btnDeleteSpell.Click += btnDeleteSpell_Click;
            btnCastSpell.Click += btnCastSpell_Click;
            btnEquipMagic.Click += btnEquip_Click;
            btnBuyMagic.Click += btnBuy_Click;
            btnSellMagic.Click += btnSell_Click;
        }

        private void LoadAllTabs()
        {
            LoadWeapons();
            LoadArmors();
            LoadRifles();
            LoadMagics();
        }

        private void LoadWeapons()
        {
            dgvWeapons.Rows.Clear();
            foreach (var w in DatabaseHelper.GetWeapons())
            {
                dgvWeapons.Rows.Add(w.Id, w.Name, w.Type, w.Damage, w.Price, w.Quantity);
            }
        }

        private void LoadArmors()
        {
            dgvArmors.Rows.Clear();
            foreach (var a in DatabaseHelper.GetArmors())
            {
                dgvArmors.Rows.Add(a.Id, a.Name, a.Type, a.Protection, a.Price, a.Quantity);
            }
        }

        private void LoadRifles()
        {
            dgvRifles.Rows.Clear();
            foreach (var r in DatabaseHelper.GetRifles())
            {
                dgvRifles.Rows.Add(r.Id, r.Name, r.Type, r.MaxAmmo, r.Ammo, r.Price, r.Quantity);
            }
        }

        private void LoadMagics()
        {
            dgvMagics.Rows.Clear();
            foreach (var m in DatabaseHelper.GetMagics())
            {
                dgvMagics.Rows.Add(m.Id, m.Name, m.ManaCost, m.Price, m.Quantity);
            }
        }

        private void LoadSpells()
        {
            dgvSpells.Rows.Clear();
            if (selectedMagicId >= 0)
            {
                foreach (var s in DatabaseHelper.GetSpells(selectedMagicId))
                {
                    dgvSpells.Rows.Add(s.Id, s.SpellName);
                }
            }
        }

        private void ClearWeaponFields()
        {
            selectedWeaponId = -1;
            txtWeaponName.Clear();
            txtWeaponType.Clear();
            nudWeaponDamage.Value = 0;
            nudWeaponPrice.Value = 0;
        }

        private void ClearArmorFields()
        {
            selectedArmorId = -1;
            txtArmorName.Clear();
            txtArmorType.Clear();
            nudArmorProtection.Value = 0;
            nudArmorPrice.Value = 0;
        }

        private void ClearRifleFields()
        {
            selectedRifleId = -1;
            txtRifleName.Clear();
            txtRifleType.Clear();
            nudRifleMaxAmmo.Value = 0;
            nudRiflePrice.Value = 0;
        }

        private void ClearMagicFields()
        {
            selectedMagicId = -1;
            selectedSpellId = -1;
            txtMagicName.Clear();
            txtSpellName.Clear();
            nudMagicMana.Value = 0;
            nudMagicPrice.Value = 0;
        }

        private bool IsEmpty(string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value)) return false;
            MessageBox.Show($"Поле \"{fieldName}\" не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private bool WarnDuplicate(bool exists, string name, string message = "")
        {
            if (!exists) return false;
            MessageBox.Show(string.IsNullOrEmpty(message) ? $"Предмет с названием \"{name}\" уже существует." : message, 
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private int GetSelectedId(DataGridView dgv)
        {
            if (dgv.CurrentRow == null) return -1;
            var val = dgv.CurrentRow.Cells[0].Value;
            return val == null ? -1 : Convert.ToInt32(val);
        }

        private bool RequireSelection(DataGridView dgv, string hint = "Сначала выберите запись.")
        {
            if (GetSelectedId(dgv) >= 0) return false;
            MessageBox.Show(hint, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private string GetTableName(int tabIndex)
        {
            return tabIndex switch
            {
                0 => "Weapons",
                1 => "Armors",
                2 => "Rifles",
                _ => "Magics"
            };
        }

        private int GetQtyColIndex(int tabIndex)
        {
            return tabIndex == 2 ? 6 : (tabIndex == 3 ? 4 : 5);
        }

        private DataGridView GetCurrentDgv()
        {
            return tabControl.SelectedIndex switch
            {
                0 => dgvWeapons,
                1 => dgvArmors,
                2 => dgvRifles,
                _ => dgvMagics
            };
        }

        private void RefreshCellInGrid(DataGridView dgv, int id, int colIndex, object value)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                {
                    row.Cells[colIndex].Value = value;
                    break;
                }
            }
        }

        // Event handlers
        private void dgvWeapons_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWeapons.CurrentRow != null)
                selectedWeaponId = Convert.ToInt32(dgvWeapons.CurrentRow.Cells[0].Value);
        }

        private void dgvArmors_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvArmors.CurrentRow != null)
                selectedArmorId = Convert.ToInt32(dgvArmors.CurrentRow.Cells[0].Value);
        }

        private void dgvRifles_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvRifles.CurrentRow != null)
                selectedRifleId = Convert.ToInt32(dgvRifles.CurrentRow.Cells[0].Value);
        }

        private void dgvMagics_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMagics.CurrentRow != null)
            {
                selectedMagicId = Convert.ToInt32(dgvMagics.CurrentRow.Cells[0].Value);
                LoadSpells();
            }
        }

        private void dgvSpells_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSpells.CurrentRow != null)
                selectedSpellId = Convert.ToInt32(dgvSpells.CurrentRow.Cells[0].Value);
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadAllTabs();
            LoadSpells();
        }

        // Weapons CRUD
        private void btnWeaponAdd_Click(object? sender, EventArgs e)
        {
            string name = txtWeaponName.Text.Trim();
            string type = txtWeaponType.Text.Trim();
            int damage = (int)nudWeaponDamage.Value;
            int price = (int)nudWeaponPrice.Value;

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
            ClearWeaponFields();
        }

        private void btnWeaponUpdate_Click(object? sender, EventArgs e)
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
            ClearWeaponFields();
        }

        private void btnWeaponDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvWeapons)) return;
            if (MessageBox.Show("Удалить выбранное оружие?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteWeapon(GetSelectedId(dgvWeapons));
                ClearWeaponFields();
                LoadWeapons();
            }
        }

        // Armors CRUD
        private void btnArmorAdd_Click(object? sender, EventArgs e)
        {
            string name = txtArmorName.Text.Trim();
            string type = txtArmorType.Text.Trim();
            int protection = (int)nudArmorProtection.Value;
            int price = (int)nudArmorPrice.Value;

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
            ClearArmorFields();
        }

        private void btnArmorUpdate_Click(object? sender, EventArgs e)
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
            ClearArmorFields();
        }

        private void btnArmorDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvArmors)) return;
            if (MessageBox.Show("Удалить выбранную броню?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteArmor(GetSelectedId(dgvArmors));
                ClearArmorFields();
                LoadArmors();
            }
        }

        // Rifles CRUD
        private void btnRifleAdd_Click(object? sender, EventArgs e)
        {
            string name = txtRifleName.Text.Trim();
            string type = txtRifleType.Text.Trim();
            int maxAmmo = (int)nudRifleMaxAmmo.Value;
            int price = (int)nudRiflePrice.Value;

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
            ClearRifleFields();
        }

        private void btnRifleUpdate_Click(object? sender, EventArgs e)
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
            ClearRifleFields();
        }

        private void btnRifleDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles)) return;
            if (MessageBox.Show("Удалить выбранную винтовку?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteRifle(GetSelectedId(dgvRifles));
                ClearRifleFields();
                LoadRifles();
            }
        }

        private void btnRifleShoot_Click(object? sender, EventArgs e)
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
                MessageBox.Show($"{rifle.getName()}: выстрел. Осталось патронов: {rifle.getAmmo()}", 
                    "Выстрел", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"{rifle.getName()}: нет патронов. Перезарядите.", 
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRifleReload_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvRifles, "Сначала выберите винтовку.")) return;
            int id = GetSelectedId(dgvRifles);
            var data = DatabaseHelper.GetRifles().FirstOrDefault(r => r.Id == id);
            if (data.Id == 0) return;

            var rifle = new Rifles(data.Name, data.Type, data.MaxAmmo);
            rifle.reload();
            DatabaseHelper.UpdateRifleAmmo(id, rifle.getAmmo());
            RefreshCellInGrid(dgvRifles, id, 4, rifle.getAmmo());
            MessageBox.Show($"{rifle.getName()} перезаряжено. Патроны: {rifle.getAmmo()}/{rifle.getMaxAmmo()}", 
                "Перезарядка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Magics CRUD
        private void btnMagicAdd_Click(object? sender, EventArgs e)
        {
            string name = txtMagicName.Text.Trim();
            int manaCost = (int)nudMagicMana.Value;
            int price = (int)nudMagicPrice.Value;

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
            ClearMagicFields();
        }

        private void btnMagicUpdate_Click(object? sender, EventArgs e)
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
            ClearMagicFields();
        }

        private void btnMagicDelete_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics)) return;
            if (MessageBox.Show("Удалить выбранное магическое оружие?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteMagic(GetSelectedId(dgvMagics));
                ClearMagicFields();
                LoadMagics();
                LoadSpells();
            }
        }

        // Spells management
        private void btnLearnSpell_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics, "Сначала выберите магическое оружие.")) return;
            string spell = txtSpellName.Text.Trim();
            if (IsEmpty(spell, "Заклинание")) return;
            int magicId = GetSelectedId(dgvMagics);
            if (WarnDuplicate(DatabaseHelper.SpellExistsForMagic(magicId, spell), spell, 
                $"Заклинание \"{spell}\" уже изучено для этого оружия.")) return;

            DatabaseHelper.AddSpell(magicId, spell);
            LoadSpells();
            txtSpellName.Clear();
            MessageBox.Show($"Заклинание \"{spell}\" изучено!", "Успех", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteSpell_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvSpells, "Выберите заклинание для удаления.")) return;
            if (MessageBox.Show("Удалить выбранное заклинание?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteSpell(GetSelectedId(dgvSpells));
                selectedSpellId = -1;
                LoadSpells();
            }
        }

        private void btnCastSpell_Click(object? sender, EventArgs e)
        {
            if (RequireSelection(dgvMagics, "Сначала выберите магическое оружие.")) return;
            string spell = txtSpellName.Text.Trim();
            if (IsEmpty(spell, "Заклинание")) return;
            int magicId = GetSelectedId(dgvMagics);
            if (!DatabaseHelper.SpellExistsForMagic(magicId, spell))
            {
                MessageBox.Show($"Заклинание \"{spell}\" не изучено для этого оружия!", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var magicData = DatabaseHelper.GetMagics().FirstOrDefault(m => m.Id == magicId);
            MessageBox.Show($"Заклинание \"{spell}\" применено! Стоимость маны: {magicData.ManaCost}", 
                "Применение заклинания", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Common actions
        private void btnEquip_Click(object? sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            string name = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";
            MessageBox.Show($"Экипирован \"{name}\"", "Экипировка", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBuy_Click(object? sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            int id = GetSelectedId(dgv);
            string table = GetTableName(tabControl.SelectedIndex);
            string name = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";
            int priceCol = tabControl.SelectedIndex == 2 ? 5 : (tabControl.SelectedIndex == 3 ? 3 : 4);
            int price = Convert.ToInt32(dgv.CurrentRow!.Cells[priceCol].Value);

            DatabaseHelper.UpdateQuantity(table, id, 1);
            int newQty = DatabaseHelper.GetQuantity(table, id);
            RefreshCellInGrid(dgv, id, GetQtyColIndex(tabControl.SelectedIndex), newQty);
            MessageBox.Show($"Куплен \"{name}\" за {price}. Кол-во: {newQty}", "Покупка", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSell_Click(object? sender, EventArgs e)
        {
            var dgv = GetCurrentDgv();
            if (RequireSelection(dgv)) return;
            int id = GetSelectedId(dgv);
            string table = GetTableName(tabControl.SelectedIndex);
            string name = dgv.CurrentRow!.Cells[1].Value?.ToString() ?? "";

            int currentQty = DatabaseHelper.GetQuantity(table, id);
            if (currentQty <= 0)
            {
                MessageBox.Show("Нет предметов для продажи.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sellPrice = SellPriceDialog.Show(name);
            if (sellPrice < 0) return;

            DatabaseHelper.UpdateQuantity(table, id, -1);
            int newQty = DatabaseHelper.GetQuantity(table, id);
            RefreshCellInGrid(dgv, id, GetQtyColIndex(tabControl.SelectedIndex), newQty);
            MessageBox.Show($"Продан \"{name}\" за {sellPrice}. Осталось: {newQty}", "Продажа", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}