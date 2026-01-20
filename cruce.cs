using System;
using System.Collections.Generic;
using System.Linq;

namespace JocCruce
{
    enum Suit { Rosu, Duba, Verde, Ghinda } // culori/suite

    class Card
    {
        public int Rank { get; } // 2,3,4,9,10,11 (11=as)
        public Suit Suit { get; }
        public Card(int rank, Suit suit) { Rank = rank; Suit = suit; }
        public override string ToString()
        {
            string r = Rank switch { 
                11 => "A", 
                10 => "10", 
                9 => "9", 
                4 => "4", 
                3 => "3", 
                2 => "2", 
                _ => Rank.ToString() 
            };
            return $"{r} de {Suit}";
        }
        // 9 = 0 , alta_carte = valarea carte
        public int SmallPoints => Rank == 9 ? 0 : Rank;

        public int Power => Rank switch {
            9 => 1,
            2 => 2,
            3 => 3,
            4 => 4,
            10 => 5,
            11 => 6,
            _ => 0
        };
    }

    class Deck
    {
        private List<Card> cards = new();
        public Deck()
        {
            int[] ranks = { 2, 3, 4, 9, 10, 11 };
            foreach (Suit s in Enum.GetValues(typeof(Suit)))
                foreach (int r in ranks)
                    cards.Add(new Card(r, s));
        }
        public void Shuffle()
        {
            var rnd = new Random();
            cards = cards.OrderBy(_ => rnd.Next()).ToList();
        }
        public Card Draw()
        { 
            var c = cards[0]; 
            cards.RemoveAt(0); 
            return c; 
        }
    }

    class Player
    {
        public string Name { get; }
        public List<Card> Hand { get; } = new();
        public List<Card> WonCards { get; } = new();
        public Player(string name) 
        { 
            Name = name; 
        }
    }

    class Team
    {
        public string Name { get; }
        public Player P1 { get; }
        public Player P2 { get; }
        public int TotalScore { get; set; } = 0;

        public Team(string name, Player p1, Player p2)
        {
            Name = name;
            P1 = p1;
            P2 = p2;
        }

        public int SmallPoints => P1.WonCards.Sum(c => c.SmallPoints) + P2.WonCards.Sum(c => c.SmallPoints);
        public int BigPoints => SmallPoints / 33;
    }

    class Trick
    {
        public List<(Player player, Card card)> Placed = new();
    }

    class Game
    {
        public Player[] Players;
        public Team Team1, Team2;
        public Suit? Trump = null;
        public int ContractBid = 0;
        public Team BiddingTeam = null;

        public int BiddingWinnerPlayerIndex = -1;

        private int[] threeFourBonusPerPlayer = new int[4]; //strigarile

        public int StartingPlayerOffset { get; set; } = 0; 

        public Game(string[] playerNames)
        {
            if (playerNames.Length != 4) throw new ArgumentException("Trebuie sa avem 4 jucatori");
            Players = new Player[4];
            for (int i = 0; i < 4; i++) 
                Players[i] = new Player(playerNames[i]);
            Team1 = new Team("Team 1", Players[0], Players[2]); 
            Team2 = new Team("Team 2", Players[1], Players[3]); 
        }

        public void StartDeal()
        {
            Trump = null;
            ContractBid = 0;
            BiddingTeam = null;
            BiddingWinnerPlayerIndex = -1;
            Array.Clear(threeFourBonusPerPlayer, 0, threeFourBonusPerPlayer.Length);

            foreach (var pl in Players)
            {
                pl.Hand.Clear();
                pl.WonCards.Clear();
            }

            var deck = new Deck();
            deck.Shuffle();
            for (int i = 0; i < 6; i++)
                for (int p = 0; p < 4; p++)
                    Players[p].Hand.Add(deck.Draw());

            foreach (var pl in Players)
            pl.Hand.Sort((a, b) =>
            {
                int s = a.Suit.CompareTo(b.Suit);
                if (s != 0) return s;
                return b.Rank.CompareTo(a.Rank); 
            });
        }

