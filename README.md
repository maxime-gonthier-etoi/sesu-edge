<p align="center">
  <img src="src/Assets/ETOI.png" alt="ETOI – Électrotechnique Océan Indien" width="220">
</p>

# SESU Edge

**Assistant portable de téléchargement des mises à jour Schneider Electric Software Update (SESU) via Microsoft Edge.**

[![Télécharger](https://img.shields.io/badge/T%C3%A9l%C3%A9charger-Windows%20x86-b42227)](https://github.com/maxime-gonthier-etoi/sesu-edge/releases/latest)

SESU Edge est un outil indépendant, gratuit, conçu pour les automaticiens et techniciens de maintenance utilisant des machines virtuelles Windows 7 SP1 32 bits pour maintenir des logiciels industriels anciens. Il fonctionne **en parallèle** de Schneider Electric Software Update : SESU détecte les mises à jour, SESU Edge récupère les liens applicables et Microsoft Edge réalise les téléchargements.

## Pourquoi cet outil ?

Sur certaines VM Windows 7, SESU 3.0.12 trouve les mises à jour mais son moteur de téléchargement échoue alors que les mêmes fichiers sont accessibles dans Edge. L'outil ne répare pas TLS et ne remplace ni SESU, ni le logiciel Schneider, ni le navigateur. Il propose un chemin de téléchargement alternatif, sans proxy local, installation supplémentaire ou modification de certificats.

## Téléchargement et prérequis

1. Télécharger `SESU-Edge.exe` dans les [Releases GitHub](https://github.com/maxime-gonthier-etoi/sesu-edge/releases).
2. Copier l'EXE sur la VM, dans un répertoire accessible.
3. Double-cliquer sur l'EXE. Aucun installateur, aucune commande BAT, aucun droit administrateur requis par l'outil.

| Élément | Prérequis |
| --- | --- |
| Système cible | Windows 7 SP1 x86 (32 bits) |
| SESU | Schneider Electric Software Update 3.0.12 installé |
| Runtime | Microsoft .NET Framework 4.8 (déjà requis par SESU) |
| Navigateur | Microsoft Edge déjà installé et capable de télécharger les fichiers |
| Réseau | Accès HTTPS aux services Schneider depuis la VM |

Windows 7 et les versions d'Edge compatibles sont des environnements anciens et non maintenus : utiliser une VM isolée conformément aux règles informatiques du site. L'outil ne rend pas Windows 7 sécurisé et ne dispense pas de vérifier les installateurs et leur signature avant exécution.

## Mode d'emploi

1. Ouvrir **SESU officiel**.
2. Cliquer sur **Rechercher des mises à jour** et attendre la fin d'un contrôle réussi.
3. Ouvrir SESU Edge, ou cliquer sur **Actualiser (F5)** s'il est déjà ouvert.
4. Cocher les fichiers voulus. Les pages Web sont décochées par défaut.
5. Cliquer sur **Télécharger les fichiers cochés dans Edge**.
6. Contrôler les téléchargements dans Edge (`Ctrl+J`). Installer les mises à jour manuellement, selon les instructions Schneider.
7. Refaire une recherche officielle et actualiser la liste après installation.

Lorsqu'une mise à jour est masquée dans SESU, elle disparaît de SESU Edge après actualisation ; lorsqu'elle est démasquée, elle réapparaît si elle est toujours présente au dernier contrôle.

> Le statut « lien transmis » ne signifie pas que le téléchargement est terminé. L'outil ne lance ni ne confirme automatiquement les installateurs.

## Fonctionnement technique

```mermaid
flowchart LR
    A["SESU officiel<br/>Recherche des mises à jour"] --> B["Cache local<br/>ID actifs non masqués"]
    B --> D["SESU Edge<br/>Croisement par identifiant"]
    C["Catalogue Schneider<br/>SesuConnect.GetUpdates"] --> D
    D --> E["Microsoft Edge<br/>Téléchargement HTTPS"]
    E --> F["Installation manuelle"]
    F --> A
```

Le programme lit la photographie du catalogue local produite par SESU. Il interroge ensuite la bibliothèque SESU déjà installée, avec ses contrôles normaux de métadonnées et le serveur de production. Il rapproche les résultats par identifiant et n'affiche pas les anciens liens de téléchargement. Aucun fichier SESU n'est distribué ni modifié par l'assistant.

Voir [architecture](docs/ARCHITECTURE.md), [dépannage](docs/DEPANNAGE.md) et [validation](docs/VALIDATION.md).

## Sécurité et limites

- Pas de certificat ajouté, pas de proxy, pas de désactivation de TLS ni de validation des métadonnées.
- Les URL initiales transmises à Edge doivent être HTTPS, sur un hôte Schneider explicitement autorisé ; le navigateur gère les redirections.
- Les packages complexes (manifestes, synchronisation de fichiers) ne sont pas téléchargés automatiquement.
- La liste dépend du dernier contrôle réussi dans SESU ; un catalogue partiel est signalé.
- L'outil dépend d'interfaces locales de SESU susceptibles de changer ; seule la version 3.0.12 sur Win7 x86 a été validée par l'utilisateur sur le prototype V3. L'interface et l'EXE de la première version publique restent à revalider dans la VM.
- Aucun composant propriétaire Schneider, journal réel, cache utilisateur ou jeton d'accès n'est inclus dans ce dépôt.

## Compilation et contributions

Le code C# WinForms cible .NET Framework 4.8, x86, avec des modules séparés et des commentaires en français. Aucune dépendance NuGet n'est nécessaire.

**Modification graphique :** ouvrir `SESU-Edge.sln` dans Visual Studio Community 2026 (charge de travail Développement Desktop .NET, pack de ciblage 4.8). Dans `src/UI`, ouvrir `MainForm.cs` avec **Afficher le concepteur** (Maj+F7). Sélectionner Release | x86 et générer la solution pour créer l'EXE dans `bin/Release`.

Voir le [guide Visual Studio](docs/VISUAL-STUDIO.md) pour modifier l'IHM, conserver les événements et compiler. Le moteur SESU n'est pas nécessaire sur le poste de développement.

```powershell
.\build.ps1
```

Le résultat est `bin/Release/SESU-Edge.exe`. Le script de compilation est réservé aux développeurs ; les utilisateurs téléchargent l'EXE portable. Les tests hors ligne du catalogue (`--self-test`) et du chargement de l’interface (`--self-test-ui`) sont intégrés.

Les propositions sont bienvenues via issues et pull requests. Toute contribution destinée au dépôt principal doit être validée par [Maxime Gonthier](https://github.com/maxime-gonthier-etoi). Voir [CONTRIBUTING.md](CONTRIBUTING.md). Les règles de branche sont administrées par le mainteneur.

## Licence

Gratuit pour les usages personnels et professionnels, y compris en entreprise. La vente, la redistribution payante et la monétisation de l'outil sont interdites sans accord écrit. Le code est public et consultable, mais ce n'est pas une licence open source au sens de l'OSI. Lire la [licence](LICENSE).

Projet maintenu par Maxime Gonthier — ETOI (Électrotechnique Océan Indien). Projet indépendant, non officiel, sans affiliation avec Schneider Electric ou Microsoft. Les marques citées appartiennent à leurs propriétaires.

---

## English summary

**SESU Edge** is an independent, portable Windows 7 SP1 x86 companion for Schneider Electric Software Update (SESU) 3.0.12. It helps industrial automation engineers when SESU detects updates but the built-in downloader fails (e.g. TLS/Schannel compatibility), while Microsoft Edge can download them.

Run a successful update check in the official SESU application first. Launch SESU Edge, refresh, select pending updates and hand their official HTTPS links to Microsoft Edge. Hidden updates are excluded. It reads the local current update IDs and queries the installed SESU library; it does not modify SESU, bypass TLS, install certificates, or automatically install packages. The portable EXE requires .NET Framework 4.8 and Edge already on the VM. See [Releases](https://github.com/maxime-gonthier-etoi/sesu-edge/releases).

Free for personal and professional use, including internal company use. Resale and monetization of the tool are prohibited. See LICENSE. Keywords: Schneider Electric Software Update, SESU download error, Windows 7 32-bit, Microsoft Edge downloader, TLS 1.2, industrial automation, Unity Pro, Control Expert, Vijeo Designer, SoMove.
