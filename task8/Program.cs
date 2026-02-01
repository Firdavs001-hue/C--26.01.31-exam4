using task8;

var savingMoney = new BankAccount("SAV001", 10000.00m, AccountTupe.Savings);
var checkingMoney = new BankAccount("CHK001", 500.00m, AccountTupe.Checking);

savingMoney.WithDraw(100.00m);
checkingMoney.WithDraw(150.00m);
savingMoney.DisplayInfo();
checkingMoney.DisplayInfo();