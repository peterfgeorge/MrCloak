Would you like to purchase the Invisible Cape?
* [Yes] -> TryPurchase
* [No] -> END

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the Invisible Cape
-> END

== NotEnoughMoney ==
You don’t have enough money to buy this item.
-> END
