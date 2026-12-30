# Validation

## Retours du prototype

Le moteur V3 a été validé par le mainteneur dans sa VM Windows 7 SP1 x86 avec SESU 3.0.12 : recherche officielle préalable, récupération effective des liens, disparition d'une mise à jour lorsqu'elle est masquée, réapparition lorsqu'elle est démasquée. L'interface publique conserve ce moteur, avec une présentation et une organisation du code revues.

## Tests automatisés

L'argument `--self-test` vérifie les URL autorisées et refusées (HTTP, faux domaine, identifiants dans l'URL, port non autorisé), ainsi que le filtrage d'un cache synthétique. Le workflow GitHub compile l'EXE x86 et exécute ces tests hors ligne sur un runner Windows. Les tests ne contactent pas Schneider et ne nécessitent aucune installation SESU.

Le test `--self-test-ui` construit le formulaire sans l’afficher : il vérifie notamment le logo, les menus et les colonnes utilisées par le moteur. Il ne valide pas l’ouverture du concepteur Visual Studio ni le rendu dans la VM.

## Recette manuelle avant déploiement

- [ ] Ouvrir la solution et le concepteur de MainForm dans Visual Studio.
- [ ] Lancer l'EXE sans élévation dans Windows 7 SP1 x86.
- [ ] Confirmer le logo et les menus Fichier / Aide / À propos.
- [ ] Contrôle réussi dans SESU puis actualisation : liste cohérente.
- [ ] Masquer puis démasquer une mise à jour : absence puis réapparition.
- [ ] Télécharger une mise à jour via Edge ; vérifier Ctrl+J.
- [ ] Tester le diagnostic lorsque le cache est absent.
- [ ] Vérifier qu'aucune configuration SESU n'est modifiée.
- [ ] Vérifier l'installation manuelle et la disparition après un nouveau contrôle.

La compilation et les tests hors ligne ne remplacent pas cette recette sur la VM cible.