        public void Auction()
        {
            Console.WriteLine("\nLicitatia incepe: ");
            Console.WriteLine("\nPe rand fiecare jucator poate PASA (P/p) sau licita un numar intre 0 si 4 (puncte mari estimate)");
            Console.WriteLine("\nO licitatie numerica trebuie sa fie STRICT mai mare decat cea mai mare licitatie cea mai mare.\n");

            int highest = -1;
            int highestPlayer = -1;

            for (int i = 0; i < 4; i++)
            {
                int pIndex = (StartingPlayerOffset + i) % 4;
                var player = Players[pIndex];
                Console.WriteLine($"\n{player.Name} cartile tale sunt : ");
                for (int k = 0; k < player.Hand.Count; k++)
                {
                    Console.WriteLine($"{k}: {player.Hand[k]}");
                }

                while (true)
                {
                    Console.Write($"{player.Name} e randul tau sa strigi (> {highest} sau P pentru pass, max 4): ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Introducere invalita, incarca cu ceva valid acum");
                        continue;
                    }

                    input = input.Trim();
                    if (input.Equals("P", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"{Players[i].Name} a spus pass");
                        break; 
                    }

                    if (!int.TryParse(input, out int bid))
                    {
                        Console.WriteLine("Te rog sa introducei un numar valid sau p/P pentru pass");
                        continue;
                    }

                    if (bid < 0 || bid > 4)
                    {
                        Console.WriteLine("Ai licitat insuficient sau prea mult. Incearca o valoare de la 0 la 4");
                        continue;
                    }

                    if (bid <= highest)
                    {
                        Console.WriteLine($"Daca nu poti licita mai mult de {highest} te rog sa pasezi (P/p)");
                        continue;
                    }

                    highest = bid;// actualizam bidul
                    highestPlayer = i; //jucatorul cu bidul actualizat
                    break;
                }
            }

            if (highestPlayer == -1)
            {
                //situatie toti au pasat deci exhiopele nu au obligatie de punte, primul care a alicitat incepe 
                ContractBid = 0;
                BiddingTeam = Team1;
                BiddingWinnerPlayerIndex = 0;
                Console.WriteLine("Toti jucatorii au pasat asa ca nici o echipa nu e obligata la un numar de puncte. Prima persoaa care a licitat da prima jos carte");
            }
            else
            {
                ContractBid = highest;
                BiddingTeam = (highestPlayer % 2 == 0) ? Team1 : Team2;
                BiddingWinnerPlayerIndex = highestPlayer;
                Console.WriteLine($"Castigatorul licitatiei: {Players[highestPlayer].Name} cu {highest} din echipa : {BiddingTeam.Name}");
            }
        }

        private int DetermineTrickWinner(Trick trick, int leaderIndex, bool isFirstTrick)
        {
            Suit leadSuit = trick.Placed[0].card.Suit;
            var trumps = trick.Placed.Where(p => p.card.Suit == Trump).ToList();
            (Player player, Card card) winner;
            if (trumps.Any())
            {
                winner = trumps.OrderByDescending(x => x.card.Power).First();
            }
            else
            {
                var inLead = trick.Placed.Where(p => p.card.Suit == leadSuit);
                winner = inLead.OrderByDescending(x => x.card.Power).First();
            }
            int idx = Array.IndexOf(Players, winner.player);
            return idx;
        }

