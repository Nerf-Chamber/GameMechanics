EXTERNAL set_flag(flag)
EXTERNAL has_flag(flag)

=== main ===
Which pokemon do you choose?
    + [Charmander]
        -> chosen("Charmander")
    + [Bulbasaur]
        -> chosen("Bulbasaur")
    + [Squirtle]
        -> chosen("Squirtle")

=== chosen(pokemon) ===
~ set_flag("starter_" + pokemon)
You chose {pokemon}!
-> END