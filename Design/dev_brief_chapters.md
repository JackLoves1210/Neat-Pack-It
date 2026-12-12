# Brief cho dev: chapter theo theme, 6 level / chapter

Ngày: 2026-12-12. Tài liệu liên quan: `Design/theme_order.md` (lý do xếp thứ tự), `Design/level_missing.md` (số level thiếu), `Design/chapters.json` (dữ liệu để code đọc).

## Trạng thái

**Đã code xong ngày 2026-12-12** (chưa commit tại thời điểm viết). Khác brief một điểm: builder đọc thẳng `Design/chapters.json` (giống `merge_book.md`), không chuyển file vào `Assets/`. Sau khi sửa `chapters.json`, chạy menu `MakeItFit/Sync Chapters` (chỉ cập nhật GameConfig) hoặc `MakeItFit/Build Game`.

Đã kiểm trong Unity: 40 chapter / 167 level; Home hiện đúng 4, 5, 6 thẻ; save cũ chuyển sang stageId; level ở chapter 3 (file level_162) nạp đúng scene. Chưa kiểm: chơi thắng hết một chapter để sang chapter kế, thử chèn level mới, Play lần 2.

## Mục tiêu

Mỗi chapter là **một theme**, tối đa **6 level**. Thứ tự chapter và thứ tự level trong chapter lấy từ `Design/chapters.json`, **không còn lấy theo số trong tên file** `level_###.json`.

Hiện có 40 chapter, 167 level. Phần lớn chapter mới có 4/6 level (thiếu tổng 73). Level mới sẽ được design bổ sung dần, nên hệ thống phải chạy đúng với chapter chưa đủ 6 và thêm level mới mà không phải đổi tên file hay đánh số lại.

## Hiện trạng code

- `GameConfigSO.levels / levelArts / levelThumbs / levelInfos` là mảng song song, index = số trong tên file − 1 (`GameBuilder.Levels.cs: SyncLevels`). Thứ tự chơi = thứ tự file.
- `LevelManager`: `ChapterOf(i) = i / LevelsPerChapter`, `ChapterCount` chia đều theo `levelsPerChapter` (builder đặt = `HomeCardsPerPage` = 6).
- `HomeScreen.ShowChapter`: trang = 6 thẻ liên tiếp; tên chapter = `theme` của level đầu trang.
- Save: `PlayerData.currentLevelIndex` và `levelStars[index]` đều theo **index thứ tự chơi**.

Vì chapter chia đều 6 theo index, hiện tại một trang Home đang trộn level của 2 theme (4 level theme này + 2 level theme sau).

## Yêu cầu

### 1. Dữ liệu chapter

- Chuyển `Design/chapters.json` vào `Assets/_Game/Levels/chapters.json` làm nguồn chính. Cấu trúc: `chapters[] { id, title, levels[] { stageId, file } }`. Các trường `name`, `difficulty`, `missing` chỉ để tham khảo, code không cần đọc.
- Builder đọc file này và sinh vào `GameConfigSO` một danh sách chapter, ví dụ:
  ```csharp
  [Serializable] public class ChapterInfo { public string id; public string title; public int firstIndex; public int count; }
  public ChapterInfo[] chapters;
  ```
- `levels / levelArts / levelThumbs / levelInfos` được **sắp lại theo thứ tự chơi mới** (nối các chapter theo thứ tự trong JSON). File `level_###.json`, `LevelArt/level_###.asset`, `thumb_###.png`, scene `Level_###.unity` giữ nguyên tên; builder tra theo `file` / `stageId` thay vì theo index.
- Builder báo lỗi rõ ràng khi: `stageId` trong chapters.json không có file level; có file level không nằm trong chapter nào; một level xuất hiện 2 lần; chapter có hơn 6 level.

### 2. LevelManager

- `ChapterCount = config.chapters.Length`.
- `ChapterOf(levelIndex)`: tra theo `firstIndex / count` của từng chapter, không chia đều nữa.
- Thêm `ChapterFirstIndex(chapter)`, `ChapterLevelCount(chapter)`, `ChapterTitle(chapter)`.
- Thứ tự chơi tuyến tính giữ nguyên: thắng level cuối của chapter thì mở level đầu của chapter kế. Chapter thiếu level thì đi tiếp bình thường, không có ô trống trong chuỗi chơi.

