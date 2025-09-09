Would you like to purchase the Blowhorn?
* [Yes] -> TryPurchase
* [No] -> END

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the blowhorn
-> END

== NotEnoughMoney ==
You don’t have enough money to buy this item.
-> END
