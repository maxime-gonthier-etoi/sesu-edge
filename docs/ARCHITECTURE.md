# Architecture et maintenance

Le code C# reste volontairement compatible avec le compilateur C# 5 de .NET Framework. Les étapes sont séparées comme une séquence d'automatisme : lecture, contrôle, traitement, restitution.

| Fichier | Responsabilité |
| --- | --- |
| `src/Program.cs` | Point d'entrée, modes interface ou autotest |
| `src/Core/Catalog.cs` | Lecture du cache GZip/XML, filtrage, interopérabilité catalogue SESU |
| `src/Core/Models.cs` | Structures sérialisables entre AppDomains |
| `src/Core/EdgeLauncher.cs` | Détection du navigateur, validation finale et transmission d'un lien |
| `src/Core/SelfTest.cs` | Tests hors ligne sans données réelles |
| `src/UI/MainForm.cs` | Événements et séquence de lecture/envoi |
| `src/UI/MainForm.Designer.cs` | Placement des contrôles, éditable avec le concepteur |
| `src/UI/MainForm.resx` | Ressources du formulaire |
| `SESU-Edge.sln` / `SESU-Edge.csproj` | Solution et projet .NET Framework 4.8, x86 |
| `src/Assets/` | Logo et icône embarqués dans l'EXE |

## Séquence

1. **Lecture** : lire en partage le fichier `%LOCALAPPDATA%\Schneider Electric\Software Update\UpdateManagerData`. Refuser un contrôle inachevé. Retenir `IsHidden=false` et `NumberNotFetchedDuringChecks=0`.
2. **Catalogue** : charger les bibliothèques déjà installées dans un AppDomain isolé, avec le fichier de configuration officiel. Lire les produits déclarés et appeler `SesuConnect.GetUpdates` sur le serveur de production. Le moteur SESU conserve ses propres validations.
3. **Comparaison** : comparer les identifiants avec le cache ; dédupliquer et signaler les éléments manquants. Vérifier que le cache n'a pas changé entre le début et la fin.
4. **Restitution** : afficher les résultats et les cas non pris en charge.
5. **Envoi** : vérifier les URL autorisées et transmettre au navigateur une par une (900 ms de séparation). Le bouton arrêter annule les liens non encore transmis, pas les téléchargements déjà lancés.

## Maintenance

Les interfaces SESU sont utilisées par réflexion afin d'éviter une référence de compilation à des composants propriétaires. Une méthode de lecture des produits est résolue par signature ; si la bibliothèque change, ne pas deviner : revérifier sa compatibilité. Ne jamais compenser une erreur en affaiblissant la validation des certificats ou des métadonnées.

Le code ne cherche pas à reproduire tous les cas de SESU (priorités, mises à jour forcées, manifestes). Une nouvelle version de SESU doit être testée avant d'être annoncée compatible.
