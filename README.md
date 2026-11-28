# OnlineBookStore
## Présentation
OnlineBookStore est une API REST développée en C# permettant la gestion d'une librairie en ligne.

## Fonctionnalités
- Gestion des livres et des auteurs.
- Consultation des catégories et des clients.
- Recherche de livres avec différents filtres.
- Gestion des paniers et de leurs articles.
- Gestion des associations entre vendeurs et livres.
- Gestion des stocks et validation des données.

## Technologies utilisées
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Mapperly
- Scalar
- Postman

## Architecture
Le projet repose sur une architecture organisée en quatre couches :
- **Domain** : entités.
- **Application** : DTO, mappers et services.
- **Infrastructure** : repositories, configurations et accès aux données.
- **Presentation** : contrôleurs REST.

## Installation
1. Cloner le dépôt.
2. Ouvrir la solution `OnlineBookStore.sln`.
3. Restaurer les packages NuGet.
4. Configurer la chaîne de connexion dans `appsettings.json`.
5. Exécuter `dotnet ef database update` depuis le dossier du projet.
6. Lancer l'application.

Les données initiales sont chargées automatiquement à partir des fichiers CSV.

## Tests
Les endpoints peuvent être testés avec Postman ou Scalar.
