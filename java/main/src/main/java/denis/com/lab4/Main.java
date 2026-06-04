package denis.com.lab4;

import java.util.ArrayList;
import java.util.List;

public class Main {
    static void main() {
//         int number = "Текст"; // Помилка 1: Невідповідність типів (String не можна присвоїти int)
//         if (number > 0 {      // Помилка 2: Пропущена закриваюча дужка ')' в умові if
//             System.out.println("Positive");
//         }

        // --- ЛОГІЧНІ ПОМИЛКИ ТА ФУНКЦІОНАЛ ---
        List<String> users = new ArrayList<>();
        users.add("Denis");
        users.add("Admin");
        users.add("Alex");

        System.out.println("--- Демонстрація функціоналу ---");

        // Логічна помилка №1: Вихід за межі масиву через неправильну умову (<= замість <)
        System.out.println("Список користувачів:");
        try {
            for (int i = 0; i <= users.size(); i++) { // Має бути i < users.size()
                System.out.println("- " + users.get(i));
            }
        } catch (IndexOutOfBoundsException e) {
            System.out.println("[Помилка виконання]: Вихід за межі масиву!");
        }

        // Логічна помилка №2: Помилка порівняння рядків через '==' замість '.equals()'
        String searchName = "Admin";
        boolean found = false;
        for (String user : users) {
            if (user == searchName) { // Має бути user.equals(searchName)
                found = true;
                break;
            }
        }
        System.out.println("Користувача 'Admin' знайдено? " + found); // Виведе false, хоча він є

        // Логічна помилка №3: Нескінченний цикл або неправильний декремент/інкремент
        int counter = 3;
        System.out.print("Зворотний відлік: ");
        while (counter > 0) {
            System.out.print(counter + " ");
            counter++; // Має бути counter-- (код буде працювати вічно, якщо не зупинити)
            if (counter > 10) { // Запобіжник для демонстрації, щоб не завис ПК
                System.out.println("... Цикл став нескінченним! Примусова зупинка.");
                break;
            }
        }
    }
}
