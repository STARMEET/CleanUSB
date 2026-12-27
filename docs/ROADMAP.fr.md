# Architecture et feuille de route

## 0.2.0 — socle
- Core indépendant de WPF : catalogue, profil, SHA-256, préparation locale.
- Interface Windows : WPF, UI française, exécution sans élévation.
- WinGet téléchargement seulement, erreurs explicites, validation Authenticode et rapports.
- Tests élémentaires de profil, valeurs de sécurité, arguments, empreinte et dossiers uniques.
- CI Windows : tests, publication autonome win-x64, empreinte du binaire ; tests manuels encore nécessaires.

## Objectifs à implémenter — pas de promesse de compatibilité

### Média et ISO
- Inspecter les images Windows légitimes et les index d'édition ; détecter les applications réellement présentes.
- Mode préparation distinct du mode écriture. Identifier disques via numéro, taille, modèle, numéro de série et type de bus. Exclure disque système, disque de démarrage, disque source, stockage non amovible et identifiants ambigus.
- Confirmation non ambiguë avant toute suppression de partition ou écriture destructrice ; revalider immédiatement la cible ; traiter annulation et retrait USB.
- UEFI/GPT, partition FAT32, cas install.wim > 4 Gio, découpage DISM vérifié, démarrage Windows réel dans une VM. Vérifier les signatures de démarrage, sans modifier Secure Boot.
- Préserver les exigences TPM/Secure Boot/CPU/RAM et le comportement BitLocker. Ne pas contourner Smart App Control.

### Personnalisation Windows
- Compte local et installation hors ligne via mécanismes Windows officiellement pris en charge selon édition/build ; signaler les versions incompatibles.
- Français, AZERTY, Paris, confidentialité, extensions et fichiers cachés, restauration système ; limiter le retour des applications supprimées quand cela est supporté.
- Ne pas modifier démarrage rapide, menu contextuel ou alignement de la barre des tâches par défaut.
- Inventorier et valider une liste précise de packages supprimables plutôt que d'effacer des dépendances ; préserver Store, Xbox, Edge, Photos, sécurité, mises à jour et pilotes.
- Suppression du lecteur Windows seulement après installation et vérification VLC, si VLC est sélectionné ; sinon conserver le lecteur.

### Logiciels
- Valider les 7 IDs et les URL finales, canaux stables, éditeurs attendus, architectures et arguments silencieux de chaque installateur.
- Résoudre version et hash auprès de la source officielle ; mettre en place cache versionné audit-able, revalidation à chaque création, reprise, téléchargement parallèle borné.
- Mode hors ligne explicite : cache vérifié marqué non actualisé ; ne jamais présenter un fichier obsolète comme à jour.
- Gérer dépendances, bootstrap en ligne et installateurs par utilisateur ; enregistrer résultats d'installation, permettre de renoncer en cas d'échec.

### Migration
- Assistant de sauvegarde/restauration indépendant ; utiliser exports autorisés et synchronisation officielle.
- Favoris, mots de passe (export/import officiel seulement), historique, extensions, préférences, adresses Chrome ; limites testées et présentées par catégorie.
- Aucun cookie, session authentifiée, onglet ou extraction de secrets ; pas de déchiffrement de bases de mots de passe.
- Archive locale à chiffrement authentifié avec mot de passe, intégrité, protection contre chemins traversants et remplacement involontaire, restauration explicite. Aucun CSV de mots de passe laissé en clair.
- Tester la compatibilité des autres navigateurs plus tard.

### Qualité et publication
- Tests VM Windows 11 sur disque virtuel jetable : démarrage, UEFI, grosses ISO, disques multiples, retrait USB, échec réseau, utilisateur non administrateur, installation apps, contrôles Windows.
- Auditer les opérations disque, composants, approvisionnement, confidentialité et migration.
- Publier une préversion fonctionnelle puis faire une demande de signature SignPath si éligible. Voir SIGNING.md.
