Would you like to purchase the Blowhorn?
-> ItemChoices

== ItemChoices ==
* [Yes] -> TryPurchase
* [No] -> DidntPurchase

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> DONE

== Purchased ==
You bought the blowhorn
-> END

== NotEnoughMoney ==
You don’t have enough money to buy this item.
-> END

== DidntPurchase ==
-> END
