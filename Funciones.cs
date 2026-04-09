// Agrega este método al archivo Form1.cs para manejar el evento Click del botón btnChooseColor.
private void BtnChooseColor_Click(object sender, EventArgs e)
{
    if (colorDialog1.ShowDialog() == DialogResult.OK)
    {
        pnlPreview.BackColor = colorDialog1.Color;
        txtHex.Text = $"#{colorDialog1.Color.R:X2}{colorDialog1.Color.G:X2}{colorDialog1.Color.B:X2}";
    }
}