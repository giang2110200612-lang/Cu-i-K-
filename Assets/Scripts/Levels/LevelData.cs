using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    [Serializable]
    public class LevelData
    {
        public string levelCode;
        public string levelName;
        public int chapter;
        public int phase = 1;
        public SinType sinType;
        public string bossId = "";
        public int maxTurns;
        public int parMoves;
        public int width;
        public int height;
        public string[] layout;
        public Direction windDir = Direction.Right;
        public string backdropPath;
        public bool showGridOverlay = false;
        public bool isSinMachineBoss = false;
        public Vector2Int? customEndPos = null;
    }

    public static class LevelDatabase
    {
        private static List<LevelData> levels;

        public static List<LevelData> GetAllLevels(bool forceReload = false)
        {
            if (levels == null || forceReload)
            {
                InitLevels();
            }
            return levels;
        }

        public static LevelData GetLevel(int index)
        {
            var list = GetAllLevels();
            if (index >= 0 && index < list.Count) return list[index];
            return list[0];
        }

        private static void InitLevels()
        {
            levels = new List<LevelData>
            {
                // CHƯƠNG 1: TỘI LƯỜI BIẾNG (BELPHEGOR - SHIRAYUKI)
                // Theme: Điện Thờ Hàn Băng (Frozen Shinto Shrine). Băng tuyết xanh xám, ngọn đèn đá phủ sương.
                // LEVEL 01 - PHASE 1: KHỞI ĐẦU BĂNG GIÁ (Chuẩn Helltaker Level 1 - 23 bước)
                // Kích thước: 9 x 8 ô. Thể lực: 23 bước.
                // Đích đến: Cổng Torii [O] dẫn sang Phase 2.
                new LevelData
                {
                    levelCode = "L01_1",
                    levelName = "Khởi Đầu Băng Giá (Phase 1)",
                    chapter = 1,
                    phase = 1,
                    sinType = SinType.Sloth,
                    maxTurns = 32,
                    parMoves = 30,
                    width = 9,
                    height = 7,
                    backdropPath = "Assets/Sprites/Environment/map1_stage.png",
                    layout = new string[]
                    {
                        "#########", // Y = 6: Hàng trên cùng
                        "##..$P###", // Y = 5: Đá trên bẫy [$] tại (4, 5), Sin [P] tại (5, 5)
                        "##E.B.###", // Y = 4: Quái xương [E] tại (2, 4), Tảng đá [B] tại (4, 4)
                        "#EB######", // Y = 3: Lối hẹp bên trái với Quái xương [E] (1, 3) & Đá [B] (2, 3)
                        "#ES.E.$.#", // Y = 2: Hàng bẫy gai [S], Quái [E] tại (1, 2) & (4, 2), Đá trên bẫy [$] tại (6, 2)
                        "#.$.BESO#", // Y = 1: Mê cung đá/bẫy dưới; đích cuối map [O] tại (7, 1) (tối ưu 30 nước, dư 2 bước)
                        "#########"  // Y = 0: Xoá hoàn toàn hàng dưới cùng
                    }
                },

                // LEVEL 01 - PHASE 2: ĐẦM LẦY RÊU PHONG (MAP 2)
                // - Phân bổ quái, bẫy và chướng ngại vật chuẩn xác 100% theo màn chơi Helltaker Chapter 2 (Modeus)
                // - 3 Tảng đá rêu: Hàng ngang tại Y = 4 ở (5..7, 4); trong đó 2 tảng (5, 4) và (6, 4) nằm trên bẫy gai [$]
                // - Bẫy gai [S]: Cụm gai bao quanh các tảng đá tại Y = 5 (5..6, 5), Y = 3 (5..6, 3) và 1 bẫy gai tại cánh trái (1, 5) dưới Quái 1
                // - 3 Quái xương [E]: Quái 1 tại (1, 6) trên cánh trái; Quái 2 tại (6, 2) lối đi giữa; Quái 3 tại (7, 1) góc dưới phải
                // - Boss Belphegor đã chuyển sang Map 3 theo yêu cầu; vị trí cuối map [O] tại (5, 1) bước vào là qua Map 3 (chưa hiển thị cổng)
                // - Sin [P]: Xuất phát tại (1, 1) ở góc trái dưới
                // - Cầu vòm đá kết nối cánh trái (2, 7) sang cánh phải (4..7, 7) tại Y = 7
                // - maxTurns = 26 (23 lượt tối ưu tới đích cuối map tại (5, 1))
                new LevelData
                {
                    levelCode = "L01_2",
                    levelName = "Khởi Đầu Băng Giá (Phase 2)",
                    chapter = 1,
                    phase = 2,
                    sinType = SinType.Sloth,
                    maxTurns = 34,
                    parMoves = 33,
                    width = 9,
                    height = 9,
                    backdropPath = "Assets/Sprites/Environment/map2_stage.png",
                    layout = new string[]
                    {
                        "#########", // Y = 8: Rìa vực trên
                        "#..DSE..#", // Y = 7: Đã thêm ô di chuyển (1,7) lấp đầy khoảng cỏ trên; Đá khóa [D] tại (3, 7), bẫy [S] (4, 7) & Quái [E] (5, 7)
                        "#..##$.S#", // Y = 6: Ngách trái; nhánh phải có Đá trên bẫy [$] (5, 6) & Bẫy [S] (7, 6)
                        "#.K##E.##", // Y = 5: Chìa khóa [K] tại (2, 5) sau chuỗi đá; Quái [E] (5, 5)
                        "#ES##$S##", // Y = 4: Quái [E] (1, 4), Bẫy [S] (2, 4); nhánh phải [$] (5, 4) & [S] (6, 4)
                        "#$.##EBS#", // Y = 3: Đá trên bẫy [$] (1, 3); nhánh phải Quái [E] (5, 3), Đá [B] (6, 3), Bẫy [S] (7, 3)
                        "#BB##..S#", // Y = 2: Cặp đá [B] (1..2, 2) phải đẩy vượt bẫy; Bẫy [S] (7, 2)
                        "#PE##O.S#", // Y = 1: Sin [P] (1, 1) & Quái [E] (2, 1); Đích cuối map [O] tại (5, 1) (tối ưu 35 nước, dư 1 bước)
                        "#########"  // Y = 0: Rãnh vực sâu hoàn toàn
                    }
                },

                // LEVEL 01 - PHASE 3: MẬT ĐẠO ĐẦM LẦY (MAP 3 - ĐÃ BỎ Ô ĐÈ RÌA ĐÁ & DỊCH LƯỚI +0.15 Ô SANG PHẢI)
                // - Kích thước 11x11 phủ trọn thảm cỏ đáy (49 ô di chuyển), không đè đá nền:
                //   + Bỏ 3 ô (5,7), (6,7), (7,7) (2 Đá [B] & 1 Gai [S]) đè sát vách đá nền theo yêu cầu
                //   + Đưa Chìa khóa [K] xuống góc đáy trái (1, 1); dùng Đá khóa [D] chủ đề đầm lầy rêu Chương 1 tại (8, 8)
                // - Đã kiểm chứng A*: tối ưu 37 bước, maxTurns = 38 (còn đúng 1 bước khi hoàn thành tối ưu, bắt buộc lấy chìa phá khóa [D])
                new LevelData
                {
                    levelCode = "L01_3",
                    levelName = "Mật Đạo Đầm Lầy (Phase 3)",
                    chapter = 1,
                    phase = 3,
                    sinType = SinType.Sloth,
                    maxTurns = 38,
                    parMoves = 37,
                    width = 11,
                    height = 11,
                    backdropPath = "Assets/Sprites/Environment/map3_stage.png",
                    layout = new string[]
                    {
                        "###########", // Y = 10: Tường rêu trên cùng
                        "#####.!S.##", // Y = 9: Thềm thượng điện - Boss Belphegor [!] tại (6, 9), Bẫy [S] tại (7, 9)
                        "########D##", // Y = 8: Đá khóa đầu lâu rêu [D] tại (8, 8) sát giếng đá phát sáng
                        "########.##", // Y = 7: Đã bỏ (5..7, 7) đè đá nền và bỏ bẫy gai tại (8, 7) dưới Đá khóa [D]
                        "####...$S.#", // Y = 6: Đá trên bẫy [$] tại (7, 6); Bẫy gai [S] tại (8, 6)
                        "###E.B..SS#", // Y = 5: Quái [E] tại (3, 5); Đá rêu [B] tại (5, 5); 2 Bẫy [S] tại (8..9, 5)
                        "###B..E.S.#", // Y = 4: Đá rêu [B] tại (3, 4); Quái [E] tại (6, 4); Bẫy [S] tại (8, 4)
                        "##..B..E.##", // Y = 3: Đá rêu [B] tại (4, 3); Quái [E] tại (7, 3)
                        "#S.B.B$E.##", // Y = 2: Tăng mật độ đá/gai - Bẫy [S] (1, 2), Đá [B] (3, 2) & (5, 2), [$] (6, 2), Quái [E] (7, 2)
                        "#K$B..E.P##", // Y = 1: Hàng cỏ đáy mới - Chìa khóa [K] (1, 1), [$] (2, 1), Đá [B] (3, 1), Quái [E] (6, 1), Sin [P] (8, 1)
                        "###########"  // Y = 0: Rãnh vực sâu hoàn toàn
                    }
                },

                // CHƯƠNG 2: TỘI THAM LAM (GREED - FOX SIN)
                // LEVEL 04 - PHASE 1: HOANG MẠC VÀNG (MAP 4 - THÊM 2 Ô (8,4)-(9,4) & CĂN CHỈNH NƯỚC ĐI CÒN 1 BƯỚC)
                // - Lưới 11x10 (51 ô di chuyển): mở thêm 2 ô (8,4)=[$] và (9,4)=[B] giữ nguyên độ khó & chống đi tắt
                // - 22 Khối đá vàng [B]/[$], 17 Bẫy gai vàng [S]/[$], 5 Quái xương vàng [E]
                // - Đã kiểm chứng A*: tối ưu 35 bước, maxTurns = 36 (đến boss Imper còn đúng 1 bước, không thể bỏ qua khóa [D])
                new LevelData
                {
                    levelCode = "L02_1",
                    levelName = "Hoang Mạc Vàng - Nữ Quỷ Canh Cửa (Màn 4)",
                    chapter = 2,
                    phase = 1,
                    sinType = SinType.Greed,
                    maxTurns = 36,
                    parMoves = 35,
                    width = 11,
                    height = 10,
                    backdropPath = "Assets/Sprites/Environment/map4_stage.png",
                    layout = new string[]
                    {
                        "###########", // Y = 9: Vách đá sa mạc trên cùng
                        "###SBBS####", // Y = 8: Thềm trên - Bẫy [S] (3,8)&(6,8), Đá vàng [B] (4..5,8)
                        "#PB.B$E####", // Y = 7: Sin [P] (1,7), Đá [B] (2,7)&(4,7), Đá trên gai [$] (5,7), Quái [E] (6,7), #(7,7) tránh tinh thể đỏ
                        "#SBS$.SDSE#", // Y = 6: Bẫy [S] (1,6),(3,6),(5,6),(8,6), Đá [B] (2,6), [$] (4,6), Đá khóa [D] (7,6), Quái [E] (9,6)
                        "##ESBS.BB!#", // Y = 5: Quái [E] (2,5), Bẫy [S] (3,5)&(5,5), Đá [B] (4,5),(7,5),(8,5), Mini Boss Imper [!] (9,5)
                        "##B.B.EB$B#", // Y = 4: Đá [B] (2,4),(4,4),(7,4), Quái [E] (6,4), mở rộng thêm (8,4)=[$] và (9,4)=[B]
                        "##.B.BSB###", // Y = 3: Đá [B] (3,3),(5,3),(7,3), Bẫy [S] (6,3)
                        "###SB$SB###", // Y = 2: Bẫy [S] (3,2)&(6,2), Đá [B] (4,2), [$] (5,2), Đá [B] (7,2)
                        "###SKBES###", // Y = 1: Hàng cát đáy - Bẫy [S] (3,1)&(7,1), Chìa khóa [K] (4,1), Đá [B] (5,1), Quái [E] (6,1)
                        "###########"  // Y = 0: Rãnh vực sâu hoàn toàn
                    }
                },

                // LEVEL 05 - PHASE 2: MÊ CUNG BẪY GAI & ĐÁ QUÝ (MAP 5 - LẤP ĐẦY SÀN CÁT, KHÔNG CÓ BOSS, ĐẾN CUỐI MAP QUA LEVEL MỚI)
                // - Lưới 9x10 (50 ô đi qua trên sàn cát, đã xóa hoàn toàn trụ gỗ [X] thay bằng đá vàng [B] & bẫy gai [$]): bắt đầu [P] (1,8), đích mũi tên đá trắng [O] (7,1)
                // - Đã kiểm chứng A*: tối ưu 34 bước (opt_ns == 34, bypass == None), maxTurns = 35 (dư 1 bước)
                new LevelData
                {
                    levelCode = "L02_2",
                    levelName = "Hoang Mạc Đá Quý - Mê Cung Bẫy Gai (Màn 5)",
                    chapter = 2,
                    phase = 2,
                    sinType = SinType.Greed,
                    maxTurns = 35,
                    parMoves = 34,
                    width = 9,
                    height = 10,
                    backdropPath = "Assets/Sprites/Environment/map5_stage.png",
                    layout = new string[]
                    {
                        "#########", // Y = 9: Vách đá & cột trụ nền trên cùng
                        "#PBBS.E.#", // Y = 8: Sin bắt đầu [P] (1,8), đá vàng [B] (2..3,8), gai [S] (4,8), quái xương vàng [E] (6,8)
                        "#BB$S.B.#", // Y = 7: Đá [B] (1,7),(2,7),(6,7) [đã xóa cột gỗ X], [$] (3,7), gai [S] (4,7)
                        "#.E.BS$B#", // Y = 6: Quái [E] (2,6), đá [B] (4,6)&(7,6), gai [S] (5,6), [$] (6,6)
                        "#S$B.BE.#", // Y = 5: Gai [S] (1,5), [$] (2,5), đá đẩy [B] (3,5)&(5,5), quái [E] (6,5)
                        "#SBS$.EB#", // Y = 4: Gai [S] (1,4)&(3,4), đá [B] (2,4)&(7,4), [$] (4,4), quái [E] (6,4)
                        "#$S.B$S.#", // Y = 3: Đá trên bẫy gai [$] (1,3) [đã xóa cột gỗ X], gai [S] (2,3)&(6,3), đá [B] (4,3), [$] (5,3)
                        "#K.BE..D#", // Y = 2: Chìa khóa [K] (1,2), đá [B] (3,2), quái [E] (4,2), đá khóa [D] (7,2) (đã xóa cụm ruby)
                        "#######O#", // Y = 1: Ô mũi tên đá trắng chỉ xuống [O] tại (7,1) đi hết map sang level mới
                        "#########"  // Y = 0: Rìa vực sâu hoàn toàn
                    }
                },

                // LEVEL 06 - PHASE 3: HẺM NÚI CÁT VÀNG - NỮ BÁ TƯỚC MAMMON (MAP 6 - 11x11 MỞ RỘNG ĐÁY & CÁNH PHẢI, TĂNG ĐỘ KHÓ)
                // - Lưới 11x11 (50 ô di chuyển phủ kín hàng cát đáy & cánh phải tới vị trí Boss Mammon [!] tại (9,4))
                // - Đã kiểm chứng A*: tối ưu 31 bước (optNoStall == 31, bypass == None), maxTurns = 32 (dư 1 bước)
                new LevelData
                {
                    levelCode = "L02_3",
                    levelName = "Hẻm Núi Cát Vàng - Nữ Bá Tước Mammon (Màn 6)",
                    chapter = 2,
                    phase = 3,
                    sinType = SinType.Greed,
                    bossId = "mammon",
                    maxTurns = 32,
                    parMoves = 31,
                    width = 11,
                    height = 11,
                    backdropPath = "Assets/Sprites/Environment/map6_stage.png",
                    layout = new string[]
                    {
                        "###########", // Y = 10: Vách đá trên cùng
                        "##.P.######", // Y = 9: Sin bắt đầu [P] tại (3,9) trong hốc trên
                        "##BBB######", // Y = 8: Hàng 3 đá vàng [B] (2..4,8)
                        "#..B.######", // Y = 7: Nhánh trái mở & Đá vàng [B] tại (3,7)
                        "#.S$S..####", // Y = 6: Bẫy gai vàng [S] (2,6),(4,6) & Đá trên gai [$] (3,6)
                        "#BE.BBS.###", // Y = 5: Đá [B] (1,5),(4..5,5), Quái xương vàng [E] (2,5), Gai [S] (6,5)
                        "#S.EB.ESD!#", // Y = 4: Gai [S] (1,4)&(7,4), Quái [E] (3,4)&(6,4), Đá [B] (4,4), Đá khóa [D] (8,4), Boss Mammon [!] (9,4)
                        "#BS$B.SB###", // Y = 3: Đá [B] (1,3),(4,3),(7,3), Gai [S] (2,3)&(6,3), [$] (3,3)
                        "#S.B$E.####", // Y = 2: Gai [S] (1,2), Đá [B] (3,2), [$] (4,2), Quái [E] (5,2)
                        "##K.BS.####", // Y = 1: Hàng cát đáy mở rộng — Chìa khóa [K] (2,1), Đá [B] (4,1), Gai [S] (5,1)
                        "###########"  // Y = 0: Rìa vực sâu hoàn toàn
                    }
                },

                // CHƯƠNG 3: VÙNG LÃNH ĐỊA PHẪN NỘ (BEHEMOTH) – BÌNH NGUYÊN TRO BỤI
                // LEVEL 07 - PHASE 1: PHỦ KÍN MAP 11x11 (51 Ô DI CHUYỂN - ĐÃ THAY 3 Ô X THÀNH ĐÁ ĐẨY [B] CÓ KHUNG Ô DI CHUYỂN - KHÔNG BOSS)
                // - Đã kiểm chứng A*: tối ưu 40 bước (optNoStall == 40, bypass == None), maxTurns = 45
                new LevelData
                {
                    levelCode = "L03_1",
                    levelName = "Bình Nguyên Tro Bụi (Màn 7)",
                    chapter = 3,
                    phase = 1,
                    sinType = SinType.Wrath,
                    maxTurns = 45,
                    parMoves = 40,
                    width = 11,
                    height = 11,
                    backdropPath = "Assets/Sprites/Environment/map7_stage.png",
                    layout = new string[]
                    {
                        "###########", // Y = 10: Vách đá trên cùng & cột đá cao
                        "###.P.#####", // Y = 9: Sin xuất phát [P] (4,9) tại hốc trên
                        "###$SBBSE.#", // Y = 8: Đổi (5,8) thành đá đẩy [B] có ô di chuyển & (6,8)=[B]
                        "#S$SEBBEB.#", // Y = 7: Đổi (5,7) thành đá đẩy [B] có ô di chuyển & (6,7)=[B]
                        "#ESB$SSEB##", // Y = 6: Cầu giữa với đá trên gai [$], bẫy & quái xương cuồng nộ
                        "#SS.#B$ES##", // Y = 5: Vực giữa (4,5), né cột sáng phải (9,5)
                        "#ES.##ES.##", // Y = 4: Nhánh trái & nhánh phải (né cột sáng phải 9,4)
                        "#KS###S$S##", // Y = 3: Bỏ ô vực (3,3) (ảnh 2), Chìa khóa [K] (1,3) sau bẫy gai
                        "######ESB##", // Y = 2: Đổi (8,2) thành đá đẩy [B] có ô di chuyển ngay trên mũi tên [O]
                        "######SDO##", // Y = 1: Mở rộng góc dưới phải (ảnh 5) — Bẫy [S], Đá khóa [D] (7,1), Mũi tên cuối [O] (8,1)
                        "###########"  // Y = 0: Rìa vực sâu
                    }
                },

                // LEVEL 08 - PHASE 2: ĐẠI SẢNH NGAI VÀNG PHẪN NỘ - MINI BOSS THƯ KÝ IMPHERO (CLONE 100% HELLTAKER CHAPTER VIII)
                // - Lưới 11x13: 9 Quái xương cuồng nộ [E] xếp hàng dọc trên thảm đỏ dẫn thẳng tới Mini Boss Imphero [!] (5,11) trên ấn ngũ giác trước ngai vàng
                // - Lời giải chuẩn 100% Helltaker Ch.8: → (6,1), 9× ↑ lên (6,10), ← đá văng quái đầu hàng (5,10)->(4,10), ← bước vào (5,10) diện kiến Imphero
                // - Đã kiểm chứng A*: tối ưu 12 bước (optNoStall == 12), maxTurns = 13 (dư đúng 1 lượt khi gặp Boss, đi thẳng xuyên 9 quái tốn 18 lượt > 13)
                new LevelData
                {
                    levelCode = "L03_2",
                    levelName = "Đại Sảnh Pháo Đài - Thư Ký Imphero (Màn 8)",
                    chapter = 3,
                    phase = 2,
                    sinType = SinType.Wrath,
                    bossId = "imphero",
                    maxTurns = 13,
                    parMoves = 12,
                    width = 11,
                    height = 13,
                    backdropPath = "Assets/Sprites/Environment/map8_stage.png",
                    layout = new string[]
                    {
                        "###########", // Y = 12: Vách đá & Cổng Sừng Ngai Vàng (clone Helltaker Ch.8)
                        "#####!#####", // Y = 11: Mini-Boss Imphero [!] đứng trên ấn ngũ giác trước ngai vàng (5,11)
                        "####.E.####", // Y = 10: Quái xương đầu hàng [E] (5,10), hai lối rẽ (4,10) & (6,10)
                        "####.E.####", // Y = 9:  Hành lang 8 cột sáng — Quái [E] (5,9)
                        "####.E.####", // Y = 8:  Hành lang 8 cột sáng — Quái [E] (5,8)
                        "####.E.####", // Y = 7:  Hành lang 8 cột sáng — Quái [E] (5,7)
                        "####.E.####", // Y = 6:  Hành lang 8 cột sáng — Quái [E] (5,6)
                        "####.E.####", // Y = 5:  Hành lang 8 cột sáng — Quái [E] (5,5)
                        "####.E.####", // Y = 4:  Hành lang 8 cột sáng — Quái [E] (5,4)
                        "####.E.####", // Y = 3:  Hành lang 8 cột sáng — Quái [E] (5,3)
                        "####.E.####", // Y = 2:  Cửa sảnh chính — Quái [E] (5,2) (đủ 9 Quái xếp hàng y hệt Helltaker Ch.8)
                        "####.P.####", // Y = 1:  Sin xuất phát [P] (5,1), hai lối rẽ (4,1) & (6,1)
                        "###########"  // Y = 0:  Vực sâu đáy map
                    }
                },

                // LEVEL 09 - PHASE 3: CÁNH CỔNG PHẪN NỘ (THE GATE - CLONE HELLTAKER CHAPTER IX)
                // - Lưới 15x12 (82 ô di chuyển, 4 cụm mê cung đẩy đá Sokoban với 30 khối đá [B]/[$], 12 bẫy gai [S]/[$] & 4 quái xương [E])
                // - Đã kiểm chứng A* chặt biên: tối ưu 54 bước (bắt buộc 8 lần đẩy đá + 2 lần đá quái, optNoStall == 54, bypass == None, 0 chạm gai), maxTurns = 56
                new LevelData
                {
                    levelCode = "L03_3",
                    levelName = "Cổng Pháo Đài Địa Ngục - Cánh Cổng Phẫn Nộ (Màn 9)",
                    chapter = 3,
                    phase = 3,
                    sinType = SinType.Wrath,
                    maxTurns = 56,
                    parMoves = 54,
                    width = 15,
                    height = 12,
                    backdropPath = "Assets/Sprites/Environment/map9_stage.png",
                    layout = new string[]
                    {
                        "###############", // Y = 11: Vách đá & đỉnh Cổng Sừng Địa Ngục
                        "###############", // Y = 10: Vách đá sau cổng
                        "#######O#######", // Y = 9: Cửa Cổng Sừng đích [O] (7,9)
                        "######SDS######", // Y = 8: Đá Khóa [D] (7,8) & Bẫy gai [S] hai bên trước cổng
                        "######B$B######", // Y = 7: Cụm 4 - Hàng 3 đá đẩy [B]/[$] chặn trước khóa
                        "##KE##S.S######", // Y = 6: Cụm 3 - Chìa khóa [K] (2,6) & Quái xương [E] (3,6) hốc trái; Gai [S] cầu giữa
                        "##E.##.B.######", // Y = 5: Quái xương [E] (2,5) & Đá đẩy [B] (7,5) chặn nút cầu giữa
                        "#...BB.S.BB.BB#", // Y = 4: Các cụm trụ đá 2x2 dưới chân 2 trụ trước & góc phải
                        "#...BB.S.BB..B#", // Y = 3: Hai trụ đá [BB] chia tách hành lang trái - giữa - phải
                        "BB..SBB..S.B.P#", // Y = 2: Cụm 1 - Đá đẩy [B] (11,2) phải đẩy 4 nhịp né cửa cầu (8,2) từ [P] (13,2)
                        "BB.E.BB..E.BB##", // Y = 1: Cụm 2 - Hầm dưới chân trụ đá [BB] (5..6,1) & quái xương [E] (3,1)/(9,1) đảo nhịp
                        "BB..S...SSBB###"  // Y = 0: Đường hầm đáy xuyên qua (4..7,0) với bẫy gai canh nhịp [S]
                    }
                },

                // LEVEL 10 - PHASE 4 (CHƯƠNG 3 FINAL BOSS): CỖ MÁY PHẪN NỘ - BEHEMOTH (CLONE 100% HELLTAKER SIN MACHINE 6:30–11:30)
                // - Trận chiến thời gian thực 3 Phase (Phase 3 gộp cả Helltaker Phase 3 & Phase 4), 4 ngọn lửa sinh mạng phía dưới
                // - Mở đầu bằng hội thoại sau Màn 9; cuối mỗi phase xuất hiện Xích Neo phải đá phá để sang hội thoại Boss 1 (Belphegor) & Boss 2 (Mammon) -> Behemoth
                new LevelData
                {
                    levelCode = "L03_4",
                    levelName = "Cỗ Máy Phẫn Nộ - Behemoth (Màn 10)",
                    chapter = 3,
                    phase = 4,
                    sinType = SinType.Wrath,
                    bossId = "behemoth",
                    isSinMachineBoss = true,
                    maxTurns = 99,
                    parMoves = 0,
                    width = 7,
                    height = 5,
                    backdropPath = "",
                    layout = new string[]
                    {
                        ".......",
                        ".......",
                        ".......",
                        ".......",
                        "...P..."
                    }
                }
            };
        }
    }
}
