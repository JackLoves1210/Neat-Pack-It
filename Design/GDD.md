#Make It Fit: Packing Puzzle
## 1. Vòng chơi (core loop)
```
Home (Sticker Book / chapter) → Level info popup → Gameplay
  kéo đồ từ khay → (ghép đồ nếu cần) → đặt lên lưới
  → khay rỗng ⇒ Win: đồ "chín"/bốc khói, chụp ảnh bức tranh, hiện caption + hashtag → 1–3 sao → level tiếp
  → hết 180s ⇒ Lose (Replay / Home)
```
Mỗi level là một "bức ảnh" đẹp: một khay đồ ăn, một vali, một góc bàn... Lúc thắng, game **chụp màn hình bảng** (`CaptureScreenshotAsync`, lưu ở `files/StageWins/<stage>.png`).
Ảnh này dùng làm thẻ trong **Sticker Book**. Mỗi stage có `Description`, `InfoText`, `WinCaption` và `WinHashtags` theo phong cách mạng xã hội, ví dụ "Packed with love and little dreams! #WeekendGetaway".

## 2. Luật chơi chi tiết (đọc từ code)

### 2.1 Bảng (board) và khay (inventory)
| Thành phần | Chi tiết |
|---|---|
| Bảng | 1 hoặc nhiều `CellGrid` (tối đa 9 lưới con trong 1 level, ví dụ ngăn tủ hay kệ). Mỗi ô có `isCellActive` (dùng để tạo hình không phải chữ nhật), `isDecorCell` và `forcedTag`. Ô 1×1 đơn vị, khe hở `CellGap = 0.03`. |
| Khay | `inventory` là một lưới riêng (4×3 đến 6×6) có **tự sắp xếp** (`_allowAutoArrange`, `TryRepack`, ngân sách tìm kiếm 20 000). Có biến thể bố cục riêng cho tablet (`InventoryLayoutVariant "Tablet"`, 43 level). |
| Block | `PuzzleBlockDefinition` là danh sách offset ô (polyomino). Hình có thể khác ở khay (`_inventoryOffsetPositions`). Tên file có kích thước: `ten_WxH`. Có 2 599 định nghĩa. |
| Xoay / lật | `PuzzleBlockRotation` 0/90/180/270 và `Flip` X/Y **chỉ do level designer đặt sẵn** (14 block trong 9 level). Người chơi **không xoay được**: `HandleTap` chỉ trả block về vị trí cũ. |

### 2.2 Thao tác kéo–thả (`PuzzleDragHandler`, `PuzzleBlockParametersSO`)
- **Nhấc block:** block phóng to ×1.1, nhấc cao 0.3 và nghiêng theo tốc độ kéo (tối đa 6°). Nó bám theo ngón tay ở chế độ Smooth.
- **Preview:** ô đích được tô Valid hoặc Invalid (`PreviewState`). Thả vào chỗ hợp lệ thì block bay về ô (0.2s) và có hiệu ứng nhún khi chạm.
- **Đẩy chỗ (displacement):** thả đè lên block khác thì game lên kế hoạch dời block cũ (`TryDisplaceAndPlace`, `DisplacementPlan`). Block bị dời rơi về container dự phòng (khay). Trong khay thì game tự sắp xếp lại các block.
- **Tap** vào block đã đặt: block quay về vị trí ban đầu (`ReturnToOriginalPosition`). Có cooldown chống tap liên tục.
- **Ô có tag** (`forcedTag`): chỉ nhận block có tag khớp. Ví dụ *Candy Fest* (`sweetbox-d`) có 6 khe A–F. Mỗi khe là **slot grid**, nhận đúng 1 món bất kể kích thước.

### 2.3 Ghép đồ (combine), cơ chế cốt lõi
Mỗi level có danh sách `CombineRule`: `inputBlocks` (2 món), `outputBlock` (1 hoặc nhiều món) và hiệu ứng (`ActionVisualSetSO`, 76 loại, ví dụ cắt, đổ nước, rắc phô mai...).
- **Cách ghép:** kéo món A thả lên món B. Vùng nhận diện có bán kính `0.2 + 0.5 × kích thước`; món đích phóng to ×1.04 khi hover. Ghép được cả trong khay lẫn **trên bảng** (`_allowCombineOnBoard = true`).
- **Chiều kéo quan trọng:** `input[0]` là món được kéo, `input[1]` là món đứng yên. Kéo ngược chiều thì hiện **dấu X** (`WrongMark`, `CombineProbeKind.Wrong`) và tăng bộ đếm `merge_fail`.
  110 rule đánh dấu `isBidirectional` (ghép chiều nào cũng được). Có level dùng 2 rule đối xứng cho ra **2 sản phẩm khác nhau tùy chiều kéo**. Ví dụ áo kéo lên quần ra `chongaoquan`, quần kéo lên áo ra `chongquanao` (cùng kích thước, chỉ khác thứ tự chồng).
