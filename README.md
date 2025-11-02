# Leaderboard Popup
This project implements a simple leaderboard popup in Unity.

Key points:  
- Uses **Zenject** for dependency injection  
- Follows the **Model–View–Presenter (MVP)** pattern  
- Loads JSON, prefabs, and avatar textures **asynchronously** with **UniTask**  
- Prefabs are **Addressables**, avatars are loaded from the web with caching
  
## How It Works

### 1. **Initialization**
  - On startup, the **Bootstrapper** loads static data from the `Resources` folder:
     - `PopupStaticData` defines available popups and their addressable keys.
     - `LeaderboardItemStaticData` defines leaderboard item configurations by player type.
   - The HUD is created by the `GameFactory`, which also sets up the leaderboard button through the `OpenPopupButtonPresenter`.

### 2. **Opening the Leaderboard Popup**
  - When the player clicks the leaderboard button:
     - The `OpenPopupButtonPresenter` calls `PopupService.Open(PopupId.Leaderboard)`.
     - The `PopupService` retrieves the popup key from static data and delegates to the `PopupManagerService` to open it.
   - Once opened, the `LeaderboardPopupPresenter` initializes the popup asynchronously.

### 3. **Loading Leaderboard Data**
  - The `LeaderboardPopupPresenter` requests leaderboard data from the `LeaderboardService`, which loads a JSON file stored in the `Resources` folder.
   - This file is parsed into a list of `LeaderboardEntry` models containing the player’s name, score, rank, avatar URL, and player type.

### 4. **Creating and Displaying Items**
  - For each entry, the `LeaderboardItemFactory`:
     - Instantiates a prefab based on player type (Diamond, Gold, Silver, Bronze, or Default).
     - Creates a `LeaderboardItemPresenter` and `LeaderboardItemView` pair.
   - The presenter binds data to the view asynchronously:
      - Sets the player’s name, score, and rank.
     - Displays a “Loading” label while fetching the avatar.
     - Downloads the avatar texture via the `RemoteTextureService` and applies it when ready.
     - Avatars are cached to avoid redundant downloads.

### 5. **Closing the Popup**
  - When the player presses the Close button:
     - The `LeaderboardPopupView` raises an event handled by the presenter.
     - The presenter calls `PopupService.Close(PopupId.Leaderboard)`, which closes the popup through the `PopupManagerService`.

### 6. **Asynchronous Loading**
  - All data, texture, and prefab loading uses **UniTask** for smooth, non-blocking execution.
   - `UniTask` is a lightweight, Unity-optimized alternative to `Task` that reduces allocations, integrates with the Unity lifecycle, and safely supports background operations using `Forget()`.
   - This keeps the UI responsive while assets load in the background.

### 7. **Architecture Overview**
  - The project follows the **Model–View–Presenter (MVP)** pattern:
     - **Model:** `LeaderboardEntry` (parsed JSON data)
     - **View:** UI MonoBehaviours such as `LeaderboardPopupView`, `LeaderboardItemView`, and `OpenPopupButtonView`
     - **Presenter:** Handles async data loading, UI updates, and service interaction.
   - Dependency Injection via **Zenject** manages services and factories.
   - The `PopupService` acts as an adapter over the `PopupManagerService`, translating internal `PopupId` enums into string keys to decouple UI logic from implementation details.

### 8. **Changes to PopupManagerService**
  - Popups are injected into the dependency container upon creation to ensure proper initialization and dependency resolution.

