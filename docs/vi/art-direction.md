# Định hướng đồ họa và âm thanh

> Quyết định của nhóm (2026-10-27): **pixel art, phong cách indie.** Mọi asset, UI, font và âm thanh phải theo hướng này.

## Hình ảnh

- **Pixel art 2D**, góc nhìn từ trên xuống, camera orthographic.
- **Kích thước đề xuất:** tàu 32×32, đạn 8×8, tile 32×32, icon power-up 16×16. Cùng một Pixels Per Unit cho mọi asset.
- **Palette cố định** 16–32 màu (gợi ý chọn từ Lospec), ghi mã màu vào bảng design token.
- **Màu người chơi:** 6 màu phân biệt được với người mù màu, đủ tương phản trên nền không gian tối.
- **Animation:** frame-by-frame bằng sprite sheet.
- **Hiệu ứng game feel:** chớp sáng khi trúng, rung màn hình nhẹ khi nổ, hạt pixel khi tàu vỡ.

## Cài đặt trong Unity

- Texture: Filter Mode = **Point**, Compression = **None**, tắt mipmap.
- Dùng **Pixel Perfect Camera** (URP 2D) để sprite không nhòe hay rung trên nhiều độ phân giải điện thoại.
- Gom sprite vào **Sprite Atlas** để giảm draw call.
- Sorting Layer: Background → World → Ship → Projectile → FX → UI.

## UI

- Font pixel có license mở (ghi credit).
- Vẫn tuân thủ accessibility của môn: nút cảm ứng ≥ 48 dp, chữ tương phản ≥ 4,5:1, spacing theo lưới 8.
- Mỗi màn hình có trạng thái loading, empty, error, cùng phong cách pixel.

## Âm thanh

- SFX kiểu **chiptune / 8-bit**: bắn, trúng, nổ, nhặt power-up, dash, bấm nút.
- Nhạc nền chiptune cho menu và trong trận.

## Bản quyền

- Asset tải về phải ghi nguồn và license trong `docs/en/credits.md` (tạo khi có asset đầu tiên).
- Asset do AI tạo phải khai báo trong `docs/en/ai-usage-log.md`.

## Đã có

Map Astro Station trên nhánh `feature/ios-port` đã dùng trang trí pixel art.
