using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ColorMixer
{
    public partial class Form1 : Form
    {
        // valores por defecto de intensidad (porcentaje 0..100)
        private const int DefaultT1 = 50;
        private const int DefaultT2 = 15;
        private const int DefaultT3 = 15;
        private const int DefaultT4 = 50;

        // carpeta para guardar los archivos de colores (carpeta "colores" junto al ejecutable)
        private readonly string colorsFolder = Path.Combine(AppContext.BaseDirectory, "colores");
        // carpeta para guardar/leer intensidades (carpeta "luminosidad" junto al ejecutable)
        private readonly string luminosityFolder = Path.Combine(AppContext.BaseDirectory, "luminosidad");

        public Form1()
        {
            InitializeComponent();

            // Inicializar paneles con los valores por defecto de los textos
            if (TryParseHexColor(txtPrimary.Text, out Color p))
            {
                pnlPrimary.BackColor = p;
            }

            if (TryParseHexColor(txtLight.Text, out Color l))
            {
                pnlLight.BackColor = l;
            }

            if (TryParseHexColor(txtDark.Text, out Color d))
            {
                pnlDark.BackColor = d;
            }

            // inicializar etiquetas de intensidad con los valores de los trackbars
            lblGen1.Text = $"{trkGen1.Value}%";
            lblGen2.Text = $"{trkGen2.Value}%";
            lblGen3.Text = $"{trkGen3.Value}%";
            lblGen4.Text = $"{trkGen4.Value}%";

            UpdateGeneratedColors();

            // si existen archivos en la carpeta 'colores' junto al ejecutable, intentar cargar el primero
            try
            {
                if (Directory.Exists(colorsFolder))
                {
                    var first = Directory.EnumerateFiles(colorsFolder)
                                         .OrderBy(f => f)
                                         .FirstOrDefault();
                    if (!string.IsNullOrEmpty(first))
                    {
                        LoadColorsFromFile(first);
                    }
                }
            }
            catch
            {
                // ignorar errores de IO en el arranque
            }

            // si existen archivos en la carpeta 'luminosidad' junto al ejecutable, intentar cargar el primero
            try
            {
                if (Directory.Exists(luminosityFolder))
                {
                    var first = Directory.EnumerateFiles(luminosityFolder)
                                         .OrderBy(f => f)
                                         .FirstOrDefault();
                    if (!string.IsNullOrEmpty(first))
                    {
                        LoadLuminosityFromFile(first);
                    }
                }
            }
            catch
            {
                // ignorar errores de IO en el arranque
            }
        }

        private void BtnPrimary_Click(object? sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Color c = colorDialog1.Color;
                pnlPrimary.BackColor = c;
                txtPrimary.Text = ColorToHex(c);
            }
        }

        private void BtnLight_Click(object? sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Color c = colorDialog1.Color;
                pnlLight.BackColor = c;
                txtLight.Text = ColorToHex(c);
            }
        }

        private void BtnDark_Click(object? sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                Color c = colorDialog1.Color;
                pnlDark.BackColor = c;
                txtDark.Text = ColorToHex(c);
            }
        }

        private void TxtPrimary_TextChanged(object? sender, EventArgs e)
        {
            if (TryParseHexColor(txtPrimary.Text, out Color c))
            {
                pnlPrimary.BackColor = c;
            }

            UpdateGeneratedColors();
        }

        private void TxtLight_TextChanged(object? sender, EventArgs e)
        {
            if (TryParseHexColor(txtLight.Text, out Color c))
            {
                pnlLight.BackColor = c;
            }

            UpdateGeneratedColors();
        }

        private void TxtDark_TextChanged(object? sender, EventArgs e)
        {
            if (TryParseHexColor(txtDark.Text, out Color c))
            {
                pnlDark.BackColor = c;
            }

            UpdateGeneratedColors();
        }

        // handlers para trackbars -> actualizan etiqueta y colores generados
        private void TrkGen1_Scroll(object? sender, EventArgs e)
        {
            lblGen1.Text = $"{trkGen1.Value}%";
            UpdateGeneratedColors();
        }

        private void TrkGen2_Scroll(object? sender, EventArgs e)
        {
            lblGen2.Text = $"{trkGen2.Value}%";
            UpdateGeneratedColors();
        }

        private void TrkGen3_Scroll(object? sender, EventArgs e)
        {
            lblGen3.Text = $"{trkGen3.Value}%";
            UpdateGeneratedColors();
        }

        private void TrkGen4_Scroll(object? sender, EventArgs e)
        {
            lblGen4.Text = $"{trkGen4.Value}%";
            UpdateGeneratedColors();
        }

        // restablece solo los trackbars a los valores por defecto y recalcula
        private void BtnResetTracks_Click(object? sender, EventArgs e)
        {
            trkGen1.Value = DefaultT1;
            trkGen2.Value = DefaultT2;
            trkGen3.Value = DefaultT3;
            trkGen4.Value = DefaultT4;

            lblGen1.Text = $"{trkGen1.Value}%";
            lblGen2.Text = $"{trkGen2.Value}%";
            lblGen3.Text = $"{trkGen3.Value}%";
            lblGen4.Text = $"{trkGen4.Value}%";

            UpdateGeneratedColors();
        }

        // aplica los valores por defecto a las intensidades (no toca los colores base)
        private void BtnApplyDefaults_Click(object? sender, EventArgs e)
        {
            BtnResetTracks_Click(sender, e);
        }

        // guardar los 3 colores en un archivo dentro de la carpeta 'colores' junto al ejecutable
        private void BtnSaveColors_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(colorsFolder);

                saveFileDialog1.InitialDirectory = colorsFolder;
                saveFileDialog1.FileName = $"colores_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
                {
                    var path = saveFileDialog1.FileName;
                    File.WriteAllLines(path, new[]
                    {
                        txtPrimary.Text.Trim(),
                        txtLight.Text.Trim(),
                        txtDark.Text.Trim()
                    });
                    MessageBox.Show(this, "Colores guardados en:\n" + path, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error guardando archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // abrir diálogo para elegir un archivo en la carpeta 'colores' y cargarlo
        private void BtnLoadColors_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(colorsFolder);
                openFileDialog1.InitialDirectory = colorsFolder;

                // si no hay archivos, informar
                var any = Directory.EnumerateFiles(colorsFolder).Any();
                if (!any)
                {
                    MessageBox.Show(this, "No se encontraron archivos en la carpeta 'colores'.", "Cargar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
                {
                    LoadColorsFromFile(openFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error cargando archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // carga 3 líneas (primary, light, dark) desde el archivo y aplica si son válidas
        private void LoadColorsFromFile(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path)
                                .Select(l => l?.Trim())
                                .Where(l => !string.IsNullOrEmpty(l))
                                .ToArray();

                if (lines.Length >= 1 && TryParseHexColor(lines[0], out Color p))
                {
                    txtPrimary.Text = lines[0].StartsWith("#") ? lines[0] : ("#" + lines[0]);
                    pnlPrimary.BackColor = p;
                }

                if (lines.Length >= 2 && TryParseHexColor(lines[1], out Color l))
                {
                    txtLight.Text = lines[1].StartsWith("#") ? lines[1] : ("#" + lines[1]);
                    pnlLight.BackColor = l;
                }

                if (lines.Length >= 3 && TryParseHexColor(lines[2], out Color d))
                {
                    txtDark.Text = lines[2].StartsWith("#") ? lines[2] : ("#" + lines[2]);
                    pnlDark.BackColor = d;
                }

                UpdateGeneratedColors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error leyendo archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- NUEVO: guardar / cargar intensidades (luminosidad) ----------

        // Guardar intensidades (trkGen1..4) en carpeta 'luminosidad' junto al ejecutable
        private void BtnSaveLum_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(luminosityFolder);

                saveFileDialog1.InitialDirectory = luminosityFolder;
                saveFileDialog1.FileName = $"luminosidad_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveFileDialog1.ShowDialog(this) == DialogResult.OK)
                {
                    var path = saveFileDialog1.FileName;
                    File.WriteAllLines(path, new[]
                    {
                        trkGen1.Value.ToString(),
                        trkGen2.Value.ToString(),
                        trkGen3.Value.ToString(),
                        trkGen4.Value.ToString()
                    });
                    MessageBox.Show(this, "Intensidades guardadas en:\n" + path, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error guardando intensidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Abrir diálogo para elegir archivo en carpeta 'luminosidad' y cargar intensidades
        private void BtnLoadLum_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(luminosityFolder);
                openFileDialog1.InitialDirectory = luminosityFolder;

                var any = Directory.EnumerateFiles(luminosityFolder).Any();
                if (!any)
                {
                    MessageBox.Show(this, "No se encontraron archivos en la carpeta 'luminosidad'.", "Cargar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
                {
                    LoadLuminosityFromFile(openFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error cargando intensidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lee hasta 4 líneas con enteros 0..100 y aplica a los trackbars (valores inválidos se ignoran)
        private void LoadLuminosityFromFile(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path)
                                .Select(l => l?.Trim())
                                .Where(l => !string.IsNullOrEmpty(l))
                                .ToArray();

                if (lines.Length >= 1 && int.TryParse(lines[0], out int v1)) trkGen1.Value = ClampTrackValue(v1);
                if (lines.Length >= 2 && int.TryParse(lines[1], out int v2)) trkGen2.Value = ClampTrackValue(v2);
                if (lines.Length >= 3 && int.TryParse(lines[2], out int v3)) trkGen3.Value = ClampTrackValue(v3);
                if (lines.Length >= 4 && int.TryParse(lines[3], out int v4)) trkGen4.Value = ClampTrackValue(v4);

                // actualizar etiquetas y colores generados
                lblGen1.Text = $"{trkGen1.Value}%";
                lblGen2.Text = $"{trkGen2.Value}%";
                lblGen3.Text = $"{trkGen3.Value}%";
                lblGen4.Text = $"{trkGen4.Value}%";

                UpdateGeneratedColors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error leyendo intensidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int ClampTrackValue(int v) => Math.Max(0, Math.Min(100, v));

        // ---------- FIN nuevo ----------

        private void UpdateGeneratedColors()
        {
            Color primary = pnlPrimary.BackColor;
            Color light = pnlLight.BackColor;
            Color dark = pnlDark.BackColor;

            // obtener factores desde los trackbars (valor 0..100 -> t 0.0..1.0)
            double t1 = trkGen1.Value / 100.0; // genLightStrong
            double t2 = trkGen2.Value / 100.0; // genLightSoft
            double t3 = trkGen3.Value / 100.0; // genDarkSoft
            double t4 = trkGen4.Value / 100.0; // genDarkStrong

            // Generados (mezcla lineal por canal)
            Color genLightStrong = MixColors(primary, light, t1);
            Color genLightSoft = MixColors(primary, light, t2);
            Color genDarkSoft = MixColors(primary, dark, t3);
            Color genDarkStrong = MixColors(primary, dark, t4);

            // Limitar desviación de luminosidad solo cuando la intensidad es <= 50%
            // si el usuario selecciona >50% queremos permitir alcanzar exactamente el color claro/obscuro
            const float maxDelta = 0.25f;
            if (trkGen1.Value <= 50) genLightStrong = ClampBrightnessClose(primary, genLightStrong, maxDelta);
            if (trkGen2.Value <= 50) genLightSoft = ClampBrightnessClose(primary, genLightSoft, maxDelta);
            if (trkGen3.Value <= 50) genDarkSoft = ClampBrightnessClose(primary, genDarkSoft, maxDelta);
            if (trkGen4.Value <= 50) genDarkStrong = ClampBrightnessClose(primary, genDarkStrong, maxDelta);

            // Actualizar UI (solo lectura en los txtGen*)
            pnlGen1.BackColor = genLightStrong;
            txtGen1.Text = ColorToHex(genLightStrong);

            pnlGen2.BackColor = genLightSoft;
            txtGen2.Text = ColorToHex(genLightSoft);

            pnlGen3.BackColor = genDarkSoft;
            txtGen3.Text = ColorToHex(genDarkSoft);

            pnlGen4.BackColor = genDarkStrong;
            txtGen4.Text = ColorToHex(genDarkStrong);
        }

        private static Color MixColors(Color a, Color b, double t)
        {
            // Mezcla lineal por canal RGB (ignora alfa en la mezcla, mantiene 255)
            byte r = (byte)Math.Round(a.R * (1 - t) + b.R * t);
            byte g = (byte)Math.Round(a.G * (1 - t) + b.G * t);
            byte bl = (byte)Math.Round(a.B * (1 - t) + b.B * t);
            return Color.FromArgb(255, r, g, bl);
        }

        private static Color ClampBrightnessClose(Color reference, Color candidate, float maxDelta)
        {
            float refB = reference.GetBrightness();
            float candB = candidate.GetBrightness();
            float diff = Math.Abs(candB - refB);
            if (diff <= maxDelta)
            {
                return candidate;
            }

            float factor = maxDelta / diff; // 0..1
            // interpolar entre reference y candidate para reducir la diferencia
            return LerpColor(reference, candidate, factor);
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            byte r = (byte)Math.Round(a.R * (1 - t) + b.R * t);
            byte g = (byte)Math.Round(a.G * (1 - t) + b.G * t);
            byte bl = (byte)Math.Round(a.B * (1 - t) + b.B * t);
            return Color.FromArgb(255, r, g, bl);
        }

        private static bool TryParseHexColor(string input, out Color color)
        {
            color = Color.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string s = input.Trim();
            if (s.StartsWith("#", StringComparison.Ordinal))
            {
                s = s.Substring(1);
            }

            // aceptamos RRGGBB o AARRGGBB
            if (s.Length != 6 && s.Length != 8)
            {
                return false;
            }

            try
            {
                int a = 255;
                int idx = 0;
                if (s.Length == 8)
                {
                    a = int.Parse(s.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    idx = 2;
                }

                int r = int.Parse(s.Substring(idx, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                int g = int.Parse(s.Substring(idx + 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                int b = int.Parse(s.Substring(idx + 4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

                color = Color.FromArgb(a, r, g, b);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string ColorToHex(Color c)
        {
            return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
        }
    }
}
