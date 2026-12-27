# Guide utilisateur — préversion 0.2.0

## Prérequis

Windows 11 x64 ; WinGet/App Installer à jour pour les téléchargements ; accès Internet pour les recherches et téléchargements. Un espace local suffisant est nécessaire. Le programme publié en mode autonome embarque le runtime .NET, mais WinGet est une dépendance système distincte.

## Préparer un dossier

1. Télécharger l'ISO depuis la [page Microsoft](https://www.microsoft.com/software-download/windows11). Choisir le fichier dans CleanUSB.
2. Cocher les logiciels souhaités. Les options Windows et la migration Chrome sont des intentions exportées, pas des modifications.
3. Cliquer sur **Préparer un dossier local**, choisir un dossier sur un disque fixe et lire la confirmation.
4. Le programme crée un nouveau dossier, écrit le profil JSON et calcule l'empreinte ISO en lecture seule. Comparer l'empreinte à celle de Microsoft quand elle est publiée : le programme ne valide pas seul l'authenticité de l'ISO.
5. Pour chaque application sélectionnée, le catalogue WinGet est actualisé une fois puis l'installateur le plus récent disponible pour son ID est demandé. L'architecture x64 est demandée sauf pour Steam. L'absence de version forcée est volontaire. Le catalogue peut néanmoins avoir un retard sur l'éditeur.
6. WinGet vérifie son hachage de manifeste ; CleanUSB vérifie Authenticode et écrit les rapports de signature et de hachage. Un fichier non validé ne doit pas être utilisé. Aucun installateur n'est exécuté.
7. Consulter le fichier status.txt, les journaux du dossier installers et les empreintes. En cas d'échec ou d'annulation, le dossier partiel subsiste : ne pas le considérer comme prêt.

Si WinGet ne peut pas accéder à sa source ou nécessite une autorisation, ouvrir WinGet séparément, vérifier ses conditions et régler l'accès par les voies officielles. Aucune acceptation automatique et aucun contournement de hash. Un installateur de démarrage (ex. Discord ou Steam) peut encore demander Internet. Aucun cache de réutilisation ni garantie d'installation hors ligne n'est implémenté dans cette préversion.

## Export de configuration

Le bouton Exporter JSON enregistre seulement les choix. Aucune image ISO ni donnée personnelle du navigateur n'est copiée. Le lecteur Windows doit rester si VLC est absent ou échoue ; c'est une règle du profil, pas encore une action. Les composants de sécurité, Edge, Photos, Store et Xbox ne sont pas modifiés.

## Migration Chrome

Le bouton d'aide renvoie au support officiel Google. Pour le transfert actuel, utiliser les fonctions de synchronisation ou export/import proposées par Chrome avec votre propre compte et autorisation. Ne jamais déposer un CSV de mots de passe en clair sur une clé USB. L'archive chiffrée, les procédures de restauration et leur compatibilité ne sont pas encore implémentées. CleanUSB ne lit ni cookies ni sessions ni fichiers de secrets.

## Désinstallation

La préversion est portable. Fermer puis supprimer son fichier exécutable. Les dossiers de préparation sont indépendants : les supprimer manuellement seulement après vérification de leur contenu. Aucun service ni tâche planifiée n'est créé. Les applications tierces ne sont pas installées par cette version.

## Limites

Ce n'est pas encore un média bootable ; aucun formatage ni DISM ni installation automatisée. Smart App Control peut bloquer le binaire non signé. Ne pas modifier les protections pour le tester.
