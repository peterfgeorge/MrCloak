That map leads to the heavily guarded Emerald Orb
It would take a master to actually pull off the heist to acquire the Orb, but the map will lead you there.
Would you like to purchase the Map to the Emerald Orb?
* [Yes] -> TryPurchase
* [No] -> END

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the Map to the Emerald Orb
-> END

== NotEnoughMoney ==
You don’t have enough money to buy this item.
-> END
