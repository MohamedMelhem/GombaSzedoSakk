1. Tabla felépítése

A jatek 8x8-as sakktablara van felosztva, fekete-feher mezokkel.

Minden mező egy Button, amire kattintani lehet.

A UniformGrid komponens automatikusan elrendezi a gombokat rácsba.

2. Szintek

Szint 1 – Bástya (feher.png):
A figura a sorban vagy oszlopban mozoghat.

Szint 2 – Huszár (lovacska.png):
A figura “L” alakban léphet: 2 mező egy iranyba + 1 mező atlo iranyba.

Szint 3 – Vezér (vezer.png):
Sorban, oszlopban vagy átlóban léphet, mint a kiralyno.

A szint minden alkalommal automatikusan vált, ha az osszes gombát összegyűjtöd.

3. Figura es gombák

Mindig 1 figura van a pályán.

Mindig 5 gomba, amelyek nem lehetnek a figura helyén vagy egymáson.

Egy mezőn csak 1 elem lehet.

Ha a figura a gombára lép, a gomba eltűnik, a többi gomba marad.

4. Lepés kezelése

A játékos szabadon kattinthat a mezőkre, de a lépés csak akkor érvényes, ha a figura szabályos lépését követi a jelenlegi szinten.

Minden helyes lépésnél nő a lépésszámláló.

Ha a lépés nem szabályos, a mezőre kattintva nem történik semmi.

5. Játék vége / szint váltás

Ha a figura összegyűjt minden gombát, megjelenik egy üzenet (MessageBox), ami mutatja a megtett lépések számát.

Ezutan a jatek átlép a kovetkezo szintre (1 → 2 → 3 → vissza 1).

A jatek automatikusan újragenerál 5 új gombát és a figura új helyre kerül.

6. Frissítés / megjelenítés

Minden kattintás után a program frissíti a táblát:

Megjeleníti a figura képét az új helyén.

Megjeleníti a még megmaradt gombákat.

Frissíti az információs szoveget: szint, lépések, megmaradt gombák.

7. Kod egyszerűsítése

Egy tábla tömb (Button[,]) tarolja az összes mezőt.

Egy lista (List<Point>) tarolja a gombák pozícióit.

A figura pozícióját egy Point változóban tartjuk.

A SzabalyosLepes függvény ellenőrzi, hogy a figura mozgása megfelel-e a szint szabályainak.

Összegzés szóban

A jatek egy sakktablahoz hasonlo jatek, ahol mindig 1 figura van, es 5 gombat kell osszegyujteni. A figura a szinthez tartozo szabalyos lepeseivel mozoghat:

Bastya: sor/oszlop

Huszar: L lepés

Vezer: sor/oszlop/átló
A jatekos szabadon kattinthat, a gombak eltunik ha a figura ra lep, es ha minden gombat osszegyujtott, kovetkezik a kovetkezo szint. A tabla fekete-feher, egy mezőn csak 1 elem lehet, a lepesek szama is szamolodik.