### 3. HomeScreen

- Trang chapter hiện đúng số level chapter đó có (4, 5 hoặc 6). Thẻ thừa thì **ẩn**; bố cục 4–5 thẻ cần căn lại cho cân (không để hở 2 ô cuối).
- Tiêu đề: `Chapter {n} · {title}` lấy từ `ChapterInfo.title`.
- `btnNext` bật khi level đầu của chapter kế đã mở.
- Thanh tiến độ chapter (ví dụ "3/4") nếu tiện thì thêm; không bắt buộc đợt này.

### 4. Chuyển save cũ

Thứ tự chơi thay đổi nên `currentLevelIndex` và `levelStars[index]` cũ sẽ trỏ sai level.

- Thêm `saveVersion` vào `PlayerData`.
- Lưu sao theo **`stageId`** (ví dụ `List<StageStar> { stageId, stars }`) để sau này đổi thứ tự hoặc chèn level mới không hỏng save.
- Migrate một lần khi load save bản cũ: dùng bảng thứ tự cũ (file 001–167 theo số) để đổi `levelStars[index]` sang `stageId`. `currentLevelIndex` mới = index của level đầu tiên chưa thắng trong thứ tự mới.
- Về sau khi chèn level mới vào giữa chapter đã qua: người chơi không bị chặn lại; level mới hiện là "chưa chơi" (0 sao), tiến độ vẫn ở chỗ cũ. Nghĩa là tiến độ cũng nên xác định theo `stageId` của level đang mở, không theo số nguyên.

Nếu game chưa phát hành cho người chơi thật thì có thể bỏ phần migrate và chỉ reset save, nhưng vẫn cần lưu theo `stageId`.

### 5. Những chỗ phụ thuộc số level

- Tutorial / gợi ý gắn theo index (nếu có) phải gắn lại theo `stageId`. Lưu ý `Loading.cs` vào thẳng `PlayLevel(0)` khi `ProgressIndex == 0`; level đầu vẫn là `suitcase-a`.
- Nhãn "Level N" ở Home và trong màn chơi: N = thứ tự chơi mới + 1.
- Bot kiểm level, `Sim/` và `Tools/` nếu chạy theo số file thì không đổi; nếu chạy theo thứ tự chơi thì đọc `chapters.json`.
- `merge_book.md` hiện là nguồn của `SyncLevelInfos` (title, theme). Giữ làm nguồn title / mô tả theo `stageId`; thứ tự và tên chapter lấy từ `chapters.json`.

## Ghi chú về dữ liệu trong chapters.json

- 3 theme 8 level được tách đôi thành 2 chapter: `roomcabinet1/2`, `fastfood1/2`, `picnic1/2`.
- `sweetdesert-a` được gộp vào chapter `sweetbox`.
- `travel-a/b` (166–167) trùng nội dung với `suitcase-c/d` nhưng **tạm giữ**.
- `eventgift` giữ nguyên vị trí; art sẽ được vẽ lại sau, không ảnh hưởng code.
- Thứ tự level trong mỗi chapter hiện xếp tạm theo độ khó tăng dần. Design sẽ lên plan chi tiết từng level của từng theme và cập nhật lại file này; code chỉ cần đọc đúng thứ tự trong file.

## Tiêu chí hoàn thành

1. Build Game chạy xong không lỗi; `GameConfig` có 40 chapter, 167 level theo đúng thứ tự `chapters.json`.
2. Home: mỗi trang đúng một theme, đúng số thẻ, tiêu đề đúng; lật tới / lui đúng điều kiện mở khoá.
3. Chơi hết chapter 4 level thì sang chapter kế, không kẹt.
4. Thêm thử 1 level mới vào `chapters.json` (một chapter thành 5 level): Build lại, Home hiện 5 thẻ, save cũ không mất sao và không bị khoá lại.
5. Save bản cũ load lên: số sao giữ đúng theo level, không crash.
6. Chạy Play 2 lần liên tiếp (domain reload đang tắt) không lỗi.
