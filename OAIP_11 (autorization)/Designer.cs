using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAIP_11__autorization_
{
    public class Designer
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string DateOfBirth { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Direction { get; set; }
        public string FirstDate { get; set; }

        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public Designer() { }

        public Designer(string Name, string Surname, string DateOfBirth, string Email,
            string PhoneNumber, string Direction, string FirstDate, string Login, string Password)
        {
            this.Name = Name;
            this.Surname = Surname;
            this.DateOfBirth = DateOfBirth;
            this.Email = Email;
            this.PhoneNumber = PhoneNumber;
            this.Direction = Direction;
            this.FirstDate = FirstDate;
            this.Login = Login;
            this.Password = Password;
        }
    }
}