- **Ra nhiều món:** 98 rule tạo hơn 1 món, ví dụ trứng + chảo ra 2 miếng trứng cuộn. Sản phẩm xuất hiện cạnh chỗ ghép. Nếu bảng không còn chỗ thì món tràn về khay (`BoardOutputOverflowMode.PerOutput`).
- **Công cụ (tool) dùng N lần:** món đầu vào cũng nằm trong đầu ra thì được giữ lại, như dao hay chảo. `usableTimes` giới hạn số lần dùng; dùng hết thì công cụ biến mất. 145 rule loại này nằm trong 45 level.
- **Lineage (công cụ bị "nuốt" rồi trả lại):** `CombineLineage` ghi lại cây nguyên liệu của mỗi món. Ví dụ ở *Italian Spaghetti* (`lunch-b`):
  nồi nước + bếp từ ra nồi nước sôi (bếp nằm "bên trong"), rồi mì + nồi sôi ra **bếp từ** + đĩa mì (bếp được trả lại).
  Bếp có `uses=2`: dùng lần 2 cho chảo sốt, sau đó biến mất. Người chơi phải lên kế hoạch thứ tự dùng thiết bị.
- **Thiết bị cố định (`isLocked`):** máy pha cà phê, bàn xoay gốm, lò nung, chảo... nằm cố định trong khay và không kéo được. Người chơi kéo nguyên liệu vào thiết bị. Thiết bị phải được dùng hết thì khay mới trống (54 thiết bị trong 41 level).
  Thiết bị khóa cũng có thể **đặt sẵn trên bảng**, như hồ cá ở `petspace-d`; khi đó người chơi ghép trực tiếp trên bảng.
- **Rác:** một số rule sinh thêm món rác (`isTrash`, ví dụ giấy gói hoa). Kéo rác vào **thùng rác** (`TrashBinView`, chỉ hiện khi đang cầm rác) để bỏ đi (16 món trong 11 level).
- Có `alternativeBlockDefinitions` (nhiều món cùng thỏa một input) và `usableTimes` theo rule. Cả hai **chưa dùng** trong level hiện tại.

### 2.4 Thắng, thua, sao
| | Chi tiết |
|---|---|
| Thắng | `StageController.IsWinConditionMet()` trả về `activeInventory.ContainedBlocks.Count == 0`, kiểm tra khi không có block đang cầm hay đang ghép. **Không bắt buộc lấp đầy bảng**, nhưng 75% level có tổng ô vừa khít nên thực tế vẫn phải lấp đầy. |
| Đồng hồ | `GameplayController._defaultTimeToWin = 180s`. Mọi level đều có `_timeToWinOverride = -1`, nên tất cả dùng chung 180s. Thanh đếm ngược có 2 mốc. |
| Sao | `_starMilestones = [0.66, 0.33]`. Bắt đầu 3 sao; mỗi mốc bị vượt thì `stars = max(1, stars-1)`. Kết quả: **3 sao nếu xong trước ~61s, 2 sao nếu trước ~121s, 1 sao nếu trước 180s** (`MAX_SCORE_PER_STAGE = 3`). |
| Thua | Lý do duy nhất là `out_of_time`. Nếu đang có animation ghép thì việc xử thua được hoãn tối đa ~5s. Popup Lose chỉ có **Replay / Home**, không có revive hay mua thêm giờ (`AddBonusTimeLimit` có trong code nhưng không có UI gọi tới). |
| Win FX | `WinTransformRule` đổi sprite món ăn sang trạng thái **Cooked/Smoke** (khói từ `Steam Fbf`). Đây là bước "nướng xong" của chapter Grill (19 rule trong 6 level). Sau đó là decoration, slide away, chụp ảnh và Win popup (sao, caption, hashtag). |
### 2.5 Trợ giúp người chơi
- **Hint** (`HintController`, item `hint`, giá 50 coin trong `ItemDefinition`):
  - Hint chỉ một **cặp ghép hợp lệ** bằng ngón tay kéo mẫu, gợi ý từ món A sang món B (`CombineHint.FindFromCombineRules`).
  - Trạng thái nút: Unavailable / Free / Active / WatchAd. Khi hết hint, nút mở popup **HintOffer** (xem quảng cáo nhận hint; số lượng do remote `hint_ad_reward_amount`).
  - Tự hiện hint sau **5s đứng yên**, áp dụng tới hết stage 12. Stage 1 hiện hint liên tục (delay 0.5s). Stage 1–2 không auto-hint vì đã có tutorial.