        public void PlayRounds()
        {
            Console.WriteLine("\nSe joaca 6 ture (pana se termina cartile din mana) la fiecare tura jucatorii aleg o carte din mana (indexul carti pe care vrei sa o dai jos)");

            int leader;
            if (BiddingWinnerPlayerIndex >= 0 && BiddingWinnerPlayerIndex < Players.Length)
            {
                leader = BiddingWinnerPlayerIndex;
            }
            else
            {
                leader = 0;
            }

            bool isFirstTrick = true;

            for (int round = 1; round <= 6; round++)
            {
                Console.WriteLine($"\n Tura {round} ");
                var trick = new Trick();
                for (int i = 0; i < 4; i++)
                {
                    int pIndex = (leader + i) % 4;
                    var player = Players[pIndex];

                    Console.WriteLine($"\n{player.Name} cartile tale:");
                    for (int k = 0; k < player.Hand.Count; k++) Console.WriteLine($"{k}: {player.Hand[k]}");

                    int choice = -1;
                    while (true)
                    {
                        Console.Write($"{player.Name} alege ce carte dai prin alegerea indexului : (0..{player.Hand.Count - 1}): ");
                        if (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice >= player.Hand.Count)
                        {
                            Console.WriteLine("Index ales nu exista incearca iar");
                            continue;
                        }

                        //conditia sa dai la culoare , daca nu tromf, daca nu ce vrei
                        if (i > 0)
                        {
                            Suit leadSuit = trick.Placed[0].card.Suit;
                            bool hasLeadSuit = player.Hand.Any(c => c.Suit == leadSuit);

                            if (hasLeadSuit)
                            {
                                if (player.Hand[choice].Suit != leadSuit)
                                {
                                    Console.WriteLine($"Trebuie sa dai la culoare {leadSuit} alege un index i care sa fie culoarea cartii date in acesta tura");
                                    continue;
                                }
                            }
                            else if (Trump != null)
                            {
                                bool hasTrump = player.Hand.Any(c => c.Suit == Trump);
                                if (hasTrump && player.Hand[choice].Suit != Trump)
                                {
                                    Console.WriteLine($"Nu ai {leadSuit} dar ai tromf {Trump}. Trebuie sa joci o carte de tromf");
                                    continue;
                                }
                            }
                        }
                        break;
                    }
                    var played = player.Hand[choice];

                    if (round == 1 && i == 0 && Trump == null)
                    {
                        Trump = played.Suit;
                        Console.WriteLine($"Trump stabilit (pe baza primei carti puse): {Trump}");
                    }

                    if (i == 0 && (played.Rank == 3 || played.Rank == 4))//verificam pentru strigare de 40 sau 20
                    {
                        int otherRank = (played.Rank == 3) ? 4 : 3;
                        bool hasOtherInSameSuit = player.Hand.Any(c => c.Suit == played.Suit && c.Rank == otherRank);
                        if (hasOtherInSameSuit)
                        {
                            int bonusSmall = (Trump != null && played.Suit == Trump) ? 40 : 20;
                            threeFourBonusPerPlayer[pIndex] += bonusSmall;
                            Console.WriteLine($"BONUS 3-4: {player.Name} primeste {bonusSmall} puncte mici (culoare {(played.Suit == Trump ? "tromf" : "netromf")})");
                        }
                    }

                    player.Hand.RemoveAt(choice);
                    trick.Placed.Add((player, played));
                    Console.WriteLine($"{player.Name} a pus {played}");
                }

                int winnerIdx = DetermineTrickWinner(trick, leader, isFirstTrick);
                isFirstTrick = false;
                var winnerPlayer = Players[winnerIdx];
                Console.WriteLine($"Castigatorul turei: {winnerPlayer.Name}");

                winnerPlayer.WonCards.AddRange(trick.Placed.Select(x => x.card));

                leader = winnerIdx;
            }
        }

