# Modifier l'interface dans Visual Studio Community 2026

Le projet est une application Windows Forms **.NET Framework 4.8, x86**. La solution permet de modifier l'IHM sans réécrire la récupération des mises à jour.

## Prérequis sur le poste de développement

Dans Visual Studio Installer, vérifier la charge de travail **Développement Desktop .NET** et le pack de ciblage / SDK .NET Framework 4.8. Le fichier `.vsconfig` contient les composants nécessaires. Ne pas convertir le projet vers .NET 8/9/10 ou .NET Framework 4.8.1 : l'EXE doit continuer à fonctionner sur Windows 7 SP1 x86.

Le poste de développement n'a pas besoin de SESU ni d'Edge pour ouvrir le concepteur. Les bibliothèques Schneider ne sont chargées qu'au moment de la recherche réelle dans la VM.

## Ouvrir le concepteur

1. Cloner le dépôt ou actualiser la copie locale.
2. Double-cliquer sur `SESU-Edge.sln`.
3. Dans l'Explorateur de solutions, développer le projet, puis `src` > `UI`.
4. Faire un clic droit sur `MainForm.cs` > **Afficher le concepteur** ou utiliser **Maj+F7**.
5. Se servir de la **Boîte à outils** (Ctrl+Alt+X) et de la fenêtre **Propriétés** (F4). Enregistrer avec Ctrl+S.

La fenêtre est organisée en conteneurs : en-tête (logo et titre), barre de boutons, grille, résumé, barre d'actions et statut. Les conteneurs `TableLayoutPanel` et `FlowLayoutPanel` repositionnent les éléments automatiquement en fonction de la taille de la fenêtre. Pour réorganiser les éléments les déplacer d'une cellule à l'autre, ou modifier les propriétés `Dock`, `Anchor`, `Margin`, `Padding` et les styles de lignes/colonnes.

On peut modifier les textes, couleurs, polices, positions, tailles, ajouter des contrôles et personnaliser les menus. Conserver les contrôles utilisés par le code métier et les cinq colonnes de la grille tant que leur logique n'est pas adaptée. Le logo et l'icône sont enregistrés dans les ressources du formulaire et incorporés à l'exécutable.

### Où modifier quoi ?

| Fichier | Rôle |
| --- | --- |
| `MainForm.cs` | Traitement des événements et logique de l'interface |
| `MainForm.Designer.cs` | Propriétés et placement des contrôles, générés par le concepteur |
| `MainForm.resx` | Images et ressources graphiques |
| `Catalog.cs` | Lecture du cache et interrogation du catalogue SESU |
| `EdgeLauncher.cs` | Transmission des liens HTTPS à Edge |

Le projet active le concepteur Windows Forms hors processus pour faciliter la conception d'un EXE x86 depuis Visual Studio 64 bits. Si Visual Studio demande de recharger le projet, accepter. Voir [le dépannage 32 bits de Microsoft](https://learn.microsoft.com/dotnet/desktop/winforms/visualstudio/troubleshoot-32bit).

## Compiler et tester

Sélectionner **Release | x86** dans la barre d'outils, puis **Générer > Générer la solution** (Ctrl+Maj+B). Le fichier portable est dans `bin/Release/SESU-Edge.exe`. En configuration Debug il est dans `bin/Debug/SESU-Edge.exe`.

Autre possibilité depuis PowerShell sur le poste de développement : `.\build.ps1`. Le script utilise le MSBuild de Visual Studio.

Les tests hors ligne du catalogue (`--self-test`) et du chargement des contrôles graphiques (`--self-test-ui`) ne nécessitent pas SESU. Lancer ensuite l'EXE dans la VM Windows 7 pour la recette complète. Le concepteur et la compilation ne sont pas un test de fonctionnement du téléchargement en conditions réelles.

## Proposer les modifications

Créer une branche dédiée, enregistrer les changements (y compris les fichiers `.Designer.cs` et `.resx`), compiler, puis ouvrir une Pull Request. Le mainteneur valide l'intégration. Ne pas inclure les dossiers `bin` et `obj` ni les fichiers utilisateurs Visual Studio.
