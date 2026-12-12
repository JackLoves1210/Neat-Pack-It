/// <summary>Scene của game. Tên scene trong Build Settings trùng tên enum.</summary>
public enum SceneType { Loading, Home, GamePlay }

/// <summary>
/// Mọi object xuất hiện nhiều lần (ô, quân, item, VFX, dòng list UI) đều đi qua PoolManager theo key này.
/// Thêm giá trị mới ở CUỐI enum (giá trị số đã lưu trong prefab MANAGER không đổi).
/// </summary>
public enum PoolType { TapVfx, Block }

/// <summary>SFX của game. Tên file clip khai báo trong SoundManager.ClipFiles.</summary>
public enum SFXType { Click, Coin, Win, Lose, Pick, Place, Merge, WrongMerge, Return, Shutter, DecorPop1, DecorPop2, DecorPop3, Popup, Tick, LevelStart }
