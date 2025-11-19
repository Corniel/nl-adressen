# Adressen
Het Nederlandse Kadaster stelt de [Basisregistratie Adressen en Gebouwen (BAG)](https://www.kadaster.nl/zakelijk/registraties/basisregistraties/bag)
publiek beschikbaar. Deze assembly maakt het mogelijk om door een deel van deze
BAG data snel te zoeken en op basis van zoektermen, plaatsen/straten/adressen
te vinden.

## Model
De stuctuur is al volgt:
Adressen (nl) -> Provincies -> Plaatsen -> Straten -> Postcodes -> Adressen

De verschillende objecten hebben en link naar hun *parent*, en een colletie van
*children*. Dit zou de doorzoekbaarheid moeten vergroten.


## Opslag
Bij de opslag is gebruik gemaakt van de hiërarchie zoals deze in inherent in de
data aanwezig is om de hoeveelheid data die opgeslagen moet worden te reduceren.

Als we kijken naar het volgende voorbeeld:
```
#Utrecht
>'t Goy
-Beusichemseweg
3997MH:33,37/53,57,59,63,65,33a,47a,49a,59-0001
J:22/40,44/48,22-0001,22a,26-0001,28-0001,28-0002,32a,40-0001,40-0002,40-0003,44-0001
K:50,54/60,64/88,50-0001,54b,58-0001,58-0002
```

Plaatsen (in dit geval ['t Goy](https://nl.wikipedia.org/wiki/%27t_Goy)) worden
gegroepeerd per provincie ([Utrecht](https://nl.wikipedia.org/wiki/Utrecht_(provincie)).
Provincies krijgen de `#`-*prefix*, en plaatsen de `>`-*prefix*.

Per plaats volgen een of meerdere straten ([Beusichemseweg](https://nl.wikipedia.org/wiki/Beusichemseweg))
die de `-`-*prefix* hebben.

Daaronder volgen de postcodes voor de straat die zelf geen *prefix* hebben. Om
opslag ruimte te besparen worden alleen het verschil tussen de eerste en latere
postcodes opgeslagen. De tweede postcode is dus niet `J`, maar `3997MJ`.

Per postcode volgen alle huisnummers die onder die postcode vallen. Voor
huisnummers zonder toevoeging is waar mogeijk een range format gebruikt:
* `22/40` betekent dat dit een (on)even range betreft.
* `22=40` betekent dat het zowel de even als de oneven nummers betref.

Dit tekst bestand wordt vervolgens ge-[GZIP](https://en.wikipedia.org/wiki/Gzip)t
om de bestandsgrootte verder te reduceren tot ca 40% van de niet-gecomprimeerde
grootte.