namespace DuongVietQuang_lmt3N4_CD242010
{
    static class LocKyTu
    {
        public static void ChiSo(TextBox o) => Loc(o, c => c >= '0' && c <= '9');

        public static void ChiChu(TextBox o) => Loc(o, c => char.IsLetter(c) || c == ' ' ||
            char.Get UnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark);

        static void Loc(TextBox o, Func<char, bool> hopLe)
        {
            string moi = new string(o.Text.Where(hopLe).ToArray());
            if (moi == o.Text) return;
            int viTri = o.SelectionStart - (o.Text.Length - moi.Length);
            o.Text = moi;
            o.SelectionStart = Math.Max(0, Math.Min(viTri, moi.Length));
        }
    }
}
