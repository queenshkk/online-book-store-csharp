# OnlineBookStore - API REST
## Présentation
OnlineBookStore est une API REST développée en C# pour la gestion d'une librairie en ligne.

## Fonctionnalités
- Gestion des livres et des auteurs.
- Consultation des catégories et des clients.
- Recherche de livres par auteur, catégorie, prix et disponibilité.
- Gestion des paniers et de leurs articles.
- Calcul du montant des paniers.
- Gestion des livres et des stocks des vendeurs.
- Consultation de l'historique des achats des clients.

## Technologies utilisées
- C# / ASP.NET Core
- Entity Framework Core
- SQL Server
- Mapperly
- Scalar
- Postman

## Architecture
Le projet est divisé en quatre couches :

- `Domain` : entités.
- `Application` : DTO, mappers et services.
- `Infrastructure` : repositories, configurations, migrations et initialisation des données.
- `Presentation` : contrôleurs de l'API.

## Modèle de données
La base de données contient huit entités : Book, Author, Subject, Client, Caddy, CaddyItem, Seller et SellerItem.

## Installation et lancement
1. Cloner le dépôt.
2. Ouvrir la solution `OnlineBookStore.sln`.
3. Restaurer les packages NuGet.
4. Vérifier la chaîne de connexion dans `appsettings.json`.
5. Appliquer les migrations avec `dotnet ef database update`.
6. Lancer le projet.

Les données initiales sont chargées à partir des fichiers CSV présents dans le dossier `Data`.

## Documentation et tests
La documentation de l'API est accessible via Scalar. Les endpoints peuvent être testés avec Postman.
