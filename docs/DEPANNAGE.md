# Dépannage

| Symptôme | Action |
| --- | --- |
| Liste vide | Dans SESU officiel, rechercher les mises à jour et attendre la fin. Actualiser SESU Edge (F5). Vérifier que l'on utilise le même compte Windows. |
| Mise à jour masquée | Le masquage est voulu : démasquer dans SESU et actualiser. |
| Catalogue partiel | Ouvrir Aide > Diagnostic. Comparer les ID retrouvés et actifs. |
| Erreur TLS | Vérifier les dates, certificats, règles réseau et accès HTTPS de la VM. Ne jamais désactiver la validation des certificats. |
| Edge introuvable | Choisir le fichier msedge.exe existant dans la VM. |
| Aucun téléchargement visible | Ctrl+J dans Edge ; vérifier les éventuelles demandes de confirmation ou erreurs. |
| Mise à jour téléchargée toujours visible | L'installation n'est pas automatique. Installer selon les instructions officielles puis relancer le contrôle dans SESU. |
| Le fichier EXE déclenche une alerte | Vérifier sa provenance et son SHA-256 publié. L'EXE n'est pas signé Authenticode. Ne pas désactiver les protections du poste. |

Pour signaler un problème, utiliser les issues GitHub. Préciser version de Windows, version SESU, version de l'outil, et diagnostic nettoyé de toute donnée personnelle ou sensible. Ne jamais joindre les DLL Schneider, caches réels, licences ou jetons.
