
# 📝 C# Exam Sheet (English)

## Part A – Theory (Short Answers)

1.

a) Define **encapsulation** in your own words and give a C# example.
b) **Inharitance** and **abstraction**?
c) Explain the term **polymorphism** and describe how it is achieved in C#.

2.

a) What is the purpose of a `try-catch` block?
b) Can you have multiple `catch` blocks in C#? Give an example.
c) What is the role of the `finally` block?

3.

a) What is an `enum` in C# and why do we use it?
b) Can an `enum` store string values directly? Why or why not?
c) Write an enum for the days of the week.

---

## Part B – Coding (Practical Tasks)

4.

Write a C# class `Car` with the following:

* Properties: `Brand`, `Model`, `Year`
* A method `Drive()` that prints `"<Brand> <Model> is driving."`
  Create two `Car` objects in `Main()` and call `Drive()` for each.

5.

Create a base class `Shape` with a virtual method `Area()`.
Derive two classes: `Circle` and `Rectangle`.

* `Circle` should have a `Radius` property and override `Area()`.
* `Rectangle` should have `Width` and `Height` and override `Area()`.
  In `Main()`, create a list of `Shape` objects and display their areas using polymorphism.

6.

Write a program that asks the user to input a number.
Use a `try-catch` block to handle the case where the user enters a non-numeric value.
If the input is invalid, print `"Invalid input, please enter a number!"`.

7.

Define an enum `OrderStatus` with values: `Pending`, `Processing`, `Shipped`, `Delivered`.
Write a method that takes an `OrderStatus` value and prints a message based on the status using `switch-case`.

---

## Part C – Problem-Solving

8.

Create an `enum` for `AccountType` (`Savings`, `Checking`).
Write a class `BankAccount` with properties: `AccountNumber`, `Balance`, and `Type` (enum).
Add a method `Withdraw(decimal amount)` that:

* Uses `try-catch` to prevent withdrawal if `amount > Balance`.
* Prints `"Withdrawal successful"` or `"Insufficient funds"`.
  Demonstrate the program in `Main()` with two accounts of different types.

---

# 📝 Экзаменационный лист по C# (Русский)

## Часть A – Теория (Краткие ответы)

1.

a) Дайте определение **инкапсуляции** своими словами и приведите пример на C#.
b) **Наследование** и **абстракция**?
c) Объясните термин **полиморфизм** и как он достигается в C#.

-- Ҷавобҳо
- a) Инкапсулясия ин классе аст, ки дар он қисмҳои дастрас яъне қисме ки модификатори public дорад ва қисмҳои дастнорас private дорад. 
- b) Наслдиҳи: ин классеҳое ҳастанд, ки ба дигар класс методҳо ва хосиятҳои худро насл медиҳанд. Агар мо хоҳем аз ягон класс насл гирем, он ба ин шакд дода мешавад: class1:class2. Мо аз класси 1 ба класси 2 насл додем.
  
     Абстаксия: Класси абстаксияҳам хосияти наслдииҳи дорад, аммо аз класси одди фарқиятҳо дорад. Фақиятҳо: экземпляри классро сохтан наметавонем, дар класс модификатор private сохтан мумкин нест, ва методҳои дохилаш метавонанд модификатори абстракт дошта бошанд, ҳангоми аз абстракт насл гирифтан ва метод модификатори насл доштан мо бояд ҳангоми ба кор даровардани метод бояд ба у модификатори override - ро диҳем.  Медодҳои абстракт дар класси абстракти метавонанд бадани холи доштабошанд ва ҳангоми дар класси наслгиранда метавонем ба онҳо бадан созем.
- c)  Полиморфизм ин гирифтани қисматҳои уммумии ҳамаи класҳо ва як клаас сохтани наслдиҳанда.
    
2.

a) Для чего используется блок `try-catch`?
b) Можно ли иметь несколько блоков `catch` в C#? Приведите пример.
c) Какова роль блока `finally`?

-- Ҷавобҳо
- a) Блоки трвй ва кетч барои пешгири кардани хатоҳо лозим аст. Барои мисол агар кетч ва ерайро истифода набарем ҳангоми хатоги барномаи мо аз кор мемонад, аммо ҳангоми бо кетч пешгири кардан танҳо бадани трай аз кор мемонад, ва бадани кетч ба кор медарояд. Манфиатаг дар он аст ки барнома аз кор намемонад.
- b) Бале, метавонад. Барои  мисол:

try
{ 

    Console.Write("Enter the number 1: ");
    int number1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter the number 2: ");
    int number2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"The result of division: {number1/number2}");
}

catch (FormatException)

{
    
    Console.WriteLine("Invalid input, please enter a number!");

}
catch (DivideByZeroException)

{
    
    Console.WriteLine("We can not divide by zero");
}

- c) Амали қисматти файнали ин нишондиҳандаи кор кардани блоки кетч ва трай аст. Қисмати файнали дар ҳалати кор кардани трай кор мекунад ва ҳам дар ҳолати кор кардани кетч кор мекунад.

3.

a) Что такое `enum` в C# и зачем он нужен?
b) Может ли `enum` хранить строковые значения напрямую? Почему да или нет?
c) Напишите перечисление для дней недели.

---

## Часть B – Программирование (Практика)

4.

Напишите класс `Car` со следующими свойствами:

* `Brand`, `Model`, `Year`
* Метод `Drive()`, который выводит `"<Brand> <Model> is driving."`
  Создайте два объекта `Car` в `Main()` и вызовите метод `Drive()` для каждого.

5.

Создайте базовый класс `Shape` с виртуальным методом `Area()`.
Наследуйте два класса: `Circle` и `Rectangle`.

* `Circle` должен иметь свойство `Radius` и переопределять метод `Area()`.
* `Rectangle` должен иметь свойства `Width` и `Height` и переопределять метод `Area()`.
  В `Main()` создайте список объектов `Shape` и выведите их площади, используя полиморфизм.

6.

Напишите программу, которая просит пользователя ввести число.
Используйте `try-catch` для обработки случая, когда введено не число.
Если ввод некорректен, выведите `"Invalid input, please enter a number!"`.

7.

Определите перечисление `OrderStatus` со значениями: `Pending`, `Processing`, `Shipped`, `Delivered`.
Напишите метод, который принимает значение `OrderStatus` и выводит сообщение в зависимости от статуса, используя `switch-case`.

---

## Часть C – Задача на применение

8.

Создайте перечисление `AccountType` (`Savings`, `Checking`).
Напишите класс `BankAccount` со свойствами: `AccountNumber`, `Balance` и `Type` (enum).
Добавьте метод `Withdraw(decimal amount)`, который:

* Использует `try-catch` для предотвращения снятия, если `amount > Balance`.
* Выводит `"Withdrawal successful"` или `"Insufficient funds"`.
  Продемонстрируйте работу программы в `Main()` с двумя счетами разных типов.

