# Emulator_joc_cruce

# 🃏 Joc de Cruce (C# Console Application)

O implementare digitală în consolă a popularului joc de cărți **Cruce**, realizată în C#. Jocul este conceput pentru 4 jucători umani (care joacă de la același terminal) împărțiți în două echipe.

---

## 📋 Cuprins
1. [Reguli de Joc](#-reguli-de-joc)
2. [Sistemul de Punctaj](#-sistemul-de-punctaj)
3. [Instalare și Rulare](#-instalare-și-rulare)
4. [Instrucțiuni de Utilizare](#-instrucțiuni-de-utilizare)
5. [Logica Implementată](#-logica-implementată)

---

## 📖 Reguli de Joc

Jocul se desfășoară între 4 jucători organizați în două echipe:
* **Echipa 1:** Jucătorul 0 și Jucătorul 2.
* **Echipa 2:** Jucătorul 1 și Jucătorul 3.

### Desfășurarea unei mâini:
1.  **Împărțirea:** Fiecare jucător primește 6 cărți (din pachetul de 24: 2, 3, 4, 9, 10, As).
2.  **Licitarea (Auction):** Fiecare jucător estimează câte "puncte mari" (0-4) poate realiza echipa sa. Cine licitează cel mai mult alege tromful și începe jocul.
3.  **Jocul (Trick-taking):**
    * Prima carte jucată în prima tură stabilește **Tromful**.
    * **Regulă obligatorie:** Jucătorii trebuie să dea la culoare.
    * Dacă nu au culoarea cerută, sunt **obligați** să dea cu Tromf.
    * Dacă nu au nici culoare, nici tromf, pot da orice carte.
4.  **Finalul jocului:** Prima echipă care ajunge la **21 de puncte mari** câștigă meciul.

---

## 🧮 Sistemul de Punctaj

### Valorile Cărților (Puncte Mici)
Suma totală a punctelor mici este 120. Un "punct mare" se obține la fiecare 33 de puncte mici.

| Carte | Simbol | Puncte Mici | Putere (Ierarhie) |
| :--- | :---: | :---: | :---: |
| **As** | A | 11 | 6 (Cea mai mare) |
| **Zece** | 10 | 10 | 5 |
| **Patru** | 4 | 4 | 4 |
| **Trei** | 3 | 3 | 3 |
| **Doi** | 2 | 2 | 2 |
| **Nouă** | 9 | 0 | 1 (Cea mai mică) |

### Strigări (Bonusuri 20/40)
Dacă un jucător pune jos un 3 sau un 4 și are în mână perechea (3 și 4 de aceeași culoare):
* **40 puncte mici:** Dacă perechea este de culoarea Tromfului.
* **20 puncte mici:** Dacă perechea este de orice altă culoare.

---

## 🚀 Instalare și Rulare

### Cerințe:
* [.NET SDK](https://dotnet.microsoft.com/download) (versiune 5.0, 6.0 sau mai nouă).

### Pași:
1.  Salvează codul sursă într-un fișier numit `Program.cs`.
2.  Deschide un terminal în folderul respectiv.
3.  Inițializează un proiect nou (dacă nu ai unul):
    ```bash
    dotnet new console
    ```
4.  Rulează aplicația:
    ```bash
    dotnet run
    ```

---

## 🎮 Instrucțiuni de Utilizare

1.  **Start:** Introduceți numele celor 4 participanți.
2.  **Licitare:** Introduceți o cifră de la `0` la `4` pentru a licita sau tastați `P` pentru a pasa.
3.  **Alegerea cărții:** În timpul turei, programul va afișa cărțile din mâna ta cu un index (0, 1, 2...). Tastează numărul corespunzător cărții pe care vrei să o joci.
4.  **Validare:** Programul nu te va lăsa să joci o carte ilegală (ex: dacă ai culoare în mână dar încerci să dai altceva).

---

## 🛠 Logica Implementată

* **OOP:** Clase dedicate pentru `Card`, `Deck`, `Player`, `Team` și `Game`.
* **Shuffle:** Algoritm de amestecare a cărților folosind `Random` și `OrderBy`.
* **Validare:** Logica complexă pentru respectarea culorii și a tromfului în metoda `PlayRounds`.
* **Penalizări:** Dacă o echipă licitează (de ex. 2 puncte mari) dar la finalul mâinii realizează mai puțin, punctele licitate se scad din scorul lor total.

---

*Realizat ca proiect educațional pentru învățarea limbajului C#.*
