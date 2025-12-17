namespace WindowsFormsApp1.Utils
{
    public static class Validator
    {
        public static bool NotEmpty(params string[] values)
        {
            foreach (var val in values)
            {
                if (string.IsNullOrWhiteSpace(val))
                    return false;
            }
            return true;
        }
    }
}
