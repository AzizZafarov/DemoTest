using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoTest
{
    public partial class FormAuthorization : Form
    {
        public static int IDUser = 0;
        public FormAuthorization()
        {
            InitializeComponent();
        }
        public static Users Enter_User;//тут
        private void buttonEnter_Click(object sender, EventArgs e)
        {
            //создание статической переменно для хранения данных пользователя


            Enter_User = null;
            Model1 model1 = new Model1();
            //поиск пользователя по логину и паролю
            Enter_User = model1.Users.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if (Enter_User != null)
                switch (Enter_User.RoleID)//переход по формам в зависимости от роли
                {
                    case 3:
                        FormAdmin formAdmin = new FormAdmin();
                        formAdmin.ShowDialog();
                        break;
                    case 2:
                        Seller formSeller = new Seller();
                        formSeller.ShowDialog();
                        break;

                    default: throw new Exception("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные");
                }
        }
    }
}
