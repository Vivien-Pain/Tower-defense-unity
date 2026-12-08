# 🪀 Toy Defense : Château de Cartes

Un jeu de **Tower Defense 3D hybride Action / Stratégie** développé sous **Unity 6 (URP)** dans l'univers d'une chambre d'enfant. Le joueur incarne une toupie de combat chargée de défendre un château de cartes contre des vagues de jouets ennemis sur un tapis de circuit automobile.

---

## 🎮 Concept & Mécaniques de Jeu

* **Héros Toupie (Action & Contrôle de foule)** : Déplacez la toupie librement sur le tapis pour bousculer les ennemis sur la route et déclenchez une **Onde de Choc Tourbillon (`Espace`)** qui repousse les groupes et rapporte des pièces bonus.
* **Construction Tactique en Temps Réel** : Placez et améliorez (Niveaux 1 à 3) **5 types de défenses** directement autour de la toupie :
  * **Sur le tapis (Hors Route)** : *Petit Soldat Vert* (tir rapide), *Canon à Billes* (dégâts de zone), *Loupe Solaire* (rayon continu à chauffe progressive).
  * **Sur la route (Pièges)** : *Briques LEGO* (dégâts au passage), *Flaque de Colle* (ralentissement).
* **Double Caméra Dynamique (`C`)** : Basculez instantanément entre la **vue 3ème personne** (action au plus près de la toupie) et la **vue tactique aérienne** (vision globale du plateau).
* **Base Destructible** : Le **Château de Cartes** (20 PV) s'effondre visuellement étage par étage à mesure qu'il subit des dégâts.
* **Persistance & Menus** : Écran d'accueil (`Menu_Principal`), menu Pause (`Échap`) avec rappel des contrôles, audio dynamique et sauvegarde automatique du meilleur record de vague via `PlayerPrefs`.

---

## 🕹️ Contrôles

| Touche | Action |
| :--- | :--- |
| **`Z Q S D`** / **`Flèches`** | Déplacer la Toupie sur le tapis |
| **`Espace`** | Dash + Onde de Choc Tourbillon |
| **`1` à `5`** | Sélectionner une défense ou un piège |
| **`E`** | Construire la défense sélectionnée |
| **`F`** | Améliorer la tour ciblée (Niv. 1 → 3) |
| **`R`** | Vendre une défense (remboursement 50 %) |
| **`C`** | Basculer Caméra 3ème personne / Vue Haute |
| **`Échap`** | Mettre le jeu en Pause |

---

## 🏗️ Architecture Technique

* **Moteur** : Unity 6 (`6000.3.x`) — Universal Render Pipeline (URP) & `UnityEngine.InputSystem`.
* **Architecture Centralisée (`_MANAGERS`)** :
  * `GestionnaireVagues.cs` : Génération progressive des vagues multi-chemins (`Chemin_01_Gauche`, `Chemin_02_Droite`).
  * `GestionnaireEconomie.cs` : Gestion des pièces, achats, ventes et récompenses.
  * `GestionnaireAudio.cs` : Centralisation de la musique d'ambiance et des bruitages (SFX) + modulation dynamique du pitch/volume de la toupie.
  * `GestionnairePause.cs` & `GestionnaireFinPartie.cs` : Gestion des états de jeu, UI et sauvegarde du record (`PlayerPrefs`).

---

## 🚀 Lancer le Projet

1. Cloner ce dépôt :
   ```bash
   git clone <URL_DE_TON_REPO_GITHUB>
   ```
2. Ouvrir le dossier racine avec **Unity Hub** (version **Unity 6** recommandée).
3. Ouvrir la scène `Assets/_Projet/Scenes/Menu_Principal.unity` et appuyer sur **Play**.
