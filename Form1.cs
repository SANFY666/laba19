using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;

namespace laba19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupListView(); 
            btnGetInfo.Click += BtnGetInfo_Click;
        }

        // таблиця
        private void SetupListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            // дві колонки
            listView1.Columns.Add("Характеристика", 250);
            listView1.Columns.Add("Значення", 450);
        }

        // кнопка для отримання інформації
        private void BtnGetInfo_Click(object sender, EventArgs e)
        {
            //видалення старого
            listView1.Items.Clear();
            listView1.Groups.Clear();

            // викликаю метод для кожного пристрою
            PrintHardwareInfo("Процесор", "Win32_Processor", new[] { "Name", "Manufacturer", "Description" });
            PrintHardwareInfo("Відеокарта", "Win32_VideoController", new[] { "Name", "VideoProcessor", "DriverVersion", "AdapterRAM" });
            PrintHardwareInfo("CD/DVD Привід", "Win32_CDROMDrive", new[] { "Name", "Drive" });
            PrintHardwareInfo("Жорсткий диск", "Win32_DiskDrive", new[] { "Caption", "Size" });
            PrintHardwareInfo("Материнська плата", "Win32_BaseBoard", new[] { "Product", "Manufacturer", "SerialNumber" });
            PrintHardwareInfo("BIOS", "Win32_BIOS", new[] { "Name", "Manufacturer", "Version" });
            PrintHardwareInfo("Мережеве обладнання", "Win32_NetworkAdapter WHERE MACAddress IS NOT NULL", new[] { "Name", "MACAddress", "AdapterType" });
        }

        // метод для отримання інформації про обладнання
        private void PrintHardwareInfo(string groupName, string wmiClass, string[] properties)
        {
            // створення нової групи для таблиці 
            ListViewGroup group = new ListViewGroup(groupName);
            listView1.Groups.Add(group);

            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM " + wmiClass);
                bool foundAny = false;

                foreach (ManagementObject obj in searcher.Get())
                {
                    foundAny = true;
                    foreach (string prop in properties)
                    {
                        try
                        {
                            string value = obj[prop]?.ToString()?.Trim() ?? "Невідомо";

                            // конвертація бт у гб
                            if ((prop == "Size" || prop == "AdapterRAM") && value != "Невідомо")
                            {
                                if (long.TryParse(value, out long bytes))
                                {
                                    double gb = bytes / (1024.0 * 1024.0 * 1024.0);
                                    value = $"{Math.Round(gb, 2)} ГБ";
                                }
                            }

                            // створення рядка для таблиці і привязка його до групи
                            ListViewItem item = new ListViewItem(prop);
                            item.SubItems.Add(value);
                            item.Group = group;

                            listView1.Items.Add(item);
                        }
                        catch
                        {
                            ListViewItem errorItem = new ListViewItem(prop);
                            errorItem.SubItems.Add("[Немає доступу]");
                            errorItem.Group = group;
                            listView1.Items.Add(errorItem);
                        }
                    }

                    // кілька однакових пристроїв
                    ListViewItem spaceItem = new ListViewItem("");
                    spaceItem.Group = group;
                    listView1.Items.Add(spaceItem);
                }

                if (!foundAny)
                {
                    ListViewItem notFoundItem = new ListViewItem("Статус");
                    notFoundItem.SubItems.Add("Пристроїв не знайдено");
                    notFoundItem.Group = group;
                    listView1.Items.Add(notFoundItem);
                }
            }
            catch (Exception ex)
            {
                ListViewItem exceptionItem = new ListViewItem("Помилка");
                exceptionItem.SubItems.Add(ex.Message);
                exceptionItem.Group = group;
                listView1.Items.Add(exceptionItem);
            }
        }
    }
}