        public void TallyAndShowResults()
        {
            Console.WriteLine("\n Rezultate pentru mana curenta:");

            // bonus 3-4 pe echipe, in puncte mici
            int team1BonusSmall = threeFourBonusPerPlayer[0] + threeFourBonusPerPlayer[2];
            int team2BonusSmall = threeFourBonusPerPlayer[1] + threeFourBonusPerPlayer[3];

            int team1SmallTotal = Team1.SmallPoints + team1BonusSmall;
            int team2SmallTotal = Team2.SmallPoints + team2BonusSmall;

            int team1BigThisRound = team1SmallTotal / 33;
            int team2BigThisRound = team2SmallTotal / 33;

            Console.WriteLine($"{Team1.Name} - puncte mici: {Team1.SmallPoints} + {team1BonusSmall} (3-4) = {team1SmallTotal}, puncte mari (runda): {team1BigThisRound}");
            Console.WriteLine($"{Team2.Name} - puncte mici: {Team2.SmallPoints} + {team2BonusSmall} (3-4) = {team2SmallTotal}, puncte mari (runda): {team2BigThisRound}");

            Console.WriteLine($"Echipa care a castigat licitatia: {BiddingTeam.Name} (licitatie de : {ContractBid})");
            Team other = (BiddingTeam == Team1) ? Team2 : Team1;

            int biddingRoundScore;
            int otherRoundScore;

            int biddingTeamBig = (BiddingTeam == Team1) ? team1BigThisRound : team2BigThisRound;
            int otherTeamBig = (other == Team1) ? team1BigThisRound : team2BigThisRound;

            if (biddingTeamBig >= ContractBid)
            {
                //licitatie indeplinita
                biddingRoundScore = biddingTeamBig;
                otherRoundScore = otherTeamBig;

                Console.WriteLine("Licitatie indeplinit!");
                Console.WriteLine($"{BiddingTeam.Name} primeste {biddingRoundScore} puncte mari");
                Console.WriteLine($"{other.Name} primeste {otherRoundScore} puncte mari");
            }
            else
            {
                //licitatie neindelinita 
                biddingRoundScore = ContractBid;
                otherRoundScore = otherTeamBig;

                Console.WriteLine("Licitatie neindeplinit! Se scad puncte la echipa cu licitatia castigata");
                Console.WriteLine($"{BiddingTeam.Name}: puncte mari inainte de penalizare = {biddingTeamBig}, dupa penalizare (runda) = - {biddingRoundScore}");
                Console.WriteLine($"{other.Name}: primeste {otherRoundScore} puncte mari (cat a realizat in aceasta runda)");
            }

            BiddingTeam.TotalScore = (biddingTeamBig >= ContractBid) ? BiddingTeam.TotalScore + biddingRoundScore : BiddingTeam.TotalScore - biddingRoundScore;
            other.TotalScore += otherRoundScore;

            Console.WriteLine("\nScor TOTAL dupa aceasta mana:");
            Console.WriteLine($"{Team1.Name}: {Team1.TotalScore} puncte mari totale");
            Console.WriteLine($"{Team2.Name}: {Team2.TotalScore} puncte mari totale");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine(" Jocul de cruce ");
            string[] names = new string[4];
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Nume jucator {i} : ");
                names[i] = Console.ReadLine() ?? $"J{i}";
            }

            var game = new Game(names);

            while (game.Team1.TotalScore < 21 && game.Team2.TotalScore < 21)
            {
                game.StartDeal();
                game.Auction();
                game.PlayRounds();
                game.TallyAndShowResults();
                game.StartingPlayerOffset = (game.StartingPlayerOffset + 1) % 4;

                Console.WriteLine("\nApasa enter pentru a continua la urmatoarea mana");
                Console.ReadLine();
            }

            Console.WriteLine("\n JOCUL S A TERMINAT ");
            if (game.Team1.TotalScore >= 21 || game.Team2.TotalScore >= 21)
            {
                Console.WriteLine($"Ambele echipe au ajuns la sau au depasit 21. Scor final - {game.Team1.Name}: {game.Team1.TotalScore}, {game.Team2.Name}: {game.Team2.TotalScore}");
            }
            else if (game.Team1.TotalScore >= 21)
            {
                Console.WriteLine($"Castigator: {game.Team1.Name} cu {game.Team1.TotalScore} puncte mari! (\"{game.Team2.Name}\" are {game.Team2.TotalScore})");
            }
            else
            {
                Console.WriteLine($"Castigator: {game.Team2.Name} cu {game.Team2.TotalScore} puncte mari! (\"{game.Team1.Name}\" are {game.Team1.TotalScore})");
            }

            Console.WriteLine("Apasa enter pentru a iesi");
            Console.ReadLine();
        }
    }
}

