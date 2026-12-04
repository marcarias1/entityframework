using RefugiAnimals.Models;
using RefugiAnimalsMarcArias.Data;
using RefugiAnimalsMarcArias.Models;
using RefugiAnimalsMarcArias.Service;

namespace InstitutApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var ctx = new RefugiContext())
            {
                ctx.Database.EnsureDeleted();
                ctx.Database.EnsureCreated();

                var luna = new Animal()
                {
                    Nom = "Luna", Especie = Especie.GOS, EsFemella = true, Pes = 22.5,
                    DataNaixement = new DateTime(2020, 3, 14), DataEntrada = new DateTime(2025, 2, 10),
                    Xip = new Xip() { Codi = "724098100000001" }
                };
                var scooby = new Animal()
                {
                    Nom = "Scooby", Especie = Especie.GOS, EsFemella = false, Pes = 31,
                    DataNaixement = new DateTime(2019, 7, 2), DataEntrada = new DateTime(2024, 11, 5),
                    Xip = new Xip() { Codi = "724098100000002" }
                };
                var lassie = new Animal()
                {
                    Nom = "Lassie", Especie = Especie.GOS, EsFemella = true, Pes = 12.8,
                    DataNaixement = new DateTime(2023, 1, 20), DataEntrada = new DateTime(2025, 9, 1),
                    Xip = new Xip() { Codi = "724098100000003" }
                };
                var milu = new Animal()
                {
                    Nom = "Milú", Especie = Especie.GOS, EsFemella = false, Pes = 18,
                    DataNaixement = new DateTime(2021, 5, 9), DataEntrada = new DateTime(2024, 6, 15),
                    Xip = new Xip() { Codi = "724098100000004" }
                };

                // 3 gats
                var felix = new Animal()
                {
                    Nom = "Felix", Especie = Especie.GAT, EsFemella = false, Pes = 3.9,
                    DataNaixement = new DateTime(2022, 4, 11), DataEntrada = new DateTime(2025, 3, 22),
                    Xip = new Xip() { Codi = "724098100000005" }
                };
                var duquessa = new Animal()
                {
                    Nom = "Duquessa", Especie = Especie.GAT, EsFemella = true, Pes = 4.2,
                    DataNaixement = new DateTime(2021, 12, 1), DataEntrada = new DateTime(2024, 12, 30),
                    Xip = new Xip() { Codi = "724098100000006" }
                };
                var garfield = new Animal()
                {
                    Nom = "Garfield", Especie = Especie.GAT, EsFemella = false, Pes = 5.6,
                    DataNaixement = new DateTime(2018, 8, 17), DataEntrada = new DateTime(2025, 7, 7),
                    Xip = new Xip() { Codi = "724098100000007" }
                };

                // 1 conill i 1 au
                var bugs = new Animal()
                {
                    Nom = "Bugs", Especie = Especie.CONILL, EsFemella = false, Pes = 1.8,
                    DataNaixement = new DateTime(2024, 2, 3), DataEntrada = new DateTime(2025, 5, 12),
                    Xip = new Xip() { Codi = "724098100000008" }
                };
                var piolin = new Animal()
                {
                    Nom = "Piolin", Especie = Especie.AU, EsFemella = false, Pes = 0.3,
                    DataNaixement = new DateTime(2023, 9, 25), DataEntrada = new DateTime(2025, 8, 19),
                    Xip = new Xip() { Codi = "724098100000009" }
                };


                var animalss = new Animal[] { piolin, bugs, garfield, duquessa, felix, milu, lassie, scooby, luna };

                foreach (var a in animalss)
                {
                    if (a.Pes > 0 && a.Pes <= 100)
                    {
                        ctx.Animal.Add(a);
                    }
                }


                ctx.SaveChanges();
                Console.WriteLine("\n=== DADES INSERIDES ===");
                List<Animal> llista = ctx.Animal.ToList();
                foreach (Animal a in llista)
                {
                    Console.WriteLine($"{a}, xip: {a.Xip.Codi}");
                }
            }

            //Exercici 1 - Obtenir animals disponibles per espècie
            using (var ctx3 = new RefugiContext())
            {
                Console.WriteLine("\n=== EXERCICI 1: LLISTAT D'ANIMALS DISPONIBLES PER ESPÈCIE ===");
                AnimalService animalService = new AnimalService(ctx3);

                //Obtenir animals disponibles de la espècie GOS
                List<Animal> animals = animalService.GetDisponibles(Especie.GOS);
                if (animals.Count == 0)
                {
                    Console.WriteLine($"No hi ha animals de la especie GOS");
                }
                else
                {
                    Console.WriteLine($"Hi ha {animals.Count} animals de la especie GOS");
                    foreach (var a in animals)
                    {
                        Console.WriteLine($"{a}");
                    }
                }

                //Obtenir animals disponibles de l'espècie ALTRES
                List<Animal> altres = animalService.GetDisponibles(Especie.ALTRES);
                if (altres.Count == 0)
                {
                    Console.WriteLine("No hi ha animals disponibles de l'espècie ALTRES");
                }
                else
                {
                    foreach (var a in altres)
                    {
                        Console.WriteLine($"{a}");
                    }
                }
            }

            //Exercici 2 - Inserim dos adoptants
            using (var ctx4 = new RefugiContext())
            {
                ctx4.Adoptant.Add(new Adoptant()
                    { DNI = "12345678Z", Nom = "Marta", Cognoms = "Puig Soler", TeJardi = true });
                ctx4.Adoptant.Add(new Adoptant()
                    { DNI = "87654321X", Nom = "Pau", Cognoms = "Ferrer Vidal", TeJardi = false });
                ctx4.SaveChanges();

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx4.ChangeTracker.Clear();

                AdoptantService adoptantService = new AdoptantService(ctx4);
                Console.WriteLine("\n=== EXERCICI 2: LLISTAT D'ADOPTANTS ===");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            //Exercici 3 - Adopció d'animals
            using (var ctx5 = new RefugiContext())
            {
                AdoptantService adoptantService = new AdoptantService(ctx5);
                Console.WriteLine("\n=== EXERCICI 3: ADOPTEM ANIMALS  ===");
                adoptantService.Adoptar("00000000A", "724098100000001"); // l'adoptant no existeix
                adoptantService.Adoptar("12345678Z", "000000000000000"); // l'animal no existeix
                adoptantService.Adoptar("87654321X", "724098100000001"); // l'adoptant no te jardí
                adoptantService.Adoptar("12345678Z", "724098100000001"); // tot correcte, s'adopta
                adoptantService.Adoptar("87654321X", "724098100000001"); // l'animal ja esta adoptat

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx5.ChangeTracker.Clear();

                //Mostrem llistat d'adoptants
                Console.WriteLine("\nMostrem llistat d'adoptants actualitzada:");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            using (var ctx6 = new RefugiContext())
            {
                Console.WriteLine("\n=== EXERCICI 4: RETORN D'ANIMALS ===");
                AdoptantService adoptantService = new AdoptantService(ctx6);
                adoptantService.Retornar("724098100000001"); //es retorna un adoptat
                adoptantService.Retornar("724098100000007"); //es retorna un NO adoptat
                adoptantService.Retornar("000000000000000"); //es retorna que no existeix

                //Mostrem llistat d'adoptants
                Console.WriteLine("\nMostrem llistat d'adoptants actualitzada:");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            using (var ctx7 = new RefugiContext())
            {
                var animalService = new AnimalService(ctx7);
                var adoptantService = new AdoptantService(ctx7);

                Console.WriteLine("\n=== A1: LÍMIT DE 3 ===");
                foreach (Animal a in animalService.GetDisponibles(Especie.GOS))
                {
                    adoptantService.Adoptar("12345678Z", a.Xip.Codi); // els tres primers, true; el quart, false (límit)
                }

                ctx7.ChangeTracker.Clear(); // abans de llegir: buida el que EF recorda
                Adoptant marta = ctx7.Adoptant.First(ad => ad.DNI == "12345678Z");
                Console.WriteLine($"{marta.Nom} té {marta.Animals.Count} animals");
            }

            using (var ctx8 = new RefugiContext())
            {
                var adoptantService = new AdoptantService(ctx8);
                adoptantService.Adoptar("87654321X",
                    "724098100000006"); // el Pau adopta un gat (canvia el codi pel d'un gat teu)

                Console.WriteLine("\n=== A2: LLISTAT D'ADOPTANTS ===");
                foreach (int min in new[] { 1, 2, 5 })
                {
                    Console.WriteLine($"Adoptants amb {min} animals o més:");
                    List<Adoptant> llista = adoptantService.LlistatAdoptants(min);
                    if (llista.Count == 0)
                    {
                        Console.WriteLine("  cap");
                    }

                    foreach (Adoptant ad in llista)
                    {
                        Console.WriteLine($"  {ad.Nom} {ad.Cognoms}: {ad.Animals.Count} animals");
                    }
                }
            }

            using (var ctx9 = new RefugiContext())
            {
                var animalService = new AnimalService(ctx9);

                Console.WriteLine("\n=== A3: CERCA PER NOM ===");
                foreach (string text in new[] { "lu", "LU", "Lu" })
                {
                    List<Animal> trobats = animalService.CercaPerNom(text);
                    Console.WriteLine(
                        $"\"{text}\": {trobats.Count} trobats · {string.Join(", ", trobats.Select(a => a.Nom))}");
                }
            }
            
            
            using (var ctxFamilia = new RefugiContext())
            {
                var nala = new Animal()
                {
                    Nom = "Nala", Especie = Especie.GOS, EsFemella = true, Pes = 22,
                    DataNaixement = DateTime.Today.AddYears(-9),
                    Xip = new Xip() { Codi = "724098100000011" },
                    Mare = null
                };
                var coco = new Animal()
                {
                    Nom = "Coco", Especie = Especie.GOS, EsFemella = true, Pes = 18,
                    DataNaixement = DateTime.Today.AddYears(-5),
                    Xip = new Xip() { Codi = "724098100000012" },
                    Mare = nala
                };
                var rocky = new Animal()
                {
                    Nom = "Rocky", Especie = Especie.GOS, EsFemella = false, Pes = 5,
                    DataNaixement = DateTime.Today.AddMonths(-4),
                    Xip = new Xip() { Codi = "724098100000013" },
                    Mare = coco
                };
                var bimba = new Animal()
                {
                    Nom = "Bimba", Especie = Especie.GOS, EsFemella = true, Pes = 4.5,
                    DataNaixement = DateTime.Today.AddMonths(-4),
                    Xip = new Xip() { Codi = "724098100000014" },
                    Mare = coco
                };

                ctxFamilia.Add(nala);
                ctxFamilia.Add(coco);
                ctxFamilia.Add(rocky);
                ctxFamilia.Add(bimba);
                ctxFamilia.SaveChanges();



            }
            
            using (var ctx7 = new RefugiContext())
            {
                //Exercici 3 - Mostrar animals
                Console.WriteLine("\n=== EXERCICI 3: MOSTEM LLISTA D'ANIMALS AMB MARES I CRIES ===");
                AnimalService animalService = new AnimalService(ctx7);
                animalService.MostraAnimal("724098100000011");
                animalService.MostraAnimal("724098100000012");
                animalService.MostraAnimal("724098100000014");
            }
            
            using (var ctx8 = new RefugiContext())
            {
                //Exercici 4 - Canviem de mare
                Console.WriteLine("\n=== EXERCICI 4: CANVIEM DE MARE ===");
                AnimalService animalService = new AnimalService(ctx8);
                animalService.CanviarMare("000000000000000", "724098100000011");   // la cria no existeix
                animalService.CanviarMare("724098100000013", "000000000000000");   // la mare no existeix
                animalService.CanviarMare("724098100000014", "724098100000013");   // la mare és mascle (el Rocky)
                animalService.CanviarMare("724098100000012", "724098100000012");   // la Coco no pot ser la seva pròpia mare
                animalService.CanviarMare("724098100000013", "724098100000012");   // el Rocky ja té la Coco de mare
                animalService.CanviarMare("724098100000013", "724098100000011");   // tot correcte: el Rocky passa a tenir la Nala de mare
                animalService.CanviarMare("724098100000014", null);                // tot correcte: la Bimba es queda sense mare

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx8.ChangeTracker.Clear();

                Console.WriteLine("\nMostrem com ha quedat a la BD:");
                animalService.MostraAnimal("724098100000011");
                animalService.MostraAnimal("724098100000012");
                animalService.MostraAnimal("724098100000014");
            }
            
            using (var ctxVoluntaris = new RefugiContext()){
                List<Animal> animals = ctxVoluntaris.Animal.OrderBy(a => a.AnimalID).Take(3).ToList();

                var aina = new Voluntari() { Nom = "Aina", Torn = Torn.MATI };
                var joan = new Voluntari() { Nom = "Joan", Torn = Torn.TARDA };
                var nuria = new Voluntari() { Nom = "Núria", Torn = Torn.CAP_DE_SETMANA };    // sense animals de moment
                ctxVoluntaris.Voluntari.AddRange(aina, joan, nuria);
                ctxVoluntaris.SaveChanges();
                /*aina.Animals.Add(animals[0]);
                aina.Animals.Add(animals[1]);
                joan.Animals.Add(animals[2]);
                ctxVoluntaris.Voluntari.AddRange(aina, joan, nuria);

                ctxVoluntaris.SaveChanges();*/

            }

            /*using (var ctxVoluntaris = new RefugiContext())
            {
                VoluntariService voluntariService = new VoluntariService(ctxVoluntaris);

                Console.WriteLine("\n=== ASSIGNAR ANIMAL ===");
                
                voluntariService.AssignarAnimal("juancarlosVI", "724098100000009"); // nom de voluntari que no existeix
                voluntariService.AssignarAnimal("Aina", "7240981003333009"); // animal que no existeix;
                voluntariService.AssignarAnimal("Aina", "724098100000009"); // Animal que Ja té.
                voluntariService.AssignarAnimal("Aina", "724098100000006"); // Animal ja adoptat
                voluntariService.AssignarAnimal("Aina", "724098100000013"); // Correcte
                voluntariService.AssignarAnimal("Aina", "724098100000011"); // Correcte
                voluntariService.AssignarAnimal("Aina", "724098100000012"); // Correcte
                voluntariService.AssignarAnimal("Aina", "724098100000014"); // MAXIM d'animals!!

                
                
                Console.WriteLine("\n=== DESASSIGNAR ANIMAL ===");

                voluntariService.DesassignarAnimal("juancarlosVI", "724098100000009"); // nom de voluntari que no existeix
                voluntariService.DesassignarAnimal("Aina", "7240981003333009"); // animal que no existeix;
                voluntariService.AssignarAnimal("Aina", "724098100000013"); // Correcte
                voluntariService.DesassignarAnimal("Aina", "724098100000012"); // Animal que no té.
                voluntariService.DesassignarAnimal("Aina", "724098100000009"); // Correcte
                
                //ctxVoluntaris.SaveChanges();


                AnimalService animalService = new AnimalService(ctxVoluntaris);
                
                Console.WriteLine("\n=== PER ESPECIE ===");
                
                animalService.EstadistiquesPerEspecie();
                
                
                // PART C
                //Animal? nala = ctxVoluntaris.Animal.FirstOrDefault(a=>a.Nom == "Nala");
                //Console.WriteLine(nala);
                //ctxVoluntaris.Animal.Remove(nala);
                // ctxVoluntaris.SaveChanges();
                // Console.WriteLine($"Conte nala la bbdd despres de guardar? { ctxVoluntaris.Animal.Contains(nala)}");
                // AMb null funciona ja que el posa ne Null, amb Restrict salta expeció de que violem la clau forana.   
                
                //Adoptant? a = ctxVoluntaris.Adoptant.FirstOrDefault(a=> a.AdoptantID == 1);
                //ctxVoluntaris.Adoptant.Remove(a);
                //ctxVoluntaris.SaveChanges();
                // deixa el estatadoptat en true pero el AdoptantID es null


                // Animal? animal = ctxVoluntaris.Animal.FirstOrDefault(a=>a.AnimalID == 2);
                // Console.WriteLine(animal);
                //ctxVoluntaris.Animal.Remove(animal);
                //ctxVoluntaris.SaveChanges();
                // Desapareix la relació;
                
                // COMPLETA
                Console.WriteLine("\n=== PER ESPECIE ===");
                //animalService.ResumEspecies(1);
            }

            using (var ctxAnimal = new RefugiContext())
            {
                AdoptantService service = new AdoptantService(ctxAnimal);

                service.Adoptar("12345678Z", "724098100000011");

                AnimalService sA = new AnimalService(ctxAnimal);

                List<Animal> animals = sA.AnimalPendents();
                Console.WriteLine("\n=== Animals Sense adoptar o amb cries sense adoptar ===");
                animals.ForEach(a => Console.WriteLine(a.ToString()));
                

                
                Console.WriteLine("\n=== Voluntaris amb menys d'1 animal ===");

                VoluntariService vS = new VoluntariService(ctxAnimal);
                
                vS.LlistaVoluntaris(1);
            }

            using (var ctxVisites = new RefugiContext())
            {
                VisitaService s = new VisitaService(ctxVisites);
                Console.WriteLine("\n=== VISITES ===");

                s.GenerarVisites(20);

                                
                // Amb cascade, s'eliminan tots els registres relacionats amb l'animal, amb restrcit no pot;

                ctxVisites.SaveChanges();
            }*/


            using (var ctxSeniors = new RefugiContext())
            {
                VoluntariService voluntariService = new VoluntariService(ctxSeniors);
                

                Console.WriteLine("\n=== ASSIGNAR ANIMAL ===");
                
                voluntariService.AssignarAnimal("Núria", "724098100000011"); 
                
                voluntariService.AssignarAnimal("Joan", "724098100000012");
                ctxSeniors.SaveChanges();
                List<Voluntari> voluntaris = voluntariService.VoluntariDeSeniors();
                
                voluntaris.ForEach(a => Console.WriteLine(a.ToString()));
                
            }
            using (var ctxVisites = new RefugiContext())
            {
                VisitaService s = new VisitaService(ctxVisites);
                
                s.GenerarVisites(20);
                
                ctxVisites.SaveChanges();
                
                s.EstadistiquesPerMotiu();
                
                s.EstadistiquesPerMes();
            }

            

            






        }
    }
}