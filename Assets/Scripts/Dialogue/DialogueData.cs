using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulOfTheRelic
{
    public enum BossEmotion
    {
        Normal,
        Sad,
        Happy,
        Disappointed,
        Angry
    }

    [Serializable]
    public class DialogueChoice
    {
        [TextArea(2, 4)] public string choiceText;
        public bool isCorrect;
        public bool isBadEnd = false;
        public string nextStageId = "";
        [TextArea(2, 4)] public string outcomeText;
        public BossEmotion resultingEmotion = BossEmotion.Normal;
        public List<string> reactionLines = new List<string>();
        public List<string> victoryFollowUpDialogues = new List<string>();
    }

    [Serializable]
    public class DialogueStage
    {
        public string stageId;
        public BossEmotion initialEmotion = BossEmotion.Normal;
        [TextArea(3, 6)] public string bossDialogue;
        public List<DialogueChoice> choices = new List<DialogueChoice>();
    }

    [Serializable]
    public class CutsceneDialogueLine
    {
        public string speakerId;
        public string speakerName;
        public string speakerTitle;
        public BossEmotion emotion = BossEmotion.Normal;
        public string dialogueText;
        public string sfxHook = "";
        public bool screenShake = false;
    }

    [Serializable]
    public class SinJudgmentScenario
    {
        public SinType sinType;
        public string bossName;
        public string bossTitle;
        [TextArea(3, 6)] public string bossOpeningDialogue;
        public List<DialogueChoice> choices = new List<DialogueChoice>();
        public List<DialogueStage> stages = new List<DialogueStage>();

        public DialogueStage GetInitialStage()
        {
            if (stages != null && stages.Count > 0)
            {
                return stages[0];
            }

            return new DialogueStage
            {
                stageId = "root",
                initialEmotion = (sinType == SinType.Sloth) ? BossEmotion.Sad : BossEmotion.Normal,
                bossDialogue = bossOpeningDialogue,
                choices = choices ?? new List<DialogueChoice>()
            };
        }

        public DialogueStage GetStage(string stageId)
        {
            if (stages == null || string.IsNullOrEmpty(stageId)) return null;
            for (int i = 0; i < stages.Count; i++)
            {
                if (stages[i] != null && stages[i].stageId == stageId)
                {
                    return stages[i];
                }
            }
            return null;
        }
    }

    public static class SinJudgmentDatabase
    {
        private static SinJudgmentScenario BuildMultiStageScenario(
            SinType sinType,
            string bossName,
            string bossTitle,
            List<DialogueStage> stages)
        {
            DialogueStage first = (stages != null && stages.Count > 0) ? stages[0] : new DialogueStage();
            return new SinJudgmentScenario
            {
                sinType = sinType,
                bossName = bossName,
                bossTitle = bossTitle,
                bossOpeningDialogue = first.bossDialogue,
                choices = first.choices,
                stages = stages
            };
        }

        public static SinJudgmentScenario GetScenario(SinType sinType, string bossId = "")
        {
            if (sinType == SinType.Greed && string.Equals(bossId, "mammon", StringComparison.OrdinalIgnoreCase))
            {
                return BuildMultiStageScenario(
                    SinType.Greed,
                    "Mammon",
                    "Nữ Bá Tước Hẻm Núi Cát Vàng",
                    new List<DialogueStage>
                    {
                        new DialogueStage
                        {
                            stageId = "q1",
                            initialEmotion = BossEmotion.Normal,
                            bossDialogue = "(Ngồi vắt chân trên ngai vàng nạm đá quý, Mammon khẽ dừng đồng tiền cổ trên đầu ngón tay khi nhìn thấy bạn bước vào đại điện)\n\"Thật thú vị... Người gác cổng nổi tiếng chặt chẽ của ta—Imper—lại tự mở khóa để ngươi bước qua mà két thu phí vẫn nhẹ tênh. Nói ta nghe xem, tên mặc vest bình thản kia: ngươi đã dùng món hời gì để qua mắt được cô ấy vậy?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Không dùng tiền—tôi chỉ cho cô ấy thấy thứ vàng bạc không mua được: sự thẳng thắn.\"",
                                    isCorrect = false,
                                    nextStageId = "q2",
                                    resultingEmotion = BossEmotion.Normal,
                                    outcomeText = "(Đồng tiền cổ trên ngón tay Mammon khẽ kêu 'tách' một tiếng rồi nằm gọn trong lòng bàn tay nàng)\n\"Sự thẳng thắn trước mặt kẻ giữ kho báu của Tham Lam? Hô... Không ngờ Imper—đứa lúc nào cũng giấu ánh mắt sau cặp kính đen—lại xiêu lòng vì một câu nói trần trụi đến thế.\"",
                                    reactionLines = new List<string>
                                    {
                                        "(Nàng chống cằm nhìn xuống đống châu báu chất cao dưới chân ngai, nụ cười bỗng pha chút chán chường khó giấu)\n\"Thật ra, sống hàng trăm năm trên núi vàng này, thứ khiến ta ngộp thở nhất lại chính là việc cái gì cũng có thể mua bằng giá niêm yết...\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi mang cả rương vàng ròng và kim cương lên dâng Nữ Bá Tước đây!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Disappointed,
                                    outcomeText = "(Mammon búng nhẹ đồng tiền cổ lăn lóc xuống nền cát, ánh nhìn nguội lạnh đi tức thì)\n\"Đem vàng tới hối lộ Nữ Bá Tước Hẻm Núi Cát Vàng chẳng khác nào chở cát ra sa mạc. Nếu chỉ có vậy thì ngay cả Imper cũng chẳng buồn nhìn ngươi lần thứ hai—tiễn khách!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi chẳng cần qua mắt ai cả—giao Dấu Ấn Tham Lam ra nhanh gọn đi!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Đôi mắt hổ phách lóe lên tia sắc lạnh, đôi cánh dơi viền vàng bung rộng che kín cả ánh đèn dầu)\n\"Ăn cướp ngay giữa kho bạc của ta mà không thèm cả một lời thương lượng? Được, ta đúc ngươi thành tượng vàng giữ cổng thay cho cái miệng hỗn láo đó!\""
                                }
                            }
                        },
                        new DialogueStage
                        {
                            stageId = "q2",
                            initialEmotion = BossEmotion.Normal,
                            bossDialogue = "(Mammon bước chậm xuống bậc thềm đá quý, kéo nhẹ sợi xích vàng trên cổ tay khi nhắc tiếp nỗi chán chường ban nãy)\n\"Ngươi nói vàng bạc không mua được thứ ngươi có. Nhưng với một chủ tiệm bánh bình thường lạc từ nhân gian xuống đây... rốt cuộc ngươi có giá trị gì hơn hàng vạn linh hồn ngoài kia mà dám đứng thương lượng ngang hàng với Tham Lam?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Vì tôi chẳng bán mình—tôi kéo cả Thất Đại Tội rời khỏi những ngai vàng buồn tẻ này.\"",
                                    isCorrect = false,
                                    nextStageId = "q3",
                                    resultingEmotion = BossEmotion.Happy,
                                    outcomeText = "(Đôi mắt hổ phách của Mammon mở lớn, làn da mật ong khẽ ửng sáng dưới ánh đuốc như vừa bắt gặp báu vật thật sự)\n\"Hô hô... Không bán mình để làm nô lệ, mà lại dám biến cả Thất Đại Tội thành 'chiến lợi phẩm' trong hành trình của riêng ngươi?!\"",
                                    reactionLines = new List<string>
                                    {
                                        "(Nàng tiến sát lại chỉ cách một bước chân, khẽ cười với vẻ vừa ngạo nghễ vừa bị chinh phục)\n\"Quả nhiên... thứ càng không mua được bằng vàng thì giá trị lại càng khiến ta phát cuồng! Nói vậy là ta bắt đầu muốn góp cổ phần vào hành trình điên rồ này rồi đấy.\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi có thể làm kế toán, lau dọn và kiểm kê kho bạc chuẩn từng đồng!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Mammon bật cười lạnh, chóp đuôi trái tim vàng quật nát tảng đá bên cạnh Sin)\n\"Ta vừa nói thứ ngán tận cổ là đếm đi đếm lại những con số chết tiệt trên núi vàng, vậy mà ngươi lại tự rao mình làm tên thư ký quèn?! Biến khỏi mắt ta!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Chắc là... sự may mắn vì tôi giải được hết bẫy ngoài hẻm núi?\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Disappointed,
                                    outcomeText = "(Mammon thở dài thu tay lại, xoay gót quay về ngai vàng)\n\"Vận may là thứ nay còn mai mất—không thương nhân nào dám đặt cược vào một kẻ còn chẳng tự định giá nổi bản thân mình.\""
                                }
                            }
                        },
                        new DialogueStage
                        {
                            stageId = "q3",
                            initialEmotion = BossEmotion.Happy,
                            bossDialogue = "(Mammon nâng nhẹ cằm bạn bằng đầu ngón tay đeo đầy nhẫn vàng, tiếp nối ngay đề nghị góp cổ phần vừa rồi với nụ cười ranh mãnh)\n\"Đã gọi là 'góp cổ phần' thì mọi giao dịch với ta đều phải rạch ròi lợi tức. Nếu ta rời bỏ Hẻm Núi Cát Vàng và ký khế ước trao Dấu Ấn Tham Lam cho ngươi ngay lúc này... cổ tức độc quyền của riêng ta là gì, Sin?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Ngồi cùng bàn ăn của tôi mỗi tối—có bánh kếp nóng, rượu ngon và vị trí đối tác hàng đầu.\"",
                                    isCorrect = true,
                                    resultingEmotion = BossEmotion.Happy,
                                    outcomeText = "(Mammon khựng lại một nhịp rồi bật cười vang đầy mãn nguyện, đôi má mật ong ửng đỏ khi ngón tay nàng khẽ níu lấy ve áo vest của bạn)\n\"Chốt cái giá quá hời đấy, ông chủ tiệm bánh! Giữa sa mạc khô khốc này chẳng núi vàng nào mua nổi một bữa tối ấm áp có rượu ngon và kẻ dám đặt ta ngang hàng như vậy đâu...\"",
                                    victoryFollowUpDialogues = new List<string>
                                    {
                                        "(Nàng tung đồng tiền cổ lên cao lần cuối rồi áp Dấu Ấn Tham Lam rực ánh kim thẳng vào lòng bàn tay Sin)\n\"Từ khoảnh khắc này, ngươi và cả cuộc chinh phục của ngươi chính thức nằm trong danh mục đầu tư độc quyền của Nữ Bá Tước Mammon—chớ hòng quỵt nợ bữa tối của ta nhé ♥\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Nàng sẽ được chia đều một phần bảy thời gian với các chị em còn lại.\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Nụ cười trên môi Mammon tắt ngấm ngay tức thì, ánh vàng quanh phòng cuộn xoáy dữ dội)\n\"Một phần bảy?! Với Tham Lam, hoặc là vị trí ưu tiên, hoặc là hủy sạch hợp đồng! Cút khỏi hẻm núi!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Chắc là cảm giác phiêu lưu cho đỡ buồn chán thôi, lời lãi tính sau!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Disappointed,
                                    outcomeText = "(Mammon thu tay về, nhún vai lạnh nhạt đóng sập quyển sổ vàng)\n\"Nói năng mơ hồ 'tính sau' với một nhà đầu tư... Thương vụ đổ bể rồi, anh bạn ạ.\""
                                }
                            }
                        }
                    });
            }

            if (sinType == SinType.Wrath && string.Equals(bossId, "imphero", StringComparison.OrdinalIgnoreCase))
            {
                return BuildMultiStageScenario(
                    SinType.Wrath,
                    "Imphero",
                    "Thư Ký Công Sở Pháo Đài Phẫn Nộ",
                    new List<DialogueStage>
                    {
                        new DialogueStage
                        {
                            stageId = "q1",
                            initialEmotion = BossEmotion.Normal,
                            bossDialogue = "(Đứng thẳng lưng chặn ngay cửa ngai vàng, Imphero kẹp chặt tập hồ sơ sắt đen chịu nhiệt và nheo đôi mắt rực lửa nhìn vết xước trên tay áo bạn)\n\"Xuyên qua cả hàng chín tên lính xương bảo vệ sảnh chính mà áo vest vẫn còn phẳng phiu—khá đấy. Nhưng trước khi được gặp Sếp Behemoth, mọi kẻ lạ đều phải qua cửa thẩm định của Thư Ký ta. Nói đi: ngươi tới đây xin đầu hàng làm sai vặt, hay muốn khiêu chiến?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Không cái nào cả—tôi mời cô rời bàn giấy ngột ngạt này, gia nhập đội của tôi.\"",
                                    isCorrect = false,
                                    nextStageId = "q2",
                                    resultingEmotion = BossEmotion.Normal,
                                    outcomeText = "(Cây bút máy rực lửa đang xoay trên đầu chiếc đuôi chợt khựng lại giữa không trung; Imphero nheo đôi mắt cam đỏ, vừa sững sờ vừa cảnh giác)\n\"C-Cái gì? Đứng trước phòng làm việc của Chủ Nhân Phẫn Nộ mà dám chiêu mộ thẳng thư ký riêng của ngài ấy ư?!\"",
                                    reactionLines = new List<string>
                                    {
                                        "(Nàng khẽ thở hắt ra một hơi dài đầy mệt mỏi khi liếc nhìn chồng hồ sơ cao ngất đang cháy sém ở góc bàn)\n\"Thú thật, ngày nào cũng phải dọn đống tro tàn và giấy tờ Sếp Behemoth đập nát đúng là muốn phát điên... Nhưng ta vẫn thắc mắc một điều.\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Vâng thưa Thư Ký! Tôi xin cúi đầu làm chân chạy vặt trung thành nhất!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Ánh mắt rực lửa lóe sáng lạnh lẽo, Imphero gập sập bảng kẹp sắt đen giáng thẳng một cú tiễn Sin bay ngược khỏi thảm đỏ)\n\"Chân chạy vặt hèn nhát ở pháo đài này thiếu gì—kẻ đến đối diện với Phẫn Nộ mà mới mở miệng đã quỳ thì không qua nổi vòng giữ xe đâu!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Thư ký xinh đẹp đừng nổi nóng mà... Cho tôi đi nhờ qua cổng một chút thôi!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Đường gân mảnh nổi rõ trên thái dương, Imphero xoay người tung cú đá thẳng hất Sin lăn dài xuống bậc thềm)\n\"Lấy giọng điệu cợt nhả đó ra trêu ngươi khi ta đang trực ca?! Sai quy trình, mời anh về lại đầu sảnh!\""
                                }
                            }
                        },
                        new DialogueStage
                        {
                            stageId = "q2",
                            initialEmotion = BossEmotion.Normal,
                            bossDialogue = "(Imphero xoay nhẹ cây bút máy nhìn thẳng vào mắt bạn, giọng hạ xuống thực tế hơn hẳn sau tiếng thở dài vừa nãy)\n\"Công việc ở đây vắt kiệt sức lực thật đấy, nhưng ít ra ta biết rõ nó trả cho ta quyền lực và trật tự. Nếu bỏ cái bàn giấy pháo đài này để đi theo một ông chủ tiệm bánh như anh... tan ca rồi tôi được gì ngoài rắc rối?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Một ly cà phê đen pha chuẩn, đĩa bánh kếp socola nóng và một ông chủ biết san sẻ việc.\"",
                                    isCorrect = false,
                                    nextStageId = "q3",
                                    resultingEmotion = BossEmotion.Happy,
                                    outcomeText = "(Vai áo sơ mi trắng của Imphero khẽ thả lỏng hẳn xuống; hai gò má thoáng ửng đỏ giữa làn khói nóng của đại sảnh)\n\"Cà phê đen đúng gu... bánh kếp socola... và một nơi tan ca không còn tiếng gầm rú đập phá bàn làm việc sao?!\"",
                                    reactionLines = new List<string>
                                    {
                                        "(Nàng vội hắng giọng dùng bảng hồ sơ che đi khóe môi đang cong nhẹ, lén chỉnh lại cà vạt đỏ cho ngay ngắn)\n\"Khụ—đ-đừng tưởng một câu đánh trúng tâm lý dân văn phòng thiếu ngủ là xong chuyện! Thỏa thuận phúc lợi thì ổn rồi, nhưng năng lực thực chiến của anh mới là vấn đề.\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Đi theo tôi thì từ giờ cô phải xin phép trước mỗi khi muốn mở miệng đấy!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Ngọn sừng nứt sáng rực sắc cam cháy, Imphero vung bảng kẹp sắt đánh vang cả sảnh đá)\n\"Rời khỏi một kẻ nóng tính để đi làm nô lệ cho một tên độc tài hợm hĩnh?! Đề nghị thương lượng bị bác bỏ vĩnh viễn!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi cũng chưa tính tới phúc lợi... cứ qua ải xong rồi mình bàn tiếp sau nhé?\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Disappointed,
                                    outcomeText = "(Imphero đặt mạnh cây bút xuống gạch chéo thẳng một đường đỏ lên tờ hồ sơ của Sin)\n\"Không kế hoạch, không cam kết rõ ràng—cách làm việc lề mề đó chính là thứ tôi ghét nhất ở công sở!\""
                                }
                            }
                        },
                        new DialogueStage
                        {
                            stageId = "q3",
                            initialEmotion = BossEmotion.Happy,
                            bossDialogue = "(Imphero lật mở trang cuối trên bảng kẹp tài liệu, nối tiếp ngay câu hỏi về năng lực thực chiến vừa rồi)\n\"Câu thẩm định cuối cùng trước khi tôi đóng dấu cho qua cổng: Sếp Behemoth bên trong đang ở trạng thái cuồng nộ nhất, hoàn toàn không dễ nói chuyện như tôi đâu. Khi ngọn lửa và xiềng xích của ngài ấy ập xuống, anh tính xử lý thế nào?\"",
                            choices = new List<DialogueChoice>
                            {
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi tự đứng mũi chịu sào đối diện Behemoth—còn cô cứ pha sẵn tách cà phê chờ kết quả.\"",
                                    isCorrect = true,
                                    resultingEmotion = BossEmotion.Happy,
                                    outcomeText = "(Imphero sững người nhìn vẻ bình thản của Sin, rồi bất giác bật cười khẽ—nụ cười hiếm hoi xóa sạch vẻ căng thẳng thường trực trên gương mặt thư ký)\n\"Tự mình gánh hết phần nguy hiểm, lại còn dặn thư ký pha cà phê chờ sẵn... Đúng là kiểu sếp khiến người ta cam tâm tình nguyện làm tăng ca mà!\"",
                                    victoryFollowUpDialogues = new List<string>
                                    {
                                        "(Nàng dùng chiếc đuôi kẹp cây bút rực lửa ký xoẹt một chữ xác nhận sáng rực lên tập hồ sơ rồi nghiêng người nhường lối)\n\"Duyệt! Cánh cổng dẫn sang Pháo Đài Phẫn Nộ mở rồi đấy—đừng có chết dưới tay Behemoth trước khi kịp rán cho tôi mẻ bánh kếp socola đấy nhé ♥\""
                                    }
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Có gì căng thẳng thì nhờ Thư Ký đứng ra hòa giải và gánh hộ tôi một tay!\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Angry,
                                    outcomeText = "(Cây bút máy bùng lửa gãy làm đôi trong tay Imphero—một cú quật bảng sắt tiễn kẻ đùn đẩy trách nhiệm bay thẳng về đầu ải)\n\"Đùn đẩy rắc rối cho cấp dưới gánh đạn hộ?! Hèn nhát thế thì đừng mơ gặp Sếp Behemoth!\""
                                },
                                new DialogueChoice
                                {
                                    choiceText = "\"Tôi sẽ tìm cách lén lút lẻn vòng cửa sau để tránh đụng độ trực diện.\"",
                                    isCorrect = false,
                                    isBadEnd = true,
                                    resultingEmotion = BossEmotion.Disappointed,
                                    outcomeText = "(Imphero gập sập tập hồ sơ, ánh mắt lộ rõ vẻ thất vọng lạnh lẽo)\n\"Kẻ đối diện Phẫn Nộ mà chỉ chăm chăm chạy trốn cửa sau thì không đủ tư cách nhận chữ ký thông hành của tôi.\""
                                }
                            }
                        }
                    });
            }

            switch (sinType)
            {
                case SinType.Sloth:
                    return BuildMultiStageScenario(
                        SinType.Sloth,
                        "Belphegor",
                        "Thiếu Nữ Ngái Ngủ Đầm Lầy Rêu",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Sad,
                                bossDialogue = "(Vắt vẻo trên chiếc võng dây leo giữa tầng rêu ẩm, Belphegor kéo ống tay áo rộng che nửa mặt rồi khẽ hé một mắt nhìn bạn)\n\"Ưm... Đẩy cả tảng đá nặng trình trịch qua bãi gai nhọn chỉ để đứng trước mặt ta thở dốc thế à? Bộ nhân gian hết chỗ nghỉ rồi sao mà tên mặc vest nhà ngươi lại mò vào giấc ngủ của ta...\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Thực ra tôi cũng vừa tan ca mệt rã rời rồi—ngủ quên chút chắc cũng chẳng sao.\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Belphegor chớp mắt ngơ ngác nhìn quầng thâm nhẹ và mùi bột bánh thoang thoảng trên tạp dề giấu dưới lớp áo vest của bạn)\n\"Hả...? Không quát tháo bắt ta giao báu vật, mà lại thở dài đồng cảm với sự mệt mỏi của một con quỷ lười biếng ư?\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng chậm rãi ngồi dậy trên mép võng, vài nhành rêu xanh khẽ rủ xuống vai áo đầy tò mò)\n\"Thú thật nhìn ngươi cũng chẳng giống hạng chiến binh hiếu chiến gì. Nếu đã kiệt sức đến mức đó...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Dậy mau đi! Tôi không có thời gian ngắm cô ngủ nướng đâu!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Đôi mắt rêu xanh bừng tỉnh lạnh buốt—hàng rễ gai khổng lồ từ lòng đất vọt lên trói chặt lấy Sin trong nháy mắt)\n\"Người đang gắt gỏng ồn ào ngoài kia có ít đâu... Đã thích vội vã thế thì nằm xuống bùn mà ngủ luôn một thể đi!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Chỉ đưa Dấu Ấn Lười Biếng ra đây thôi, rồi tôi biến ngay cho cô ngủ tiếp.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Nàng kéo trùm khăn lên quá đầu, quay lưng vào vách đá rồi phẩy tay tắt ngấm ánh sáng vòng ma thuật)\n\"Nhạt nhẽo và máy móc y hệt mấy kẻ từng đi qua đây... Đừng phí lời với một người không hề hiểu ý nghĩa của sự nghỉ ngơi.\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Sad,
                                bossDialogue = "(Belphegor chống cằm đong đưa nhẹ chiếc võng, nối tiếp ngay suy nghĩ vừa nãy bằng giọng khẽ khàng)\n\"Đã mệt đến rã rời như thế, sao lúc nãy ngươi không nằm yên ở căn nhà của ngươi đi—mà lại liều mạng băng qua đầm lầy chông gai để tìm tới ta làm gì?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Bởi một mình ăn bánh kếp uống rượu trên sofa mãi cũng cô đơn—tôi muốn rủ nàng về cùng.\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Nàng sững người suốt mấy giây liền, hai bên gò má nhợt nhạt bỗng ửng lên sắc hồng dịu dàng hiếm thấy)\n\"Đ-Đi qua bao nhiêu gai nhọn chỉ vì... không muốn ngồi ăn bánh kếp một mình trên ghế sofa thôi sao?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Belphegor bật cười khẽ, ánh mắt ngái ngủ ánh lên tia ấm áp chưa từng có suốt hàng thế kỷ cô độc ở đầm rêu)\n\"Thật hoang đường... Nhưng nghe tới chuyện có người đợi mình bên đĩa bánh ấm, tự nhiên cái võng lạnh lẽo này cũng hết muốn nằm nữa.\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vì tôi muốn chứng tỏ sức mạnh chinh phục toàn bộ vùng đất mới này!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Belphegor ngáp dài một hơi thượt rồi kéo chăn rêu phủ kín người)\n\"Chinh phục với chẳng vinh quang... Mới nghe thôi đã thấy mệt thay rồi. Mấy gã thích ra vẻ anh hùng lúc nào cũng chán phèo.\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tại ở yên một chỗ thấy vô tích sự quá, phải đi làm cho có thành tích!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Làn sương độc xanh đặc quánh tức thì dâng trào nuốt trọn khoảng sân đá rêu)\n\"Chê người thích nghỉ ngơi là vô tích sự ngay trước mặt Đại Tội Lười Biếng?! Vậy thì ở lại đây học cách yên lặng vĩnh viễn nhé!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Happy,
                                bossDialogue = "(Belphegor khẽ bước chân trần xuống nền cỏ rêu mát lạnh, nắm nhẹ vạt áo vest của bạn và hỏi tiếp nỗi băn khoăn cuối cùng về ngôi nhà đó)\n\"Nhưng nếu ta thật sự rời cái võng quen thuộc này để đi theo ngươi khỏi Đầm Lầy Rêu... mỗi sáng thức dậy ở nơi mới đó, ngươi lấy gì bảo đảm ta sẽ không hối hận?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Gối êm, bánh kếp nóng rưới mật, cà phê thơm—và tuyệt đối không bao giờ gọi nàng dậy sớm.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Đôi mắt buồn ngủ của Belphegor bỗng sáng long lanh đầy mãn nguyện, nàng tựa nhẹ đầu vào vai áo bạn khẽ mỉm cười)\n\"Không chuông báo thức, có bánh kếp ấm đợi sẵn khi nào mình tỉnh giấc... Lời hứa của ông chủ tiệm bánh quả nhiên biết cách đánh thẳng vào điểm yếu của Lười Biếng rồi...\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng khẽ chỉnh lại chiếc cà vạt đỏ cho Sin rồi đặt viên Dấu Ấn Lười Biếng tỏa ánh ngọc lục bảo vào tay bạn)\n\"Nhận lấy Dấu Ấn đầu tiên đi nhé—đừng để ta phải chờ bữa sáng đó quá lâu trên chặng đường tiếp theo đấy ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Yên tâm, tôi sẽ lên lịch dậy lúc 5 giờ sáng chạy bộ rèn sức khỏe cho cả hai!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Sắc mặt Belphegor tối sầm lại như mây giông, từng dây gai khổng lồ bật tung xuyên mặt đất)\n\"Năm giờ sáng?! Chạy bộ?! Kẻ dị giáo tàn nhẫn nhất lịch sử Địa Ngục—làm phân bón cho rêu ngay!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Nàng muốn nằm góc nào thì tự lo, tôi còn bận việc chinh phục mấy vùng đất khác.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Belphegor thu tay khỏi áo Sin, ánh sáng ấm áp trong mắt tan biến trong tích tắc)\n\"Hóa ra lời mời ban nãy cũng chỉ là nói cho xuôi tai... Thôi, chiếc võng rêu tuy lạnh nhưng ít ra không hứa suông.\""
                                    }
                                }
                            }
                        });

                case SinType.Greed:
                    return BuildMultiStageScenario(
                        SinType.Greed,
                        "Imper",
                        "Nữ Quỷ Canh Cửa Tham Lam",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Đứng chắn trước cánh cổng sắt vàng giữa biển cát, Imper đẩy nhẹ cặp kính đen lấp lánh ánh mặt trời sa mạc, chùm chìa khóa trên hông khẽ reo leng keng)\n\"Dừng bước, anh chàng mặc vest! Muốn qua Trạm Thu Phí Hoang Mạc Vàng để tiến sâu vào lãnh địa của Nữ Bá Tước Mammon, mọi lữ khách đều phải nộp lệ phí xứng đáng. Mở túi ra cho ta xem nào!\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Túi tôi trống trơn—nhưng đằng sau cặp kính đen đó, cô đang canh một cánh cổng quá buồn chán đúng không?\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Normal,
                                        outcomeText = "(Imper khựng tay lại trên gọng kính đen, khóe môi thoáng nhếch lên đầy bất ngờ lẫn thích thú)\n\"Ồ? Bị đoán trúng tim đen ngay từ câu đầu tiên cơ đấy... Đứng canh cái cổng đồng không mông quạnh này nhìn lũ xương khô đi qua đi lại đúng là ngán đến tận cổ thật.\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng khoanh tay tựa nhẹ vào vách đá, ánh mắt sắc sảo sau tròng kính đen quét một lượt từ đầu tới chân Sin)\n\"Nhưng nói gì thì nói, quy tắc vẫn là quy tắc của Tham Lam. Không xu dính túi thì lấy gì ra mặc cả cho xứng đáng đây?\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Chẳng có xu nào hết—đồ lính gác mau tránh ra cho tôi đi qua!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Ánh phản chiếu vàng trên tròng kính đen lóe lên lạnh ngắt, sợi xích vàng từ tay Imper quật nát cả mảng sàn dưới chân Sin)\n\"Đã rỗng túi còn dám to tiếng ra lệnh cho người giữ khóa của Hẻm Núi Cát Vàng?! Cút về đầu sa mạc mà học lại phép lịch sự!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vàng bạc chỉ là vật ngoài thân thôi, sống giản dị thanh bần mới đáng quý chứ!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Imper bật cười khẩy sau cặp kính đen, quay lưng xoay chìa khóa khóa chặt cánh cổng lại)\n\"Mang bài giảng đạo đức rỗng tuếch đó tới thuyết giảng cho mấy cây xương rồng ngoài kia nghe đi, nhà hiền triết nghèo rớt!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Imper rút một chiếc chìa khóa vàng xoay tít trên ngón tay đeo găng hở ngón, tiếp nối ngay câu hỏi mặc cả vừa rồi)\n\"Nào, kẻ tay trắng tinh quái kia. Nếu không có vàng bạc để qua cửa, vậy anh định mang cái gì ra đổi lấy đường vào gặp sếp Mammon của ta?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Một tấm vé đi thẳng tới mọi kho báu khác—nếu cô chịu bỏ trạm gác này để đi cùng tôi.\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Gò má Imper bất giác ửng hồng nhẹ sau bàn tay đang nâng gọng kính đen, chiếc răng nanh khẽ lộ ra trong nụ cười vừa ngỡ ngàng vừa hào hứng)\n\"Chà... Không mang vàng tới nộp, mà lại dám rủ thẳng người giữ khóa bỏ trạm đi săn kho báu cả Địa Ngục cùng anh?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng hắng giọng lấy lại vẻ ngầu lòi cố hữu, nhưng chiếc đuôi mũi khóa vàng phía sau vẫn khẽ ve vẩy không giấu nổi)\n\"Khẩu khí liều lĩnh đến phát thích đấy anh bạn! Nghe bùi tai hơn hẳn mấy tên lữ khách run rẩy từng quỳ ở đây.\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Không mở cửa thì đừng trách tôi tự dùng sức phá tan cánh cổng này!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Imper búng tay một cái—hàng loạt lưỡi gai vàng ròng từ nền cát bật tung lên khóa chặt mọi đường lui)\n\"Muốn dùng nắm đấm cướp khóa của ta? Nằm im đó đếm hạt cát đến sang năm đi cưng!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tôi sẽ ở lại làm chân sai vặt lau chùi chìa khóa cho cô suốt đời!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Imper lắc đầu ngao ngán, vẫy tay tiễn khách không thương tiếc)\n\"Lại một kẻ tự hạ thấp mình làm nô lệ... Chán ngắt! Thứ ta cần để bỏ cái trạm này là một cộng sự xứng tầm, chẳng phải osin!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Happy,
                                bossDialogue = "(Imper bước sát lại gần, nghiêng đầu đẩy nhẹ cặp kính đen để nhìn thẳng vào mắt Sin, chốt lại điều kiện cuối cho lời mời cộng sự vừa rồi)\n\"Đã muốn ta bỏ trạm gác và giao luôn chìa khóa thông hành vào sâu trong Hẻm Núi Cát Vàng... Vậy phần chia cho 'cộng sự đầu tiên' của anh ở chương này có gì chắc chắn nào, Sin?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Cổ phần hạng nhất trong đội—cùng bánh kếp nóng, rượu ngon và tự do khỏi cảnh giữ cổng.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Imper bật cười giòn tan, hai bên má đỏ bừng lên chẳng còn che giấu nổi dưới cặp kính đen ngầu lòi)\n\"Tự do khỏi cảnh chôn chân ngoài sa mạc, lại còn được giữ cổ phần hạng nhất bên cạnh một ông chủ tiệm bánh dám đi chinh phục cả bảy Đại Tội... Hời quá mức quy định rồi đấy!\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng tháo chiếc chìa khóa vàng sáng loáng trên hông ném gọn vào tay Sin rồi mở tung lối vào sâu trong hẻm núi)\n\"Kể từ giây phút này ta chính thức gia nhập đội của anh! Vào gặp Nữ Bá Tước Mammon đi—đừng để sếp ta biết là tôi không thu đồng lệ phí nào của anh nhé ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Mấy đồng xu lẻ còn sót trong túi áo vest này, cô cầm tạm làm tin!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Imper tối sầm mặt lại sau cặp kính đen, tung một cú đá xoáy tiễn Sin bay tuốt ra rìa bản đồ)\n\"Vừa rủ ta làm cộng sự chia kho báu cả thế giới xong lại ném ra mấy đồng xu lẻ?! Đùa giỡn với Tham Lam là tự tìm đường chết!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Cứ mở cửa trước đi, sau này thắng rồi tôi tính chia phần cho cô sau!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Imper thu chìa khóa về thắt lưng, khoanh tay lạnh lùng quay gót)\n\"Hứa hẹn miệng 'để sau tính'... Thương vụ mập mờ kiểu đó ta gặp nhiều rồi—cánh cổng đóng tại đây!\""
                                    }
                                }
                            }
                        });

                case SinType.Gluttony:
                    return BuildMultiStageScenario(
                        SinType.Gluttony,
                        "Beelzebub",
                        "Nữ Quỷ Tham Ăn",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Ngồi bên chiếc bàn tiệc dài dằng dặc nhưng trống trơn chẳng còn vị nào mới lạ, Beelzebub khẽ xoay ly rượu vang đỏ nhìn bạn)\n\"Lạ thật đấy... Một người trần lạc vào đại điện tiệc tùng nghìn năm của ta mà trên người chẳng hề toát ra mùi máu tanh hay sợ hãi—ngược lại toàn mùi bơ thơm và rượu ngọt. Ngươi là đầu bếp tự dâng mình làm món khai vị sao?~\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Ăn tôi thì xong một bữa là hết. Để tôi đứng bếp làm cho nàng trăm bữa tiệc đáng nhớ hơn.\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Đôi mắt đỏ thẫm của Beelzebub khẽ sáng rực, chiếc nĩa bạc trên tay dừng lại giữa không trung)\n\"Ôi chà... Tự biến mình từ món khai vị thành đầu bếp riêng của Đại Tội Tham Ăn cơ đấy?\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng chống cằm lên bàn, ánh nhìn bỗng trở nên nghiêm túc đầy khao khát của kẻ đã nếm chán mọi thứ tầm thường)\n\"Nhưng khoan đã anh bạn trẻ—suốt nghìn năm nay ta chưa từng thiếu sơn hào hải vị đắt tiền nhất cõi này...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Thịt tôi dai lắm, ăn vào khó tiêu chứ chẳng bổ béo gì đâu!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Beelzebub thở dài thất vọng, phẩy nhẹ tay đẩy Sin ra khỏi đại sảnh bằng luồng gió lạnh)\n\"Đã lạc vào bàn tiệc mà mở miệng câu đầu tiên đã tự chê mình dở tệ... Chẳng có chút thi vị ẩm thực nào cả!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Ăn tham thế mà vẫn đòi hỏi? Tự đi tìm gì khác mà lấp bụng đi!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Beelzebub nheo mắt cười lạnh—đàn côn trùng bóng tối tức thì ập xuống nuốt chửng ánh sáng quanh Sin)\n\"Xúc phạm khẩu vị của Nữ Hoàng Tiệc Tùng ngay trên bàn ăn của ta? Vậy ngươi chính thức trở thành món chính rồi đấy!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Beelzebub gõ nhẹ đầu ngón tay lên mặt bàn trống, tiếp tục nỗi trăn trở vừa nãy bằng giọng trầm sâu)\n\"Cao lương mỹ vị nào ta cũng ăn đến thuộc lòng hương vị rồi. Là một chủ tiệm bánh từ nhân gian, ngươi có món gì đủ sức khiến một kẻ đã chán ngấy mọi thứ như ta phải rung động lại cảm giác thèm ăn không?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Bánh kếp socola nóng hổi vừa ra chảo, phủ kem tươi và thưởng thức cùng ly rượu vang ấm.\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Khóe môi Beelzebub khẽ hé mở kinh ngạc, hương vị ấm áp mộc mạc ấy như đánh thức thứ ký ức xa xăm trong nàng)\n\"Bánh kếp làm tại nhà... ăn cùng rượu vang tối muộn sau một ngày dài ư? Món ăn bình dị mà chạm đúng vào cơn đói thật sự của linh hồn đấy chứ!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng rời khỏi chiếc ngai lớn ở đầu bàn tiệc, từng bước chậm rãi tiến sát về phía Sin)\n\"Lâu lắm rồi ta mới thấy có người nấu ăn không để khoe mẽ nguyên liệu xa xỉ, mà để vỗ về kẻ đang trống rỗng...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Rau luộc thanh đạm không dầu mỡ cho nhẹ bụng và tốt cho sức khỏe!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Mặt Beelzebub tối sầm ngay lập tức—chiếc bàn tiệc dài rung chuyển rồi hất văng Sin khỏi đại điện)\n\"Mang đồ ăn kiêng thanh đạm lên bàn tiệc của Tham Ăn?! Ta trông giống người cần ăn kiêng lắm hả?!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Mì gói nấu nhanh cho tiện, còn dư sức đi vượt mấy màn sau nữa!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Beelzebub lắc đầu chán nản, khép cánh cửa đại sảnh lại trước mặt Sin)\n\"Nấu ăn qua loa chỉ để đối phó xong chuyện... Tâm huyết đó không đủ tư cách bước vào gian bếp của ta.\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Happy,
                                bossDialogue = "(Beelzebub khẽ chạm ngón tay lên ve áo vest của bạn, ánh mắt vừa say mê vừa giữ chút ích kỷ bản năng)\n\"Vậy nếu ta trao Dấu Ấn Tham Ăn và đi theo nếm thử món bánh kếp ấm áp đó... trên bàn ăn đông đúc cùng các chị em kia, liệu ngươi có quên mất phần của riêng ta không, Sin?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Không bao giờ—mỗi tối luôn có phần bánh kếp mới nhất và thực đơn riêng chờ nàng.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Beelzebub bật cười khẽ đầy mãn nguyện, vòng tay khoác lấy cánh tay bạn chẳng buồn giấu vẻ thích thú)\n\"Luôn có một phần nóng hổi dành riêng cho ta dù bàn ăn có đông tới đâu... Anh chàng đầu bếp này biết cách trói dạ dày lẫn trái tim người khác thật đấy!\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng đặt viên Dấu Ấn Tham Ăn rực đỏ thẫm vào túi áo ngực của Sin rồi nháy mắt tinh nghịch)\n\"Nhận lấy Dấu Ấn đi quý ông mặc vest—hôm nào về tiệm, ta sẽ kiểm tra từng mẻ bánh của ngươi đấy ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Ai trả nhiều tiền công hơn thì tôi ưu tiên phần ngon hơn thôi.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Beelzebub thu tay về cười nhạt, quay lưng bước vào màn sương tím)\n\"Đem tiền bạc ra cân đo tình nghĩa trên bàn ăn thì món ngon mấy cũng hóa nguội lạnh. Kết thúc bữa tiệc ở đây nhé!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Nàng phụ tôi rửa chén đĩa xong thì phần bánh mới tới lượt!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Cả đại điện tiệc tùng rung chuyển dữ dội—Beelzebub chẳng thèm nói lời thứ hai đã tống cổ Sin về đầu ải)\n\"Bắt thực khách tối cao của Tham Ăn đi rửa bát?! Hôm nay ngươi làm miếng lót đĩa luôn đi!\""
                                    }
                                }
                            }
                        });

                case SinType.Envy:
                    return BuildMultiStageScenario(
                        SinType.Envy,
                        "Leviathan",
                        "Nữ Quỷ Đố Kỵ",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Đứng giữa rừng gương thủy tinh soi rọi hàng trăm hình ảnh lộng lẫy của chính mình, Leviathan liếc lạnh nhìn bộ vest giản dị của bạn)\n\"Thật nực cười... Trước vạn tấm gương chiếu sáng rực rỡ thế này, kẻ nào bước vào cũng phải tự ti trước hào quang của ta. Tại sao ánh mắt ngươi lại bình thản đến vậy—bộ trong mắt ngươi chẳng có gì đáng để ghen tị sao?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vì hào quang đó đẹp thật, nhưng đứng giữa ngàn tấm gương vẫn toát ra vẻ cô đơn.\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Hàng trăm mặt gương sau lưng Leviathan chợt gợn sóng nhẹ như mặt hồ bị chạm trúng đáy sâu)\n\"C-Cô đơn?! Ngươi... dám nói nữ quỷ được cả vạn tấm gương tôn vinh như ta đang cô đơn sao?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng khẽ quay mặt né tránh ánh nhìn trực diện của Sin, ngón tay siết nhẹ viên ngọc thủy tinh)\n\"Nhưng dù vậy... một kẻ đang đi tìm gặp đủ cả bảy chị em bọn ta như ngươi chắc gặp ai cũng nói những lời thấu hiểu ngọt ngào kiểu đó chứ gì!\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Quả thật chẳng có gì đáng để tôi phải bận tâm ghen tị cả.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Cơn tự ái và đố kỵ bùng nổ tức thì—Leviathan bóp nát hàng trăm mảnh gương sắc lẹm trút thẳng xuống Sin)\n\"Dám coi thường vẻ huy hoàng của ta ngay giữa thánh địa của Đố Kỵ?! Để mảnh gương cắt nát sự tự phụ của ngươi!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Xin lỗi, tại mắt tôi nhìn lâu bị chói đèn nên hơi mờ thôi...\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Leviathan bĩu môi thu hồi ánh sáng quanh phòng, quay lưng biến vào sau khung gương lớn)\n\"Chống chế ngượng ngập và nhạt nhẽo! Đừng làm mất thời gian của ta với mấy câu bào chữa trẻ con đó.\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Disappointed,
                                bossDialogue = "(Hàng gương đồng loạt xoay thẳng góc chiếu về phía bạn, Leviathan nheo mắt truy vấn tiếp nỗi nghi ngờ vừa rồi)\n\"Đừng đánh trống lảng nữa. Ngươi đi gặp hết người này tới người khác trong Thất Đại Tội—vậy nói thật đi, trong sáu chị em của ta, ai mới là người khiến ngươi ấn tượng nhất?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Mỗi người một vẻ, nhưng khoảnh khắc này thì không tấm gương nào sáng hơn người trước mặt tôi.\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Đôi tai nhọn của Leviathan đỏ ửng lên sau mái tóc dài, mọi tấm gương quanh phòng bất giác chỉ phản chiếu duy nhất gương mặt ngượng ngùng ấy)\n\"Chậc... Biết rõ ta nhạy cảm chuyện hơn thua mà vẫn trả lời khéo đến mức không bắt bẻ nổi là sao chứ?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng bước nhẹ tới gần, hạ bớt lớp mặt nạ kiêu căng để lộ chút bất an ẩn giấu bấy lâu)\n\"Nhưng lời khen trong một khoảnh khắc thì dễ nói lắm... Ta sợ nhất là cảm giác bị bỏ quên phía sau khi mọi người cùng đứng chung một mái nhà.\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Chắc chắn là Lucifer—Nữ Vương luôn đứng đầu mà!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Nêu tên chị gái làm người nổi bật nhất trước mặt Đố Kỵ—cả rừng gương vỡ vụn thành cơn bão thủy tinh nghiền nát Sin)\n\"Lúc nào cũng là Lucifer đứng đầu! Đã ngưỡng mộ chị ta đến thế thì cút khỏi phòng gương của ta ngay!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tôi chẳng quan tâm so sánh ai cả, chỉ muốn xong việc rồi đi tiếp thôi.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Leviathan khép chặt hàng gương lại, vẻ ấm áp thoáng qua tắt lịm hoàn toàn)\n\"Thờ ơ lạnh nhạt như đi trả bài... Sự vô tâm đó còn đáng ghét hơn cả lời chê bai thẳng mặt!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Leviathan nhìn vào hình ảnh hai người phản chiếu trong tấm gương lớn, đặt nốt câu hỏi về nỗi sợ bị bỏ quên ban nãy)\n\"Nếu ta giao Dấu Ấn Đố Kỵ và bước vào căn nhà đầy quỷ nữ cá tính của ngươi... làm sao ta chắc rằng mình sẽ không bị lu mờ giữa họ?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Mỗi sáng luôn có tách trà nóng đặt riêng trước mặt nàng—và tôi không bao giờ thiên vị sau lưng ai.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Nỗi bất an trong mắt Leviathan tan biến nhường chỗ cho nụ cười kiêu hãnh dịu dàng hiếm hoi)\n\"Ghi sổ lời hứa tách trà buổi sáng đấy nhé! Chỉ cần ngươi luôn công bằng và nhìn thẳng về phía ta như lúc này... ta chẳng việc gì phải đố kỵ với bất kỳ ai nữa.\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng khẽ đặt viên Dấu Ấn Đố Kỵ trong suốt như pha lê vào túi áo ngực của Sin)\n\"Coi như ngươi vượt qua bài kiểm tra của Phòng Gương rồi đấy—mau đi tiếp đi, đừng để các chị em khác giành mất chỗ ngồi của ta ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Cứ ngoan ngoãn nghe lời thì tự nhiên sẽ được tôi để ý nhiều hơn thôi.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Ánh mắt Leviathan lạnh đi trước thái độ ban ơn bề trên—mảnh gương sắc lẹm lập tức hạ màn)\n\"Ta hỏi sự trân trọng, chứ không xin bố thí tình cảm kiểu ban ơn! Cút ngay!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vào đó rồi nàng tự tìm cách cạnh tranh nổi bật hơn họ đi chứ.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Leviathan lắc đầu cười nhạt rồi xóa sạch lối thoát bằng một cái búng tay)\n\"Đẩy người ta vào vòng ganh đua vô tận chỉ để tiêu khiển... Thật vô trách nhiệm hết chỗ nói!\""
                                    }
                                }
                            }
                        });

                case SinType.Wrath:
                    return GetBehemothScenario();

                case SinType.Lust:
                    return BuildMultiStageScenario(
                        SinType.Lust,
                        "Asmodeus",
                        "Nữ Quỷ Dâm Dục",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Đôi mắt hồng ánh lên hình trái tim rực sáng, Asmodeus bước sát lại gần chạm nhẹ lên ve áo vest và lắng nghe nhịp tim của bạn)\n\"Gần thêm chút nữa đi quý ông mặc vest~ Tim anh đập nhanh hơn khi ở gần ta kìa... Nhưng ánh mắt anh lại tỉnh táo lạ thường, chẳng giống lũ phàm nhân mê muội trước kia chút nào. Anh thật sự muốn tìm gì ở đây?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Đứng trước mỹ nhân thế này tim không loạn nhịp mới là giả—nhưng tôi muốn đi cùng nàng lâu dài.\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Asmodeus khẽ reo lên, hai tay áp lên gò má đang ửng hồng vì bất ngờ xen lẫn thích thú cực độ)\n\"Ái chà~ Thừa nhận bản thân bị rung động không chút ngại ngùng, lại còn nói chuyện đường dài nữa sao?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng xoay nhẹ một vòng rồi ghé sát lại, giọng bỗng dịu xuống pha chút tò mò chân thành)\n\"Mấy gã từng tới đây toàn nói yêu đương bay bổng cho qua chuyện, rồi hễ đụng thử thách thật sự là co giò chạy mất...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tránh ra, tôi chỉ lấy Dấu Ấn rồi về tiệm bánh của tôi thôi.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Asmodeus bĩu môi hờn dỗi, những sợi dây gai hồng tức thì quấn chặt lấy Sin kéo ngược ra cửa)\n\"Lạnh như tảng đá vậy mà cũng lạc vào điện Dâm Dục sao? Về nướng bánh một mình tiếp đi nhé!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Hành động của cô quá sỗ sàng và thiếu đứng đắn rồi đấy!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Đôi mắt trái tim tối sầm lại trước lời giáo huấn khắt khe—cả căn phòng phủ kín làn khói hồng ngạt thở)\n\"Giảng đạo đức trước mặt Đại Tội Dâm Dục?! Để ta dạy lại anh thế nào là mất kiểm soát nhé!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Asmodeus chống cằm nhìn thẳng vào mắt Sin, nối tiếp mối nghi ngờ về những gã đàn ông hời hợt vừa rồi)\n\"Vậy một ông chủ tiệm bánh bình thường như anh có chiêu gì đặc biệt hơn đám miệng lưỡi trơn tru đó để khiến ta tin vào chữ 'lâu dài'?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Một buổi tối lãng mạn tự tay chuẩn bị—bánh nóng, rượu vang và sự lắng nghe thật lòng.\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Asmodeus đỏ mặt tía tai, đôi mắt trái tim rung rinh liên hồi như lần đầu biết rung động thật sự)\n\"Bánh tự làm... rượu ngon... và chịu ngồi lắng nghe cả những điều ta chưa từng nói ra?! Nghe còn ngọt ngào hơn mọi câu tán tỉnh trên đời!!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng ôm ngực thở khẽ, nở nụ cười rạng rỡ mà vẫn thoáng chút e dè hiếm thấy)\n\"Được lắm anh bạn~ Nhưng nói thật cho ta biết một điều cuối này thôi nhé...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vì tôi sở hữu sức mạnh chinh phục bất bại không ai địch nổi!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Asmodeus ngáp dài chán nản rồi quay lưng khép màn nhung hồng lại)\n\"Nghe như lời thoại truyện tranh thiếu nhi vậy... Chẳng có chút chân thành hay quyến rũ nào cả!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Thật ra tôi cũng chưa từng nghĩ xa đến chuyện đó đâu...\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Asmodeus trừng mắt giận dữ khi nghe lời thoái thác—cây roi hồng giáng xuống khóa chặt lối ra)\n\"Đùa giỡn với trái tim người khác rồi bảo chưa nghĩ xa?! Đáng đời cho kẻ thiếu nghiêm túc!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Happy,
                                bossDialogue = "(Asmodeus đan nhẹ ngón tay vào tay áo Sin, hỏi nốt điều nàng bận tâm nhất sau lời hứa buổi tối lãng mạn vừa rồi)\n\"Một buổi tối như thế giữa ngôi nhà có đủ cả các chị em khác... Liệu anh có dám công khai nắm tay ta bước đi mà không hề e ngại ánh nhìn của họ chứ, Sin?~\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Đi bên nàng là niềm tự hào—nắm tay công khai chứ việc gì phải giấu giếm ai.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Asmodeus khẽ reo lên sung sướng rồi ôm chầm lấy cánh tay Sin chẳng chút do dự)\n\"Không giấu giếm, không né tránh! Anh chàng ngầu nhất mà ta từng gặp suốt cả nghìn năm đây rồi ♥\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng trao Dấu Ấn Dâm Dục rực sắc hồng ấm áp vào tay bạn rồi nháy mắt tinh nghịch)\n\"Nhận lấy Dấu Ấn đi Sin~ Đừng quên buổi tối bánh nóng rượu ngon anh đã hứa với ta đấy nhé ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Chắc mình giữ bí mật riêng cho đỡ phiền phức với mọi người hơn.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Asmodeus cụp mắt buông tay Sin ra, lặng lẽ lùi vào bóng tối)\n\"Tình cảm giấu giếm lén lút thì mãi mãi chẳng thể đứng dưới ánh sáng... Tạm biệt nhé, kẻ nhát gan.\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tôi còn nhiều người khác phải bận tâm, nàng tự lo phần mình trước đi.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Sự vô tâm châm ngòi tức thì cho cơn giận ái tình—chiếc lồng thép hồng khép sập lại trong nháy mắt)\n\"Nói thẳng ra mặt là chẳng thèm để tâm?! Vậy ở lại đây mà nếm trải sự cô độc vĩnh viễn đi!\""
                                    }
                                }
                            }
                        });

                case SinType.Pride:
                    return BuildMultiStageScenario(
                        SinType.Pride,
                        "Lucifer",
                        "Nữ Vương Kiêu Ngạo",
                        new List<DialogueStage>
                        {
                            new DialogueStage
                            {
                                stageId = "q1",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Ngồi uy nghi trên ngai đá hắc diện thạch, Nữ Vương Lucifer khẽ xoay ly rượu vang đỏ thẫm trong tay, ánh nhìn kiêu kỳ khóa chặt lấy bạn)\n\"Thì ra kẻ phàm trần mang tên Sin làm rung chuyển cả sáu tầng Địa Ngục trước đó chính là ngươi. Quỳ xuống hành lễ trước Nữ Vương tối cao đi, rồi ta sẽ xét xem liệu có ban cho ngươi đặc ân giữ lại mạng sống mà quay về tiệm bánh cũ hay không.\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Tôi không quỳ trước ai cả. Tôi đến để mời Nữ Vương rời khỏi cái ngai này đi cùng tôi.\"",
                                        isCorrect = false,
                                        nextStageId = "q2",
                                        resultingEmotion = BossEmotion.Normal,
                                        outcomeText = "(Ly rượu vang trên tay Lucifer dừng hẳn lại giữa không trung; sau một thoáng tĩnh lặng rợn người, nàng bật cười trầm đầy hứng thú)\n\"Ngươi... đứng dưới ngai vàng của Kiêu Ngạo mà từ chối quỳ gối, lại còn dám mời ta làm đồng hành của một chủ tiệm bánh phàm trần ư?!\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng đặt ly rượu xuống tay vịn, đứng dậy bước chậm xuống bậc thềm với khí thế áp đảo)\n\"Ít ra sống lưng của ngươi còn thẳng hơn hàng triệu kẻ từng bò tới đây. Nhưng mời được sáu đứa em ta đi cùng vẫn chưa phải bảo chứng để lay chuyển Nữ Vương...\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Xin Nữ Vương tha mạng! Tôi chỉ muốn xin đường quay về nhà an toàn thôi!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Lucifer nhếch mép khinh miệt, búng nhẹ ngón tay xóa sạch mọi bước tiến của Sin khỏi đại sảnh)\n\"Kẻ run rẩy cầu xin tha mạng ngay khi vừa thấy ngai vàng... Chẳng hiểu sao sáu đứa em ta lại để một tên hèn nhát đi tới tận đây!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Bà cũng chỉ là ải cuối cùng thôi—mau giao Dấu Ấn ra cho gọn!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Lòng kiêu hãnh tối cao bị chà đạp thẳng mặt—luồng ma lực hắc ám nổ tung nghiền nát cả sàn đá)\n\"Dám gọi Nữ Vương tối cao của Thất Đại Tội là 'ải cuối cùng'? Ngươi chưa đủ tư cách nhìn thấy bình minh ngày mai đâu!\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q2",
                                initialEmotion = BossEmotion.Normal,
                                bossDialogue = "(Lucifer khoanh tay đứng đối diện bạn, đôi sừng trắng uy nghi ánh lên sắc lạnh khi tiếp tục truy xét lý do vừa nãy)\n\"Đám em gái của ta có thể bị thuyết phục bởi đồ ngọt, sự thấu hiểu hay những bản giao kèo. Nhưng ta là Kiêu Ngạo tối cao đứng trên vạn quỷ—tại sao ta phải hạ mình rời bỏ ngai vàng Địa Ngục để bước theo ngươi?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Bởi đứng trên ngai vàng cô độc một mình hàng nghìn năm cũng chán ngắt rồi, đúng không Nữ Vương?\"",
                                        isCorrect = false,
                                        nextStageId = "q3",
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Lucifer khựng người suốt mấy nhịp thở; lớp băng kiêu ngạo bao quanh gương mặt tuyệt mỹ bỗng nứt ra một khe hở dịu dàng rất khẽ)\n\"Hừm... Đúng là một kẻ nhìn xuyên qua lớp áo giáp hào nhoáng đến đáng ghét.\"",
                                        reactionLines = new List<string>
                                        {
                                            "(Nàng khẽ quay mặt giấu chút bối rối, nhấc một chiếc ly khác rót đầy rượu vang đỏ sánh)\n\"Khi tất cả chỉ biết quỳ mọp sợ hãi, kẻ đứng trên đỉnh cao cũng chỉ có một mình... Nhưng muốn mời Nữ Vương xuống trần, một câu chạm trúng tim đen vẫn chưa đủ đâu.\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vì thiếu bà thì bộ sưu tập bảy Dấu Ấn của tôi bị khuyết mất một mảnh!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Ánh mắt Lucifer rực sáng tia sấm sét—nàng nâng tay giáng đòn trừng phạt tức thì)\n\"Coi Nữ Vương Địa Ngục như một con tem trong bộ sưu tập?! Sự ngạo mạn ngu xuẩn đó đủ tiễn ngươi xuống vực sâu rồi!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Vì tôi hứa sẽ lập đền thờ tôn thờ ngài như thần linh!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Lucifer thở dài ngán ngẩm, đặt mạnh ly rượu xuống rồi quay lưng bước lên ngai)\n\"Tôn thờ với chẳng sùng bái—dưới chân ngai này hàng vạn kẻ nịnh bợ đang quỳ sẵn rồi. Ta tưởng ngươi khác bọn họ chứ.\""
                                    }
                                }
                            },
                            new DialogueStage
                            {
                                stageId = "q3",
                                initialEmotion = BossEmotion.Happy,
                                bossDialogue = "(Lucifer đưa nhẹ chiếc ly rượu vang thứ hai về phía Sin, nụ cười kiêu sa pha lẫn nét thử thách sau lời thừa nhận cô độc vừa rồi)\n\"Nếu ta thật sự bỏ lại cả cung điện hắc diện thạch và vương miện cô độc này để đi cùng ngươi... thế giới của một chủ tiệm bánh nhỏ bé lấy gì ra để xứng đáng tiếp đãi Nữ Vương?\"",
                                choices = new List<DialogueChoice>
                                {
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Không có cung điện—chỉ có rượu vang, bánh kếp nóng trên sofa và cả sáu cô em gái đang chờ ngài.\"",
                                        isCorrect = true,
                                        resultingEmotion = BossEmotion.Happy,
                                        outcomeText = "(Lucifer bật cười rạng rỡ chẳng còn giữ chút khoảng cách nào, khẽ chạm ly rượu vang cùng bạn với ánh mắt đầy tán thưởng)\n\"Bánh kếp nóng ăn kèm rượu vang đỏ trên chiếc sofa ấm, cùng đầy đủ cả sáu đứa em ngang ngạnh của ta... Một lời mời quá bình dị mà lại cao quý đến mức ta chẳng thể từ chối, Sin!\"",
                                        victoryFollowUpDialogues = new List<string>
                                        {
                                            "(Nàng trao chiếc Dấu Ấn Kiêu Ngạo cuối cùng, thắp sáng trọn vẹn cả bảy mảnh vòng tròn ma thuật rực rỡ)\n\"Cầm lấy Dấu Ấn thứ bảy đi, ông chủ tiệm bánh—từ giờ căn nhà nhỏ đó chính thức có Nữ Vương Địa Ngục đồng hành rồi đấy ♥\""
                                        }
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Căn hộ hơi chật chút nhưng chịu khó ở ghép chung cũng vui mà.\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Disappointed,
                                        outcomeText = "(Lucifer nhướng mày thất vọng, thu lại chiếc ly rượu rồi quay phắt về ngai vàng)\n\"Nói thẳng với Nữ Vương Kiêu Ngạo là về chui rúc trong căn hộ chật chội?! Đợi dọn nhà rộng rãi ra rồi hãy quay lại mời ta!\""
                                    },
                                    new DialogueChoice
                                    {
                                        choiceText = "\"Ở thế giới đó ngài cũng phải tự đi làm phụ giúp tiền nhà với tôi đấy nhé!\"",
                                        isCorrect = false,
                                        isBadEnd = true,
                                        resultingEmotion = BossEmotion.Angry,
                                        outcomeText = "(Lucifer sững lại ba giây rồi cho cả đại sảnh nổ tung trong ngọn lửa hắc ám)\n\"Mời Nữ Vương Địa Ngục về để... đi làm thuê trả tiền nhà?! Cút khỏi tầm mắt ta ngay lập tức!\""
                                    }
                                }
                            }
                        });

                default:
                    return null;
            }
        }

        public static SinJudgmentScenario GetBehemothScenario()
        {
            return BuildMultiStageScenario(
                SinType.Wrath,
                "Behemoth",
                "Đại Diện Phẫn Nộ — Đao Phủ Cỗ Máy Tội Lỗi",
                new List<DialogueStage>
                {
                    new DialogueStage
                    {
                        stageId = "q1",
                        initialEmotion = BossEmotion.Disappointed,
                        bossDialogue = "(Cỗ Máy Phẫn Nộ nổ tung thành từng mảnh thép nung chảy. Behemoth khuỵu một gối giữa làn tro tàn, thở dốc nhìn trân trối người phàm trần vẫn đứng vững trước mặt)\n\"Hộc... hộc... Không thể tin được! Cỗ máy phán quyết bất khả chiến bại của ta lại bị ngươi đá nát hoàn toàn sao?! Nhưng điều khiến ta điên đầu hơn cả là—tại sao cả Belphegor lẫn Mammon đều tự nguyện đứng ra bảo vệ một kẻ phàm trần như ngươi?!\"",
                        choices = new List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "\"Vì tôi chẳng tới để tiêu diệt họ—tôi mời họ cùng về ăn bánh kếp và thưởng rượu bên tôi.\"",
                                isCorrect = false,
                                nextStageId = "q2",
                                resultingEmotion = BossEmotion.Happy,
                                outcomeText = "(Gò má Behemoth bỗng ửng đỏ giữa lớp tro bụi nóng bỏng, đôi găng tay gai sắt khẽ siết chặt lại đầy bối rối)\n\"C-Cái gì?! Xuyên qua ba tầng địa ngục, đánh sập cả Cỗ Máy Phẫn Nộ của ta... rốt cuộc chỉ để rủ lũ ác quỷ tụi ta về nhà ăn bánh kếp và uống rượu sao?!\"",
                                reactionLines = new List<string>
                                {
                                    "(Nàng vội ngoảnh mặt đi giấu ánh nhìn dao động, chiếc đuôi quỷ phía sau khẽ quất nhẹ xuống sàn thép)\n\"Ngươi... thật sự là kẻ phàm trần điên khùng và cứng đầu nhất từng đặt chân vào Pháo Đài này đấy, Sin.\""
                                }
                            },
                            new DialogueChoice
                            {
                                choiceText = "\"Tôi vượt qua xiềng xích chỉ để nói: đôi mắt rực lửa của cô thật sự rất cuốn hút!\"",
                                isCorrect = false,
                                nextStageId = "q2",
                                resultingEmotion = BossEmotion.Happy,
                                outcomeText = "(Đôi mắt cam rực của Behemoth mở lớn ngỡ ngàng, gương mặt đỏ bừng lên chẳng kém gì lò dung nham dưới vực)\n\"Đ-Đồ vô liêm sỉ!! Đứng giữa đống đổ nát của pháo đài mà dám nhìn thẳng vào mặt Đao Phủ Phẫn Nộ buông lời khen ngợi tỉnh bơ vậy sao?!\"",
                                reactionLines = new List<string>
                                {
                                    "(Nàng vội hắng giọng dùng găng tay gai che bớt nửa mặt, nhưng khóe môi vẫn khẽ nhếch lên không giấu nổi)\n\"Hừm... Đừng tưởng mấy lời khen sỗ sàng đó làm ta quên mất mục đích thật sự của ngươi khi bước tới đây!\""
                                }
                            }
                        }
                    },
                    new DialogueStage
                    {
                        stageId = "q2",
                        initialEmotion = BossEmotion.Normal,
                        bossDialogue = "(Behemoth chống tay đứng thẳng dậy, ngọn lửa quanh vai nàng giờ chỉ còn lại quầng sáng ấm áp rực rỡ thay cho sát khí ban đầu)\n\"Nói thật đi, ông chủ tiệm bánh... Khi vòng dịch chuyển đưa ngươi rơi xuống thế giới khắc nghiệt này, ngươi hoàn toàn có thể quay đầu tìm đường trốn về căn bếp yên bình kia. Tại sao ngươi lại chọn đi tiếp và thu phục cả những Đại Tội như bọn ta?\"",
                        choices = new List<DialogueChoice>
                        {
                            new DialogueChoice
                            {
                                choiceText = "\"Bởi hành trình chinh phục vùng đất mới này sẽ khuyết mất một mảnh ghép nếu thiếu Nữ Vương Phẫn Nộ.\"",
                                isCorrect = true,
                                resultingEmotion = BossEmotion.Happy,
                                outcomeText = "(Behemoth sững người một thoáng rồi bật cười khẽ—nụ cười hiếm hoi nhưng rạng rỡ hơn bất kỳ ngọn lửa nào từng cháy trong pháo đài)\n\"Dám đặt ta vào mảnh ghép không thể thiếu bên cạnh Belphegor và Mammon cơ đấy... Khẩu khí ngang ngược y hệt cách ngươi đá vỡ từng sợi xích phán quyết của ta vậy, Sin!\"",
                                victoryFollowUpDialogues = new List<string>
                                {
                                    "(Nàng tung Dấu Ấn Phẫn Nộ khắc hình Rồng Lửa sáng chói vào lòng bàn tay Sin rồi khoanh tay ngoảnh mặt đi)\n\"Nhận lấy Dấu Ấn Rồng Lửa đi! Nếu trở về mà bánh kếp nguội lạnh hay thiếu mất ly rượu vang như lời đồn... Cỗ Máy Phẫn Nộ sẽ khởi động lại ngay giữa phòng khách nhà ngươi đấy ♥\""
                                }
                            },
                            new DialogueChoice
                            {
                                choiceText = "\"Vì sau lớp giáp gai sắt và ngọn lửa giận dữ kia, tôi biết cô cũng mỏi mệt muốn có người hiểu mình.\"",
                                isCorrect = true,
                                resultingEmotion = BossEmotion.Happy,
                                outcomeText = "(Đôi mắt hổ phách rực lửa khẽ rung động mạnh, Behemoth đỏ mặt tía tai quay ngoắt đi giấu khuôn mặt nóng bừng)\n\"Im... im ngay đi!! Đao Phủ Địa Ngục thì biết mệt mỏi gì chứ?! ...Hừ, nhưng nếu có một kẻ lì lợm đến mức chịu đựng được cả ba tầng xiềng xích để nói câu đó thì...\"",
                                victoryFollowUpDialogues = new List<string>
                                {
                                    "(Behemoth khẽ gõ găng tay gai xuống sàn, trao Dấu Ấn Phẫn Nộ rực cháy vào tay Sin với vẻ miễn cưỡng đầy dịu dàng)\n\"Coi như ngươi được phép mang Dấu Ấn Phẫn Nộ và cả ta rời khỏi cái pháo đài nóng nực này! Mau dẫn đường đi, kẻo ta đổi ý đấy ♥\""
                                }
                            }
                        }
                    }
                });
        }

        public static List<CutsceneDialogueLine> GetSinMachineIntroLines()
        {
            return new List<CutsceneDialogueLine>
            {
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ — Đao Phủ Pháo Đài",
                    emotion = BossEmotion.Angry,
                    dialogueText = "(Cánh Cổng Phẫn Nộ rung chuyển dữ dội ngay khi Sin vừa bước qua bài kiểm tra của Imphero. Hàng loạt xiềng xích rực đỏ trồi lên từ vực thẳm bao vây lấy cây cầu)\n\"DỪNG LẠI NGAY, KẺ PHÀM TRẦN! Cả thư ký của ta ngươi cũng dám lôi kéo, rồi còn dắt theo cả những Đại Tội rời bỏ ngai vàng tới tận đây sao?!\"",
                    sfxHook = "intro",
                    screenShake = true
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ — Đao Phủ Pháo Đài",
                    emotion = BossEmotion.Normal,
                    dialogueText = "(Từ làn khói dung nham, nữ quỷ cao lớn với cặp sừng nứt lửa và đôi găng tay gai sắt đáp mạnh xuống bệ chỉ huy phía trên)\n\"Ta là BEHEMOTH — Chủ Nhân Chương Ba và Đao Phủ Pháo Đài Phẫn Nộ! Sự ngạo mạn của ngươi sẽ kết thúc ngay trên cây cầu phán quyết này!\"",
                    sfxHook = "land",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ — Đao Phủ Pháo Đài",
                    emotion = BossEmotion.Angry,
                    dialogueText = "(Bởi tội lỗi của ngươi đã vượt quá giới hạn dung thứ, đôi mắt Behemoth bùng tia sét đỏ khiến hai hàng bánh răng thép hai bên cầu đồng loạt gầm rú chuyển động)\n\"Hãy gánh chịu toàn bộ cơn thịnh nộ của pháo đài đi... KHỞI ĐỘNG CỖ MÁY PHẪN NỘ!!\"",
                    sfxHook = "machine_start",
                    screenShake = true
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ — Đao Phủ Pháo Đài",
                    emotion = BossEmotion.Angry,
                    dialogueText = "\"Giữ chặt 4 ngọn lửa sinh mạng dưới chân đi! Né tránh mưa xích, vượt qua bẫy gai hai đầu cầu, và ĐÁ NÁT XÍCH NEO ở cuối đợt nếu ngươi đủ bản lĩnh sống sót!\"",
                    sfxHook = "bind",
                    screenShake = true
                }
            };
        }

        public static List<CutsceneDialogueLine> GetPhase1ClearLines()
        {
            return new List<CutsceneDialogueLine>
            {
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ",
                    emotion = BossEmotion.Disappointed,
                    dialogueText = "(Cặp Xích Neo tầng một nổ tung thành từng mảnh bụi sắt giữa không trung. Behemoth nhíu mày nhìn xuống cây cầu vừa tạm dừng chuyển động)\n\"Hừm... Đá nát được cả cặp xích mở màn của ta sao? Khá hơn hẳn lũ linh hồn vừa nghe tiếng bánh răng đã khuỵu gối rồi đấy...\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "belphegor",
                    speakerName = "BELPHEGOR",
                    speakerTitle = "Đại Diện Lười Biếng",
                    emotion = BossEmotion.Sad,
                    dialogueText = "(Nghe tiếng máy móc gầm vang vừa dứt, thiếu nữ áo rêu khẽ ló đầu ra từ mép cầu, dụi mắt ngái ngủ nhìn Behemoth)\n\"Ngáp... Khả năng chịu đòn của cậu ta đáng gờm lắm đấy Behemoth... Ồn ào thế này làm tớ tỉnh hết cả giấc ngủ rồi, đừng cố chấp chặn đường nữa...\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "belphegor",
                    speakerName = "BELPHEGOR",
                    speakerTitle = "Đại Diện Lười Biếng",
                    emotion = BossEmotion.Happy,
                    dialogueText = "(Belphegor quay sang Sin khẽ giơ tay cổ vũ với nụ cười dịu dàng nhớ lại giao ước ở Đầm Lầy Rêu)\n\"Cố gắng qua cửa này nhé Sin... Cậu vẫn còn nợ tớ bữa bánh kếp ấm, tách cà phê ngon và một buổi sáng không chuông báo thức đấy, đừng có gục ở đây nha~\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ",
                    emotion = BossEmotion.Angry,
                    dialogueText = "(Nghe Belphegor nhắc đến bánh kếp và cổ vũ công khai ngay trước mặt, ngọn lửa quanh găng tay Behemoth bùng phát dữ dội gấp đôi)\n\"IM NGAY, BELPHEGOR!! Chị em Đại Tội mà lại đi đứng ngoài cổ vũ cho kẻ phạm tội vì mấy chiếc bánh kếp?! ĐỂ XEM PHASE 2 TĂNG TỐC NGHIỀN NÁT NGƯƠI THẾ NÀO!!\"",
                    sfxHook = "spell",
                    screenShake = true
                }
            };
        }

        public static List<CutsceneDialogueLine> GetPhase2ClearLines()
        {
            return new List<CutsceneDialogueLine>
            {
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Đại Diện Tội Phẫn Nộ",
                    emotion = BossEmotion.Angry,
                    dialogueText = "(Hai trụ Xích Neo tầng hai tiếp tục vỡ tan tành thành mưa tia lửa! Behemoth nghiến răng gầm vang)\n\"KHÔNG THỂ NÀO!! Ngay cả tầng xiềng xích thứ hai cũng bị tên chủ tiệm bánh cứng đầu này đá nát?! Xương cốt ngươi đúc bằng thép hay sao hả?!\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "mammon",
                    speakerName = "MAMMON",
                    speakerTitle = "Nữ Bá Tước Tham Lam",
                    emotion = BossEmotion.Normal,
                    dialogueText = "(Ánh kim sa mạc khẽ lóe sáng ngay bên rìa cây cầu; Nữ Bá Tước Mammon khoanh tay nhướn mày nhìn thẳng lên đài chỉ huy)\n\"Thế là đủ chứng minh rồi đấy, Behemoth. Cô còn định hành hạ món đầu tư đắt giá của ta đến bao giờ nữa đây?\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "mammon",
                    speakerName = "MAMMON",
                    speakerTitle = "Nữ Bá Tước Tham Lam",
                    emotion = BossEmotion.Happy,
                    dialogueText = "(Mammon tung đồng tiền cổ trên đầu ngón tay, khẽ cười đầy tự đắc nhớ tới bản khế ước tại Hẻm Núi Cát Vàng)\n\"Người này đã đặt cược cả bản thân lẫn chiến lợi phẩm vào hợp đồng độc quyền với ta. Cô mà làm hỏng dù chỉ một góc áo vest của hắn, cả Pháo Đài Phẫn Nộ cũng chẳng đủ bồi thường cổ tức cho ta đâu!\"",
                    sfxHook = "",
                    screenShake = false
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Chủ Nhân Phẫn Nộ",
                    emotion = BossEmotion.Angry,
                    dialogueText = "(Nghe Mammon đòi bồi thường cổ tức ngay giữa trận chiến sinh tử, Behemoth nổi trận lôi đình phóng luồng sấm lửa xuống mặt cầu)\n\"ĐẦU TƯ VỚI CHẲNG CỔ TỨC?! Mấy tờ khế ước vàng bạc của ngươi, MAMMON, lẫn lời hứa bánh kếp của BELPHEGOR đều vô nghĩa trước PHÁN QUYẾT TỐI THƯỢNG của ta!!\"",
                    sfxHook = "land",
                    screenShake = true
                },
                new CutsceneDialogueLine
                {
                    speakerId = "behemoth",
                    speakerName = "BEHEMOTH",
                    speakerTitle = "Chủ Nhân Phẫn Nộ",
                    emotion = BossEmotion.Angry,
                    dialogueText = "\"Đứng vững nếu còn đủ sức đi, Sin!! MỞ TOÀN BỘ XÍCH PHÁN QUYẾT — PHASE 3 CÔNG SUẤT TỐI ĐA!!\"",
                    sfxHook = "spell",
                    screenShake = true
                }
            };
        }
    }
}