- **CombineHint tự hiện lại** sau **3 lần ghép sai** (`_reshowAfterWrongCombines = 3`).
- **IdleNudge:** đứng yên thì block gợi ý rung nhẹ (biên độ 0.08, 0.45s).
- **Tutorial** (`TutorialDirector`): guided step cho `suitcase-a`, stage 1 và stage 2 (ghép, rồi kéo vào vali). Tutorial bị kích hoạt lại sau 4s đứng yên hoặc 3 lần ghép sai.
  Remote segmentation có hiệu ứng `game_merge_tip` / `game_tutorial_short`, tức mẹo ghép hay tutorial ngắn hơn tùy nhóm người dùng.

### 2.6 Meta và liveops
- **Chapter:** `ChapterConfigSO` có 30 chapter, mỗi chapter 4 stage. Có các biến thể `default`, `ab1`, `ab2`, `newdata` (lấy qua Addressables `chapter-config@remote`).
  `StageRegistrySO` chứa 167 stage. `StageParametersSO`: `_maxLevel = 100`, `_resetLevel = 1`. Khi hết nội dung, game hiện popup "End of contents… New levels are coming soon!" (`ContentEndFeature`).
- **Sticker Book:** sổ dán hình theo chapter. Mỗi trang là một chapter với các thẻ level (ảnh chụp lúc thắng). Có 10 sticker trang trí (hot_dog, sushi, watermelon, pizza, cat_sandwiches, book, cat_hug, passport, foundation, cat_vali).
  Sticker mở bằng level, coin hoặc quảng cáo (`StickerUnlockType`); 2 sticker mèo có giá 50. Kéo sticker dán lên trang có animation bóc và dán
## 3. Level design

### 3.1 Định dạng dữ liệu
Level được lưu dưới dạng **Unity scene** (`Stage_<chapter>-<x>.unity`). Mỗi scene là một Addressables bundle `stage_scenes_*`; bundle `*_remote_*` được tải từ CDN.
Dữ liệu nằm trong component `StageController._stageData`:
```
StageData
  _cellGrids[]        : gridId, size, pivot, cells[{isCellActive, isDecorCell, forcedTag}]
  _puzzleBlocks[]     : blockDefinition, gridId ("" = nằm trong khay), position, profilePositions(Tablet),
                        rotation, flip, isLocked, usableTimes, isTrash, forcedCellTag
  _combineRules[]     : inputBlocks[{def, alt[], anyRotation, anyFlip}], outputBlock[placement],
                        actionVisualSet, isBidirectional, usableTimes
  _winTransformRules[]: fromBlock → toSprite (Cooked / Smoke / None)
  _puzzleBlockBoxes[] : hộp nhả đồ theo wave (có code, CHƯA level nào dùng)
_inventoryGridData, _inventoryVariants, _timeToWinOverride
```
Ngoài ra có các tính năng đã code nhưng **chưa dùng** trong 168 scene: `SubStageSequencer` (level nhiều bước), `GridlessBlockContainer` (khay tự do không lưới), `PuzzleBlockBox` (hộp quà nhả đồ theo wave).

### 3.2 Số liệu tổng (168 scene, `reports/stage_features.csv`, `reports/combine_solver.csv`)
| Chỉ số | Min | Trung vị | TB | Max |
|---|---|---|---|---|
| Ô trên bảng | 1 | 16 | 15.8 | 35 |
| Số block ban đầu | 2 | 9 | 9.0 | 18 |
| Tổng ô của block ban đầu | 6 | 25 | 25.3 | 48 |
| Rule ghép dùng được | 1 | 5 | 8.3 | 83 |

