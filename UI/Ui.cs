using System;
using System.Drawing;
using System.Windows.Forms;

namespace TourismManagementSystem.UI
{
    public static class Theme
    {
        public static readonly Color Customer = Color.FromArgb(10, 35, 75);
        public static readonly Color Admin = Color.FromArgb(94, 64, 160);
        public static readonly Color SuperAdmin = Color.FromArgb(156, 52, 64);
        public static readonly Color Green = Color.FromArgb(0, 150, 110);
        public static readonly Color GreenDark = Color.FromArgb(0, 122, 90);
        public static readonly Color Light = Color.FromArgb(226, 242, 245);
        public static readonly Color PageBack = Color.FromArgb(243, 247, 250);
        public static readonly Color Ink = Color.FromArgb(33, 47, 61);
        public static readonly Color Muted = Color.FromArgb(96, 116, 134);
        public static readonly Color BorderSoft = Color.FromArgb(197, 213, 224);
    }

    public static class Nav
    {
        public static void WatchForm(Form form)
        {
            form.FormClosed += (s, e) =>
            {
                if (Application.OpenForms.Count == 0)
                    Application.ExitThread();
            };
        }

        public static void Open(Form current, Form next)
        {
            WatchForm(next);
            next.Show();
            current.Close();
        }
    }

    public static class FormHelpers
    {
        public static bool IsValidPhone(string phone)
        {
            if (phone == null || phone.Length != 11) return false;
            if (!phone.StartsWith("01")) return false;
            foreach (char c in phone)
                if (c < '0' || c > '9') return false;
            return true;
        }

        public const string PhoneMessage =
            "Phone number must be exactly 11 digits and start with 01 (for example: 01712345678).";

        public static bool IsValidPassword(string password)
        {
            if (password == null || password.Length < 6) return false;
            bool upper = false, lower = false, digit = false;
            foreach (char c in password)
            {
                if (c >= 'A' && c <= 'Z') upper = true;
                else if (c >= 'a' && c <= 'z') lower = true;
                else if (c >= '0' && c <= '9') digit = true;
            }
            return upper && lower && digit;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || email.Length > 120) return false;
            foreach (char c in email)
                if (char.IsWhiteSpace(c)) return false;
            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@') || at == email.Length - 1)
                return false;
            string local = email.Substring(0, at);
            string domain = email.Substring(at + 1);
            if (local.StartsWith(".") || local.EndsWith(".") || local.Contains(".."))
                return false;
            foreach (char c in local)
                if (!char.IsLetterOrDigit(c) && "._%+-".IndexOf(c) < 0) return false;
            string[] labels = domain.Split('.');
            if (labels.Length < 2) return false;
            foreach (string label in labels)
            {
                if (label.Length == 0 || label.StartsWith("-") || label.EndsWith("-"))
                    return false;
                foreach (char c in label)
                    if (!char.IsLetterOrDigit(c) && c != '-') return false;
            }
            string tld = labels[labels.Length - 1];
            if (tld.Length < 2) return false;
            foreach (char c in tld)
                if (!char.IsLetter(c)) return false;
            return true;
        }

        public const string EmailMessage =
            "Please enter a valid email address (for example: name@example.com).";

        public const string PasswordMessage =
            "Password must be at least 6 characters and contain one capital letter, " +
            "one small letter and one number (for example: Abc123).";

        public static int GetSelectedId(DataGridView grid, string column)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains(column)) return 0;
            object value = grid.CurrentRow.Cells[column].Value;
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        public static string GetSelectedText(DataGridView grid, string column)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains(column)) return "";
            object value = grid.CurrentRow.Cells[column].Value;
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        public static void HideGridColumns(DataGridView grid, params string[] columns)
        {
            foreach (string column in columns)
                if (grid.Columns.Contains(column))
                    grid.Columns[column].Visible = false;
        }
    }
}
