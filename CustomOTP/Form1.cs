using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CustomOTP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            iniFile = new IniFile(iniFilePath);
           
        }

        string iniFilePath = Path.Combine(Environment.CurrentDirectory, "config.ini");
        IniFile iniFile;


        private void SaveSettings()
        {
            iniFile.WriteValue("GENEL", "OTPpass", txt_OTPpass.Text.ToString());
            iniFile.WriteValue("GENEL", "CustomPath", txt_CustomOTP.Text);
            iniFile.WriteValue("GENEL", "CustomCheck", chk_CustomOTP.Checked.ToString());
        }
        private void LoadSettings()
        {
            string Loader = "";
     
            Loader = iniFile.ReadValue("GENEL", "CustomCheck") ?? "True";
            chk_CustomOTP.Checked = BoolCevir(Loader);
            Loader = iniFile.ReadValue("GENEL", "OTPpass") ?? "000000";
            txt_OTPpass.Text = Loader;
            Loader = iniFile.ReadValue("GENEL", "CustomPath") ?? "Spoof txt nin dosya yolu seçin";
            txt_CustomOTP.Text = Loader;
        }

        private bool BoolCevir(string deger)
        {
            if (deger == "True")
            {
                return true;
            }
            else
                return false;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSettings();
            this.MaximizeBox = false;
          
          
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hReservedNull, uint dwFlags);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll")]

        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private delegate int GenerateOTP(int param, string hardwareID, string password, out int codeAddress);





        public string MyGenerateOTP()
        {
            try
            {
                string szOTPPassword = txt_OTPpass.Text;
                string szOTPHardwareID = string.Empty;
                string otpCode = "000000"; // OTP varsayılan değeri

                // Custom OTP durumu
                if (chk_CustomOTP.Checked)
                {
                    // Tek bir hardware ID alıyoruz
                    szOTPHardwareID = GetHardwareId_Custom();

                    // OTP işlemi için DLL'yi yüklüyoruz
                    IntPtr hModule = LoadLibraryEx("C:\\Program Files (x86)\\AnyOTPSetup\\AnyOTPBiz.dll", IntPtr.Zero, 0x00000008);
                    if (hModule == IntPtr.Zero)
                    {
                        MessageBox.Show("Failed to load AnyOTP DLL.");
                        return "ANYOTP YUKLU DEGIL";
                    }

                    // GenerateOTP fonksiyonunu bul
                    IntPtr pGenerateOTPAddress = (IntPtr)((long)hModule + 0x6327);
                    GenerateOTP pGenerateOTP = (GenerateOTP)Marshal.GetDelegateForFunctionPointer(pGenerateOTPAddress, typeof(GenerateOTP));

                    // OTP üretme işlemi
                    int codeAddress;
                    int result = pGenerateOTP(0, szOTPHardwareID, szOTPPassword, out codeAddress);

                    // OTP kodunu bellekte oku
                    const int bufferSize = 12; // Assuming each character is a WCHAR (2 bytes)
                    byte[] buffer = new byte[bufferSize];
                    int bytesRead;

                    if (ReadProcessMemory(GetCurrentProcess(), (IntPtr)codeAddress, buffer, bufferSize, out bytesRead))
                    {
                        otpCode = Encoding.Unicode.GetString(buffer).TrimEnd('\0');
                    }

                    // Eğer OTP "000000" değilse OTP'yi döndür
                    if (otpCode != "000000")
                    {

                        return otpCode; // OTP'yi döndür
                    }

                    // Eğer sonuç 000000 ise hata mesajı döndür
                    return "Geçerli bir OTP üretilemedi. DOğru Spoofinfo.txt yi seçtiğinizi ve .reg dosyasını çalıştırdığınıza emin olun.";
                }
                else
                {
                    // Birden fazla hardware ID ile işlem yapılıyor
                    List<string> hardwareIds = GetAllHardwareIds();

                    foreach (var hardwareId in hardwareIds)
                    {


                        // OTP işlemi için AnyOTP DLL'sini yüklüyoruz
                        IntPtr hModule = LoadLibraryEx("C:\\Program Files (x86)\\AnyOTPSetup\\AnyOTPBiz.dll", IntPtr.Zero, 0x00000008);
                        if (hModule == IntPtr.Zero)
                        {
                            MessageBox.Show("Failed to load AnyOTP DLL.");
                            return "ANYOTP YUKLU DEGIL";
                        }

                        // GenerateOTP fonksiyonunu bul
                        IntPtr pGenerateOTPAddress = (IntPtr)((long)hModule + 0x6327);
                        GenerateOTP pGenerateOTP = (GenerateOTP)Marshal.GetDelegateForFunctionPointer(pGenerateOTPAddress, typeof(GenerateOTP));

                        // OTP üretme işlemi
                        int codeAddress;
                        int result = pGenerateOTP(0, hardwareId, szOTPPassword, out codeAddress);

                        // OTP kodunu bellekte oku
                        const int bufferSize = 12; // Assuming each character is a WCHAR (2 bytes)
                        byte[] buffer = new byte[bufferSize];
                        int bytesRead;

                        if (ReadProcessMemory(GetCurrentProcess(), (IntPtr)codeAddress, buffer, bufferSize, out bytesRead))
                        {
                            otpCode = Encoding.Unicode.GetString(buffer).TrimEnd('\0');
                        }

                        // Eğer OTP "000000" değilse OTP'yi döndür
                        if (otpCode != "000000")
                        {

                            return otpCode; // OTP'yi döndür
                        }
                    }

                    // Eğer tüm OTP'ler 000000 dönerse, hata mesajı döndür
                    return "000000";
                }
            }
            catch (Exception ex)
            {
             
                MessageBox.Show("Otp Alma işleminde Hata  Oluştu");
                Durdur();
                return "OTP işleminde hata.";
            }
        }


        public List<string> GetAllHardwareIds()
        {
            List<string> hardwareIds = new List<string>();

            try
            {
                // Tüm disk bölümlerini getir
                var partitionSearcher = new ManagementObjectSearcher("SELECT DeviceID FROM Win32_DiskPartition");
                foreach (var partition in partitionSearcher.Get())
                {
                    string bootDevice = partition["DeviceID"]?.ToString();

                    // BootDevice geçerli değilse devam et
                    if (string.IsNullOrEmpty(bootDevice))
                    {
                        continue;
                    }

                    // Disk bölümüyle ilişkili disk sürücüsünü bul
                    var diskSearcher = new ManagementObjectSearcher("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" + bootDevice + "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition");
                    foreach (var disk in diskSearcher.Get())
                    {
                        string pnpDeviceID = disk["PNPDeviceID"]?.ToString();

                        uint signature = 0;
                        try
                        {
                            signature = Convert.ToUInt32(disk["Signature"] ?? 0);
                        }
                        catch
                        {
                            // Dönüşüm başarısız olursa, signature değerini 0 olarak kabul et
                            signature = 0;
                        }

                        // Eğer PNPDeviceID geçersizse devam ediyoruz
                        if (string.IsNullOrEmpty(pnpDeviceID) || pnpDeviceID.Length < 16)
                        {
                            continue;
                        }

                        // PNPDeviceID ve signature bilgilerini kullanarak hardware ID oluştur
                        string signatureHex = signature.ToString("X").PadLeft(4, '0');  // Signature en az 4 karakter uzunluğunda
                        string last16OfPNP = pnpDeviceID.Substring(pnpDeviceID.Length - 16);
                        string first4OfSignatureHex = signatureHex.Substring(0, 4);


                        string hardwareId = first4OfSignatureHex + last16OfPNP;


                        hardwareIds.Add(hardwareId);
                    }
                }


                if (hardwareIds.Count == 0)
                {
                    hardwareIds.Add("0000");
                 
                }


                return hardwareIds;
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Bir sorun oluştu. Log dosyasını geliştiriciye gönderin.");
                hardwareIds.Add("Hardware ID oluştururken hata oluştu.");
                return hardwareIds;
            }
        }





        public string GetHardwareId_Custom()
        {
            string hardwareId = string.Empty;
            var searcher = new ManagementObjectSearcher("SELECT PNPDeviceID, Signature FROM Win32_DiskDrive");

            string pnpDeviceID = "";
            string signaturex = "";

            if (File.Exists(txt_CustomOTP.Text))
            {

                // İlk satırı ve ikinci satırı al
                string[] lines = File.ReadAllLines(txt_CustomOTP.Text);
                pnpDeviceID = lines.Length > 0 ? lines[0] : string.Empty;
                signaturex = lines.Length > 1 ? lines[1] : string.Empty;


            }
            else
            {
                MessageBox.Show("Dosya bulunamadı: " + txt_CustomOTP.Text);
            }


            foreach (var item in searcher.Get())
            {
                //string pnpDeviceID = item["PNPDeviceID"]?.ToString();

                uint signature = uint.Parse(signaturex);



                if (string.IsNullOrEmpty(pnpDeviceID) || pnpDeviceID.Length < 16)
                    continue;

                string signatureHex = signature.ToString("X");

                signatureHex = signatureHex.PadLeft(4, '0');


                string last16OfPNP = pnpDeviceID.Substring(pnpDeviceID.Length - 16);


                string first4OfSignatureHex = signatureHex.Substring(0, 4);

                hardwareId = first4OfSignatureHex + last16OfPNP;
                break;
            }

            return hardwareId;


        }

        private void Durdur()
        {
            tmr_Main.Stop();

            btn_StartStop.Text = "Başlat";
            btn_StartStop.BackColor = Color.DodgerBlue;

        }

        private void tmr_Main_Tick(object sender, EventArgs e)
        {
            if (chk_CustomOTP.Checked && txt_CustomOTP.Text.Contains("SpoofInfo.txt"))
            {
                lbl_OTP.Text = MyGenerateOTP();
            }
            else if (chk_CustomOTP.Checked)
            {
                MessageBox.Show("SpoofInfo.txt dosyasa yolunu seçiniz.");
                Durdur();
            }
            else 
            { 
                lbl_OTP.Text = MyGenerateOTP();
            }
            
          
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            SaveSettings();
            tmr_Main.Stop();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
            tmr_Main.Stop();
        }

        private  void button1_Click(object sender, EventArgs e)
        {
        

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files|*.txt"; 
            openFileDialog.Title = "Select SpoofInfo.txt";

            // TextBox'taki yolu başlangıç dizini olarak ayarla
            string lastSelectedPath = txt_CustomOTP.Text;
            if (!string.IsNullOrEmpty(lastSelectedPath) && System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(lastSelectedPath)))
            {
                openFileDialog.InitialDirectory = System.IO.Path.GetDirectoryName(lastSelectedPath);
            }
            else
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                openFileDialog.InitialDirectory = desktopPath;
            }

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Seçilen dosya yolunu al
                string selectedFilePath = openFileDialog.FileName;

                // Seçilen yolu TextBox'a yaz
                txt_CustomOTP.Text = selectedFilePath;

                if (txt_CustomOTP.Text.Contains("Spoof"))
                {
                    btn_Spoofinfo.BackColor = Color.Chartreuse;
                  
                }
                else
                {
                    btn_Spoofinfo.BackColor = Color.Firebrick;
                    MessageBox.Show("Spofinfo.txt Dosyası Seçin", "Uyarı");
                }
            }
        }

        private void txt_OTPpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_StartStop_Click(object sender, EventArgs e)
        {
            if (chk_CustomOTP.Checked && txt_CustomOTP.Text.Contains("SpoofInfo.txt"))
            {
                string OTP = MyGenerateOTP();

                if (OTP.Contains("Ge"))
                {
                    MessageBox.Show(OTP);
                }
                else
                {
                    lbl_OTP.Text = OTP;
                }
                   
            }
            else if (chk_CustomOTP.Checked)
            {
                MessageBox.Show("SpoofInfo.txt dosyasa yolunu seçiniz.");
                Durdur();
            }
            else
            {
                lbl_OTP.Text = MyGenerateOTP();
            }

            //if (btn_StartStop.Text == "Başlat") 
            //{
            //    tmr_Main.Start();

            //    btn_StartStop.Text = "Durdur";
            //    btn_StartStop.BackColor = Color.Chartreuse;
            //}
            //else
            //{
            //    tmr_Main.Stop();

            //    btn_StartStop.Text = "Başlat";
            //    btn_StartStop.BackColor = Color.DodgerBlue;
            //}
        }

        private void btn_Copy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(lbl_OTP.Text);
        }

        private async void btn_CopyOTP_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(lbl_OTP.Text);
            btn_CopyOTP.Text = "KOPYALANDI";
            btn_CopyOTP.BackColor = System.Drawing.Color.Chartreuse;

            await Task.Delay(1000);

            btn_CopyOTP.Text = "OTP KOPYALA";
            btn_CopyOTP.BackColor = System.Drawing.Color.Firebrick;
        }
    }
}
