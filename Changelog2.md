# LocationBTP — Rapport de Modifications

## Version 1.0.0 — Release Complète
**Date :** 18 Mai 2026  
**Projet :** LocationBTP — Système de Gestion de Location de Machines BTP  
**Stack :** ASP.NET Core MVC · Entity Framework Core · SQL Server · Identity

---

## 🆕 Nouvelles Fonctionnalités

### 🎨 Interface Utilisateur
- Refonte complète de toutes les vues avec le framework **Tabler UI**
- Trois layouts distincts : Admin, Technicien, Client
- Sélection automatique du layout selon le rôle via `_ViewStart.cshtml`
- Bouton connexion masqué pour les visiteurs (accessible discrètement dans le footer)
- Page d'accueil publique avec hero section, stats rapides et section "Comment ça marche"
- Cards machines avec images, hover effect et badges de statut colorés

### 🏗️ Modèles & Base de Données
- Ajout du champ `ImageUrl` sur `Machine` pour les photos du catalogue
- Ajout du champ `Matricule` sur `Machine` pour l'immatriculation
- Ajout du champ `TokenSuivi` sur `Reservation` pour le suivi sans compte
- Migration `AddImageUrlToMachine`
- Migration `AddMatriculeMachine`
- Migration `AddTokenSuiviToReservation`

### 📧 Système d'Emails (MailKit + Mailtrap)
- Envoi automatique d'un email à la **création de réservation** avec lien de suivi unique
- Envoi automatique du **contrat PDF** en pièce jointe à la confirmation
- Configuration SMTP via `appsettings.json` (compatible Gmail & Mailtrap)
- Support Mailtrap pour les environnements de test/développement

### 📄 Génération PDF (QuestPDF)
- Génération automatique du contrat PDF à la confirmation admin
- Contrat sur **une seule page** avec : infos client, machine, dates, montants HT/TVA/TTC, caution, signatures
- Sauvegarde dans `wwwroot/contrats/`
- Boutons téléchargement PDF depuis la page détail réservation

### 🔗 Suivi Client Sans Compte
- Token unique généré à chaque réservation (`Guid.NewGuid().ToString("N")`)
- Route dédiée `/Reservations/Suivi/{token}`
- Page de suivi affichant **toutes les réservations** du même email
- Statut en temps réel : réservation, contrat, caution
- Téléchargement PDF directement depuis la page de suivi

### 👤 Gestion des Rôles & Authentification
- Trois rôles : `Admin`, `Technicien`, visiteur (sans compte)
- Redirection après login selon le rôle (`AccountController`)
- Création technicien = compte Identity automatique avec rôle assigné
- Suppression technicien = suppression du compte Identity associé
- Rôles et admin par défaut créés au démarrage (`Program.cs`)

### 🔔 Notifications
- Création automatique de notifications à chaque événement clé
- Badge compteur en temps réel dans la sidebar admin (via `@inject AppDbContext`)
- Page notifications stylée avec badges colorés par type
- Bouton **Rembourser** direct depuis les notifications

### 📊 Dashboard Administrateur
- Statistiques complètes : machines dispo/louées/maintenance, réservations, clients, CA
- Alertes automatiques : cautions à rembourser, réservations en attente
- Cautions à rembourser avec bouton direct depuis le dashboard
- Dernières réservations avec badges statuts colorés
- Chiffre d'affaires calculé sur les contrats terminés

### 🔧 Dashboard Technicien
- Contrats avec **caution versée sans état des lieux départ** (en orange)
- Contrats avec **état des lieux départ fait sans retour** (en bleu)
- Bouton direct vers le formulaire état des lieux pré-rempli avec le contrat
- Machines en maintenance avec bouton Terminer
- Historique des derniers états des lieux

### 📋 États des Lieux
- Upload de **plusieurs photos** avec prévisualisation avant envoi
- Slider niveau carburant (0-100%)
- Galerie photos dans la vue détail
- Logique automatique au retour :
  - Conforme → caution passe en `ARemborser`
  - Non conforme → caution `Retenue`
  - Notification automatique à l'admin dans les deux cas
- Filtre : seules les machines avec caution versée apparaissent dans la sélection

### 💰 Gestion des Cautions
- Page cautions entièrement refaite avec alerte visuelle pour les cautions à rembourser
- Boutons **Rembourser** et **Retenir** directs
- À la confirmation admin : contrat + caution générés automatiquement
- Caution versée → machine passe en `Reservee` (disparaît du catalogue)
- État des lieux retour → caution passe en `ARemborser` + machine en `HorsService`
- Remboursement → machine repasse en `Disponible` + réapparaît dans le catalogue

### 🚀 Flux Location Complet
- Vérification des conflits de dates (exclut les réservations `Annulee` et `Terminee`)
- Création automatique du client si email inconnu
- Statuts machine enchaînés : `Disponible` → `Reservee` → `HorsService` → `Disponible`
- Statuts réservation enchaînés : `EnAttente` → `Confirmee` → `Terminee`
- Statuts caution enchaînés : `EnAttente` → `Versee` → `ARemborser` → `Remboursee`

---

## 🛠️ Corrections de Bugs