- **Độ "khít":** dùng solver duyệt đồ thị ghép (bỏ qua hình học). Số level có end-state lấp kín 100% ô là **126/168**; slack 1–2 ô là 28 level; slack 3–7 ô là 14 level. Mọi level đều có lời giải.
- **Hình khối:** 2×2 (424), 1×1 (357), 1×2 hoặc 2×1 (548), 3×3 (42), 2×3 (63), I3 (47). Chỉ 11 block không phải chữ nhật (hình L). Thử thách nằm ở **ghép đúng món** và **xếp vừa khít**, không phải ở hình kỳ dị.
- **Bảng lớn hơn ≠ khó hơn.** Level khó nhất là level có bảng nhỏ (6–9 ô) nhưng 10–12 block phải ghép thành 1–3 món cuối. Ví dụ:
  - *MeowCarpet*: 10 block, 12 lần ghép, còn 1 món.
  - *Bento Lunch Box*: 14 block, 12 lần ghép.
  - *Flower Stand*: 3 968 trạng thái ghép khả dĩ, 19 rule kiểu công cụ.

### 3.3 Đường cong độ khó, lineup AB1 (đang chạy trên MuMu, `reports/lineup_ab1.csv`)
| Level | Ô bảng TB | Block TB | Lần ghép tối thiểu TB | Món cuối TB | Số trạng thái (trung vị) | Level có thiết bị khóa | Level có tool | Level lấp kín |
|---|---|---|---|---|---|---|---|---|
| 1–20 | 14.8 | 8.1 | 2.1 | 6.3 | 8 | 1 | 3 | 18/20 |
| 21–40 | 18.8 | 9.8 | 3.1 | 7.3 | 14 | 2 | 2 | 14/20 |
| 41–60 | 14.9 | 10.0 | 5.2 | 5.5 | 19 | 7 | 6 | 15/20 |
| 61–80 | 15.6 | 9.4 | 4.5 | 5.5 | 30 | 6 | 8 | 13/20 |
| 81–100 | 14.1 | 8.8 | 5.2 | 5.2 | 16 | 6 | 7 | 15/20 |
| 101–120 | 18.9 | 8.9 | 3.5 | 6.0 | 14 | 0 | 10 | 14/20 |

- **Nhịp chapter:** chapter "đồ vật" (vali, kit, tủ, hộp quà) gồm nhiều block, ít ghép và thiên về xếp hình. Chapter "nấu ăn / thủ công" (Tea Break, Workshop, Fast Food, Painting) có bảng nhỏ, chuỗi ghép dài và thiết bị khóa. Hai kiểu xen kẽ nhau tạo nhịp căng rồi nghỉ.
- Level 1 là *Weekend Escape* (vali 4×2): áo + quần ghép thành 1 chồng 2×2, máy sấy hình L 3 ô, máy ảnh 1×1, vừa đúng 8 ô. Tutorial dạy đúng 2 thao tác (ghép, kéo vào vali).
- Các cơ chế được giới thiệu dần: tool dùng N lần xuất hiện lần đầu ở level 12, thiết bị khóa ở level 13, ô có tag/slot ở level 16 và rác ở level 31. Ví dụ rõ nhất về lineage là bếp từ ở level 113.

### 3.4 Ví dụ phân tích level
```
lunchbox-a "Japanese Bento"  bảng 4x3 (12 ô), khay 4x3
  khay: cá hồi sống 2x1, chảo vuông 2x2 [KHÓA, dùng 2 lần], 2 quả trứng 1x1, cà rốt 2x1, dưa chuột 2x1
  cá hồi + chảo  → chảo (giữ lại) + cá hồi áp chảo 2x1
  trứng + chảo   → chảo (hết lượt, biến mất) + 2 miếng trứng cuộn 1x1
  → 5 món, 8/12 ô (bento có khoảng trống cho đẹp)

sweetbox-d "Candy Fest"  6 khe slot A–F, mỗi khe nhận đúng 1 món có tag
  dao cắt kẹo 1x1 (2 lần) + cây kẹo → nhiều miếng kẹo 2x2 [tag E/B]
  kẹo dẻo 2x1 (2 lần) + gói kẹo     → túi kẹo 2x2 [tag C/F]
  2 món có sẵn tag A/D; 4 miếng vỏ dưa phải ghép theo cặp đúng thứ tự (bidir)
```
