# Flute Knight

**Flute Knight** là một trò chơi 2D kết hợp giữa thể loại **Bullet Hell** và **Rhythm Game**, được phát triển bằng **Unity và C#**. Trong game, người chơi điều khiển nhân vật Flute Knight để né tránh các đòn tấn công của boss và phản đòn theo **nhịp điệu của âm nhạc**.

## Cốt truyện (cơ bản)
Câu chuyện diễn ra tại một vùng đất âm nhạc nơi mà sự hài hòa đã bị phá vỡ bởi những thế lực tiêu cực. Âm nhạc từng mang lại sự cân bằng và cảm hứng cho thế giới, nhưng giờ đây nó đang dần bị thay thế bởi sự hỗn loạn.

Flute Knight – một hiệp sĩ sử dụng âm nhạc làm sức mạnh – đứng lên chiến đấu để khôi phục lại sự hài hòa của thế giới. Bằng cây sáo của mình, anh phải đối mặt với những kẻ thù bị tha hóa và sử dụng nhịp điệu để phản đòn và chiến thắng.

## Gameplay

Người chơi có thể:

* Di chuyển nhân vật bằng **W, A, S, D** hoặc phím mũi tên
* **Parry (Shift)** để chặn đạn của boss
* **Attack (K)** để gây sát thương
* Thực hiện hành động **đúng nhịp beat của nhạc** để đạt điểm đánh giá tốt hơn (Miss / Good / Perfect)

Khi parry thành công, người chơi sẽ thu thập **chord** để kích hoạt cơ chế **Harmony Loop** giúp tăng sức mạnh.

## Core Systems

### Rhythm System

Gameplay được đồng bộ với nhịp nhạc thông qua BPM. Hệ thống `RhythmClock` phát sự kiện mỗi khi xuất hiện beat mới để các cơ chế khác trong game đồng bộ theo nhạc.

### Harmony Loop

Khi người chơi thu thập đủ chord từ việc parry đạn, hệ thống Harmony Loop sẽ kích hoạt và áp dụng các hiệu ứng buff hoặc debuff lên nhân vật.

### Boss System

Boss tấn công theo các **attack pattern đồng bộ với nhịp nhạc** và có nhiều phase khác nhau để tăng độ khó của trận đấu.

## Tools

Dự án sử dụng các công cụ:

* **Unity** – Game Engine
* **C#** – Ngôn ngữ lập trình
* **Pixilart / Piskel** – Thiết kế sprite
* **MuseScore** – Soạn nhạc và thiết kế rhythm


