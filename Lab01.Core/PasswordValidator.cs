namespace Lab01.Core
{
    public class PasswordValidator
    {
        public bool isValid(string password)
        {
            //throw new NotImplementedException();

            int length = password.Length;

            if (length < 6 || length > 13)
            {
                return false;
            }

            return true;
        }
    }
}
