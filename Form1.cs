using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dodajPracownika
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        public static class Globals
        {
            public static String password;
        }

        /*
         ********************************************************************************
            nazwa funkcji: generatePassword
            parametry wejściowe: brak
            wartość zwracana: password (typ: string)
            informacje: 
            1. Zostają inicjalizowane:
                - obiekt typu Random o nazwie rand.
                - zmienną o nazwie lengthOfPassword typu int, pobierający swoją wartość z pola w interfejsie użytkownika o nazwie charsCountInput.
                - trzy tablice typu char przechowujące określone typy znaków:
                    a) litery małe i duże
                    b) cyfry z zakresu 0-9
                    c) znaki specjalne
                - obiekt typu List o nazwie finalChars
                - tablicę typu char o nazwie password
            2. Funkcja sprawdza, które pola typu CheckBox zostały zaznaczone przez użytkownika, oraz jaką liczbę wpisał w polu o nazwie charsCountInput.
            3. Na podstawie zaznaczonych pól typu CheckBox dołącza konkretne tablice do obiektu przechowującego dane typu List.
            4. Wywołuje pętlę, której iterator jest równy wartości podanej w charsCountInput i przechowywanej w zmiennej o nazwie lengthOfPassword. 
            Kod wewnątrz pętli wstawia do każdego elementu tablicy o nazwie password znak z obiektu listy poprzez losowo generowany numer indeksu.
            5. Tablica zostaje przekonwertowana na typ String i zwracana przez funkcję.
            autor: Daniel Polus
          *******************************************************************************
*/
        public string generatePassword()
        {
            Random rand = new Random();
            int lengthOfPassword = int.Parse(charsCountInput.Text);

            char[] smallAndBigChars =
            {
        'a','b','c','d','e','f','g','h','i','j','k','l','m',
        'n','o','p','q','r','s','t','u','v','w','x','y','z',
        'A','B','C','D','E','F','G','H','I','J','K','L','M',
        'N','O','P','Q','R','S','T','U','V','W','X','Y','Z'
    };

            char[] digits = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            char[] specialChars = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '-', '=' };

            List<char> finalChars = new List<char>();

            char[] password = new char[lengthOfPassword];

            if (smallAndBigCharsCheckbox.Checked)
                finalChars.AddRange(smallAndBigChars);

            if (digitCheckbox.Checked)
                finalChars.AddRange(digits);

            if (specialCharsCheckbox.Checked)
                finalChars.AddRange(specialChars);


            for (int i = 0; i < lengthOfPassword; i++)
            {
                password[i] = finalChars[rand.Next(finalChars.Count)];
            }

            return new string(password);
        }

         /*
         ********************************************************************************
         nazwa funkcji: generatePasswordButton_Click
         parametry wejściowe: brak
         wartość zwracana: brak
         informacje: Przypisuje do zmiennej o nazwie password, która jest elementem statycznej klasy publicznej wartość którą zwróci funkcja generatePassword.
         autor: Daniel Polus
         *******************************************************************************
         */
        public void generatePasswordButton_Click(object sender, EventArgs e)
        {
            Globals.password = generatePassword();
        }

        /*
        ********************************************************************************
        nazwa funkcji: confirmButton_Click
        parametry wejściowe: brak
        wartość zwracana: brak
        informacje: Sprawdza czy pola o nazwach: nameInput, surnameInput, positionInput oraz zmienna będąca częścią statycznej i publicznej klasy Globals o nazwie password
        zostały prawidłowo uzupełnione. Następnie w przypadku:
        a) prawidłowo wprowadzonych danych wyświetla element MessageBox, zawierające dane wcześniej wprowadzone przez użytkownika.
        b) nieprawidłowo wprowadzonych wyświetla element MessageBox, informujący użytkownika o wprowadzeniu błędnych danych.
        autor: Daniel Polus
        *******************************************************************************
        */
        private void confirmButton_Click(object sender, EventArgs e)
        {
            if (nameInput.Text.Length > 0 && surnameInput.Text.Length > 0 && positionInput.Text.Length > 0 && Globals.password.Length > 0)
            {
                String name = nameInput.Text, surname = surnameInput.Text, position = positionInput.Text;
                MessageBox.Show(
                        "Imie: " + name + "\nNazwisko: " + surname + "\nStanowisko: " + position + "\nHaslo: " + Globals.password,
                        "Dane"
                    );
            } else
            {
                MessageBox.Show(
                    "Nie podales wszystkich wartosci!",
                    "Blad!"
                    );
            }
        }
    }
}
