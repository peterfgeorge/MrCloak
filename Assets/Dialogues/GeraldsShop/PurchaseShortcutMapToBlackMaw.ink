That map leads to a shortcut to the Black Maw
The the shortcut itself is perilous and its very difficult to find without the map...
Would you like to purchase the Shortcut Map to the Black Maw?
* [Yes] -> TryPurchase
* [No] -> END

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the Shortcut Map to the Black Maw
-> END

== NotEnoughMoney ==
You don’t have enough money to buy this item.
-> END