| Bug | Correction |
|---|---|
| Enum `Statut` absent dans la vue Edit Machine | Ajout de `asp-items="Html.GetEnumSelectList<StatutMachine>()"` |
| `ImageUrl` non sauvegardé après Edit | Ajout de `ImageUrl` dans `[Bind]` du controller |
| Images externes non chargées (hotlinking) | Migration vers images locales `wwwroot/images/machines/` |
| `TechnicienId` vide à la création de maintenance | Correction du `SelectList` avec bon `ViewData` key |
| FOREIGN KEY error à la création de réservation | `ClientId` maintenant créé automatiquement |
| Technicien connecté voit le layout Admin | Correction du `_ViewStart.cshtml` + suppression `Layout` forcé dans vues |
| App démarre sur le dashboard admin | Ajout vérification `!User.Identity.IsAuthenticated` dans `HomeController` |
| Machines réservées bloquent nouvelles réservations | Exclusion des statuts `Annulee` et `Terminee` dans la vérification conflits |
| PDF contrat sur 2 pages | Réduction marges et tailles de police dans `PdfService` |
| Token suivi URL non reconnue | Ajout route dédiée dans `Program.cs` |
| Accolade en trop dans `ReservationsController` | Suppression accolade finale superflue |

---

## 📁 Fichiers Modifiés

### Controllers
- `HomeController.cs` — ajout vérification auth, stats détaillées, données technicien
- `ReservationsController.cs` — flux complet, token suivi, email, conflit dates
- `MachinesController.cs` — ajout `ImageUrl` et `Matricule` dans Bind
- `TechniciensController.cs` — création/suppression compte Identity
- `CautionsController.cs` — actions Rembourser et Retenir avec logique machine
- `EtatDesLieuxController.cs` — upload photos, logique retour, filtre contrats
- `MaintenancesController.cs` — statut auto, action Terminer
- `AccountController.cs` — redirection par rôle après login
- `NotificationsController.cs` — chargement avec relations

### Models
- `Machine.cs` — ajout `ImageUrl`, `Matricule`
- `Reservation.cs` — ajout `TokenSuivi`

### Services
- `EmailService.cs` — nouveau service MailKit
- `PdfService.cs` — nouveau service QuestPDF
- `ContratService.cs` — intégration PDF + email à la génération
- `NotificationService.cs` — service notification en base

### Views
- `_LayoutAdmin.cshtml` — badge notifications, style complet
- `_LayoutClient.cshtml` — navbar publique, footer, bouton connexion masqué
- `_LayoutTechnicien.cshtml` — sidebar technicien
- `_Layout.cshtml` — layout public visiteur
- `_ViewStart.cshtml` — sélection layout par rôle
- `Home/IndexAdmin.cshtml` — dashboard complet avec alertes
- `Home/IndexTechnicien.cshtml` — dashboard technicien avec contrats à traiter
- `Home/IndexClient.cshtml` — catalogue public avec hero, stats, "comment ça marche"
- `Machines/Index.cshtml` — tableau avec images miniatures, badges statuts
- `Machines/Create.cshtml` — formulaire 2 colonnes, preview image live
- `Machines/Edit.cshtml` — aperçu actuel, preview image live
- `Machines/Delete.cshtml` — confirmation avec aperçu machine
- `Machines/Details.cshtml` — page détail publique avec bouton réserver
- `Reservations/Create.cshtml` — formulaire visiteur, calcul prix temps réel
- `Reservations/Details.cshtml` — gestion contrat + caution + PDF
- `Reservations/Index.cshtml` — liste avec badges et boutons confirmer/annuler
- `Reservations/Confirmation.cshtml` — page succès avec étapes suivantes
- `Reservations/Suivi.cshtml` — page suivi sans compte
- `Cautions/Index.cshtml` — alertes remboursement, boutons directs
- `EtatDesLieux/Create.cshtml` — upload photos, slider carburant
- `EtatDesLieux/Edit.cshtml` — ajout photos existantes + nouvelles
- `EtatDesLieux/Index.cshtml` — tableau complet avec badges
- `EtatDesLieux/Details.cshtml` — galerie photos
- `Notifications/Index.cshtml` — notifications stylées par type
- `Techniciens/Index.cshtml` — liste propre (séparé du dashboard)

### Configuration
- `appsettings.json` — ajout section `EmailSettings`
- `Program.cs` — enregistrement services Email, PDF, routes, rôles par défaut

---

## 📦 Dépendances Ajoutées

```xml
<PackageReference Include="QuestPDF" Version="2024.x" />
<PackageReference Include="MailKit" Version="4.x" />
```

---

## 🗄️ Migrations

```
AddImageUrlToMachine
AddMatriculeMachine  
AddTokenSuiviToReservation
```

---

## ⚙️ Configuration Requise

```json
"EmailSettings": {
  "Host": "sandbox.smtp.mailtrap.io",
  "Port": 587,
  "Email": "votre_username",
  "Password": "votre_password",
  "NomExpediteur": "LocationBTP"
}
```

---

## 🧪 Tests Effectués

- ✅ Réservation visiteur → email reçu avec lien suivi
- ✅ Confirmation admin → PDF généré + email avec pièce jointe
- ✅ Suivi client via token unique
- ✅ État des lieux retour → caution `ARemborser` + notification admin
- ✅ Remboursement caution → machine `Disponible` + catalogue mis à jour
- ✅ Login technicien → dashboard technicien avec bon layout
- ✅ Login admin → dashboard admin
- ✅ Visiteur → catalogue public sans bouton connexion
- ✅ Conflits de dates correctement gérés

---

*LocationBTP v1.0.0 — Développé avec ASP.NET Core MVC*
