using UnityEngine;

public class PhoneChargingPuzzle : MonoBehaviour
{
    // Vai trò (SRP - Logic): Quản lý câu đố chiếc điện thoại cũ hết pin (tách riêng với UI, KHÔNG tham chiếu Canvas/TMP/Button).
    // Yêu cầu:
    // - Kế thừa lớp nền Puzzle và Interface tương tác phù hợp (gắn lên PF_DeadPhone_3D).
    // - Khi chưa tìm thấy dây sạc trong Vali: tương tác chỉ bắn độc thoại báo máy hết pin, cần tìm sạc trong vali.
    // - Khi đã có dây sạc: mở panel sạc (chuyển Player sang puzzleState), quản lý 4 trạng thái:
    //   1) Dead (chờ UI báo người chơi đã kéo dây sạc cắm vào cổng)
    //   2) Charging (đợi vài giây sạc pin rồi tự chuyển sang Lockscreen)
    //   3) Lockscreen (nhập mật khẩu 6 số 101206 từ ngày sinh 10/12/2006 trên CCCD Nguyễn Công Bằng)
    //   4) DraftMessage (mở khóa thành công -> hiện tin nhắn nháp dẫn tới tủ quần áo bí mật, bật cờ StoryFlag.PhoneUnlocked & LastTenantMessageRead, gọi CompletePuzzle()).
    // - Bắn Event ra ngoài cho PhoneChargingUI lắng nghe (đổi trạng thái màn hình, đổi chuỗi passcode, nhập sai, đóng/mở panel).
    // - Mở các hàm public để UI gọi ngược vào (báo đã cắm sạc, nhập số, xóa, xác nhận, đóng panel trả Player về freeState).
}
